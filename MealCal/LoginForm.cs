using System.Runtime.CompilerServices;

namespace MealCal
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            btnLogin.Click += btnLogin_Click;
            lblCreateAccount.Click += btnRegister_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (email == "" || password == "")
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            MessageBox.Show("Login form is working! Database login will be added later.");
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (RegisterForm registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }

            this.Show();
        }
    }
}
