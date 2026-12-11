namespace MealCal.UserControls.MyOrders
{
    partial class OrderHistoryControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            historyGrid = new DataGridView();
            colOrderID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlOrderHistory = new Panel();
            label60 = new Label();
            pnlPickupReminder = new Panel();
            label12 = new Label();
            label11 = new Label();
            pnlCalorieRewards = new Panel();
            panel1 = new Panel();
            label19 = new Label();
            label13 = new Label();
            panel2 = new Panel();
            label14 = new Label();
            label15 = new Label();
            lblTargetCalories = new Label();
            lblTodaysCalories = new Label();
            prgDailyCalories = new ProgressBar();
            panel3 = new Panel();
            label16 = new Label();
            lblPointsFromOrder = new Label();
            label17 = new Label();
            label18 = new Label();
            btnOrderHistory = new Button();
            btnActiveOrders = new Button();
            lblOrderTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
            pnlOrderHistory.SuspendLayout();
            pnlPickupReminder.SuspendLayout();
            pnlCalorieRewards.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // historyGrid
            // 
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.AllowUserToResizeColumns = false;
            historyGrid.AllowUserToResizeRows = false;
            historyGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            historyGrid.BackgroundColor = Color.White;
            historyGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            historyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            historyGrid.Columns.AddRange(new DataGridViewColumn[] { colOrderID, colDate, colAmount, colStatus });
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.Location = new Point(18, 37);
            historyGrid.Name = "historyGrid";
            historyGrid.RowHeadersVisible = false;
            historyGrid.Size = new Size(722, 393);
            historyGrid.TabIndex = 30;
            historyGrid.Visible = false;
            // 
            // colOrderID
            // 
            colOrderID.HeaderText = "Order ID";
            colOrderID.Name = "colOrderID";
            colOrderID.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // colAmount
            // 
            colAmount.HeaderText = "Amount";
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlOrderHistory
            // 
            pnlOrderHistory.BackColor = Color.White;
            pnlOrderHistory.Controls.Add(label60);
            pnlOrderHistory.Controls.Add(historyGrid);
            pnlOrderHistory.Location = new Point(20, 143);
            pnlOrderHistory.Name = "pnlOrderHistory";
            pnlOrderHistory.Size = new Size(759, 447);
            pnlOrderHistory.TabIndex = 31;
            // 
            // label60
            // 
            label60.AutoSize = true;
            label60.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label60.ForeColor = Color.DarkSlateGray;
            label60.Location = new Point(18, 11);
            label60.Name = "label60";
            label60.Size = new Size(126, 23);
            label60.TabIndex = 31;
            label60.Text = "Order History ";
            // 
            // pnlPickupReminder
            // 
            pnlPickupReminder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPickupReminder.BackColor = Color.PowderBlue;
            pnlPickupReminder.Controls.Add(label12);
            pnlPickupReminder.Controls.Add(label11);
            pnlPickupReminder.Location = new Point(20, 596);
            pnlPickupReminder.Name = "pnlPickupReminder";
            pnlPickupReminder.Size = new Size(759, 75);
            pnlPickupReminder.TabIndex = 32;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.DarkSlateGray;
            label12.Location = new Point(21, 32);
            label12.Name = "label12";
            label12.Size = new Size(559, 17);
            label12.TabIndex = 32;
            label12.Text = "Please pick up your order within 10 minutes once it is ready to assure its freshness. Thank you!";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.OrangeRed;
            label11.Location = new Point(21, 15);
            label11.Name = "label11";
            label11.Size = new Size(128, 17);
            label11.TabIndex = 31;
            label11.Text = "PICK-UP REMINDER";
            // 
            // pnlCalorieRewards
            // 
            pnlCalorieRewards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlCalorieRewards.BackColor = Color.White;
            pnlCalorieRewards.BorderStyle = BorderStyle.FixedSingle;
            pnlCalorieRewards.Controls.Add(panel1);
            pnlCalorieRewards.Controls.Add(label13);
            pnlCalorieRewards.Controls.Add(panel2);
            pnlCalorieRewards.Controls.Add(panel3);
            pnlCalorieRewards.Location = new Point(799, 143);
            pnlCalorieRewards.Name = "pnlCalorieRewards";
            pnlCalorieRewards.Size = new Size(351, 528);
            pnlCalorieRewards.TabIndex = 33;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.PowderBlue;
            panel1.Controls.Add(label19);
            panel1.Location = new Point(20, 275);
            panel1.Name = "panel1";
            panel1.Size = new Size(458, 50);
            panel1.TabIndex = 42;
            // 
            // label19
            // 
            label19.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label19.AutoEllipsis = true;
            label19.BackColor = Color.Transparent;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.DarkSlateGray;
            label19.Location = new Point(10, 16);
            label19.Name = "label19";
            label19.Size = new Size(545, 17);
            label19.TabIndex = 33;
            label19.Text = "Today's order calories update after pick-up.";
            label19.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DarkSlateGray;
            label13.Location = new Point(20, 11);
            label13.Name = "label13";
            label13.Size = new Size(227, 23);
            label13.TabIndex = 29;
            label13.Text = "Calorie and Rewards Recap";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(lblTargetCalories);
            panel2.Controls.Add(lblTodaysCalories);
            panel2.Controls.Add(prgDailyCalories);
            panel2.Location = new Point(20, 48);
            panel2.Name = "panel2";
            panel2.Size = new Size(458, 98);
            panel2.TabIndex = 43;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.DarkSlateGray;
            label14.Location = new Point(17, 14);
            label14.Name = "label14";
            label14.Size = new Size(103, 17);
            label14.TabIndex = 33;
            label14.Text = "Today's Calories";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.DarkSlateGray;
            label15.Location = new Point(17, 32);
            label15.Name = "label15";
            label15.Size = new Size(80, 17);
            label15.TabIndex = 34;
            label15.Text = "Daily Target:";
            // 
            // lblTargetCalories
            // 
            lblTargetCalories.AutoSize = true;
            lblTargetCalories.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTargetCalories.ForeColor = Color.DarkSlateGray;
            lblTargetCalories.Location = new Point(98, 32);
            lblTargetCalories.Name = "lblTargetCalories";
            lblTargetCalories.Size = new Size(55, 17);
            lblTargetCalories.TabIndex = 35;
            lblTargetCalories.Text = "000 kcal";
            // 
            // lblTodaysCalories
            // 
            lblTodaysCalories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTodaysCalories.AutoEllipsis = true;
            lblTodaysCalories.BackColor = Color.Transparent;
            lblTodaysCalories.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodaysCalories.ForeColor = Color.OrangeRed;
            lblTodaysCalories.Location = new Point(145, 8);
            lblTodaysCalories.Name = "lblTodaysCalories";
            lblTodaysCalories.Size = new Size(409, 25);
            lblTodaysCalories.TabIndex = 37;
            lblTodaysCalories.Text = "000 kcal";
            lblTodaysCalories.TextAlign = ContentAlignment.MiddleRight;
            // 
            // prgDailyCalories
            // 
            prgDailyCalories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            prgDailyCalories.Location = new Point(17, 61);
            prgDailyCalories.Name = "prgDailyCalories";
            prgDailyCalories.Size = new Size(531, 18);
            prgDailyCalories.TabIndex = 36;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.LemonChiffon;
            panel3.Controls.Add(label16);
            panel3.Controls.Add(lblPointsFromOrder);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label18);
            panel3.Location = new Point(20, 152);
            panel3.Name = "panel3";
            panel3.Size = new Size(458, 98);
            panel3.TabIndex = 44;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.DarkSlateGray;
            label16.Location = new Point(13, 14);
            label16.Name = "label16";
            label16.Size = new Size(136, 17);
            label16.TabIndex = 38;
            label16.Text = "Points from this order";
            // 
            // lblPointsFromOrder
            // 
            lblPointsFromOrder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPointsFromOrder.AutoEllipsis = true;
            lblPointsFromOrder.BackColor = Color.Transparent;
            lblPointsFromOrder.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPointsFromOrder.ForeColor = Color.OrangeRed;
            lblPointsFromOrder.Location = new Point(150, 12);
            lblPointsFromOrder.Name = "lblPointsFromOrder";
            lblPointsFromOrder.Size = new Size(404, 20);
            lblPointsFromOrder.TabIndex = 41;
            lblPointsFromOrder.Text = "+0 pts";
            lblPointsFromOrder.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.DarkSlateGray;
            label17.Location = new Point(13, 45);
            label17.Name = "label17";
            label17.Size = new Size(110, 17);
            label17.TabIndex = 39;
            label17.Text = "Points redeemed:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.DarkSlateGray;
            label18.Location = new Point(129, 45);
            label18.Name = "label18";
            label18.Size = new Size(37, 17);
            label18.TabIndex = 40;
            label18.Text = "0 pts";
            // 
            // btnOrderHistory
            // 
            btnOrderHistory.BackColor = Color.White;
            btnOrderHistory.Cursor = Cursors.Hand;
            btnOrderHistory.FlatAppearance.BorderColor = Color.Silver;
            btnOrderHistory.FlatStyle = FlatStyle.Flat;
            btnOrderHistory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrderHistory.ForeColor = Color.DarkSlateGray;
            btnOrderHistory.Location = new Point(206, 95);
            btnOrderHistory.Name = "btnOrderHistory";
            btnOrderHistory.Size = new Size(180, 29);
            btnOrderHistory.TabIndex = 36;
            btnOrderHistory.Text = "Order History";
            btnOrderHistory.UseVisualStyleBackColor = false;
            // 
            // btnActiveOrders
            // 
            btnActiveOrders.BackColor = Color.White;
            btnActiveOrders.Cursor = Cursors.Hand;
            btnActiveOrders.FlatAppearance.BorderColor = Color.Silver;
            btnActiveOrders.FlatStyle = FlatStyle.Flat;
            btnActiveOrders.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActiveOrders.ForeColor = Color.DarkSlateGray;
            btnActiveOrders.Location = new Point(20, 95);
            btnActiveOrders.Name = "btnActiveOrders";
            btnActiveOrders.Size = new Size(180, 29);
            btnActiveOrders.TabIndex = 35;
            btnActiveOrders.Text = "Active Pick-Up Orders";
            btnActiveOrders.UseVisualStyleBackColor = false;
            // 
            // lblOrderTitle
            // 
            lblOrderTitle.AutoSize = true;
            lblOrderTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderTitle.ForeColor = Color.DarkSlateGray;
            lblOrderTitle.Location = new Point(18, 35);
            lblOrderTitle.Name = "lblOrderTitle";
            lblOrderTitle.Size = new Size(151, 37);
            lblOrderTitle.TabIndex = 34;
            lblOrderTitle.Text = "My Orders";
            // 
            // OrderHistoryControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(btnOrderHistory);
            Controls.Add(btnActiveOrders);
            Controls.Add(lblOrderTitle);
            Controls.Add(pnlCalorieRewards);
            Controls.Add(pnlPickupReminder);
            Controls.Add(pnlOrderHistory);
            Name = "OrderHistoryControl";
            Size = new Size(1170, 690);
            ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
            pnlOrderHistory.ResumeLayout(false);
            pnlOrderHistory.PerformLayout();
            pnlPickupReminder.ResumeLayout(false);
            pnlPickupReminder.PerformLayout();
            pnlCalorieRewards.ResumeLayout(false);
            pnlCalorieRewards.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView historyGrid;
        private Panel pnlOrderHistory;
        private Label label60;
        private Panel pnlPickupReminder;
        private Label label12;
        private Label label11;
        private Panel pnlCalorieRewards;
        private Panel panel1;
        private Label label19;
        private Label label13;
        private Panel panel2;
        private Label label14;
        private Label label15;
        private Label lblTargetCalories;
        private Label lblTodaysCalories;
        private ProgressBar prgDailyCalories;
        private Panel panel3;
        private Label label16;
        private Label lblPointsFromOrder;
        private Label label17;
        private Label label18;
        private Button btnOrderHistory;
        private Button btnActiveOrders;
        private Label lblOrderTitle;
        private DataGridViewTextBoxColumn colOrderID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStatus;
    }
}
