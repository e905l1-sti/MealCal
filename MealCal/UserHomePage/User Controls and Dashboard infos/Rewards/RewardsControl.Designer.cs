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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            pnlPointsHistory = new Panel();
            label6 = new Label();
            dgvPointsHistory = new DataGridView();
            pictureBox3 = new PictureBox();
            panel6 = new Panel();
            label9 = new Label();
            label8 = new Label();
            btnRedeem = new Button();
            pictureBox5 = new PictureBox();
            label7 = new Label();
            label10 = new Label();
            colDate = new DataGridViewTextBoxColumn();
            colTransaction = new DataGridViewTextBoxColumn();
            colPoints = new DataGridViewTextBoxColumn();
            colDetails = new DataGridViewTextBoxColumn();
            pnlPointsOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlRewardsCatalog.SuspendLayout();
            pnlPointsHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPointsHistory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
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
            pnlPointsOverview.Size = new Size(611, 205);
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
            prgRewardProgress.Size = new Size(491, 23);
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
            pnlRewardsCatalog.Controls.Add(panel6);
            pnlRewardsCatalog.Controls.Add(label3);
            pnlRewardsCatalog.Location = new Point(20, 305);
            pnlRewardsCatalog.Name = "pnlRewardsCatalog";
            pnlRewardsCatalog.AutoScroll = true;
            pnlRewardsCatalog.Size = new Size(611, 365);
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
            // pnlPointsHistory
            // 
            pnlPointsHistory.AutoScroll = true;
            pnlPointsHistory.BackColor = Color.White;
            pnlPointsHistory.BorderStyle = BorderStyle.FixedSingle;
            pnlPointsHistory.Controls.Add(pictureBox3);
            pnlPointsHistory.Controls.Add(label6);
            pnlPointsHistory.Controls.Add(dgvPointsHistory);
            pnlPointsHistory.Location = new Point(647, 85);
            pnlPointsHistory.Name = "pnlPointsHistory";
            pnlPointsHistory.Size = new Size(490, 350);
            pnlPointsHistory.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkSlateGray;
            label6.Location = new Point(50, 10);
            label6.Name = "label6";
            label6.Size = new Size(118, 21);
            label6.TabIndex = 6;
            label6.Text = "Points History";
            // 
            // dgvPointsHistory
            // 
            dgvPointsHistory.AllowUserToAddRows = false;
            dgvPointsHistory.AllowUserToDeleteRows = false;
            dgvPointsHistory.AllowUserToResizeColumns = false;
            dgvPointsHistory.AllowUserToResizeRows = false;
            dgvPointsHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvPointsHistory.BackgroundColor = Color.White;
            dgvPointsHistory.BorderStyle = BorderStyle.None;
            dgvPointsHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPointsHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvPointsHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPointsHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPointsHistory.Columns.Add(colDate);
            dgvPointsHistory.Columns.Add(colTransaction);
            dgvPointsHistory.Columns.Add(colPoints);
            dgvPointsHistory.Columns.Add(colDetails);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.DimGray;
            dataGridViewCellStyle2.Padding = new Padding(2);
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.DimGray;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPointsHistory.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPointsHistory.GridColor = Color.Gainsboro;
            dgvPointsHistory.Location = new Point(10, 40);
            dgvPointsHistory.MultiSelect = false;
            dgvPointsHistory.Name = "dgvPointsHistory";
            dgvPointsHistory.ReadOnly = true;
            dgvPointsHistory.RowHeadersVisible = false;
            dgvPointsHistory.ScrollBars = ScrollBars.None;
            dgvPointsHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPointsHistory.Size = new Size(470, 285);
            dgvPointsHistory.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(18, 6);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(26, 28);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(label10);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(pictureBox5);
            panel6.Controls.Add(btnRedeem);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label9);
            panel6.Location = new Point(24, 45);
            panel6.Name = "panel6";
            panel6.Size = new Size(259, 146);
            panel6.TabIndex = 57;
            panel6.Tag = "Rice Meals";
            // 
            // label9
            // 
            label9.BackColor = Color.LemonChiffon;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Gray;
            label9.ImageAlign = ContentAlignment.TopLeft;
            label9.Location = new Point(124, 44);
            label9.Name = "label9";
            label9.Size = new Size(55, 20);
            label9.TabIndex = 18;
            label9.Text = "620 kcal ";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(124, 14);
            label8.Name = "label8";
            label8.Size = new Size(86, 15);
            label8.TabIndex = 16;
            label8.Text = "Pork Tonkatsu";
            // 
            // btnRedeem
            // 
            btnRedeem.BackColor = Color.OrangeRed;
            btnRedeem.Cursor = Cursors.Hand;
            btnRedeem.FlatAppearance.BorderColor = Color.Silver;
            btnRedeem.FlatAppearance.BorderSize = 0;
            btnRedeem.FlatStyle = FlatStyle.Flat;
            btnRedeem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRedeem.ForeColor = Color.White;
            btnRedeem.Location = new Point(149, 108);
            btnRedeem.Name = "btnRedeem";
            btnRedeem.Size = new Size(96, 29);
            btnRedeem.TabIndex = 15;
            btnRedeem.Text = "Redeem";
            btnRedeem.UseVisualStyleBackColor = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(11, 12);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(107, 103);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // label7
            // 
            label7.BackColor = Color.Honeydew;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.ForestGreen;
            label7.Location = new Point(124, 77);
            label7.Name = "label7";
            label7.Size = new Size(121, 28);
            label7.TabIndex = 49;
            label7.Text = "In Stock";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.OrangeRed;
            label10.Location = new Point(11, 118);
            label10.Name = "label10";
            label10.Size = new Size(62, 19);
            label10.TabIndex = 50;
            label10.Text = "100 pts";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colTransaction
            // 
            colTransaction.HeaderText = "Transaction";
            colTransaction.Name = "colTransaction";
            colTransaction.ReadOnly = true;
            // 
            // colPoints
            // 
            colPoints.HeaderText = "Points";
            colPoints.Name = "colPoints";
            colPoints.ReadOnly = true;
            // 
            // colDetails
            // 
            colDetails.HeaderText = "Details";
            colDetails.Name = "colDetails";
            colDetails.ReadOnly = true;
            // 
            // RewardsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = false;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pnlPointsHistory);
            Controls.Add(pnlRewardsCatalog);
            Controls.Add(pnlPointsOverview);
            Controls.Add(lblRewardsDescription);
            Controls.Add(lblRewardsAndPoints);
            Name = "RewardsControl";
            Size = new Size(1170, 690);
            pnlPointsOverview.ResumeLayout(false);
            pnlPointsOverview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlRewardsCatalog.ResumeLayout(false);
            pnlRewardsCatalog.PerformLayout();
            pnlPointsHistory.ResumeLayout(false);
            pnlPointsHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPointsHistory).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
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
        private Panel pnlPointsHistory;
        private DataGridView dgvPointsHistory;
        private Label label6;
        private PictureBox pictureBox3;
        private Panel panel6;
        private Label label10;
        private Label label7;
        private PictureBox pictureBox5;
        private Button btnRedeem;
        private Label label8;
        private Label label9;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colTransaction;
        private DataGridViewTextBoxColumn colPoints;
        private DataGridViewTextBoxColumn colDetails;
    }
}
