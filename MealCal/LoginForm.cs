using System.Runtime.CompilerServices;

namespace MealCal
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            CenterLoginPanel();

            btnLogin.Click += btnLogin_Click;
            lblCreateAccount.Click += btnRegister_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            this.Resize += LoginForm_Resize;
        }
        private void CenterLoginPanel()
        {
            pnlLogin.Left = (this.ClientSize.Width - pnlLogin.Width) / 2;
            pnlLogin.Top = (this.ClientSize.Height - pnlLogin.Height) / 2;
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginPanel();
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

            OrderingForm ordering = new OrderingForm();

            ordering.Show();

            // Hide the Login Form
            this.Hide();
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

        private void pbBackground_Resize(object sender, EventArgs e)
        {
                CenterLoginPanel();
            }

        private void lblCreateAccount_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();

            register.ShowDialog(this);
        }
    }
    }
