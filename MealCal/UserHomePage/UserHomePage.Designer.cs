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
            pnlSidebar = new Panel();
            pictureBox3 = new PictureBox();
            btnLogout = new Button();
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
            pnlToastNotifications = new Panel();
            lblToastMessage = new Label();
            lblToastTitle = new Label();
            btnToastClose = new Button();
            toastTimer = new System.Windows.Forms.Timer(components);
            pnlFoodContent = new Panel();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            pnlProfile.SuspendLayout();
            pnlToastNotifications.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = false;
            pnlSidebar.BackColor = Color.White;
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(pictureBox3);
            pnlSidebar.Controls.Add(btnLogout);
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
            pnlSidebar.Size = new Size(200, 749);
            pnlSidebar.TabIndex = 2;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(198, 140);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.Maroon;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.FromArgb(192, 0, 0);
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.Location = new Point(11, 692);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(156, 35);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "    Log Out";
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnProfile
            // 
            btnProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnProfile.Cursor = Cursors.Hand;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnProfile.ForeColor = Color.DarkSlateGray;
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.ImageAlign = ContentAlignment.MiddleLeft;
            btnProfile.Location = new Point(3, 486);
            btnProfile.Name = "btnProfile";
            btnProfile.Padding = new Padding(10, 0, 0, 0);
            btnProfile.Size = new Size(192, 42);
            btnProfile.TabIndex = 6;
            btnProfile.Text = "  My Profile";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.TextImageRelation = TextImageRelation.ImageBeforeText;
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
            btnFeedback.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnFeedback.Cursor = Cursors.Hand;
            btnFeedback.FlatAppearance.BorderSize = 0;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnFeedback.ForeColor = Color.DarkSlateGray;
            btnFeedback.Image = (Image)resources.GetObject("btnFeedback.Image");
            btnFeedback.ImageAlign = ContentAlignment.MiddleLeft;
            btnFeedback.Location = new Point(3, 394);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Padding = new Padding(10, 0, 0, 0);
            btnFeedback.Size = new Size(192, 42);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "  Feedback";
            btnFeedback.TextAlign = ContentAlignment.MiddleLeft;
            btnFeedback.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFeedback.UseVisualStyleBackColor = true;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnRewards
            // 
            btnRewards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRewards.Cursor = Cursors.Hand;
            btnRewards.FlatAppearance.BorderSize = 0;
            btnRewards.FlatStyle = FlatStyle.Flat;
            btnRewards.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnRewards.ForeColor = Color.DarkSlateGray;
            btnRewards.Image = (Image)resources.GetObject("btnRewards.Image");
            btnRewards.ImageAlign = ContentAlignment.MiddleLeft;
            btnRewards.Location = new Point(3, 346);
            btnRewards.Name = "btnRewards";
            btnRewards.Padding = new Padding(10, 0, 0, 0);
            btnRewards.Size = new Size(192, 42);
            btnRewards.TabIndex = 4;
            btnRewards.Text = "  Rewards and Points";
            btnRewards.TextAlign = ContentAlignment.MiddleLeft;
            btnRewards.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRewards.UseVisualStyleBackColor = true;
            btnRewards.Click += btnRewards_Click;
            // 
            // btnCalorieTracker
            // 
            btnCalorieTracker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCalorieTracker.Cursor = Cursors.Hand;
            btnCalorieTracker.FlatAppearance.BorderSize = 0;
            btnCalorieTracker.FlatStyle = FlatStyle.Flat;
            btnCalorieTracker.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnCalorieTracker.ForeColor = Color.DarkSlateGray;
            btnCalorieTracker.Image = (Image)resources.GetObject("btnCalorieTracker.Image");
            btnCalorieTracker.ImageAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.Location = new Point(3, 298);
            btnCalorieTracker.Name = "btnCalorieTracker";
            btnCalorieTracker.Padding = new Padding(10, 0, 0, 0);
            btnCalorieTracker.Size = new Size(192, 42);
            btnCalorieTracker.TabIndex = 3;
            btnCalorieTracker.Text = "  Calorie Tracker";
            btnCalorieTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalorieTracker.UseVisualStyleBackColor = true;
            btnCalorieTracker.Click += btnCalorieTracker_Click;
            // 
            // btnMyOrders
            // 
            btnMyOrders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnMyOrders.Cursor = Cursors.Hand;
            btnMyOrders.FlatAppearance.BorderSize = 0;
            btnMyOrders.FlatStyle = FlatStyle.Flat;
            btnMyOrders.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnMyOrders.ForeColor = Color.DarkSlateGray;
            btnMyOrders.Image = (Image)resources.GetObject("btnMyOrders.Image");
            btnMyOrders.ImageAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.Location = new Point(3, 250);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Padding = new Padding(10, 0, 0, 0);
            btnMyOrders.Size = new Size(192, 42);
            btnMyOrders.TabIndex = 2;
            btnMyOrders.Text = "  My Orders";
            btnMyOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMyOrders.UseVisualStyleBackColor = true;
            btnMyOrders.Click += btnMyOrders_Click;
            // 
            // btnOrderFood
            // 
            btnOrderFood.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnOrderFood.Cursor = Cursors.Hand;
            btnOrderFood.FlatAppearance.BorderSize = 0;
            btnOrderFood.FlatStyle = FlatStyle.Flat;
            btnOrderFood.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnOrderFood.ForeColor = Color.DarkSlateGray;
            btnOrderFood.Image = (Image)resources.GetObject("btnOrderFood.Image");
            btnOrderFood.ImageAlign = ContentAlignment.MiddleLeft;
            btnOrderFood.Location = new Point(3, 202);
            btnOrderFood.Name = "btnOrderFood";
            btnOrderFood.Padding = new Padding(10, 0, 0, 0);
            btnOrderFood.Size = new Size(192, 42);
            btnOrderFood.TabIndex = 0;
            btnOrderFood.Text = "  Order Food";
            btnOrderFood.TextAlign = ContentAlignment.MiddleLeft;
            btnOrderFood.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnOrderFood.UseVisualStyleBackColor = true;
            btnOrderFood.Click += btnOrderFood_Click_1;
            // 
            // btnHome
            // 
            btnHome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnHome.Cursor = Cursors.Hand;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnHome.ForeColor = Color.DarkSlateGray;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageAlign = ContentAlignment.MiddleLeft;
            btnHome.Location = new Point(3, 154);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(10, 0, 0, 0);
            btnHome.Size = new Size(192, 42);
            btnHome.TabIndex = 0;
            btnHome.Text = "  Home";
            btnHome.TextAlign = ContentAlignment.MiddleLeft;
            btnHome.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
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
            pnlProfile.Size = new Size(1170, 60);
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
            lblUserRole.AutoSize = false;
            lblUserRole.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserRole.ForeColor = Color.Gray;
            lblUserRole.ImageAlign = ContentAlignment.MiddleRight;
            lblUserRole.Location = new Point(300, 27);
            lblUserRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblUserRole.TextAlign = ContentAlignment.MiddleRight;
            lblUserRole.AutoEllipsis = true;
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(844, 13);
            lblUserRole.TabIndex = 12;
            lblUserRole.Text = "Role";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = false;
            lblUserName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.DarkSlateGray;
            lblUserName.ImageAlign = ContentAlignment.MiddleRight;
            lblUserName.Location = new Point(300, 8);
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblUserName.TextAlign = ContentAlignment.MiddleRight;
            lblUserName.AutoEllipsis = true;
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(844, 17);
            lblUserName.TabIndex = 11;
            lblUserName.Text = "Username";
            // 
            // pnlToastNotifications
            // 
            pnlToastNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlToastNotifications.BackColor = Color.White;
            pnlToastNotifications.Controls.Add(lblToastMessage);
            pnlToastNotifications.Controls.Add(lblToastTitle);
            pnlToastNotifications.Controls.Add(btnToastClose);
            pnlToastNotifications.Location = new Point(1005, 68);
            pnlToastNotifications.Visible = false;
            pnlToastNotifications.BorderStyle = BorderStyle.None;
            pnlToastNotifications.Name = "pnlToastNotifications";
            pnlToastNotifications.Size = new Size(350, 95);
            pnlToastNotifications.TabIndex = 0;
            pnlToastNotifications.Paint += pnlToastNotifications_Paint;
            // 
            // lblToastMessage
            // 
            lblToastMessage.Location = new Point(16, 50);
            lblToastMessage.Name = "lblToastMessage";
            lblToastMessage.Size = new Size(310, 35);
            lblToastMessage.TabIndex = 1;
            // 
            // lblToastTitle
            // 
            lblToastTitle.BackColor = Color.White;
            lblToastTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToastTitle.ForeColor = Color.Orange;
            lblToastTitle.Location = new Point(16, 11);
            lblToastTitle.Name = "lblToastTitle";
            lblToastTitle.Size = new Size(285, 28);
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
            // pnlFoodContent
            // 
            pnlFoodContent.Location = new Point(200, 60);
            pnlFoodContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlFoodContent.AutoScroll = true;
            pnlFoodContent.Name = "pnlFoodContent";
            pnlFoodContent.Size = new Size(1170, 689);
            pnlFoodContent.TabIndex = 4;
            // 
            // UserHomePage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = false;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlProfile);
            Controls.Add(pnlToastNotifications);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlFoodContent);
            MinimumSize = new Size(1100, 650);
            Name = "UserHomePage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserHomePage";
            WindowState = FormWindowState.Maximized;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            pnlProfile.ResumeLayout(false);
            pnlProfile.PerformLayout();
            pnlToastNotifications.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlSidebar;
        private Panel pnlProfile;
        private Button btnHome;
        private Button btnOrderFood;
        private Button btnFeedback;
        private Button btnRewards;
        private Button btnCalorieTracker;
        private Button btnMyOrders;
        private Label lblAccount;
        private Button btnProfile;
        private Button btnLogout;
        private PictureBox pictureBox3;
        private Label lblUserName;
        private Label lblUserRole;
        private Panel pnlContent;
        private Panel pnlToastNotifications;
        private Button btnToastClose;
        private Label lblToastMessage;
        private Label lblToastTitle;
        private System.Windows.Forms.Timer toastTimer;
        private Panel pnlFoodContent;
    }
}
