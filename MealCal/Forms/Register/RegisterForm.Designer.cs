namespace MealCal
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            centerLayout = new TableLayoutPanel();
            pnlConfirmRow = new Panel();
            pnlShowRow = new Panel();
            pnlSubmitRow = new Panel();
            pnlLoginRow = new Panel();
            registrationActions = new FlowLayoutPanel();
            pnlRegister = new Panel();
            txtFullName = new TextBox();
            lblBackToLogin = new Label();
            txtConfirmPassword = new TextBox();
            pictureBox3 = new PictureBox();
            lblConfirmPassword = new Label();
            label3 = new Label();
            btnRegister = new Button();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            label1 = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            lblWelcome = new Label();
            label2 = new Label();
            centerLayout.SuspendLayout();
            pnlConfirmRow.SuspendLayout();
            pnlShowRow.SuspendLayout();
            pnlSubmitRow.SuspendLayout();
            pnlLoginRow.SuspendLayout();
            registrationActions.SuspendLayout();
            pnlRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // centerLayout
            // 
            centerLayout.BackColor = Color.Transparent;
            centerLayout.ColumnCount = 1;
            centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            centerLayout.Controls.Add(pnlRegister, 0, 0);
            centerLayout.Dock = DockStyle.Fill;
            centerLayout.Location = new Point(0, 0);
            centerLayout.Margin = new Padding(0);
            centerLayout.Name = "centerLayout";
            centerLayout.RowCount = 1;
            centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            centerLayout.Size = new Size(1008, 661);
            centerLayout.TabIndex = 0;
            // 
            // registrationActions
            // 
            registrationActions.AutoSize = true;
            registrationActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            registrationActions.FlowDirection = FlowDirection.TopDown;
            registrationActions.WrapContents = false;
            registrationActions.Location = new Point(41, 358);
            registrationActions.Margin = new Padding(0);
            registrationActions.Name = "registrationActions";
            registrationActions.Size = new Size(281, 148);
            registrationActions.Controls.Add(pnlConfirmRow);
            registrationActions.Controls.Add(pnlShowRow);
            registrationActions.Controls.Add(pnlSubmitRow);
            registrationActions.Controls.Add(pnlLoginRow);
            // 
            // pnlConfirmRow
            // 
            pnlConfirmRow.Name = "pnlConfirmRow";
            pnlConfirmRow.Size = new Size(281, 53);
            pnlConfirmRow.Margin = new Padding(0);
            pnlConfirmRow.Controls.Add(lblConfirmPassword);
            pnlConfirmRow.Controls.Add(txtConfirmPassword);
            // 
            // pnlShowRow
            // 
            pnlShowRow.Name = "pnlShowRow";
            pnlShowRow.Size = new Size(281, 25);
            pnlShowRow.Margin = new Padding(0);
            pnlShowRow.Controls.Add(chkShowPassword);
            // 
            // pnlSubmitRow
            // 
            pnlSubmitRow.Name = "pnlSubmitRow";
            pnlSubmitRow.Size = new Size(281, 39);
            pnlSubmitRow.Margin = new Padding(0);
            pnlSubmitRow.Controls.Add(btnRegister);
            // 
            // pnlLoginRow
            // 
            pnlLoginRow.Name = "pnlLoginRow";
            pnlLoginRow.Size = new Size(281, 31);
            pnlLoginRow.Margin = new Padding(0);
            pnlLoginRow.Controls.Add(label3);
            pnlLoginRow.Controls.Add(lblBackToLogin);
            // 
            // pnlRegister
            // 
            pnlRegister.BackColor = Color.White;
            pnlRegister.Controls.Add(registrationActions);
            pnlRegister.Controls.Add(label2);
            pnlRegister.Controls.Add(txtFullName);
            pnlRegister.Controls.Add(pictureBox3);
            pnlRegister.Controls.Add(txtPassword);
            pnlRegister.Controls.Add(label1);
            pnlRegister.Controls.Add(txtEmail);
            pnlRegister.Controls.Add(lblEmail);
            pnlRegister.Controls.Add(lblWelcome);
            pnlRegister.Location = new Point(316, 75);
            pnlRegister.Anchor = AnchorStyles.None;
            pnlRegister.AutoSize = true;
            pnlRegister.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRegister.MinimumSize = new Size(375, 0);
            pnlRegister.Padding = new Padding(0, 0, 0, 4);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(375, 510);
            pnlRegister.TabIndex = 0;
            pnlRegister.Paint += pnlRegister_Paint;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.SlateGray;
            txtFullName.Location = new Point(41, 222);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(281, 27);
            txtFullName.TabIndex = 25;
            // 
            // lblBackToLogin
            // 
            lblBackToLogin.AutoSize = true;
            lblBackToLogin.BackColor = Color.Transparent;
            lblBackToLogin.Cursor = Cursors.Hand;
            lblBackToLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBackToLogin.ForeColor = Color.OrangeRed;
            lblBackToLogin.Location = new Point(181, 0);
            lblBackToLogin.Name = "lblBackToLogin";
            lblBackToLogin.Size = new Size(40, 15);
            lblBackToLogin.TabIndex = 24;
            lblBackToLogin.Text = "Log in";
            lblBackToLogin.Click += lblBackToLogin_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.SlateGray;
            txtConfirmPassword.Location = new Point(0, 20);
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(281, 27);
            txtConfirmPassword.TabIndex = 16;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(62, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(260, 143);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 22;
            pictureBox3.TabStop = false;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.ForeColor = Color.SlateGray;
            lblConfirmPassword.Location = new Point(0, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(120, 17);
            lblConfirmPassword.TabIndex = 17;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(43, 0);
            label3.Name = "label3";
            label3.Size = new Size(142, 15);
            label3.TabIndex = 20;
            label3.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.OrangeRed;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.ControlLightLight;
            btnRegister.Location = new Point(0, 0);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(281, 36);
            btnRegister.TabIndex = 19;
            btnRegister.Text = "CREATE ACCOUNT";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.SlateGray;
            chkShowPassword.Location = new Point(173, 0);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 18;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.SlateGray;
            txtPassword.Location = new Point(41, 326);
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(281, 27);
            txtPassword.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SlateGray;
            label1.Location = new Point(41, 306);
            label1.Name = "label1";
            label1.Size = new Size(66, 17);
            label1.TabIndex = 15;
            label1.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.SlateGray;
            txtEmail.Location = new Point(41, 275);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(281, 27);
            txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.SlateGray;
            lblEmail.Location = new Point(41, 255);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(95, 17);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Email Address";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.OrangeRed;
            lblWelcome.Location = new Point(103, 146);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(175, 25);
            lblWelcome.TabIndex = 9;
            lblWelcome.Text = "Create an Account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SlateGray;
            label2.Location = new Point(41, 202);
            label2.Name = "label2";
            label2.Size = new Size(71, 17);
            label2.TabIndex = 26;
            label2.Text = "Full Name";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1008, 661);
            Controls.Add(centerLayout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(1024, 650);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            WindowState = FormWindowState.Maximized;
            centerLayout.ResumeLayout(false);
            pnlConfirmRow.ResumeLayout(false);
            pnlConfirmRow.PerformLayout();
            pnlShowRow.ResumeLayout(false);
            pnlShowRow.PerformLayout();
            pnlSubmitRow.ResumeLayout(false);
            pnlSubmitRow.PerformLayout();
            pnlLoginRow.ResumeLayout(false);
            pnlLoginRow.PerformLayout();
            registrationActions.ResumeLayout(false);
            pnlRegister.ResumeLayout(false);
            pnlRegister.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel centerLayout;
        private Panel pnlConfirmRow;
        private Panel pnlShowRow;
        private Panel pnlSubmitRow;
        private Panel pnlLoginRow;
        private FlowLayoutPanel registrationActions;
        private Panel pnlRegister;
        private Label lblWelcome;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtPassword;
        private Label label1;
        private CheckBox chkShowPassword;
        private Label label3;
        private Button btnRegister;
        private PictureBox pictureBox3;
        private Label lblBackToLogin;
        private TextBox txtFullName;
        private Label label2;
    }
}