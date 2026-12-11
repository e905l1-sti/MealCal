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
            lblStaffSection = new Label();
            btnFeedback = new Button();
            pnlContent = new Panel();
            lblUserRole = new Label();
            pnlProfile = new Panel();
            btnCalorieTracker = new Button();
            btnMyOrders = new Button();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            rewardsToolStripMenuItem1 = new ToolStripMenuItem();
            menuStripOrder = new MenuStrip();
            pnlSidebar = new Panel();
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
            // lblUserName
            // 
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            pictureBox3.Location = new Point(3, 18);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(190, 132);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 9;
            pictureBox3.TabStop = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.LightCoral;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.Firebrick;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.Location = new Point(18, 666);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(152, 42);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "    Log Out";
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnSettings.ForeColor = Color.DarkSlateGray;
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(3, 379);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(10, 0, 0, 0);
            btnSettings.Size = new Size(192, 42);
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
            lblAccount.Visible = false;
            // 
            // lblStaffSection
            // 
            lblStaffSection.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStaffSection.ForeColor = Color.Gray;
            lblStaffSection.Location = new Point(30, 169);
            lblStaffSection.Name = "lblStaffSection";
            lblStaffSection.Size = new Size(215, 22);
            lblStaffSection.TabIndex = 13;
            lblStaffSection.Text = "CANTEEN STAFF";
            lblStaffSection.TextAlign = ContentAlignment.MiddleLeft;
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
            btnFeedback.Location = new Point(3, 320);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Padding = new Padding(10, 0, 0, 0);
            btnFeedback.Size = new Size(192, 42);
            btnFeedback.TabIndex = 5;
            btnFeedback.Text = "  Feedback";
            btnFeedback.TextAlign = ContentAlignment.MiddleLeft;
            btnFeedback.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFeedback.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.AutoScroll = true;
            pnlContent.Location = new Point(0, 57);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(884, 692);
            pnlContent.TabIndex = 6;
            // 
            // lblUserRole
            // 
            lblUserRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            pnlProfile.Dock = DockStyle.Fill;
            pnlProfile.Location = new Point(200, 0);
            pnlProfile.Name = "pnlProfile";
            pnlProfile.Size = new Size(884, 749);
            pnlProfile.TabIndex = 8;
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
            btnCalorieTracker.Location = new Point(3, 261);
            btnCalorieTracker.Name = "btnCalorieTracker";
            btnCalorieTracker.Padding = new Padding(10, 0, 0, 0);
            btnCalorieTracker.Size = new Size(192, 42);
            btnCalorieTracker.TabIndex = 3;
            btnCalorieTracker.Text = "  Pick-Up Orders";
            btnCalorieTracker.TextAlign = ContentAlignment.MiddleLeft;
            btnCalorieTracker.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCalorieTracker.UseVisualStyleBackColor = true;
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
            btnMyOrders.Location = new Point(3, 204);
            btnMyOrders.Name = "btnMyOrders";
            btnMyOrders.Padding = new Padding(10, 0, 0, 0);
            btnMyOrders.Size = new Size(192, 42);
            btnMyOrders.TabIndex = 2;
            btnMyOrders.Text = "  Inventory";
            btnMyOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnMyOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMyOrders.UseVisualStyleBackColor = true;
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
            menuStripOrder.Visible = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.AutoScroll = false;
            pnlSidebar.BackColor = Color.FromArgb(250, 250, 252);
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(lblStaffSection);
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
            pnlSidebar.Size = new Size(200, 749);
            pnlSidebar.TabIndex = 7;
            // 
            // StaffHomePage
            // 
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 749);
            Controls.Add(pnlProfile);
            Controls.Add(menuStripOrder);
            Controls.Add(pnlSidebar);
            Name = "StaffHomePage";
            Text = "StaffHomePage";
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
        private Label lblUserName;
        private PictureBox pictureBox3;
        private Button btnLogout;
        private Button btnSettings;
        private Label lblAccount;
        private Label lblStaffSection;
        private Button btnFeedback;
        private Panel pnlContent;
        private Label lblUserRole;
        private Panel pnlProfile;
        private Button btnCalorieTracker;
        private Button btnMyOrders;
        private ToolStripMenuItem helpToolStripMenuItem1;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem rewardsToolStripMenuItem1;
        private MenuStrip menuStripOrder;
        private Panel pnlSidebar;
    }
}