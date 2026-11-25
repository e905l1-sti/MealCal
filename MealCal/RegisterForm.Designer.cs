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
            pnlRegister = new Panel();
            txtFullName = new TextBox();
            lblFullName = new Label();
            lblWelcome = new Label();
            lblMealCal = new Label();
            lblTag = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPassword = new TextBox();
            label1 = new Label();
            txtConfirmPassword = new TextBox();
            label2 = new Label();
            chkShowPassword = new CheckBox();
            lblCreateAccount = new Label();
            label3 = new Label();
            btnRegister = new Button();
            pnlRegister.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRegister
            // 
            pnlRegister.BackColor = Color.White;
            pnlRegister.Controls.Add(lblCreateAccount);
            pnlRegister.Controls.Add(label3);
            pnlRegister.Controls.Add(btnRegister);
            pnlRegister.Controls.Add(chkShowPassword);
            pnlRegister.Controls.Add(txtConfirmPassword);
            pnlRegister.Controls.Add(label2);
            pnlRegister.Controls.Add(txtPassword);
            pnlRegister.Controls.Add(label1);
            pnlRegister.Controls.Add(txtEmail);
            pnlRegister.Controls.Add(lblEmail);
            pnlRegister.Controls.Add(txtFullName);
            pnlRegister.Controls.Add(lblFullName);
            pnlRegister.Controls.Add(lblWelcome);
            pnlRegister.Controls.Add(lblMealCal);
            pnlRegister.Controls.Add(lblTag);
            pnlRegister.Location = new Point(262, 47);
            pnlRegister.Name = "pnlRegister";
            pnlRegister.Size = new Size(350, 437);
            pnlRegister.TabIndex = 0;
            // 
            // txtFullName
            // 
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.ForeColor = Color.SlateGray;
            txtFullName.Location = new Point(31, 147);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(281, 27);
            txtFullName.TabIndex = 10;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.SlateGray;
            lblFullName.Location = new Point(31, 127);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(71, 17);
            lblFullName.TabIndex = 11;
            lblFullName.Text = "Full Name";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.DarkSlateGray;
            lblWelcome.Location = new Point(84, 91);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(175, 25);
            lblWelcome.TabIndex = 9;
            lblWelcome.Text = "Create an Account";
            // 
            // lblMealCal
            // 
            lblMealCal.AutoSize = true;
            lblMealCal.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMealCal.ForeColor = Color.ForestGreen;
            lblMealCal.Location = new Point(95, 17);
            lblMealCal.Name = "lblMealCal";
            lblMealCal.Size = new Size(153, 47);
            lblMealCal.TabIndex = 2;
            lblMealCal.Text = "MealCal";
            // 
            // lblTag
            // 
            lblTag.AutoSize = true;
            lblTag.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTag.ForeColor = Color.ForestGreen;
            lblTag.Location = new Point(82, 64);
            lblTag.Name = "lblTag";
            lblTag.Size = new Size(177, 15);
            lblTag.TabIndex = 3;
            lblTag.Text = "Your Campus Meals, Made Easy.";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.SlateGray;
            txtEmail.Location = new Point(31, 197);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(281, 27);
            txtEmail.TabIndex = 12;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.SlateGray;
            lblEmail.Location = new Point(31, 177);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(95, 17);
            lblEmail.TabIndex = 13;
            lblEmail.Text = "Email Address";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.SlateGray;
            txtPassword.Location = new Point(31, 247);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(281, 27);
            txtPassword.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SlateGray;
            label1.Location = new Point(31, 227);
            label1.Name = "label1";
            label1.Size = new Size(66, 17);
            label1.TabIndex = 15;
            label1.Text = "Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.SlateGray;
            txtConfirmPassword.Location = new Point(31, 298);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(281, 27);
            txtConfirmPassword.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.SlateGray;
            label2.Location = new Point(31, 278);
            label2.Name = "label2";
            label2.Size = new Size(120, 17);
            label2.TabIndex = 17;
            label2.Text = "Confirm Password";
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = Color.SlateGray;
            chkShowPassword.Location = new Point(31, 331);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(108, 19);
            chkShowPassword.TabIndex = 18;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.AutoSize = true;
            lblCreateAccount.BackColor = Color.Transparent;
            lblCreateAccount.Cursor = Cursors.Hand;
            lblCreateAccount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCreateAccount.ForeColor = Color.ForestGreen;
            lblCreateAccount.Location = new Point(219, 406);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Size = new Size(40, 15);
            lblCreateAccount.TabIndex = 21;
            lblCreateAccount.Text = "Log in";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(82, 406);
            label3.Name = "label3";
            label3.Size = new Size(142, 15);
            label3.TabIndex = 20;
            label3.Text = "Already have an account?";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.ForestGreen;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = SystemColors.ControlLightLight;
            btnRegister.Location = new Point(31, 356);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(281, 36);
            btnRegister.TabIndex = 19;
            btnRegister.Text = "CREATE ACCOUNT";
            btnRegister.UseVisualStyleBackColor = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(984, 661);
            Controls.Add(pnlRegister);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            pnlRegister.ResumeLayout(false);
            pnlRegister.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRegister;
        private Label lblMealCal;
        private Label lblTag;
        private Label lblWelcome;
        private TextBox txtFullName;
        private Label lblFullName;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtConfirmPassword;
        private Label label2;
        private TextBox txtPassword;
        private Label label1;
        private CheckBox chkShowPassword;
        private Label lblCreateAccount;
        private Label label3;
        private Button btnRegister;
    }
}