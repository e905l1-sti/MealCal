using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace MealCal;

public static class PasswordSecurity
{
    private const string Algorithm = "pbkdf2-sha256";
    private const int Iterations = 600_000;
    private const int SaltLength = 16;
    private const int HashLength = 32;
    private static readonly object MigrationLock = new();
    private static bool migrationComplete;

    // Creates a salted PBKDF2 password hash rather than storing plaintext.
    public static string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        byte[] salt = RandomNumberGenerator.GetBytes(SaltLength);
        byte[] digest = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashLength);
        try { return $"{Algorithm}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(digest)}"; }
        finally { CryptographicOperations.ZeroMemory(digest); }
    }

    // Verifies a password against its stored hash with a constant-time comparison.
    public static bool Verify(string password, string? storedHash)
    {
        if (!TryParse(storedHash, out int iterations, out byte[] salt, out byte[] expected)) return false;
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, HashLength);
        try { return CryptographicOperations.FixedTimeEquals(actual, expected); }
        finally { CryptographicOperations.ZeroMemory(actual); CryptographicOperations.ZeroMemory(expected); }
    }

    // Checks whether the value follows the supported password hash format.
    public static bool IsHash(string? value) => TryParse(value, out _, out _, out _);

    // Validates and decodes the stored hash parameters, salt and digest.
    private static bool TryParse(string? value, out int iterations, out byte[] salt, out byte[] digest)
    {
        iterations = 0; salt = Array.Empty<byte>(); digest = Array.Empty<byte>();
        if (string.IsNullOrEmpty(value) || value.Length > 255) return false;
        string[] parts = value.Split('$');
        if (parts.Length != 4 || parts[0] != Algorithm ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations) ||
            iterations < Iterations || iterations > 5_000_000) return false;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            digest = Convert.FromBase64String(parts[3]);
            return salt.Length == SaltLength && digest.Length == HashLength;
        }
        catch (FormatException) { return false; }
    }

    // Runs the legacy-password migration once per application process.
    public static void EnsureMigrated(SqlConnection connection)
    {
        lock (MigrationLock)
        {
            if (migrationComplete) return;
            MigrateExistingPasswords(connection);
            migrationComplete = true;
        }
    }

    // The previous MealCal versions stored passwords directly in password_hash.
    // Migration is transactional and verifies every converted value before committing.
    // Converts plaintext passwords to hashes while preserving existing valid hashes.
    public static (int Converted, int ExistingHashes) MigrateExistingPasswords(SqlConnection connection)
    {
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        EnsureStorage(connection, transaction);
        var legacy = new List<(int Id, string Password)>();
        int alreadyHashed = 0;
        using (var select = new SqlCommand("SELECT user_id,password_hash FROM dbo.Users WITH (UPDLOCK,HOLDLOCK)", connection, transaction))
        using (var reader = select.ExecuteReader())
        {
            while (reader.Read())
            {
                if (reader.IsDBNull(1)) throw new InvalidOperationException("An account has no stored password; migration was cancelled.");
                string value = reader.GetString(1);
                if (IsHash(value)) { alreadyHashed++; continue; }
                if (value.StartsWith(Algorithm + "$", StringComparison.Ordinal))
                    throw new InvalidOperationException("An account has an invalid encoded password; migration was cancelled.");
                legacy.Add((reader.GetInt32(0), value));
            }
        }
        foreach (var account in legacy)
        {
            string hash = Hash(account.Password);
            if (!Verify(account.Password, hash)) throw new InvalidOperationException("Password migration verification failed.");
            using var update = new SqlCommand("UPDATE dbo.Users SET password_hash=@hash WHERE user_id=@id", connection, transaction);
            update.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = hash;
            update.Parameters.Add("@id", SqlDbType.Int).Value = account.Id;
            if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("Password migration did not update exactly one account.");
        }
        // Block accidental plain-text writes from older clients or direct SQL inserts.
        using (var guard = new SqlCommand(@"
            IF NOT EXISTS(SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID('dbo.Users') AND name='CK_Users_PasswordHashFormat')
            ALTER TABLE dbo.Users WITH CHECK ADD CONSTRAINT CK_Users_PasswordHashFormat
                CHECK (password_hash IS NOT NULL AND password_hash COLLATE Latin1_General_100_BIN2 LIKE 'pbkdf2-sha256$%$%$%' AND LEN(password_hash)>=85);", connection, transaction))
        {
            guard.CommandTimeout = 60;
            guard.ExecuteNonQuery();
        }
        transaction.Commit();
        return (legacy.Count, alreadyHashed);
    }

    // Checks and prepares the database password column for secure hash storage.
    private static void EnsureStorage(SqlConnection connection, SqlTransaction transaction)
    {
        string type; int maxLength; bool nullable;
        using (var command = new SqlCommand(@"
            SELECT TYPE_NAME(system_type_id),max_length,is_nullable FROM sys.columns
            WHERE object_id=OBJECT_ID('dbo.Users') AND name='password_hash';", connection, transaction))
        using (var reader = command.ExecuteReader())
        {
            if (!reader.Read()) throw new InvalidOperationException("The Users password column was not found.");
            type = reader.GetString(0); maxLength = reader.GetInt16(1); nullable = reader.GetBoolean(2);
        }
        if (type is not ("nvarchar" or "varchar" or "nchar" or "char"))
            throw new InvalidOperationException("The Users password column must use a text data type.");
        int capacity = maxLength < 0 ? int.MaxValue : type is "nvarchar" or "nchar" ? maxLength / 2 : maxLength;
        if (capacity < 100 || type is "char" or "nchar")
        {
            string newType = type is "nvarchar" or "nchar" ? "NVARCHAR" : "VARCHAR";
            int size = Math.Max(255, capacity);
            using var alter = new SqlCommand($"ALTER TABLE dbo.Users ALTER COLUMN password_hash {newType}({size}) {(nullable ? "NULL" : "NOT NULL")}", connection, transaction);
            alter.ExecuteNonQuery();
        }
    }

    // Verifies the current password before saving a hash of the replacement.
    public static bool ChangePassword(SqlConnection connection, SqlTransaction? transaction, int userId, string current, string replacement)
    {
        if (transaction is null)
        {
            using var ownTransaction = connection.BeginTransaction();
            bool changed = ChangePassword(connection, ownTransaction, userId, current, replacement);
            if (changed) ownTransaction.Commit();
            return changed;
        }
        string? stored = null;
        using (var select = new SqlCommand("SELECT password_hash FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE user_id=@id", connection, transaction))
        {
            select.Parameters.Add("@id", SqlDbType.Int).Value = userId;
            stored = select.ExecuteScalar() as string;
        }
        if (!Verify(current, stored)) return false;
        using var update = new SqlCommand("UPDATE dbo.Users SET password_hash=@hash WHERE user_id=@id", connection, transaction);
        update.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = Hash(replacement);
        update.Parameters.Add("@id", SqlDbType.Int).Value = userId;
        return update.ExecuteNonQuery() == 1;
    }
}
