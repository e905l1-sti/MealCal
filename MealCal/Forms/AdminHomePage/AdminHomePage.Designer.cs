namespace MealCal.Forms.AdminHomePage
{
    partial class AdminHomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminHomePage));
            toastTimer = new System.Windows.Forms.Timer(components);
            pnlFoodContent = new Panel();
            lblUserName = new Label();
            pictureBox3 = new PictureBox();
            btnLogout = new Button();
            btnAdminSettings = new Button();
            btnAdminProfile = new Button();
            lblAccount = new Label();
            btnAdminFeedback = new Button();
            pnlContent = new Panel();
            lblUserRole = new Label();
            pnlProfile = new Panel();
            btnAdminOrderFood = new Button();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            rewardsToolStripMenuItem1 = new ToolStripMenuItem();
            menuStripOrder = new MenuStrip();
            btnAdminSalesManagement = new Button();
            pnlSidebar = new Panel();
            btnCalorieTracker = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlProfile.SuspendLayout();
            menuStripOrder.SuspendLayout();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // toastTimer
            // 
            toastTimer.Interval = 3500;
            // 
            // pnlFoodContent
            // 
            pnlFoodContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFoodContent.BorderStyle = BorderStyle.FixedSingle;
            pnlFoodContent.Location = new Point(200, 34);
            pnlFoodContent.Name = "pnlFoodContent";
            pnlFoodContent.Size = new Size(884, 707);
            pnlFoodContent.TabIndex = 9;
            pnlFoodContent.Visible = false;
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
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(192, 0, 0);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.Red;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.Location = new Point(11, 667);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(159, 42);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "    Log Out";
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnAdminSettings
            // 
            btnAdminSettings.Cursor = Cursors.Hand;
            btnAdminSettings.FlatAppearance.BorderSize = 0;
            btnAdminSettings.FlatStyle = FlatStyle.Flat;
            btnAdminSettings.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnAdminSettings.ForeColor = Color.DarkSlateGray;
            btnAdminSettings.Image = (Image)resources.GetObject("btnAdminSettings.Image");
            btnAdminSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminSettings.Location = new Point(-1, 365);
            btnAdminSettings.Name = "btnAdminSettings";
            btnAdminSettings.Padding = new Padding(10, 0, 0, 0);
            btnAdminSettings.Size = new Size(200, 42);
            btnAdminSettings.TabIndex = 7;
            btnAdminSettings.Text = "  Settings";
            btnAdminSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminSettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminSettings.UseVisualStyleBackColor = true;
            // 
            // btnAdminProfile
            // 
            btnAdminProfile.Cursor = Cursors.Hand;
            btnAdminProfile.FlatAppearance.BorderSize = 0;
            btnAdminProfile.FlatStyle = FlatStyle.Flat;
            btnAdminProfile.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnAdminProfile.ForeColor = Color.DarkSlateGray;
            btnAdminProfile.Image = (Image)resources.GetObject("btnAdminProfile.Image");
            btnAdminProfile.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminProfile.Location = new Point(-1, 449);
            btnAdminProfile.Name = "btnAdminProfile";
            btnAdminProfile.Padding = new Padding(10, 0, 0, 0);
            btnAdminProfile.Size = new Size(200, 42);
            btnAdminProfile.TabIndex = 6;
            btnAdminProfile.Text = "  My Profile";
            btnAdminProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminProfile.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminProfile.UseVisualStyleBackColor = true;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Cursor = Cursors.Hand;
            lblAccount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccount.ForeColor = Color.DarkSlateGray;
            lblAccount.Location = new Point(11, 420);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(80, 16);
            lblAccount.TabIndex = 0;
            lblAccount.Text = "ACCOUNT";
            // 
            // btnAdminFeedback
            // 
            btnAdminFeedback.Cursor = Cursors.Hand;
            btnAdminFeedback.FlatAppearance.BorderSize = 0;
            btnAdminFeedback.FlatStyle = FlatStyle.Flat;
            btnAdminFeedback.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnAdminFeedback.ForeColor = Color.DarkSlateGray;
            btnAdminFeedback.Image = (Image)resources.GetObject("btnAdminFeedback.Image");
            btnAdminFeedback.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminFeedback.Location = new Point(-1, 317);
            btnAdminFeedback.Name = "btnAdminFeedback";
            btnAdminFeedback.Padding = new Padding(10, 0, 0, 0);
            btnAdminFeedback.Size = new Size(200, 42);
            btnAdminFeedback.TabIndex = 5;
            btnAdminFeedback.Text = "  Feedback";
            btnAdminFeedback.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminFeedback.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminFeedback.UseVisualStyleBackColor = true;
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
            pnlProfile.Location = new Point(200, 30);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(884, 60);
            pnlProfile.TabIndex = 8;
            // 
            // btnAdminOrderFood
            // 
            btnAdminOrderFood.Cursor = Cursors.Hand;
            btnAdminOrderFood.FlatAppearance.BorderSize = 0;
            btnAdminOrderFood.FlatStyle = FlatStyle.Flat;
            btnAdminOrderFood.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnAdminOrderFood.ForeColor = Color.DarkSlateGray;
            btnAdminOrderFood.Image = (Image)resources.GetObject("btnAdminOrderFood.Image");
            btnAdminOrderFood.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminOrderFood.Location = new Point(-1, 213);
            btnAdminOrderFood.Name = "btnAdminOrderFood";
            btnAdminOrderFood.Padding = new Padding(10, 0, 0, 0);
            btnAdminOrderFood.Size = new Size(200, 42);
            btnAdminOrderFood.TabIndex = 0;
            btnAdminOrderFood.Text = "  Inventory";
            btnAdminOrderFood.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminOrderFood.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminOrderFood.UseVisualStyleBackColor = true;
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.BackColor = Color.White;
            helpToolStripMenuItem1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            helpToolStripMenuItem1.ForeColor = Color.DarkSlateGray;
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(47, 26);
            helpToolStripMenuItem1.Text = "Help";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.BackColor = Color.White;
            helpToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            helpToolStripMenuItem.ForeColor = Color.DarkSlateGray;
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(66, 26);
            helpToolStripMenuItem.Text = "Reports";
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.BackColor = Color.White;
            reportsToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            reportsToolStripMenuItem.ForeColor = Color.DarkSlateGray;
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(70, 26);
            reportsToolStripMenuItem.Text = "Rewards";
            // 
            // rewardsToolStripMenuItem1
            // 
            rewardsToolStripMenuItem1.BackColor = Color.White;
            rewardsToolStripMenuItem1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rewardsToolStripMenuItem1.ForeColor = Color.DarkSlateGray;
            rewardsToolStripMenuItem1.Name = "rewardsToolStripMenuItem1";
            rewardsToolStripMenuItem1.Size = new Size(61, 26);
            rewardsToolStripMenuItem1.Text = "Orders";
            // 
            // menuStripOrder
            // 
            menuStripOrder.AutoSize = false;
            menuStripOrder.BackColor = Color.White;
            menuStripOrder.Items.AddRange(new ToolStripItem[] { rewardsToolStripMenuItem1, reportsToolStripMenuItem, helpToolStripMenuItem, helpToolStripMenuItem1 });
            menuStripOrder.Location = new Point(200, 0);
            menuStripOrder.Name = "menuStripOrder";
            menuStripOrder.Size = new Size(884, 30);
            menuStripOrder.TabIndex = 6;
            menuStripOrder.Text = "menuStrip";
            // 
            // btnAdminSalesManagement
            // 
            btnAdminSalesManagement.Cursor = Cursors.Hand;
            btnAdminSalesManagement.FlatAppearance.BorderSize = 0;
            btnAdminSalesManagement.FlatStyle = FlatStyle.Flat;
            btnAdminSalesManagement.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnAdminSalesManagement.ForeColor = Color.DarkSlateGray;
            btnAdminSalesManagement.Image = (Image)resources.GetObject("btnAdminSalesManagement.Image");
            btnAdminSalesManagement.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdminSalesManagement.Location = new Point(-1, 165);
            btnAdminSalesManagement.Name = "btnAdminSalesManagement";
            btnAdminSalesManagement.Padding = new Padding(10, 0, 0, 0);
            btnAdminSalesManagement.Size = new Size(200, 42);
            btnAdminSalesManagement.TabIndex = 0;
            btnAdminSalesManagement.Text = " Sales Management";
            btnAdminSalesManagement.TextAlign = ContentAlignment.MiddleLeft;
            btnAdminSalesManagement.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdminSalesManagement.UseVisualStyleBackColor = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = true;
            pnlSidebar.BackColor = Color.White;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(btnCalorieTracker);
            pnlSidebar.Controls.Add(pictureBox3);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnAdminSettings);
            pnlSidebar.Controls.Add(btnAdminProfile);
            pnlSidebar.Controls.Add(lblAccount);
            pnlSidebar.Controls.Add(btnAdminFeedback);
            pnlSidebar.Controls.Add(btnAdminOrderFood);
            pnlSidebar.Controls.Add(btnAdminSalesManagement);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 741);
            pnlSidebar.TabIndex = 7;
            pnlSidebar.Paint += pnlSidebar_Paint;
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
            btnCalorieTracker.Location = new Point(-1, 269);
            btnCalorieTracker.Name = "btnCalorieTracker";
            btnCalorieTracker.Padding = new Padding(10, 0, 0, 0);
            btnCalorieTracker.Size = new Size(200, 42);
            btnCalorieTracker.TabIndex = 4;
            btnCalorieTracker.Text = "Users/Accounts";
            btnCalorieTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalorieTracker.UseVisualStyleBackColor = true;
            // 
            // AdminHomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 741);
            Controls.Add(pnlProfile);
            Controls.Add(menuStripOrder);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlFoodContent);
            Name = "AdminHomePage";
            Text = "AdminHomePage";
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            menuStripOrder.ResumeLayout(false);
            menuStripOrder.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer toastTimer;
        private Panel pnlFoodContent;
        private Label lblUserName;
        private PictureBox pictureBox3;
        private Button btnLogout;
        private Button btnAdminSettings;
        private Button btnAdminProfile;
        private Label lblAccount;
        private Button btnAdminFeedback;
        private Panel pnlContent;
        private Label lblUserRole;
        private Panel pnlProfile;
        private Button btnAdminOrderFood;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem rewardsToolStripMenuItem1;
        private MenuStrip menuStripOrder;
        private Button btnAdminSalesManagement;
        private Panel pnlSidebar;
        private Button btnCalorieTracker;
    }
}