namespace MealCal;

public static class UserSession
{
    public static int? UserId { get; private set; }
    public static string FullName { get; private set; } = "Guest";
    public static string Email { get; private set; } = string.Empty;
    public static int RoleId { get; private set; }

    // Stores the authenticated account identity for the current session.
    public static void Start(int userId, int roleId, string fullName, string email)
    {
        UserId = userId;
        RoleId = roleId;
        FullName = string.IsNullOrWhiteSpace(fullName) ? email : fullName;
        Email = email;
    }

    // Clears the signed-in account when logging out.
    public static void End()
    {
        UserId = null;
        RoleId = 0;
        FullName = "Guest";
        Email = string.Empty;
    }
}
