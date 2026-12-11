using System;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class RegisterForm : Form
    {
        // Original control positions
        private int originalPanelHeight;
        private int originalShowPasswordTop;
        private int originalRegisterTop;
        private int originalBackToLoginTop;
        private int originalAlreadyHaveAccountTop;

        // Space occupied by Confirm Password
        private int compactOffset;

        // Already have an account label
        private Label? lblAlreadyHaveAccount;

        // Constructor
        public RegisterForm()
        {
            InitializeComponent();

            // Connect button and label events
            btnRegister.Click += btnRegister_Click;
            lblBackToLogin.Click += lblBackToLogin_Click;

            // Password events
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            txtPassword.TextChanged += txtPassword_TextChanged;

            // Hide passwords by default
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            // Find the Already have an account label
            lblAlreadyHaveAccount =
                FindLabelByText(this, "Already have an account");

            // Save original positions
            originalPanelHeight = pnlRegister.Height;
            originalShowPasswordTop = chkShowPassword.Top;
            originalRegisterTop = btnRegister.Top;
            originalBackToLoginTop = lblBackToLogin.Top;

            if (lblAlreadyHaveAccount != null)
            {
                originalAlreadyHaveAccountTop =
                    lblAlreadyHaveAccount.Top;
            }

            // Calculate space occupied by confirmation controls
            compactOffset = Math.Max(
                0,
                chkShowPassword.Top - lblConfirmPassword.Top
            );

            // Hide Confirm Password initially
            SetConfirmPasswordVisibility(false);

            // Center registration panel
            CenterRegisterPanel();

            this.Resize += (s, e) => CenterRegisterPanel();
        }

        // Find a label by its displayed text
        private Label? FindLabelByText(Control parent, string text)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label &&
                    label.Text.Contains(
                        text,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return label;
                }

                Label? found = FindLabelByText(control, text);

                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        // Center registration panel
        private void CenterRegisterPanel()
        {
            pnlRegister.Left =
                (this.ClientSize.Width - pnlRegister.Width) / 2;

            pnlRegister.Top =
                (this.ClientSize.Height - pnlRegister.Height) / 2;
        }

        // Detect password typing
        private void txtPassword_TextChanged(
            object? sender, EventArgs e)
        {
            bool showConfirmPassword =
                txtPassword.Text.Length > 0;

            SetConfirmPasswordVisibility(showConfirmPassword);
        }

        // Show or hide Confirm Password
        private void SetConfirmPasswordVisibility(bool visible)
        {
            lblConfirmPassword.Visible = visible;
            txtConfirmPassword.Visible = visible;

            int offset = visible ? 0 : compactOffset;

            // Move controls below Confirm Password
            chkShowPassword.Top =
                originalShowPasswordTop - offset;

            btnRegister.Top =
                originalRegisterTop - offset;

            lblBackToLogin.Top =
                originalBackToLoginTop - offset;

            // Move Already have an account text too
            if (lblAlreadyHaveAccount != null)
            {
                lblAlreadyHaveAccount.Top =
                    originalAlreadyHaveAccountTop - offset;

                lblAlreadyHaveAccount.Visible = true;
            }

            // Adjust panel height
            pnlRegister.Height = visible
                ? originalPanelHeight
                : originalPanelHeight - compactOffset;

            // Clear confirmation when hidden
            if (!visible)
            {
                txtConfirmPassword.Clear();
            }

            CenterRegisterPanel();
        }

        // Show or hide both passwords
        private void chkShowPassword_CheckedChanged(
            object? sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;

            txtPassword.UseSystemPasswordChar = !showPassword;
            txtConfirmPassword.UseSystemPasswordChar = !showPassword;
        }

        // Register button
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Check empty fields
            if (fullName == "" || email == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // Validate email
            try
            {
                MailAddress emailAddress = new MailAddress(email);

                if (emailAddress.Address != email)
                {
                    MessageBox.Show("Please enter a valid email address.");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // Check password length
            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.");
                return;
            }

            // Check password confirmation
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            // Save account to database
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();
                    PasswordSecurity.EnsureMigrated(connection);

                    using (SqlTransaction transaction =
                           connection.BeginTransaction())
                    {
                        // Check existing email
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE email = @email";

                        using (SqlCommand checkCommand =
                               new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@email", email);

                            int emailCount = Convert.ToInt32(
                                checkCommand.ExecuteScalar());

                            if (emailCount > 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Email already exists.");
                                return;
                            }
                        }

                        // Create Student account (role_id = 1)
                        string insertQuery = @"
                    DECLARE @newUserId INT;

                    SELECT @newUserId =
                        ISNULL(MAX(user_id), 0) + 1
                    FROM Users WITH (UPDLOCK, HOLDLOCK);

                    INSERT INTO Users
                    (user_id, role_id, full_name, email, password_hash)
                    VALUES
                    (@newUserId, 1, @name, @email, @password);
                ";

                        using (SqlCommand insertCommand =
                               new SqlCommand(insertQuery, connection, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@name", fullName);
                            insertCommand.Parameters.AddWithValue("@email", email);
                            insertCommand.Parameters.AddWithValue("@password", PasswordSecurity.Hash(password));

                            insertCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    "Registration successful! You can now log in.",
                    "MealCal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message);
            }
        }

        // Return to LoginForm
        private void lblBackToLogin_Click(
            object? sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlRegister_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}