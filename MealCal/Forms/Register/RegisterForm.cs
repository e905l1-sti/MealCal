using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class RegisterForm : Form
    {

        // this runs when new regisform is created
        public RegisterForm()
        {
            InitializeComponent();

            btnRegister.Click += btnRegister_Click;
            lblBackToLogin.Click += lblBackToLogin_Click;

            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // hides both password fields by default
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            CenterRegisterPanel();

            this.Resize += (s, e) => CenterRegisterPanel();
        }

        // centers the registration panel btoh horizontally and vertically
        private void CenterRegisterPanel()
        {
            pnlRegister.Left = (this.ClientSize.Width - pnlRegister.Width) / 2;
            pnlRegister.Top = (this.ClientSize.Height - pnlRegister.Height) / 2;
        }

        // showing or hiding password in the registerform
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // filling out the information to create account
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            string fullName = txtFullName.Text;
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (fullName == "" || email == "" ||
                password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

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

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            //database connection when creating an account
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    // checking if email already exists
                    string query = "SELECT COUNT(*) FROM Users WHERE email = @email";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@email", email);

                    int emailCount = (int)command.ExecuteScalar();

                    if (emailCount > 0)
                    {
                        MessageBox.Show("Email already exists.");
                        return;
                    }

                    // registering a new account then gone to sql query
                    query = @"INSERT INTO Users
                  (user_id, role_id, full_name, email, password_hash)
                  SELECT ISNULL(MAX(user_id), 0) + 1,
                  1, @name, @email, @password
                  FROM Users WITH (UPDLOCK, HOLDLOCK)";

                    command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@name", fullName);
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@password", password);

                    // saves the new account to the database
                    command.ExecuteNonQuery();

                    MessageBox.Show("Registration successful!");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // the login button below the create button
        private void lblBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
