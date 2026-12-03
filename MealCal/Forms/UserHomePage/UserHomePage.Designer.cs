namespace MealCal
{
    partial class UserHomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserHomePage));
            menuStripOrder = new MenuStrip();
            rewardsToolStripMenuItem1 = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            pnlSidebar = new Panel();
            pictureBox3 = new PictureBox();
            btnLogout = new Button();
            btnSettings = new Button();
            btnProfile = new Button();
            lblAccount = new Label();
            btnFeedback = new Button();
            btnRewards = new Button();
            btnCalorieTracker = new Button();
            btnMyOrders = new Button();
            btnOrderFood = new Button();
            btnHome = new Button();
            pnlProfile = new Panel();
            pnlContent = new Panel();
            lblUserRole = new Label();
            lblUserName = new Label();
            pnlFoodContent = new Panel();
            pnlToastNotifications = new Panel();
            lblToastMessage = new Label();
            lblToastTitle = new Label();
            btnToastClose = new Button();
            toastTimer = new System.Windows.Forms.Timer(components);
            menuStripOrder.SuspendLayout();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlProfile.SuspendLayout();
            pnlToastNotifications.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripOrder
            // 
            menuStripOrder.AutoSize = false;
            menuStripOrder.BackColor = Color.WhiteSmoke;
            menuStripOrder.Items.AddRange(new ToolStripItem[] { rewardsToolStripMenuItem1, reportsToolStripMenuItem, helpToolStripMenuItem, helpToolStripMenuItem1 });
            menuStripOrder.Location = new Point(200, 0);
            menuStripOrder.Name = "menuStripOrder";
            menuStripOrder.Size = new Size(884, 30);
            menuStripOrder.TabIndex = 0;
            menuStripOrder.Text = "menuStrip";
            menuStripOrder.ItemClicked += menuStripOrder_ItemClicked;
            // 
            // rewardsToolStripMenuItem1
            // 
            rewardsToolStripMenuItem1.BackColor = Color.WhiteSmoke;
            rewardsToolStripMenuItem1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rewardsToolStripMenuItem1.ForeColor = Color.DarkSlateGray;
            rewardsToolStripMenuItem1.Name = "rewardsToolStripMenuItem1";
            rewardsToolStripMenuItem1.Size = new Size(61, 26);
            rewardsToolStripMenuItem1.Text = "Orders";
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.BackColor = Color.WhiteSmoke;
            reportsToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            reportsToolStripMenuItem.ForeColor = Color.DarkSlateGray;
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(70, 26);
            reportsToolStripMenuItem.Text = "Rewards";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.BackColor = Color.WhiteSmoke;
            helpToolStripMenuItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            helpToolStripMenuItem.ForeColor = Color.DarkSlateGray;
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(66, 26);
            helpToolStripMenuItem.Text = "Reports";
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.BackColor = Color.WhiteSmoke;
            helpToolStripMenuItem1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            helpToolStripMenuItem1.ForeColor = Color.DarkSlateGray;
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(47, 26);
            helpToolStripMenuItem1.Text = "Help";
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = true;
            pnlSidebar.BackColor = Color.WhiteSmoke;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(pictureBox3);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnProfile);
            pnlSidebar.Controls.Add(lblAccount);
            pnlSidebar.Controls.Add(btnFeedback);
            pnlSidebar.Controls.Add(btnRewards);
            pnlSidebar.Controls.Add(btnCalorieTracker);
            pnlSidebar.Controls.Add(btnMyOrders);
            pnlSidebar.Controls.Add(btnOrderFood);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 741);
            pnlSidebar.TabIndex = 2;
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
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(11, 629);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(173, 42);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Log Out";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnSettings.ForeColor = Color.DarkSlateGray;
            btnSettings.Location = new Point(11, 525);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(181, 42);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnProfile
            // 
            btnProfile.Cursor = Cursors.Hand;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnProfile.ForeColor = Color.DarkSlateGray;
            btnProfile.Location = new Point(11, 490);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(181, 42);
            btnProfile.TabIndex = 6;
            btnProfile.Text = "My Profile";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Cursor = Cursors.Hand;
            lblAccount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccount.ForeColor = Color.DarkSlateGray;
            lblAccount.Location = new Point(11, 467);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(80, 16);
            lblAccount.TabIndex = 0;
            lblAccount.Text = "ACCOUNT";
            // 
            // btnFeedback
            // 
            btnFeedback.Cursor = Cursors.Hand;
            btnFeedback.FlatAppearance.BorderSize = 0;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnFeedback.ForeColor = Color.DarkSlateGray;
            btnFeedback.Location = new Point(11, 394);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(181, 42);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "Feedback";
            btnFeedback.TextAlign = ContentAlignment.MiddleLeft;
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnRewards
            // 
            btnRewards.Cursor = Cursors.Hand;
            btnRewards.FlatAppearance.BorderSize = 0;
            btnRewards.FlatStyle = FlatStyle.Flat;
            btnRewards.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnRewards.ForeColor = Color.DarkSlateGray;
            btnRewards.Location = new Point(11, 346);
            btnRewards.Name = "btnRewards";
            btnRewards.Size = new Size(181, 42);
            btnRewards.TabIndex = 4;
            btnRewards.Text = "Rewards and Points";
            btnRewards.TextAlign = ContentAlignment.MiddleLeft;
            btnRewards.UseVisualStyleBackColor = true;
            btnRewards.Click += btnRewards_Click;
            // 
            // btnCalorieTracker
            // 
            btnCalorieTracker.Cursor = Cursors.Hand;
            btnCalorieTracker.FlatAppearance.BorderSize = 0;
            btnCalorieTracker.FlatStyle = FlatStyle.Flat;
            btnCalorieTracker.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnCalorieTracker.ForeColor = Color.DarkSlateGray;
            btnCalorieTracker.Location = new Point(11, 298);
            btnCalorieTracker.Name = "btnCalorieTracker";
            btnCalorieTracker.Size = new Size(181, 42);
            btnCalorieTracker.TabIndex = 3;
            btnCalorieTracker.Text = "Calorie Tracker";
            btnCalorieTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.UseVisualStyleBackColor = true;
            btnCalorieTracker.Click += btnCalorieTracker_Click;
            // 
            // btnMyOrders
            // 
            btnMyOrders.Cursor = Cursors.Hand;
            btnMyOrders.FlatAppearance.BorderSize = 0;
            btnMyOrders.FlatStyle = FlatStyle.Flat;
            btnMyOrders.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnMyOrders.ForeColor = Color.DarkSlateGray;
            btnMyOrders.Location = new Point(11, 250);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Size = new Size(181, 42);
            btnMyOrders.TabIndex = 2;
            btnMyOrders.Text = "My Orders";
            btnMyOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.UseVisualStyleBackColor = true;
            btnMyOrders.Click += btnMyOrders_Click;
            // 
            // btnOrderFood
            // 
            btnOrderFood.Cursor = Cursors.Hand;
            btnOrderFood.FlatAppearance.BorderSize = 0;
            btnOrderFood.FlatStyle = FlatStyle.Flat;
            btnOrderFood.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnOrderFood.ForeColor = Color.DarkSlateGray;
            btnOrderFood.Location = new Point(11, 202);
            btnOrderFood.Name = "btnOrderFood";
            btnOrderFood.Size = new Size(181, 42);
            btnOrderFood.TabIndex = 1;
            btnOrderFood.Text = "Order Food";
            btnOrderFood.TextAlign = ContentAlignment.MiddleLeft;
            btnOrderFood.UseVisualStyleBackColor = true;
            btnOrderFood.Click += btnOrderFood_Click_1;
            // 
            // btnHome
            // 
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnHome.ForeColor = Color.DarkSlateGray;
            btnHome.Location = new Point(11, 154);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(181, 42);
            btnHome.TabIndex = 0;
            btnHome.Text = "Home";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.UseVisualStyleBackColor = true;
            btnHome.Click += btnHome_Click;
            // 
            // pnlProfile
            // 
            pnlProfile.BackColor = Color.White;
            pnlProfile.Controls.Add(pnlContent);
            pnlProfile.Controls.Add(lblUserRole);
            pnlProfile.Controls.Add(lblUserName);
            pnlProfile.Dock = DockStyle.Top;
            pnlProfile.Location = new Point(200, 30);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(884, 60);
            pnlProfile.TabIndex = 3;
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
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ImageAlign = ContentAlignment.MiddleRight;
            lblUserName.Location = new Point(696, 15);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(69, 17);
            lblUserName.TabIndex = 11;
            lblUserName.Text = "Username";
            // 
            // pnlFoodContent
            // 
            pnlFoodContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFoodContent.BorderStyle = BorderStyle.FixedSingle;
            pnlFoodContent.Location = new Point(200, 90);
            pnlFoodContent.Name = "pnlFoodContent";
            pnlFoodContent.Size = new Size(884, 741);
            pnlFoodContent.TabIndex = 4;
            pnlFoodContent.Visible = false;
            // 
            // pnlToastNotifications
            // 
            pnlToastNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlToastNotifications.BackColor = Color.White;
            pnlToastNotifications.Controls.Add(lblToastMessage);
            pnlToastNotifications.Controls.Add(lblToastTitle);
            pnlToastNotifications.Controls.Add(btnToastClose);
            pnlToastNotifications.Location = new Point(720, 96);
            pnlToastNotifications.Name = "pnlToastNotifications";
            pnlToastNotifications.Size = new Size(350, 95);
            pnlToastNotifications.TabIndex = 0;
            pnlToastNotifications.Paint += pnlToastNotifications_Paint;
            // 
            // lblToastMessage
            // 
            lblToastMessage.Location = new Point(16, 50);
            lblToastMessage.Name = "lblToastMessage";
            lblToastMessage.Size = new Size(241, 35);
            lblToastMessage.TabIndex = 1;
            // 
            // lblToastTitle
            // 
            lblToastTitle.BackColor = Color.White;
            lblToastTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToastTitle.ForeColor = Color.Orange;
            lblToastTitle.Location = new Point(16, 11);
            lblToastTitle.Name = "lblToastTitle";
            lblToastTitle.Size = new Size(120, 28);
            lblToastTitle.TabIndex = 1;
            lblToastTitle.Click += lblToastTittle_Click;
            // 
            // btnToastClose
            // 
            btnToastClose.FlatAppearance.BorderColor = Color.White;
            btnToastClose.FlatAppearance.BorderSize = 0;
            btnToastClose.FlatAppearance.MouseDownBackColor = Color.White;
            btnToastClose.FlatAppearance.MouseOverBackColor = Color.White;
            btnToastClose.FlatStyle = FlatStyle.Flat;
            btnToastClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToastClose.Location = new Point(321, 3);
            btnToastClose.Name = "btnToastClose";
            btnToastClose.Size = new Size(25, 25);
            btnToastClose.TabIndex = 1;
            btnToastClose.Text = "X";
            btnToastClose.UseVisualStyleBackColor = false;
            btnToastClose.Click += btnToastClose_Click;
            // 
            // toastTimer
            // 
            toastTimer.Interval = 3500;
            // 
            // UserHomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1084, 741);
            Controls.Add(pnlProfile);
            Controls.Add(menuStripOrder);
            Controls.Add(pnlToastNotifications);
            Controls.Add(pnlFoodContent);
            Controls.Add(pnlSidebar);
            MainMenuStrip = menuStripOrder;
            MinimumSize = new Size(1100, 650);
            Name = "UserHomePage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserHomePage";
            WindowState = FormWindowState.Maximized;
            menuStripOrder.ResumeLayout(false);
            menuStripOrder.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlToastNotifications.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private MenuStrip menuStripOrder;
        private Panel pnlSidebar;
        private Panel pnlProfile;
        private Button btnHome;
        private Button btnOrderFood;
        private Button btnFeedback;
        private Button btnRewards;
        private Button btnCalorieTracker;
        private Button btnMyOrders;
        private Label lblAccount;
        private Button btnSettings;
        private Button btnProfile;
        private Button btnLogout;
        private PictureBox pictureBox3;
        private ToolStripMenuItem rewardsToolStripMenuItem1;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private Label lblUserName;
        private Label lblUserRole;
        private Panel pnlContent;
        private Panel pnlFoodContent;
        private Panel pnlToastNotifications;
        private Button btnToastClose;
        private Label lblToastMessage;
        private Label lblToastTitle;
        private System.Windows.Forms.Timer toastTimer;
    }
}