namespace MealCal.Forms.StaffHomePage
{
    partial class StaffHomePage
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StaffHomePage));
            toastTimer = new System.Windows.Forms.Timer(components);
            lblUserName = new Label();
            pictureBox3 = new PictureBox();
            btnLogout = new Button();
            btnSettings = new Button();
            lblAccount = new Label();
            btnFeedback = new Button();
            pnlContent = new Panel();
            lblUserRole = new Label();
            pnlProfile = new Panel();
            btnCalorieTracker = new Button();
            btnMyOrders = new Button();
            pnlSidebar = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlProfile.SuspendLayout();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // toastTimer
            // 
            toastTimer.Interval = 3500;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.DarkSlateGray;
            lblUserName.ImageAlign = ContentAlignment.MiddleRight;
            lblUserName.Location = new Point(696, 15);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(69, 17);
            lblUserName.TabIndex = 11;
            lblUserName.Text = "Username";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-18, -19);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(226, 161);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.Gainsboro;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.DarkSlateGray;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.Location = new Point(24, 547);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(156, 35);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "    Log Out";
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnSettings.ForeColor = Color.DarkSlateGray;
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(-1, 333);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(10, 0, 0, 0);
            btnSettings.Size = new Size(200, 42);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "  Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSettings.UseVisualStyleBackColor = true;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Cursor = Cursors.Hand;
            lblAccount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccount.ForeColor = Color.DarkSlateGray;
            lblAccount.Location = new Point(11, 467);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(0, 16);
            lblAccount.TabIndex = 0;
            // 
            // btnFeedback
            // 
            btnFeedback.Cursor = Cursors.Hand;
            btnFeedback.FlatAppearance.BorderSize = 0;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnFeedback.ForeColor = Color.DarkSlateGray;
            btnFeedback.Image = (Image)resources.GetObject("btnFeedback.Image");
            btnFeedback.ImageAlign = ContentAlignment.MiddleLeft;
            btnFeedback.Location = new Point(-1, 274);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Padding = new Padding(10, 0, 0, 0);
            btnFeedback.Size = new Size(200, 42);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "  Feedback";
            btnFeedback.TextAlign = ContentAlignment.MiddleLeft;
            btnFeedback.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFeedback.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.Location = new Point(0, 57);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(864, 711);
            pnlContent.TabIndex = 6;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoSize = true;
            lblUserRole.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserRole.ForeColor = Color.Gray;
            lblUserRole.ImageAlign = ContentAlignment.MiddleRight;
            lblUserRole.Location = new Point(696, 32);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(30, 13);
            lblUserRole.TabIndex = 12;
            lblUserRole.Text = "Role";
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.White;
            pnlProfile.BorderStyle = BorderStyle.FixedSingle;
            pnlProfile.Controls.Add(pnlContent);
            pnlProfile.Controls.Add(lblUserRole);
            pnlProfile.Controls.Add(lblUserName);
            pnlProfile.Dock = DockStyle.Top;
            pnlProfile.Location = new Point(200, 0);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(884, 60);
            pnlProfile.TabIndex = 8;
            // 
            // btnCalorieTracker
            // 
            btnCalorieTracker.Cursor = Cursors.Hand;
            btnCalorieTracker.FlatAppearance.BorderSize = 0;
            btnCalorieTracker.FlatStyle = FlatStyle.Flat;
            btnCalorieTracker.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnCalorieTracker.ForeColor = Color.DarkSlateGray;
            btnCalorieTracker.Image = (Image)resources.GetObject("btnCalorieTracker.Image");
            btnCalorieTracker.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.Location = new Point(-1, 215);
            btnCalorieTracker.Name = "btnCalorieTracker";
            btnCalorieTracker.Padding = new Padding(10, 0, 0, 0);
            btnCalorieTracker.Size = new Size(200, 42);
            btnCalorieTracker.TabIndex = 3;
            btnCalorieTracker.Text = "   Pick-Up Orders";
            btnCalorieTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalorieTracker.UseVisualStyleBackColor = true;
            // 
            // btnMyOrders
            // 
            btnMyOrders.Cursor = Cursors.Hand;
            btnMyOrders.FlatAppearance.BorderSize = 0;
            btnMyOrders.FlatStyle = FlatStyle.Flat;
            btnMyOrders.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnMyOrders.ForeColor = Color.DarkSlateGray;
            btnMyOrders.Image = (Image)resources.GetObject("btnMyOrders.Image");
            btnMyOrders.ImageAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.Location = new Point(-1, 158);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Padding = new Padding(10, 0, 0, 0);
            btnMyOrders.Size = new Size(200, 42);
            btnMyOrders.TabIndex = 2;
            btnMyOrders.Text = "  Inventory";
            btnMyOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMyOrders.UseVisualStyleBackColor = true;
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = true;
            pnlSidebar.BackColor = Color.White;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(pictureBox3);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(lblAccount);
            pnlSidebar.Controls.Add(btnFeedback);
            pnlSidebar.Controls.Add(btnCalorieTracker);
            pnlSidebar.Controls.Add(btnMyOrders);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 651);
            pnlSidebar.TabIndex = 7;
            // 
            // StaffHomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 651);
            Controls.Add(pnlProfile);
            Controls.Add(pnlSidebar);
            Name = "StaffHomePage";
            Text = "StaffHomepage";
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer toastTimer;
        private Label lblUserName;
        private PictureBox pictureBox3;
        private Button btnLogout;
        private Button btnSettings;
        private Label lblAccount;
        private Button btnFeedback;
        private Panel pnlContent;
        private Label lblUserRole;
        private Panel pnlProfile;
        private Button btnCalorieTracker;
        private Button btnMyOrders;
        private Panel pnlSidebar;
    }
}