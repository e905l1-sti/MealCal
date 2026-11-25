namespace MealCal
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMealCal = new Label();
            lblTag = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            label1 = new Label();
            lblCreateAccount = new Label();
            pnlLogin = new Panel();
            lblForgotPassword = new Label();
            lblWelcome = new Label();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblMealCal
            // 
            lblMealCal.AutoSize = true;
            lblMealCal.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealCal.ForeColor = Color.ForestGreen;
            lblMealCal.Location = new Point(87, 24);
            lblMealCal.Name = "lblMealCal";
            lblMealCal.Size = new Size(153, 47);
            lblMealCal.TabIndex = 0;
            lblMealCal.Text = "MealCal";
            // 
            // lblTag
            // 
            lblTag.AutoSize = true;
            lblTag.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTag.ForeColor = Color.ForestGreen;
            lblTag.Location = new Point(76, 71);
            lblTag.Name = "lblTag";
            lblTag.Size = new Size(177, 15);
            lblTag.TabIndex = 1;
            lblTag.Text = "Your Campus Meals, Made Easy.";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.SlateGray;
            txtEmail.Location = new Point(17, 159);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(281, 27);
            txtEmail.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.SlateGray;
            lblEmail.Location = new Point(17, 139);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(95, 17);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email Address";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.SlateGray;
            lblPassword.Location = new Point(17, 194);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(66, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.SlateGray;
            txtPassword.Location = new Point(17, 214);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(281, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.SlateGray;
            chkShowPassword.Location = new Point(17, 247);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.ForestGreen;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLightLight;
            btnLogin.Location = new Point(17, 282);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(281, 36);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "LOG IN";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(55, 336);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 5;
            label1.Text = "New to MealCal?";
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.AutoSize = true;
            lblCreateAccount.BackColor = Color.Transparent;
            lblCreateAccount.Cursor = Cursors.Hand;
            lblCreateAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreateAccount.ForeColor = Color.ForestGreen;
            lblCreateAccount.Location = new Point(148, 336);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(107, 15);
            lblCreateAccount.TabIndex = 6;
            lblCreateAccount.Text = "Create an account";
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(lblWelcome);
            pnlLogin.Controls.Add(lblForgotPassword);
            pnlLogin.Controls.Add(lblMealCal);
            pnlLogin.Controls.Add(lblCreateAccount);
            pnlLogin.Controls.Add(lblTag);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(txtEmail);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblEmail);
            pnlLogin.Controls.Add(chkShowPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.ForeColor = Color.Black;
            pnlLogin.Location = new Point(422, 28);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(321, 395);
            pnlLogin.TabIndex = 7;
            // 
            // lblForgotPassword
            // 
            lblForgotPassword.AutoSize = true;
            lblForgotPassword.BackColor = Color.Transparent;
            lblForgotPassword.Cursor = Cursors.Hand;
            lblForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblForgotPassword.ForeColor = Color.ForestGreen;
            lblForgotPassword.Location = new Point(199, 247);
            lblForgotPassword.Name = "lblForgotPassword";
            lblForgotPassword.Size = new Size(99, 15);
            lblForgotPassword.TabIndex = 7;
            lblForgotPassword.Text = "Forgot pasword?";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.DarkSlateGray;
            lblWelcome.Location = new Point(67, 96);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(198, 25);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "Welcome to MealCal!";
            lblWelcome.Click += this.lblWelcome_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblMealCal;
        private Label lblTag;
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label label1;
        private Label lblCreateAccount;
        private Panel pnlLogin;
        private Label lblForgotPassword;
        private Label lblWelcome;
    }
}
