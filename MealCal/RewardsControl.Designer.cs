namespace MealCal
{
    partial class RewardsControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RewardsControl));
            lblRewardsAndPoints = new Label();
            lblRewardsDescription = new Label();
            pnlPointsOverview = new Panel();
            lblPointsProgress = new Label();
            prgRewardProgress = new ProgressBar();
            lblTotalRedeemed = new Label();
            lblLifetimeEarned = new Label();
            label5 = new Label();
            label4 = new Label();
            lblAvailablePoints = new Label();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pnlRewardsCatalog = new Panel();
            label3 = new Label();
            flpRewards = new FlowLayoutPanel();
            pnlPointsHistory = new Panel();
            label6 = new Label();
            dgvPointsHistory = new DataGridView();
            colDate = new DataGridViewTextBoxColumn();
            colTransaction = new DataGridViewTextBoxColumn();
            colPoints = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlPointsOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlRewardsCatalog.SuspendLayout();
            pnlPointsHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPointsHistory).BeginInit();
            SuspendLayout();
            // 
            // lblRewardsAndPoints
            // 
            lblRewardsAndPoints.AutoSize = true;
            lblRewardsAndPoints.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRewardsAndPoints.ForeColor = Color.DarkSlateGray;
            lblRewardsAndPoints.Location = new Point(14, 14);
            lblRewardsAndPoints.Name = "lblRewardsAndPoints";
            lblRewardsAndPoints.Size = new Size(268, 37);
            lblRewardsAndPoints.TabIndex = 1;
            lblRewardsAndPoints.Text = "Rewards and Points";
            // 
            // lblRewardsDescription
            // 
            lblRewardsDescription.AutoSize = true;
            lblRewardsDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRewardsDescription.ForeColor = Color.Gray;
            lblRewardsDescription.Location = new Point(20, 51);
            lblRewardsDescription.Name = "lblRewardsDescription";
            lblRewardsDescription.Size = new Size(391, 15);
            lblRewardsDescription.TabIndex = 2;
            lblRewardsDescription.Text = "Earn points from your orders, redeem rewards, and claim exclusive items.";
            // 
            // pnlPointsOverview
            // 
            pnlPointsOverview.BackColor = Color.White;
            pnlPointsOverview.BorderStyle = BorderStyle.FixedSingle;
            pnlPointsOverview.Controls.Add(lblPointsProgress);
            pnlPointsOverview.Controls.Add(prgRewardProgress);
            pnlPointsOverview.Controls.Add(lblTotalRedeemed);
            pnlPointsOverview.Controls.Add(lblLifetimeEarned);
            pnlPointsOverview.Controls.Add(label5);
            pnlPointsOverview.Controls.Add(label4);
            pnlPointsOverview.Controls.Add(lblAvailablePoints);
            pnlPointsOverview.Controls.Add(label2);
            pnlPointsOverview.Controls.Add(pictureBox2);
            pnlPointsOverview.Controls.Add(label1);
            pnlPointsOverview.Controls.Add(pictureBox1);
            pnlPointsOverview.Location = new Point(20, 85);
            pnlPointsOverview.Name = "pnlPointsOverview";
            pnlPointsOverview.Size = new Size(1018, 205);
            pnlPointsOverview.TabIndex = 3;
            // 
            // lblPointsProgress
            // 
            lblPointsProgress.AutoSize = true;
            lblPointsProgress.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPointsProgress.ForeColor = Color.Gray;
            lblPointsProgress.Location = new Point(41, 157);
            lblPointsProgress.Name = "lblPointsProgress";
            lblPointsProgress.Size = new Size(70, 15);
            lblPointsProgress.TabIndex = 25;
            lblPointsProgress.Text = "0 / 1,000 pts";
            // 
            // prgRewardProgress
            // 
            prgRewardProgress.BackColor = Color.White;
            prgRewardProgress.Location = new Point(41, 131);
            prgRewardProgress.Maximum = 1000;
            prgRewardProgress.Name = "prgRewardProgress";
            prgRewardProgress.Size = new Size(453, 23);
            prgRewardProgress.Style = ProgressBarStyle.Continuous;
            prgRewardProgress.TabIndex = 24;
            // 
            // lblTotalRedeemed
            // 
            lblTotalRedeemed.AutoSize = true;
            lblTotalRedeemed.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRedeemed.ForeColor = Color.DarkSlateGray;
            lblTotalRedeemed.Location = new Point(356, 90);
            lblTotalRedeemed.Name = "lblTotalRedeemed";
            lblTotalRedeemed.Size = new Size(44, 20);
            lblTotalRedeemed.TabIndex = 11;
            lblTotalRedeemed.Text = "0 pts";
            // 
            // lblLifetimeEarned
            // 
            lblLifetimeEarned.AutoSize = true;
            lblLifetimeEarned.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLifetimeEarned.ForeColor = Color.DarkSlateGray;
            lblLifetimeEarned.Location = new Point(356, 53);
            lblLifetimeEarned.Name = "lblLifetimeEarned";
            lblLifetimeEarned.Size = new Size(44, 20);
            lblLifetimeEarned.TabIndex = 10;
            lblLifetimeEarned.Text = "0 pts";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Gray;
            label5.Location = new Point(258, 94);
            label5.Name = "label5";
            label5.Size = new Size(95, 15);
            label5.TabIndex = 9;
            label5.Text = "Total Redeemed:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(258, 58);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 8;
            label4.Text = "Lifetime Earned:";
            // 
            // lblAvailablePoints
            // 
            lblAvailablePoints.AutoSize = true;
            lblAvailablePoints.Font = new Font("Segoe UI", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailablePoints.ForeColor = Color.OrangeRed;
            lblAvailablePoints.Location = new Point(99, 73);
            lblAvailablePoints.Name = "lblAvailablePoints";
            lblAvailablePoints.Size = new Size(96, 45);
            lblAvailablePoints.TabIndex = 7;
            lblAvailablePoints.Text = "0 pts";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(104, 58);
            label2.Name = "label2";
            label2.Size = new Size(91, 15);
            label2.TabIndex = 4;
            label2.Text = "Available Points";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(41, 58);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 51);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(41, 12);
            label1.Name = "label1";
            label1.Size = new Size(135, 21);
            label1.TabIndex = 4;
            label1.Text = "Points Overview";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(14, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(21, 25);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlRewardsCatalog
            // 
            pnlRewardsCatalog.BackColor = Color.White;
            pnlRewardsCatalog.BorderStyle = BorderStyle.FixedSingle;
            pnlRewardsCatalog.Controls.Add(label3);
            pnlRewardsCatalog.Controls.Add(flpRewards);
            pnlRewardsCatalog.Location = new Point(20, 305);
            pnlRewardsCatalog.Name = "pnlRewardsCatalog";
            pnlRewardsCatalog.Size = new Size(611, 393);
            pnlRewardsCatalog.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(10, 10);
            label3.Name = "label3";
            label3.Size = new Size(236, 21);
            label3.TabIndex = 5;
            label3.Text = "Redeemable Rewards Catalog";
            // 
            // flpRewards
            // 
            flpRewards.AutoScroll = true;
            flpRewards.Location = new Point(10, 40);
            flpRewards.Name = "flpRewards";
            flpRewards.Size = new Size(586, 348);
            flpRewards.TabIndex = 0;
            // 
            // pnlPointsHistory
            // 
            pnlPointsHistory.BackColor = Color.White;
            pnlPointsHistory.BorderStyle = BorderStyle.FixedSingle;
            pnlPointsHistory.Controls.Add(label6);
            pnlPointsHistory.Controls.Add(dgvPointsHistory);
            pnlPointsHistory.Location = new Point(648, 305);
            pnlPointsHistory.Name = "pnlPointsHistory";
            pnlPointsHistory.Size = new Size(390, 393);
            pnlPointsHistory.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(10, 10);
            label6.Name = "label6";
            label6.Size = new Size(118, 21);
            label6.TabIndex = 6;
            label6.Text = "Points History";
            // 
            // dgvPointsHistory
            // 
            dgvPointsHistory.AllowUserToAddRows = false;
            dgvPointsHistory.AllowUserToDeleteRows = false;
            dgvPointsHistory.BackgroundColor = Color.White;
            dgvPointsHistory.BorderStyle = BorderStyle.None;
            dgvPointsHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPointsHistory.Columns.AddRange(new DataGridViewColumn[] { colDate, colTransaction, colPoints, colStatus });
            dgvPointsHistory.Location = new Point(10, 40);
            dgvPointsHistory.MultiSelect = false;
            dgvPointsHistory.Name = "dgvPointsHistory";
            dgvPointsHistory.ReadOnly = true;
            dgvPointsHistory.RowHeadersVisible = false;
            dgvPointsHistory.ScrollBars = ScrollBars.Vertical;
            dgvPointsHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPointsHistory.Size = new Size(365, 348);
            dgvPointsHistory.TabIndex = 0;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.Width = 91;
            // 
            // colTransaction
            // 
            colTransaction.HeaderText = "Transaction";
            colTransaction.Name = "colTransaction";
            colTransaction.ReadOnly = true;
            colTransaction.Width = 91;
            // 
            // colPoints
            // 
            colPoints.HeaderText = "Points";
            colPoints.Name = "colPoints";
            colPoints.ReadOnly = true;
            colPoints.Width = 91;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 91;
            // 
            // RewardsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FloralWhite;
            Controls.Add(pnlPointsHistory);
            Controls.Add(pnlRewardsCatalog);
            Controls.Add(pnlPointsOverview);
            Controls.Add(lblRewardsDescription);
            Controls.Add(lblRewardsAndPoints);
            Name = "RewardsControl";
            Size = new Size(1060, 701);
            pnlPointsOverview.ResumeLayout(false);
            pnlPointsOverview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlRewardsCatalog.ResumeLayout(false);
            pnlRewardsCatalog.PerformLayout();
            pnlPointsHistory.ResumeLayout(false);
            pnlPointsHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPointsHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRewardsAndPoints;
        private Label lblRewardsDescription;
        private Panel pnlPointsOverview;
        private PictureBox pictureBox1;
        private Label lblAvailablePoints;
        private Label label2;
        private PictureBox pictureBox2;
        private Label label1;
        private Label lblLifetimeEarned;
        private Label label5;
        private Label label4;
        private Label lblTotalRedeemed;
        private ProgressBar prgRewardProgress;
        private Label lblPointsProgress;
        private Panel pnlRewardsCatalog;
        private Label label3;
        private FlowLayoutPanel flpRewards;
        private Panel pnlPointsHistory;
        private DataGridView dgvPointsHistory;
        private Label label6;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTransaction;
        private DataGridViewTextBoxColumn colPoints;
        private DataGridViewTextBoxColumn colStatus;
    }
}
