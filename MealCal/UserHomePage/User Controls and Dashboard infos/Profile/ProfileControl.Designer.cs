namespace MealCal
{
    partial class ProfileControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblProfileDescription = new Label();
            lblMyProfile = new Label();
            pnlUserInformation = new Panel();
            btnEditProfile = new Button();
            btnSaveChanges = new Button();
            txtContactNum = new TextBox();
            label4 = new Label();
            txtID = new TextBox();
            lblID = new Label();
            txtEmailAddress = new TextBox();
            label2 = new Label();
            txtFullName = new TextBox();
            label1 = new Label();
            btnChangePhoto = new Button();
            lblInitials = new Label();
            picProfile = new PictureBox();
            label3 = new Label();
            label16 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            numDailyCalorieGoal = new NumericUpDown();
            btnSaveCalorieGoal = new Button();
            chkWarnCalorieGoal = new CheckBox();
            lblPickupWindow = new Label();
            cmbPickupWindow = new ComboBox();
            chkOrderReady = new CheckBox();
            chkStockAlerts = new CheckBox();
            chkRewardAlerts = new CheckBox();
            prgDailyCalories = new ProgressBar();
            label11 = new Label();
            chkHalal = new CheckBox();
            chkVegetarian = new CheckBox();
            chkLowSugar = new CheckBox();
            pnlDietaryPreferences = new Panel();
            lblCalorieIntake = new Label();
            chkNutFree = new CheckBox();
            pnlAccountSecurity = new Panel();
            btnUpdatePassword = new Button();
            txtConfirmPassword = new TextBox();
            label19 = new Label();
            txtNewPassword = new TextBox();
            label18 = new Label();
            txtCurrentPassword = new TextBox();
            label17 = new Label();
            label15 = new Label();
            panel2 = new Panel();
            btnViewRewards = new Button();
            label24 = new Label();
            panel3 = new Panel();
            label23 = new Label();
            label22 = new Label();
            lblRewardPoints = new Label();
            label21 = new Label();
            label20 = new Label();
            pnlUserInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDailyCalorieGoal).BeginInit();
            pnlDietaryPreferences.SuspendLayout();
            pnlAccountSecurity.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblProfileDescription
            // 
            lblProfileDescription.AutoSize = true;
            lblProfileDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProfileDescription.ForeColor = Color.Gray;
            lblProfileDescription.Location = new Point(20, 51);
            lblProfileDescription.Name = "lblProfileDescription";
            lblProfileDescription.Size = new Size(416, 15);
            lblProfileDescription.TabIndex = 9;
            lblProfileDescription.Text = "Manage your account information, preferences, awards, and security settings.";
            // 
            // lblMyProfile
            // 
            lblMyProfile.AutoSize = true;
            lblMyProfile.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMyProfile.ForeColor = Color.DarkSlateGray;
            lblMyProfile.Location = new Point(14, 14);
            lblMyProfile.Name = "lblMyProfile";
            lblMyProfile.Size = new Size(151, 37);
            lblMyProfile.TabIndex = 8;
            lblMyProfile.Text = "My Profile";
            // 
            // pnlUserInformation
            // 
            pnlUserInformation.BackColor = Color.White;
            pnlUserInformation.BorderStyle = BorderStyle.FixedSingle;
            pnlUserInformation.Controls.Add(btnEditProfile);
            pnlUserInformation.Controls.Add(btnSaveChanges);
            pnlUserInformation.Controls.Add(txtContactNum);
            pnlUserInformation.Controls.Add(label4);
            pnlUserInformation.Controls.Add(txtID);
            pnlUserInformation.Controls.Add(lblID);
            pnlUserInformation.Controls.Add(txtEmailAddress);
            pnlUserInformation.Controls.Add(label2);
            pnlUserInformation.Controls.Add(txtFullName);
            pnlUserInformation.Controls.Add(label1);
            pnlUserInformation.Controls.Add(btnChangePhoto);
            pnlUserInformation.Controls.Add(lblInitials);
            pnlUserInformation.Controls.Add(picProfile);
            pnlUserInformation.Controls.Add(label3);
            pnlUserInformation.Location = new Point(14, 82);
            pnlUserInformation.Name = "pnlUserInformation";
            pnlUserInformation.Size = new Size(716, 245);
            pnlUserInformation.TabIndex = 10;
            // 
            // btnEditProfile
            // 
            btnEditProfile.FlatAppearance.BorderColor = Color.LightGray;
            btnEditProfile.FlatStyle = FlatStyle.Flat;
            btnEditProfile.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnEditProfile.ForeColor = Color.DarkSlateGray;
            btnEditProfile.Location = new Point(442, 183);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(116, 31);
            btnEditProfile.TabIndex = 28;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = true;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.FlatAppearance.BorderColor = Color.LightGray;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnSaveChanges.ForeColor = Color.DarkSlateGray;
            btnSaveChanges.Location = new Point(564, 183);
            btnSaveChanges.Enabled = false;
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(116, 31);
            btnSaveChanges.TabIndex = 27;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = true;
            // 
            // txtContactNum
            // 
            txtContactNum.ReadOnly = true;
            txtContactNum.MaxLength = 40;
            txtContactNum.BorderStyle = BorderStyle.FixedSingle;
            txtContactNum.Location = new Point(427, 124);
            txtContactNum.PlaceholderText = "Optional";
            txtContactNum.Name = "txtContactNum";
            txtContactNum.Size = new Size(253, 23);
            txtContactNum.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(427, 106);
            label4.Name = "label4";
            label4.Size = new Size(109, 17);
            label4.TabIndex = 25;
            label4.Text = "Contact Number";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtID
            // 
            txtID.ReadOnly = true;
            txtID.BorderStyle = BorderStyle.FixedSingle;
            txtID.Location = new Point(427, 70);
            txtID.Name = "txtID";
            txtID.Size = new Size(253, 23);
            txtID.TabIndex = 24;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblID.ForeColor = Color.DarkSlateGray;
            lblID.Location = new Point(427, 52);
            lblID.Name = "lblID";
            lblID.Size = new Size(166, 17);
            lblID.TabIndex = 23;
            lblID.Text = "Student ID / Employee ID";
            lblID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEmailAddress
            // 
            txtEmailAddress.ReadOnly = true;
            txtEmailAddress.BorderStyle = BorderStyle.FixedSingle;
            txtEmailAddress.Location = new Point(168, 124);
            txtEmailAddress.Name = "txtEmailAddress";
            txtEmailAddress.Size = new Size(253, 23);
            txtEmailAddress.TabIndex = 22;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(168, 106);
            label2.Name = "label2";
            label2.Size = new Size(95, 17);
            label2.TabIndex = 21;
            label2.Text = "Email Address";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFullName
            // 
            txtFullName.ReadOnly = true;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Location = new Point(168, 70);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(253, 23);
            txtFullName.TabIndex = 20;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(168, 52);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 19;
            label1.Text = "Full Name";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnChangePhoto
            // 
            btnChangePhoto.FlatAppearance.BorderColor = Color.LightGray;
            btnChangePhoto.FlatStyle = FlatStyle.Flat;
            btnChangePhoto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangePhoto.ForeColor = Color.DarkSlateGray;
            btnChangePhoto.Location = new Point(15, 153);
            btnChangePhoto.Name = "btnChangePhoto";
            btnChangePhoto.Size = new Size(116, 31);
            btnChangePhoto.TabIndex = 18;
            btnChangePhoto.Text = "Change Photo";
            btnChangePhoto.UseVisualStyleBackColor = true;
            // 
            // lblInitials
            // 
            lblInitials.AutoSize = true;
            lblInitials.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInitials.ForeColor = Color.OrangeRed;
            lblInitials.Location = new Point(51, 82);
            lblInitials.Name = "lblInitials";
            lblInitials.Size = new Size(43, 37);
            lblInitials.TabIndex = 17;
            lblInitials.Text = "JL";
            lblInitials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picProfile
            // 
            picProfile.Location = new Point(26, 52);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(95, 95);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 16;
            picProfile.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(15, 11);
            label3.Name = "label3";
            label3.Size = new Size(297, 21);
            label3.TabIndex = 15;
            label3.Text = "User Information and Account Details";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.DarkSlateGray;
            label16.Location = new Point(15, 11);
            label16.Name = "label16";
            label16.Size = new Size(251, 21);
            label16.TabIndex = 15;
            label16.Text = "Calorie and Dietary Preferences";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.DarkSlateGray;
            label14.Location = new Point(15, 52);
            label14.Name = "label14";
            label14.Size = new Size(119, 17);
            label14.TabIndex = 19;
            label14.Text = "Daily Calorie Goal";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DarkSlateGray;
            label13.Location = new Point(171, 52);
            label13.Name = "label13";
            label13.Size = new Size(100, 17);
            label13.TabIndex = 21;
            label13.Text = "Today's intake:";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.DarkSlateGray;
            label12.Location = new Point(494, 52);
            label12.Name = "label12";
            label12.Size = new Size(129, 17);
            label12.TabIndex = 23;
            label12.Text = "Dietary Preferences";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // numDailyCalorieGoal
            // 
            numDailyCalorieGoal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            numDailyCalorieGoal.Location = new Point(15, 72);
            numDailyCalorieGoal.Minimum = 500;
            numDailyCalorieGoal.Maximum = 10000;
            numDailyCalorieGoal.Increment = 50;
            numDailyCalorieGoal.Value = 2000;
            numDailyCalorieGoal.ThousandsSeparator = true;
            numDailyCalorieGoal.Name = "numDailyCalorieGoal";
            numDailyCalorieGoal.Size = new Size(130, 23);
            numDailyCalorieGoal.TabIndex = 29;
            // 
            // btnSaveCalorieGoal
            // 
            btnSaveCalorieGoal.BackColor = Color.OrangeRed;
            btnSaveCalorieGoal.Cursor = Cursors.Hand;
            btnSaveCalorieGoal.FlatAppearance.BorderSize = 0;
            btnSaveCalorieGoal.FlatStyle = FlatStyle.Flat;
            btnSaveCalorieGoal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSaveCalorieGoal.ForeColor = Color.White;
            btnSaveCalorieGoal.Location = new Point(15, 238);
            btnSaveCalorieGoal.Name = "btnSaveCalorieGoal";
            btnSaveCalorieGoal.Size = new Size(180, 32);
            btnSaveCalorieGoal.TabIndex = 45;
            btnSaveCalorieGoal.Text = "Save Goal & Preferences";
            btnSaveCalorieGoal.UseMnemonic = false;
            btnSaveCalorieGoal.UseVisualStyleBackColor = false;
            // 
            // chkWarnCalorieGoal
            // 
            chkWarnCalorieGoal.AutoSize = true;
            chkWarnCalorieGoal.ForeColor = Color.DarkSlateGray;
            chkWarnCalorieGoal.Location = new Point(15, 133);
            chkWarnCalorieGoal.Name = "chkWarnCalorieGoal";
            chkWarnCalorieGoal.Size = new Size(232, 19);
            chkWarnCalorieGoal.TabIndex = 46;
            chkWarnCalorieGoal.Text = "Notify me about my daily calorie goal";
            chkWarnCalorieGoal.UseVisualStyleBackColor = true;
            // 
            // lblPickupWindow
            // 
            lblPickupWindow.AutoSize = true;
            lblPickupWindow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPickupWindow.ForeColor = Color.DarkSlateGray;
            lblPickupWindow.Location = new Point(15, 165);
            lblPickupWindow.Name = "lblPickupWindow";
            lblPickupWindow.Text = "Preferred pick-up window";
            // 
            // cmbPickupWindow
            // 
            cmbPickupWindow.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPickupWindow.Items.AddRange(new object[] { "11:00 AM - 12:00 PM", "12:00 PM - 1:00 PM", "1:00 PM - 2:00 PM", "2:00 PM - 3:00 PM", "3:00 PM - 4:00 PM" });
            cmbPickupWindow.Location = new Point(15, 186);
            cmbPickupWindow.Name = "cmbPickupWindow";
            cmbPickupWindow.Size = new Size(190, 23);
            cmbPickupWindow.TabIndex = 47;
            // 
            // chkOrderReady
            // 
            chkOrderReady.AutoSize = true;
            chkOrderReady.ForeColor = Color.DarkSlateGray;
            chkOrderReady.Location = new Point(245, 165);
            chkOrderReady.Name = "chkOrderReady";
            chkOrderReady.Text = "Order ready notifications";
            chkOrderReady.UseVisualStyleBackColor = true;
            // 
            // chkStockAlerts
            // 
            chkStockAlerts.AutoSize = true;
            chkStockAlerts.ForeColor = Color.DarkSlateGray;
            chkStockAlerts.Location = new Point(245, 188);
            chkStockAlerts.Name = "chkStockAlerts";
            chkStockAlerts.Text = "Stock alerts";
            chkStockAlerts.UseVisualStyleBackColor = true;
            // 
            // chkRewardAlerts
            // 
            chkRewardAlerts.AutoSize = true;
            chkRewardAlerts.ForeColor = Color.DarkSlateGray;
            chkRewardAlerts.Location = new Point(245, 211);
            chkRewardAlerts.Name = "chkRewardAlerts";
            chkRewardAlerts.Text = "Reward points notifications";
            chkRewardAlerts.UseVisualStyleBackColor = true;
            // 
            // prgDailyCalories
            // 
            prgDailyCalories.Location = new Point(171, 73);
            prgDailyCalories.Maximum = 5000;
            prgDailyCalories.Name = "prgDailyCalories";
            prgDailyCalories.Size = new Size(277, 22);
            prgDailyCalories.Style = ProgressBarStyle.Continuous;
            prgDailyCalories.TabIndex = 30;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Gray;
            label11.Location = new Point(15, 110);
            label11.Name = "label11";
            label11.Size = new Size(262, 13);
            label11.TabIndex = 31;
            label11.Text = "Adjust your goal and preferences anytime.";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chkHalal
            // 
            chkHalal.AutoSize = true;
            chkHalal.ForeColor = Color.DarkSlateGray;
            chkHalal.Location = new Point(494, 76);
            chkHalal.Name = "chkHalal";
            chkHalal.Size = new Size(69, 19);
            chkHalal.TabIndex = 32;
            chkHalal.Text = "Halal";
            chkHalal.UseVisualStyleBackColor = true;
            // 
            // chkVegetarian
            // 
            chkVegetarian.AutoSize = true;
            chkVegetarian.ForeColor = Color.DarkSlateGray;
            chkVegetarian.Location = new Point(587, 74);
            chkVegetarian.Name = "chkVegetarian";
            chkVegetarian.Size = new Size(81, 19);
            chkVegetarian.TabIndex = 33;
            chkVegetarian.Text = "Vegetarian";
            chkVegetarian.UseVisualStyleBackColor = true;
            // 
            // chkLowSugar
            // 
            chkLowSugar.AutoSize = true;
            chkLowSugar.ForeColor = Color.DarkSlateGray;
            chkLowSugar.Location = new Point(494, 101);
            chkLowSugar.Name = "chkLowSugar";
            chkLowSugar.Size = new Size(81, 19);
            chkLowSugar.TabIndex = 34;
            chkLowSugar.Text = "Low-sugar";
            chkLowSugar.UseVisualStyleBackColor = true;
            // 
            // pnlDietaryPreferences
            // 
            pnlDietaryPreferences.BackColor = Color.White;
            pnlDietaryPreferences.BorderStyle = BorderStyle.FixedSingle;
            pnlDietaryPreferences.Controls.Add(btnSaveCalorieGoal);
            pnlDietaryPreferences.Controls.Add(chkWarnCalorieGoal);
            pnlDietaryPreferences.Controls.Add(lblPickupWindow);
            pnlDietaryPreferences.Controls.Add(cmbPickupWindow);
            pnlDietaryPreferences.Controls.Add(chkOrderReady);
            pnlDietaryPreferences.Controls.Add(chkStockAlerts);
            pnlDietaryPreferences.Controls.Add(chkRewardAlerts);
            pnlDietaryPreferences.Controls.Add(lblCalorieIntake);
            pnlDietaryPreferences.Controls.Add(chkNutFree);
            pnlDietaryPreferences.Controls.Add(chkLowSugar);
            pnlDietaryPreferences.Controls.Add(chkVegetarian);
            pnlDietaryPreferences.Controls.Add(chkHalal);
            pnlDietaryPreferences.Controls.Add(label11);
            pnlDietaryPreferences.Controls.Add(prgDailyCalories);
            pnlDietaryPreferences.Controls.Add(numDailyCalorieGoal);
            pnlDietaryPreferences.Controls.Add(label12);
            pnlDietaryPreferences.Controls.Add(label13);
            pnlDietaryPreferences.Controls.Add(label14);
            pnlDietaryPreferences.Controls.Add(label16);
            pnlDietaryPreferences.Location = new Point(14, 349);
            pnlDietaryPreferences.Name = "pnlDietaryPreferences";
            pnlDietaryPreferences.Size = new Size(716, 289);
            pnlDietaryPreferences.TabIndex = 11;
            // 
            // lblCalorieIntake
            // 
            lblCalorieIntake.AutoSize = true;
            lblCalorieIntake.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCalorieIntake.ForeColor = Color.DarkSlateGray;
            lblCalorieIntake.Location = new Point(267, 52);
            lblCalorieIntake.Name = "lblCalorieIntake";
            lblCalorieIntake.Size = new Size(64, 17);
            lblCalorieIntake.TabIndex = 36;
            lblCalorieIntake.Text = "0000 kcal";
            lblCalorieIntake.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chkNutFree
            // 
            chkNutFree.AutoSize = true;
            chkNutFree.ForeColor = Color.DarkSlateGray;
            chkNutFree.Location = new Point(587, 99);
            chkNutFree.Name = "chkNutFree";
            chkNutFree.Size = new Size(86, 19);
            chkNutFree.TabIndex = 35;
            chkNutFree.Text = "Nut-free";
            chkNutFree.UseVisualStyleBackColor = true;
            // 
            // pnlAccountSecurity
            // 
            pnlAccountSecurity.BackColor = Color.White;
            pnlAccountSecurity.BorderStyle = BorderStyle.FixedSingle;
            pnlAccountSecurity.Controls.Add(btnUpdatePassword);
            pnlAccountSecurity.Controls.Add(txtConfirmPassword);
            pnlAccountSecurity.Controls.Add(label19);
            pnlAccountSecurity.Controls.Add(txtNewPassword);
            pnlAccountSecurity.Controls.Add(label18);
            pnlAccountSecurity.Controls.Add(txtCurrentPassword);
            pnlAccountSecurity.Controls.Add(label17);
            pnlAccountSecurity.Controls.Add(label15);
            pnlAccountSecurity.Location = new Point(747, 349);
            pnlAccountSecurity.Name = "pnlAccountSecurity";
            pnlAccountSecurity.Size = new Size(383, 289);
            pnlAccountSecurity.TabIndex = 12;
            // 
            // btnUpdatePassword
            // 
            btnUpdatePassword.BackColor = Color.OrangeRed;
            btnUpdatePassword.FlatAppearance.BorderColor = Color.LightGray;
            btnUpdatePassword.FlatAppearance.BorderSize = 0;
            btnUpdatePassword.FlatStyle = FlatStyle.Flat;
            btnUpdatePassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdatePassword.ForeColor = Color.White;
            btnUpdatePassword.Location = new Point(19, 236);
            btnUpdatePassword.Name = "btnUpdatePassword";
            btnUpdatePassword.Size = new Size(177, 31);
            btnUpdatePassword.TabIndex = 43;
            btnUpdatePassword.Text = "Update Password";
            btnUpdatePassword.UseVisualStyleBackColor = false;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Location = new Point(19, 193);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(132, 23);
            txtConfirmPassword.TabIndex = 42;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.DarkSlateGray;
            label19.Location = new Point(19, 173);
            label19.Name = "label19";
            label19.Size = new Size(120, 17);
            label19.TabIndex = 41;
            label19.Text = "Confirm Password";
            label19.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNewPassword
            // 
            txtNewPassword.UseSystemPasswordChar = true;
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Location = new Point(19, 130);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(132, 23);
            txtNewPassword.TabIndex = 40;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.DarkSlateGray;
            label18.Location = new Point(16, 110);
            label18.Name = "label18";
            label18.Size = new Size(97, 17);
            label18.TabIndex = 39;
            label18.Text = "New Password";
            label18.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.UseSystemPasswordChar = true;
            txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentPassword.Location = new Point(19, 73);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Size = new Size(132, 23);
            txtCurrentPassword.TabIndex = 38;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.DarkSlateGray;
            label17.Location = new Point(16, 53);
            label17.Name = "label17";
            label17.Size = new Size(116, 17);
            label17.TabIndex = 37;
            label17.Text = "Current Password";
            label17.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.DarkSlateGray;
            label15.Location = new Point(16, 12);
            label15.Name = "label15";
            label15.Size = new Size(139, 21);
            label15.TabIndex = 16;
            label15.Text = "Account Security";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(btnViewRewards);
            panel2.Controls.Add(label24);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label20);
            panel2.Location = new Point(747, 82);
            panel2.Name = "panel2";
            panel2.Size = new Size(383, 245);
            panel2.TabIndex = 13;
            // 
            // btnViewRewards
            // 
            btnViewRewards.BackColor = Color.OrangeRed;
            btnViewRewards.FlatAppearance.BorderColor = Color.LightGray;
            btnViewRewards.FlatAppearance.BorderSize = 0;
            btnViewRewards.FlatStyle = FlatStyle.Flat;
            btnViewRewards.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewRewards.ForeColor = Color.White;
            btnViewRewards.Location = new Point(18, 184);
            btnViewRewards.Name = "btnViewRewards";
            btnViewRewards.Size = new Size(177, 31);
            btnViewRewards.TabIndex = 44;
            btnViewRewards.Text = "View/Redeem Rewards";
            btnViewRewards.UseVisualStyleBackColor = false;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label24.ForeColor = Color.Gray;
            label24.Location = new Point(18, 154);
            label24.Name = "label24";
            label24.Size = new Size(264, 13);
            label24.TabIndex = 32;
            label24.Text = "Use points for snacks, drinks, and meal discounts.";
            label24.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LemonChiffon;
            panel3.Controls.Add(label23);
            panel3.Controls.Add(label22);
            panel3.Controls.Add(lblRewardPoints);
            panel3.Controls.Add(label21);
            panel3.Location = new Point(18, 48);
            panel3.Name = "panel3";
            panel3.Size = new Size(345, 92);
            panel3.TabIndex = 17;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = Color.DarkSlateGray;
            label23.Location = new Point(166, 35);
            label23.Name = "label23";
            label23.Size = new Size(66, 25);
            label23.TabIndex = 26;
            label23.Text = "00 pts";
            label23.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.DarkSlateGray;
            label22.Location = new Point(166, 14);
            label22.Name = "label22";
            label22.Size = new Size(114, 17);
            label22.TabIndex = 25;
            label22.Text = "Earned this month";
            label22.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRewardPoints.ForeColor = Color.OrangeRed;
            lblRewardPoints.Location = new Point(20, 35);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(112, 37);
            lblRewardPoints.TabIndex = 25;
            lblRewardPoints.Text = "000 pts";
            lblRewardPoints.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.DarkSlateGray;
            label21.Location = new Point(20, 14);
            label21.Name = "label21";
            label21.Size = new Size(99, 17);
            label21.TabIndex = 24;
            label21.Text = "Available Points";
            label21.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.DarkSlateGray;
            label20.Location = new Point(18, 12);
            label20.Name = "label20";
            label20.Size = new Size(283, 21);
            label20.TabIndex = 16;
            label20.Text = "Reward Points and Wallet Summary";
            // 
            // ProfileControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel2);
            Controls.Add(pnlAccountSecurity);
            Controls.Add(pnlDietaryPreferences);
            Controls.Add(pnlUserInformation);
            Controls.Add(lblProfileDescription);
            Controls.Add(lblMyProfile);
            Name = "ProfileControl";
            Size = new Size(1170, 690);
            pnlUserInformation.ResumeLayout(false);
            pnlUserInformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDailyCalorieGoal).EndInit();
            pnlDietaryPreferences.ResumeLayout(false);
            pnlDietaryPreferences.PerformLayout();
            pnlAccountSecurity.ResumeLayout(false);
            pnlAccountSecurity.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProfileDescription;
        private Label lblMyProfile;
        private Panel pnlUserInformation;
        private Label lblInitials;
        private PictureBox picProfile;
        private Label label3;
        private Label label1;
        private Button btnChangePhoto;
        private TextBox txtContactNum;
        private Label label4;
        private TextBox txtID;
        private Label lblID;
        private TextBox txtEmailAddress;
        private Label label2;
        private TextBox txtFullName;
        private Button btnEditProfile;
        private Button btnSaveChanges;
        private Label label16;
        private Label label14;
        private Label label13;
        private Label label12;
        private NumericUpDown numDailyCalorieGoal;
        private Button btnSaveCalorieGoal;
        private CheckBox chkWarnCalorieGoal;
        private Label lblPickupWindow;
        private ComboBox cmbPickupWindow;
        private CheckBox chkOrderReady;
        private CheckBox chkStockAlerts;
        private CheckBox chkRewardAlerts;
        private ProgressBar prgDailyCalories;
        private Label label11;
        private CheckBox chkHalal;
        private CheckBox chkVegetarian;
        private CheckBox chkLowSugar;
        private Panel pnlDietaryPreferences;
        private CheckBox chkNutFree;
        private Label lblCalorieIntake;
        private Panel pnlAccountSecurity;
        private Label label15;
        private Button btnUpdatePassword;
        private TextBox txtConfirmPassword;
        private Label label19;
        private TextBox txtNewPassword;
        private Label label18;
        private TextBox txtCurrentPassword;
        private Label label17;
        private Panel panel2;
        private Panel panel3;
        private Label label20;
        private Label label21;
        private Button btnViewRewards;
        private Label label24;
        private Label label23;
        private Label label22;
        private Label lblRewardPoints;
    }
}
