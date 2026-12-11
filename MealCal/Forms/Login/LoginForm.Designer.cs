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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            label1 = new Label();
            lblCreateAccount = new Label();
            centerLayout = new TableLayoutPanel();
            pnlLogin = new Panel();
            lblWelcome = new Label();
            lblForgotPassword = new Label();
            pictureBox3 = new PictureBox();
            centerLayout.SuspendLayout();
            pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.SlateGray;
            txtEmail.Location = new Point(41, 206);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(281, 27);
            txtEmail.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.SlateGray;
            lblEmail.Location = new Point(41, 186);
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
            lblPassword.Location = new Point(41, 241);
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
            txtPassword.Location = new Point(41, 261);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(281, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.SlateGray;
            chkShowPassword.Location = new Point(41, 294);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.OrangeRed;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLightLight;
            btnLogin.Location = new Point(41, 329);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(281, 36);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "LOG IN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(79, 383);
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
            lblCreateAccount.ForeColor = Color.OrangeRed;
            lblCreateAccount.Location = new Point(172, 383);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(107, 15);
            lblCreateAccount.TabIndex = 6;
            lblCreateAccount.Text = "Create an account";
            // 
            // centerLayout
            // 
            centerLayout.BackColor = Color.Transparent;
            centerLayout.ColumnCount = 1;
            centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            centerLayout.Controls.Add(pnlLogin, 0, 0);
            centerLayout.Dock = DockStyle.Fill;
            centerLayout.Location = new Point(0, 0);
            centerLayout.Margin = new Padding(0);
            centerLayout.Name = "centerLayout";
            centerLayout.RowCount = 1;
            centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            centerLayout.Size = new Size(1008, 611);
            centerLayout.TabIndex = 0;
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(pictureBox3);
            pnlLogin.Controls.Add(lblWelcome);
            pnlLogin.Controls.Add(lblForgotPassword);
            pnlLogin.Controls.Add(lblCreateAccount);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(txtEmail);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblEmail);
            pnlLogin.Controls.Add(chkShowPassword);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.ForeColor = Color.Black;
            pnlLogin.Location = new Point(316, 93);
            pnlLogin.Anchor = AnchorStyles.None;
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(375, 424);
            pnlLogin.TabIndex = 7;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.OrangeRed;
            lblWelcome.Location = new Point(91, 143);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(198, 25);
            lblWelcome.TabIndex = 8;
            lblWelcome.Text = "Welcome to MealCal!";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // lblForgotPassword
            // 
            lblForgotPassword.AutoSize = true;
            lblForgotPassword.BackColor = Color.Transparent;
            lblForgotPassword.Cursor = Cursors.Hand;
            lblForgotPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblForgotPassword.ForeColor = Color.OrangeRed;
            lblForgotPassword.Location = new Point(223, 294);
            lblForgotPassword.Name = "lblForgotPassword";
            lblForgotPassword.Size = new Size(99, 15);
            lblForgotPassword.TabIndex = 7;
            lblForgotPassword.Text = "Forgot pasword?";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(62, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(260, 143);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 10;
            pictureBox3.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            BackgroundImage = (Image)resources.GetObject("pbBackground.Image");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1008, 611);
            Controls.Add(centerLayout);
            MinimumSize = new Size(1024, 650);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            centerLayout.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtEmail;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label label1;
        private Label lblCreateAccount;
        private TableLayoutPanel centerLayout;
        private Panel pnlLogin;
        private Label lblForgotPassword;
        private Label lblWelcome;
        private PictureBox pictureBox3;
    }
}
