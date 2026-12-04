using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class LoginForm : Form
    {
        // runs when new login is instantiated
        public LoginForm()
        {
            InitializeComponent();
            CenterLoginPanel();

            lblCreateAccount.Click += btnRegister_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            this.Resize += LoginForm_Resize;
        }

        // centers the login panel either horizontally and vertically
        private void CenterLoginPanel()
        {
            pnlLogin.Left = (this.ClientSize.Width - pnlLogin.Width) / 2;
            pnlLogin.Top = (this.ClientSize.Height - pnlLogin.Height) / 2;
        }

        // keeps the login panel in center when the window is resized
        private void LoginForm_Resize(object? sender, EventArgs e)
        {
            CenterLoginPanel();
        }

        // showing the password or hiding it in loginform
        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // Checking account and opening the correct dashboard
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    // Get the account role
                    string query = @"
                SELECT role_id
                FROM Users
                WHERE email = @email
                AND password_hash = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);

                        object? result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show("Invalid email or password.");
                            return;
                        }

                        int roleId = Convert.ToInt32(result);

                        Form? dashboard = null;

                        // Open dashboard based on account role
                        switch (roleId)
                        {
                            case 1:
                                // Student
                                dashboard = new UserHomePage();
                                break;

                            case 2:
                                // Canteen Staff
                                dashboard = new MealCal.Forms.StaffHomePage.StaffHomePage();
                                break;

                            case 3:
                                // Admin (temporarily using Staff Dashboard)
                                dashboard = new MealCal.Forms.AdminHomePage.AdminHomePage();
                                break;

                            default:
                                MessageBox.Show("Invalid account role.");
                                return;
                        }

                        // Return to LoginForm when dashboard closes
                        dashboard.FormClosed += (s, args) =>
                        {
                            this.Show();
                            txtPassword.Clear();
                        };

                        this.Hide();
                        dashboard.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }

        // the register button below the login
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            this.Hide();

            using (RegisterForm registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }

            this.Show();
        }

        // keeps the login panel centered when the background is resized
        private void pbBackground_Resize(object sender, EventArgs e)
        {
                CenterLoginPanel();
            }

        // opens the registration form when create account is clicked
        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();

            register.ShowDialog(this);
        }
        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }
    }
    }
