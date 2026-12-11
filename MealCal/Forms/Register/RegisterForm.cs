using System;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class RegisterForm : Form
    {
        // Initializes registration and connects the password-confirmation and account actions.
        public RegisterForm()
        {
            InitializeComponent();

            // Connect button and label events
            btnRegister.Click += btnRegister_Click;
            lblBackToLogin.Click += lblBackToLogin_Click;

            // Password events
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            txtPassword.TextChanged += txtPassword_TextChanged;

            // Hide Confirm Password initially
            SetConfirmPasswordVisibility(false);

        }

        // Shows or hides password-confirmation controls as the password is entered.
        private void txtPassword_TextChanged(
            object? sender, EventArgs e)
        {
            bool showConfirmPassword =
                txtPassword.Text.Length > 0;

            SetConfirmPasswordVisibility(showConfirmPassword);
        }

        // Shows or hides the confirmation row; the Designer flow layout repositions the other controls.
        private void SetConfirmPasswordVisibility(bool visible)
        {
            pnlConfirmRow.Visible = visible;
            if (!visible) txtConfirmPassword.Clear();
        }

        // Switches password masking on or off based on the checkbox.
        private void chkShowPassword_CheckedChanged(
            object? sender, EventArgs e)
        {
            bool showPassword = chkShowPassword.Checked;

            txtPassword.UseSystemPasswordChar = !showPassword;
            txtConfirmPassword.UseSystemPasswordChar = !showPassword;
        }

        // Validates account details and inserts the new student with a securely hashed password.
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

        // Returns the user to the login form.
        private void lblBackToLogin_Click(
            object? sender, EventArgs e)
        {
            this.Close();
        }

        // Reserved registration panel paint event; no custom drawing is performed.
        private void pnlRegister_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}