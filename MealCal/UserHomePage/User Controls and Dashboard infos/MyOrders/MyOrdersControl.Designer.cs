namespace MealCal
{
    partial class MyOrdersControl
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblOrderTitle = new Label();
            btnActiveOrders = new Button();
            btnOrderHistory = new Button();
            pnlOrderProgress = new Panel();
            button1 = new Button();
            btnCancelOrder = new Button();
            lblAmount = new Label();
            label10 = new Label();
            lblTotalItems = new Label();
            label9 = new Label();
            lblTotalCalories = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblStep4 = new Label();
            lblStep3 = new Label();
            lblStep2 = new Label();
            lblStep1 = new Label();
            dgvOrderItems = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colCalories = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            lblPickUpTime = new Label();
            label3 = new Label();
            lblOrderID = new Label();
            label1 = new Label();
            label60 = new Label();
            historyGrid = new DataGridView();
            colOrderID = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlLine1 = new Panel();
            pnlLine3 = new Panel();
            pnlLine2 = new Panel();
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
            pnlOrderProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
            pnlPickupReminder.SuspendLayout();
            pnlCalorieRewards.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblOrderTitle
            // 
            lblOrderTitle.AutoSize = true;
            lblOrderTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderTitle.ForeColor = Color.DarkSlateGray;
            lblOrderTitle.Location = new Point(21, 24);
            lblOrderTitle.Name = "lblOrderTitle";
            lblOrderTitle.Size = new Size(151, 37);
            lblOrderTitle.TabIndex = 2;
            lblOrderTitle.Text = "My Orders";
            // 
            // btnActiveOrders
            // 
            btnActiveOrders.BackColor = Color.White;
            btnActiveOrders.Cursor = Cursors.Hand;
            btnActiveOrders.FlatAppearance.BorderColor = Color.Silver;
            btnActiveOrders.FlatStyle = FlatStyle.Flat;
            btnActiveOrders.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnActiveOrders.ForeColor = Color.DarkSlateGray;
            btnActiveOrders.Location = new Point(21, 76);
            btnActiveOrders.Name = "btnActiveOrders";
            btnActiveOrders.Size = new Size(180, 29);
            btnActiveOrders.TabIndex = 24;
            btnActiveOrders.Text = "Active Pick-Up Orders";
            btnActiveOrders.UseVisualStyleBackColor = false;
            // 
            // btnOrderHistory
            // 
            btnOrderHistory.BackColor = Color.White;
            btnOrderHistory.Cursor = Cursors.Hand;
            btnOrderHistory.FlatAppearance.BorderColor = Color.Silver;
            btnOrderHistory.FlatStyle = FlatStyle.Flat;
            btnOrderHistory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOrderHistory.ForeColor = Color.DarkSlateGray;
            btnOrderHistory.Location = new Point(206, 76);
            btnOrderHistory.Name = "btnOrderHistory";
            btnOrderHistory.Size = new Size(180, 29);
            btnOrderHistory.TabIndex = 25;
            btnOrderHistory.Text = "Order History";
            btnOrderHistory.UseVisualStyleBackColor = false;
            // 
            // pnlOrderProgress
            // 
            pnlOrderProgress.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlOrderProgress.BackColor = Color.White;
            pnlOrderProgress.BorderStyle = BorderStyle.FixedSingle;
            pnlOrderProgress.Controls.Add(button1);
            pnlOrderProgress.Controls.Add(btnCancelOrder);
            pnlOrderProgress.Controls.Add(lblAmount);
            pnlOrderProgress.Controls.Add(label10);
            pnlOrderProgress.Controls.Add(lblTotalItems);
            pnlOrderProgress.Controls.Add(label9);
            pnlOrderProgress.Controls.Add(lblTotalCalories);
            pnlOrderProgress.Controls.Add(label8);
            pnlOrderProgress.Controls.Add(label7);
            pnlOrderProgress.Controls.Add(label6);
            pnlOrderProgress.Controls.Add(label5);
            pnlOrderProgress.Controls.Add(label4);
            pnlOrderProgress.Controls.Add(lblStep4);
            pnlOrderProgress.Controls.Add(lblStep3);
            pnlOrderProgress.Controls.Add(lblStep2);
            pnlOrderProgress.Controls.Add(lblStep1);
            pnlOrderProgress.Controls.Add(dgvOrderItems);
            pnlOrderProgress.Controls.Add(lblPickUpTime);
            pnlOrderProgress.Controls.Add(label3);
            pnlOrderProgress.Controls.Add(lblOrderID);
            pnlOrderProgress.Controls.Add(label1);
            pnlOrderProgress.Controls.Add(label60);
            pnlOrderProgress.Controls.Add(historyGrid);
            pnlOrderProgress.Controls.Add(pnlLine1);
            pnlOrderProgress.Controls.Add(pnlLine3);
            pnlOrderProgress.Controls.Add(pnlLine2);
            pnlOrderProgress.Location = new Point(20, 143);
            pnlOrderProgress.Name = "pnlOrderProgress";
            pnlOrderProgress.Size = new Size(759, 447);
            pnlOrderProgress.TabIndex = 26;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.OrangeRed;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.Silver;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(590, 404);
            button1.Name = "button1";
            button1.Size = new Size(151, 29);
            button1.TabIndex = 37;
            button1.Text = "Confirm Pick-Up";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelOrder.BackColor = Color.White;
            btnCancelOrder.Cursor = Cursors.Hand;
            btnCancelOrder.FlatAppearance.BorderColor = Color.Silver;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelOrder.ForeColor = Color.DarkSlateGray;
            btnCancelOrder.Location = new Point(459, 404);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(127, 29);
            btnCancelOrder.TabIndex = 36;
            btnCancelOrder.Text = "Cancel Order";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // lblAmount
            // 
            lblAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = Color.DarkSlateGray;
            lblAmount.Location = new Point(634, 373);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(48, 17);
            lblAmount.TabIndex = 35;
            lblAmount.Text = "₱00.00";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(567, 373);
            label10.Name = "label10";
            label10.Size = new Size(62, 17);
            label10.TabIndex = 34;
            label10.Text = "Amount:";
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalItems.ForeColor = Color.DarkSlateGray;
            lblTotalItems.Location = new Point(391, 373);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(15, 17);
            lblTotalItems.TabIndex = 33;
            lblTotalItems.Text = "0";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkSlateGray;
            label9.Location = new Point(305, 373);
            label9.Name = "label9";
            label9.Size = new Size(81, 17);
            label9.TabIndex = 32;
            label9.Text = "Total Items:";
            // 
            // lblTotalCalories
            // 
            lblTotalCalories.AutoSize = true;
            lblTotalCalories.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCalories.ForeColor = Color.OrangeRed;
            lblTotalCalories.Location = new Point(165, 373);
            lblTotalCalories.Name = "lblTotalCalories";
            lblTotalCalories.Size = new Size(43, 17);
            lblTotalCalories.TabIndex = 31;
            lblTotalCalories.Text = "0 kcal";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.OrangeRed;
            label8.Location = new Point(25, 373);
            label8.Name = "label8";
            label8.Size = new Size(135, 17);
            label8.TabIndex = 30;
            label8.Text = "Total Order Calories:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(559, 152);
            label7.Name = "label7";
            label7.Size = new Size(58, 13);
            label7.TabIndex = 29;
            label7.Text = "Picked Up";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(391, 152);
            label6.Name = "label6";
            label6.Size = new Size(97, 13);
            label6.TabIndex = 28;
            label6.Text = "Ready for Pick-up";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(212, 152);
            label5.Name = "label5";
            label5.Size = new Size(57, 13);
            label5.TabIndex = 27;
            label5.Text = "Preparing";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(44, 152);
            label4.Name = "label4";
            label4.Size = new Size(50, 13);
            label4.TabIndex = 26;
            label4.Text = "Pending";
            // 
            // lblStep4
            // 
            lblStep4.BackColor = Color.OrangeRed;
            lblStep4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStep4.ForeColor = Color.White;
            lblStep4.Location = new Point(559, 99);
            lblStep4.Name = "lblStep4";
            lblStep4.Size = new Size(50, 47);
            lblStep4.TabIndex = 22;
            lblStep4.Text = "4";
            lblStep4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep3
            // 
            lblStep3.BackColor = Color.OrangeRed;
            lblStep3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStep3.ForeColor = Color.White;
            lblStep3.Location = new Point(391, 99);
            lblStep3.Name = "lblStep3";
            lblStep3.Size = new Size(50, 47);
            lblStep3.TabIndex = 21;
            lblStep3.Text = "3";
            lblStep3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep2
            // 
            lblStep2.BackColor = Color.OrangeRed;
            lblStep2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStep2.ForeColor = Color.White;
            lblStep2.Location = new Point(219, 99);
            lblStep2.Name = "lblStep2";
            lblStep2.Size = new Size(50, 47);
            lblStep2.TabIndex = 20;
            lblStep2.Text = "2";
            lblStep2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep1
            // 
            lblStep1.BackColor = Color.OrangeRed;
            lblStep1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStep1.ForeColor = Color.White;
            lblStep1.Location = new Point(44, 99);
            lblStep1.Name = "lblStep1";
            lblStep1.Size = new Size(50, 47);
            lblStep1.TabIndex = 19;
            lblStep1.Text = "1";
            lblStep1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.AllowUserToResizeColumns = false;
            dgvOrderItems.AllowUserToResizeRows = false;
            dgvOrderItems.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvOrderItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colQty, colPrice, colCalories, colTotal });
            dgvOrderItems.EnableHeadersVisualStyles = false;
            dgvOrderItems.Location = new Point(18, 185);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.Size = new Size(723, 173);
            dgvOrderItems.TabIndex = 18;
            // 
            // colItem
            // 
            colItem.HeaderText = "Item";
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            // 
            // colQty
            // 
            colQty.HeaderText = "Qty";
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colCalories
            // 
            colCalories.HeaderText = "Calories";
            colCalories.Name = "colCalories";
            colCalories.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // lblPickUpTime
            // 
            lblPickUpTime.AutoSize = true;
            lblPickUpTime.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPickUpTime.ForeColor = Color.OrangeRed;
            lblPickUpTime.Location = new Point(515, 56);
            lblPickUpTime.Name = "lblPickUpTime";
            lblPickUpTime.Size = new Size(64, 17);
            lblPickUpTime.TabIndex = 17;
            lblPickUpTime.Text = "00:00 pm";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OrangeRed;
            label3.Location = new Point(451, 56);
            label3.Name = "label3";
            label3.Size = new Size(58, 17);
            label3.TabIndex = 16;
            label3.Text = "Pick-Up:";
            // 
            // lblOrderID
            // 
            lblOrderID.AutoSize = true;
            lblOrderID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrderID.ForeColor = Color.DarkSlateGray;
            lblOrderID.Location = new Point(79, 56);
            lblOrderID.Name = "lblOrderID";
            lblOrderID.Size = new Size(88, 17);
            lblOrderID.TabIndex = 15;
            lblOrderID.Text = "00-0000-0000";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(18, 56);
            label1.Name = "label1";
            label1.Size = new Size(65, 17);
            label1.TabIndex = 14;
            label1.Text = "Order ID:";
            // 
            // label60
            // 
            label60.AutoSize = true;
            label60.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label60.ForeColor = Color.DarkSlateGray;
            label60.Location = new Point(18, 33);
            label60.Name = "label60";
            label60.Size = new Size(112, 23);
            label60.TabIndex = 13;
            label60.Text = "Active Order";
            // 
            // historyGrid
            // 
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.AllowUserToResizeColumns = false;
            historyGrid.AllowUserToResizeRows = false;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            historyGrid.BackgroundColor = Color.White;
            historyGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            historyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            historyGrid.Columns.AddRange(new DataGridViewColumn[] { colOrderID, colDate, colAmount, colStatus });
            historyGrid.Dock = DockStyle.Fill;
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.Location = new Point(0, 0);
            historyGrid.MultiSelect = false;
            historyGrid.Name = "historyGrid";
            historyGrid.ReadOnly = true;
            historyGrid.RowHeadersVisible = false;
            historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            historyGrid.Size = new Size(757, 445);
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
            // pnlLine1
            // 
            pnlLine1.BackColor = Color.LightGray;
            pnlLine1.Location = new Point(90, 122);
            pnlLine1.Name = "pnlLine1";
            pnlLine1.Size = new Size(90, 5);
            pnlLine1.TabIndex = 23;
            // 
            // pnlLine3
            // 
            pnlLine3.BackColor = Color.LightGray;
            pnlLine3.Location = new Point(434, 122);
            pnlLine3.Name = "pnlLine3";
            pnlLine3.Size = new Size(90, 5);
            pnlLine3.TabIndex = 25;
            // 
            // pnlLine2
            // 
            pnlLine2.BackColor = Color.LightGray;
            pnlLine2.Location = new Point(262, 120);
            pnlLine2.Name = "pnlLine2";
            pnlLine2.Size = new Size(90, 5);
            pnlLine2.TabIndex = 24;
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
            pnlPickupReminder.TabIndex = 27;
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
            pnlCalorieRewards.TabIndex = 28;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.PowderBlue;
            panel1.Controls.Add(label19);
            panel1.Location = new Point(20, 275);
            panel1.Name = "panel1";
            panel1.Size = new Size(309, 50);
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
            label19.Size = new Size(287, 17);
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
            panel2.Size = new Size(309, 98);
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
            lblTodaysCalories.Size = new Size(151, 25);
            lblTodaysCalories.TabIndex = 37;
            lblTodaysCalories.Text = "000 kcal";
            lblTodaysCalories.TextAlign = ContentAlignment.MiddleRight;
            // 
            // prgDailyCalories
            // 
            prgDailyCalories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            prgDailyCalories.Location = new Point(17, 61);
            prgDailyCalories.Name = "prgDailyCalories";
            prgDailyCalories.Size = new Size(273, 18);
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
            panel3.Size = new Size(309, 98);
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
            lblPointsFromOrder.Size = new Size(146, 20);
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
            // MyOrdersControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pnlCalorieRewards);
            Controls.Add(pnlPickupReminder);
            Controls.Add(btnOrderHistory);
            Controls.Add(btnActiveOrders);
            Controls.Add(lblOrderTitle);
            Controls.Add(pnlOrderProgress);
            MinimumSize = new Size(1070, 690);
            Name = "MyOrdersControl";
            Size = new Size(1170, 690);
            pnlOrderProgress.ResumeLayout(false);
            pnlOrderProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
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
        private Label lblOrderTitle;
        private Button btnActiveOrders;
        private Button btnOrderHistory;
        private Panel pnlOrderProgress;
        private Label label60;
        private Label label1;
        private DataGridView dgvOrderItems;
        private Label lblPickUpTime;
        private Label label3;
        private Label lblOrderID;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colCalories;
        private DataGridViewTextBoxColumn colTotal;
        private Label lblStep1;
        private Label lblStep4;
        private Label lblStep3;
        private Label lblStep2;
        private Panel pnlLine3;
        private Panel pnlLine2;
        private Panel pnlLine1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label10;
        private Label lblTotalItems;
        private Label label9;
        private Label lblTotalCalories;
        private Label label8;
        private Label label7;
        private Button btnCancelOrder;
        private Label lblAmount;
        private Button button1;
        private Panel pnlPickupReminder;
        private Label label12;
        private Label label11;
        private Panel pnlCalorieRewards;
        private Label label14;
        private Label label13;
        private Label label17;
        private Label label16;
        private Label lblTodaysCalories;
        private ProgressBar prgDailyCalories;
        private Label lblTargetCalories;
        private Label label15;
        private Panel panel3;
        private Panel panel1;
        private Label label19;
        private Label lblPointsFromOrder;
        private Label label18;
        private Panel panel2;
        private DataGridView historyGrid;
        private DataGridViewTextBoxColumn colOrderID;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colStatus;
    }
}
