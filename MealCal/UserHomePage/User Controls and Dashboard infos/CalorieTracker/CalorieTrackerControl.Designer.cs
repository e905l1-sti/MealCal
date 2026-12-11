namespace MealCal
{
    partial class CalorieTrackerControl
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CalorieTrackerControl));
            lblCalorieTitle = new Label();
            pnlDailySummary = new Panel();
            progressDailyCalories = new ProgressBar();
            lblCaloriesRemaining = new Label();
            lblDailyPercentage = new Label();
            label1 = new Label();
            lblCalorieGoal = new Label();
            lblKcalConsumed = new Label();
            lblCaloriesConsumed = new Label();
            lblSubmitFeedback = new Label();
            pnlNutritionHighlights = new Panel();
            lblHighlightCalories = new Label();
            lblTrackStatus = new Label();
            label2 = new Label();
            pnlMealBreakdown = new Panel();
            lblTotalCalories = new Label();
            label6 = new Label();
            lblTotalLogged = new Label();
            label5 = new Label();
            dgvMealBreakdown = new DataGridView();
            colTime = new DataGridViewTextBoxColumn();
            colItem = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colServingQty = new DataGridViewTextBoxColumn();
            colCalories = new DataGridViewTextBoxColumn();
            cmbMealType = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            pnlAddCalorieIntake = new Panel();
            btnAddItem = new Button();
            numServingQuantity = new NumericUpDown();
            label9 = new Label();
            cmbCanteenItem = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            pnlWeeklySummary = new Panel();
            dgvWeeklySummary = new DataGridView();
            colDay = new DataGridViewTextBoxColumn();
            colCaloriesIntake = new DataGridViewTextBoxColumn();
            colGoal = new DataGridViewTextBoxColumn();
            label10 = new Label();
            pnlNutritionTips = new Panel();
            label11 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            pnlDailySummary.SuspendLayout();
            pnlNutritionHighlights.SuspendLayout();
            pnlMealBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMealBreakdown).BeginInit();
            pnlAddCalorieIntake.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numServingQuantity).BeginInit();
            pnlWeeklySummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeeklySummary).BeginInit();
            pnlNutritionTips.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblCalorieTitle
            // 
            lblCalorieTitle.AutoSize = true;
            lblCalorieTitle.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCalorieTitle.ForeColor = Color.DarkSlateGray;
            lblCalorieTitle.Location = new Point(14, 14);
            lblCalorieTitle.Name = "lblCalorieTitle";
            lblCalorieTitle.Size = new Size(209, 37);
            lblCalorieTitle.TabIndex = 4;
            lblCalorieTitle.Text = "Calorie Tracker";
            // 
            // pnlDailySummary
            // 
            pnlDailySummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlDailySummary.BackColor = Color.White;
            pnlDailySummary.BorderStyle = BorderStyle.FixedSingle;
            pnlDailySummary.Controls.Add(progressDailyCalories);
            pnlDailySummary.Controls.Add(lblCaloriesRemaining);
            pnlDailySummary.Controls.Add(lblDailyPercentage);
            pnlDailySummary.Controls.Add(label1);
            pnlDailySummary.Controls.Add(lblCalorieGoal);
            pnlDailySummary.Controls.Add(lblKcalConsumed);
            pnlDailySummary.Controls.Add(lblCaloriesConsumed);
            pnlDailySummary.Controls.Add(lblSubmitFeedback);
            pnlDailySummary.Location = new Point(20, 85);
            pnlDailySummary.Name = "pnlDailySummary";
            pnlDailySummary.Size = new Size(556, 136);
            pnlDailySummary.TabIndex = 6;
            // 
            // progressDailyCalories
            // 
            progressDailyCalories.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressDailyCalories.Location = new Point(15, 86);
            progressDailyCalories.Maximum = 5000;
            progressDailyCalories.Name = "progressDailyCalories";
            progressDailyCalories.Size = new Size(526, 22);
            progressDailyCalories.Style = ProgressBarStyle.Continuous;
            progressDailyCalories.TabIndex = 13;
            // 
            // lblCaloriesRemaining
            // 
            lblCaloriesRemaining.AutoSize = true;
            lblCaloriesRemaining.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCaloriesRemaining.ForeColor = Color.ForestGreen;
            lblCaloriesRemaining.Location = new Point(350, 111);
            lblCaloriesRemaining.Name = "lblCaloriesRemaining";
            lblCaloriesRemaining.Size = new Size(104, 13);
            lblCaloriesRemaining.TabIndex = 12;
            lblCaloriesRemaining.Text = "000 kcal remaining";
            // 
            // lblDailyPercentage
            // 
            lblDailyPercentage.AutoSize = true;
            lblDailyPercentage.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDailyPercentage.ForeColor = Color.DarkSlateGray;
            lblDailyPercentage.Location = new Point(15, 111);
            lblDailyPercentage.Name = "lblDailyPercentage";
            lblDailyPercentage.Size = new Size(104, 13);
            lblDailyPercentage.TabIndex = 11;
            lblDailyPercentage.Text = "0.00% of daily goal";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(340, 42);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 10;
            label1.Text = "Goal:";
            // 
            // lblCalorieGoal
            // 
            lblCalorieGoal.AutoSize = true;
            lblCalorieGoal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCalorieGoal.ForeColor = Color.DarkSlateGray;
            lblCalorieGoal.Location = new Point(372, 42);
            lblCalorieGoal.Name = "lblCalorieGoal";
            lblCalorieGoal.Size = new Size(60, 15);
            lblCalorieGoal.TabIndex = 9;
            lblCalorieGoal.Text = "0000 kcal";
            // 
            // lblKcalConsumed
            // 
            lblKcalConsumed.AutoSize = true;
            lblKcalConsumed.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKcalConsumed.ForeColor = Color.DarkSlateGray;
            lblKcalConsumed.Location = new Point(140, 48);
            lblKcalConsumed.Name = "lblKcalConsumed";
            lblKcalConsumed.Size = new Size(83, 13);
            lblKcalConsumed.TabIndex = 8;
            lblKcalConsumed.Text = "kcal consumed";
            // 
            // lblCaloriesConsumed
            // 
            lblCaloriesConsumed.AutoSize = true;
            lblCaloriesConsumed.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCaloriesConsumed.ForeColor = Color.OrangeRed;
            lblCaloriesConsumed.Location = new Point(15, 38);
            lblCaloriesConsumed.Name = "lblCaloriesConsumed";
            lblCaloriesConsumed.Size = new Size(101, 45);
            lblCaloriesConsumed.TabIndex = 7;
            lblCaloriesConsumed.Text = "0,000";
            // 
            // lblSubmitFeedback
            // 
            lblSubmitFeedback.AutoSize = true;
            lblSubmitFeedback.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubmitFeedback.ForeColor = Color.DarkSlateGray;
            lblSubmitFeedback.Location = new Point(15, 10);
            lblSubmitFeedback.Name = "lblSubmitFeedback";
            lblSubmitFeedback.Size = new Size(186, 21);
            lblSubmitFeedback.TabIndex = 6;
            lblSubmitFeedback.Text = "Daily Calorie Summary";
            // 
            // pnlNutritionHighlights
            // 
            pnlNutritionHighlights.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlNutritionHighlights.BackColor = Color.White;
            pnlNutritionHighlights.BorderStyle = BorderStyle.FixedSingle;
            pnlNutritionHighlights.Controls.Add(lblHighlightCalories);
            pnlNutritionHighlights.Controls.Add(lblTrackStatus);
            pnlNutritionHighlights.Controls.Add(label2);
            pnlNutritionHighlights.Location = new Point(594, 85);
            pnlNutritionHighlights.Name = "pnlNutritionHighlights";
            pnlNutritionHighlights.Size = new Size(556, 136);
            pnlNutritionHighlights.TabIndex = 7;
            // 
            // lblHighlightCalories
            // 
            lblHighlightCalories.AutoSize = true;
            lblHighlightCalories.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHighlightCalories.ForeColor = Color.DarkSlateGray;
            lblHighlightCalories.Location = new Point(149, 45);
            lblHighlightCalories.Name = "lblHighlightCalories";
            lblHighlightCalories.Size = new Size(143, 17);
            lblHighlightCalories.TabIndex = 9;
            lblHighlightCalories.Text = "000 kcal left for today";
            // 
            // lblTrackStatus
            // 
            lblTrackStatus.AutoSize = true;
            lblTrackStatus.BackColor = Color.Honeydew;
            lblTrackStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrackStatus.ForeColor = Color.ForestGreen;
            lblTrackStatus.Location = new Point(15, 45);
            lblTrackStatus.Name = "lblTrackStatus";
            lblTrackStatus.Size = new Size(73, 17);
            lblTrackStatus.TabIndex = 8;
            lblTrackStatus.Text = "ON TRACK";
            lblTrackStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(15, 10);
            label2.Name = "label2";
            label2.Size = new Size(165, 21);
            label2.TabIndex = 7;
            label2.Text = "Nutrition Highlights";
            // 
            // pnlMealBreakdown
            // 
            pnlMealBreakdown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMealBreakdown.AutoScroll = true;
            pnlMealBreakdown.BackColor = Color.White;
            pnlMealBreakdown.BorderStyle = BorderStyle.FixedSingle;
            pnlMealBreakdown.Controls.Add(lblTotalCalories);
            pnlMealBreakdown.Controls.Add(label6);
            pnlMealBreakdown.Controls.Add(lblTotalLogged);
            pnlMealBreakdown.Controls.Add(label5);
            pnlMealBreakdown.Controls.Add(dgvMealBreakdown);
            pnlMealBreakdown.Controls.Add(cmbMealType);
            pnlMealBreakdown.Controls.Add(label4);
            pnlMealBreakdown.Controls.Add(label3);
            pnlMealBreakdown.Location = new Point(20, 231);
            pnlMealBreakdown.Name = "pnlMealBreakdown";
            pnlMealBreakdown.Size = new Size(741, 230);
            pnlMealBreakdown.TabIndex = 8;
            // 
            // lblTotalCalories
            // 
            lblTotalCalories.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalCalories.AutoSize = true;
            lblTotalCalories.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCalories.ForeColor = Color.OrangeRed;
            lblTotalCalories.Location = new Point(574, 205);
            lblTotalCalories.Name = "lblTotalCalories";
            lblTotalCalories.Size = new Size(60, 15);
            lblTotalCalories.TabIndex = 15;
            lblTotalCalories.Text = "0000 kcal";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.OrangeRed;
            label6.Location = new Point(540, 205);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 14;
            label6.Text = "Total:";
            // 
            // lblTotalLogged
            // 
            lblTotalLogged.AutoSize = true;
            lblTotalLogged.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalLogged.ForeColor = Color.DarkSlateGray;
            lblTotalLogged.Location = new Point(88, 205);
            lblTotalLogged.Name = "lblTotalLogged";
            lblTotalLogged.Size = new Size(48, 15);
            lblTotalLogged.TabIndex = 13;
            lblTotalLogged.Text = "0 items";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(14, 205);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 12;
            label5.Text = "Total logged:";
            // 
            // dgvMealBreakdown
            // 
            dgvMealBreakdown.AllowUserToAddRows = false;
            dgvMealBreakdown.AllowUserToDeleteRows = false;
            dgvMealBreakdown.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMealBreakdown.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvMealBreakdown.BackgroundColor = Color.White;
            dgvMealBreakdown.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMealBreakdown.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMealBreakdown.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMealBreakdown.Columns.AddRange(new DataGridViewColumn[] { colTime, colItem, colCategory, colServingQty, colCalories });
            dgvMealBreakdown.EnableHeadersVisualStyles = false;
            dgvMealBreakdown.GridColor = Color.Gainsboro;
            dgvMealBreakdown.Location = new Point(10, 45);
            dgvMealBreakdown.Name = "dgvMealBreakdown";
            dgvMealBreakdown.ReadOnly = true;
            dgvMealBreakdown.RowHeadersVisible = false;
            dgvMealBreakdown.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMealBreakdown.Size = new Size(719, 151);
            dgvMealBreakdown.TabIndex = 10;
            // 
            // colTime
            // 
            colTime.HeaderText = "Time";
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            // 
            // colItem
            // 
            colItem.HeaderText = "Item";
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colServingQty
            // 
            colServingQty.HeaderText = "Serving Qty";
            colServingQty.Name = "colServingQty";
            colServingQty.ReadOnly = true;
            // 
            // colCalories
            // 
            colCalories.HeaderText = "Calories (kcal)";
            colCalories.Name = "colCalories";
            colCalories.ReadOnly = true;
            // 
            // cmbMealType
            // 
            cmbMealType.FormattingEnabled = true;
            cmbMealType.Items.AddRange(new object[] { "All Meals", "Rice Meals", "Beverages", "Snacks" });
            cmbMealType.Location = new Point(472, 15);
            cmbMealType.Name = "cmbMealType";
            cmbMealType.Size = new Size(172, 23);
            cmbMealType.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(402, 19);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 9;
            label4.Text = "Meal Type:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(14, 13);
            label3.Name = "label3";
            label3.Size = new Size(218, 21);
            label3.TabIndex = 8;
            label3.Text = "Meal and Order Breakdown";
            // 
            // pnlAddCalorieIntake
            // 
            pnlAddCalorieIntake.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlAddCalorieIntake.AutoScroll = true;
            pnlAddCalorieIntake.BackColor = Color.White;
            pnlAddCalorieIntake.BorderStyle = BorderStyle.FixedSingle;
            pnlAddCalorieIntake.Controls.Add(btnAddItem);
            pnlAddCalorieIntake.Controls.Add(numServingQuantity);
            pnlAddCalorieIntake.Controls.Add(label9);
            pnlAddCalorieIntake.Controls.Add(cmbCanteenItem);
            pnlAddCalorieIntake.Controls.Add(label8);
            pnlAddCalorieIntake.Controls.Add(label7);
            pnlAddCalorieIntake.ForeColor = Color.White;
            pnlAddCalorieIntake.Location = new Point(779, 231);
            pnlAddCalorieIntake.Name = "pnlAddCalorieIntake";
            pnlAddCalorieIntake.Size = new Size(371, 230);
            pnlAddCalorieIntake.TabIndex = 9;
            // 
            // btnAddItem
            // 
            btnAddItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddItem.BackColor = Color.OrangeRed;
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(199, 119);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(156, 27);
            btnAddItem.TabIndex = 14;
            btnAddItem.Text = "+ Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            // 
            // numServingQuantity
            // 
            numServingQuantity.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numServingQuantity.Location = new Point(13, 119);
            numServingQuantity.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numServingQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numServingQuantity.Name = "numServingQuantity";
            numServingQuantity.Size = new Size(130, 27);
            numServingQuantity.TabIndex = 13;
            numServingQuantity.TextAlign = HorizontalAlignment.Center;
            numServingQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkSlateGray;
            label9.Location = new Point(13, 101);
            label9.Name = "label9";
            label9.Size = new Size(104, 15);
            label9.TabIndex = 12;
            label9.Text = "Serving Quantity:";
            // 
            // cmbCanteenItem
            // 
            cmbCanteenItem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCanteenItem.FormattingEnabled = true;
            cmbCanteenItem.Location = new Point(13, 63);
            cmbCanteenItem.Name = "cmbCanteenItem";
            cmbCanteenItem.Size = new Size(341, 23);
            cmbCanteenItem.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkSlateGray;
            label8.Location = new Point(13, 45);
            label8.Name = "label8";
            label8.Size = new Size(121, 15);
            label8.TabIndex = 10;
            label8.Text = "Canteen Menu Item:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkSlateGray;
            label7.Location = new Point(13, 13);
            label7.Name = "label7";
            label7.Size = new Size(151, 21);
            label7.TabIndex = 9;
            label7.Text = "Add Calorie Intake";
            // 
            // pnlWeeklySummary
            // 
            pnlWeeklySummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlWeeklySummary.AutoScroll = true;
            pnlWeeklySummary.BackColor = Color.White;
            pnlWeeklySummary.BorderStyle = BorderStyle.FixedSingle;
            pnlWeeklySummary.Controls.Add(dgvWeeklySummary);
            pnlWeeklySummary.Controls.Add(label10);
            pnlWeeklySummary.Location = new Point(20, 470);
            pnlWeeklySummary.Name = "pnlWeeklySummary";
            pnlWeeklySummary.Size = new Size(741, 200);
            pnlWeeklySummary.TabIndex = 10;
            // 
            // dgvWeeklySummary
            // 
            dgvWeeklySummary.AllowUserToAddRows = false;
            dgvWeeklySummary.AllowUserToDeleteRows = false;
            dgvWeeklySummary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWeeklySummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWeeklySummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvWeeklySummary.BackgroundColor = Color.White;
            dgvWeeklySummary.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvWeeklySummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvWeeklySummary.ColumnHeadersHeight = 36;
            dgvWeeklySummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvWeeklySummary.Columns.AddRange(new DataGridViewColumn[] { colDay, colCaloriesIntake, colGoal });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle3.SelectionBackColor = Color.MistyRose;
            dataGridViewCellStyle3.SelectionForeColor = Color.DarkSlateGray;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvWeeklySummary.DefaultCellStyle = dataGridViewCellStyle3;
            dgvWeeklySummary.EnableHeadersVisualStyles = false;
            dgvWeeklySummary.GridColor = Color.Gainsboro;
            dgvWeeklySummary.Location = new Point(14, 36);
            dgvWeeklySummary.MultiSelect = false;
            dgvWeeklySummary.Name = "dgvWeeklySummary";
            dgvWeeklySummary.ReadOnly = true;
            dgvWeeklySummary.RowHeadersVisible = false;
            dgvWeeklySummary.RowTemplate.Height = 18;
            dgvWeeklySummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWeeklySummary.Size = new Size(711, 151);
            dgvWeeklySummary.TabIndex = 10;
            // 
            // colDay
            // 
            colDay.HeaderText = "Day";
            colDay.Name = "colDay";
            colDay.ReadOnly = true;
            // 
            // colCaloriesIntake
            // 
            colCaloriesIntake.HeaderText = "Calories Consumed";
            colCaloriesIntake.Name = "colCaloriesIntake";
            colCaloriesIntake.ReadOnly = true;
            // 
            // colGoal
            // 
            colGoal.HeaderText = "Daily Goal";
            colGoal.Name = "colGoal";
            colGoal.ReadOnly = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkSlateGray;
            label10.Location = new Point(14, 12);
            label10.Name = "label10";
            label10.Size = new Size(172, 21);
            label10.TabIndex = 9;
            label10.Text = "Weekly Calorie Trend";
            // 
            // pnlNutritionTips
            // 
            pnlNutritionTips.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlNutritionTips.AutoScroll = true;
            pnlNutritionTips.BackColor = Color.White;
            pnlNutritionTips.BorderStyle = BorderStyle.FixedSingle;
            pnlNutritionTips.Controls.Add(label11);
            pnlNutritionTips.Controls.Add(pictureBox3);
            pnlNutritionTips.Controls.Add(pictureBox2);
            pnlNutritionTips.Controls.Add(pictureBox1);
            pnlNutritionTips.Controls.Add(label14);
            pnlNutritionTips.Controls.Add(label13);
            pnlNutritionTips.Controls.Add(label12);
            pnlNutritionTips.Location = new Point(779, 470);
            pnlNutritionTips.Name = "pnlNutritionTips";
            pnlNutritionTips.Size = new Size(371, 200);
            pnlNutritionTips.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.LightGreen;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.DarkSlateGray;
            label11.Location = new Point(71, 57);
            label11.Name = "label11";
            label11.Size = new Size(131, 17);
            label11.TabIndex = 11;
            label11.Text = "Eat a balanced meal";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(28, 138);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(37, 41);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(28, 91);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(37, 41);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(27, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 41);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.OrangeRed;
            label14.Location = new Point(13, 12);
            label14.Name = "label14";
            label14.Size = new Size(160, 21);
            label14.TabIndex = 14;
            label14.Text = "QUICK HEALTH TIPS";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.LightSalmon;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DarkSlateGray;
            label13.Location = new Point(71, 150);
            label13.Name = "label13";
            label13.Size = new Size(147, 17);
            label13.TabIndex = 13;
            label13.Text = "Choose healthy snacks";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.LightBlue;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.DarkSlateGray;
            label12.Location = new Point(71, 104);
            label12.Name = "label12";
            label12.Size = new Size(93, 17);
            label12.TabIndex = 12;
            label12.Text = "Stay hydrated";
            // 
            // CalorieTrackerControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(pnlNutritionTips);
            Controls.Add(pnlWeeklySummary);
            Controls.Add(pnlAddCalorieIntake);
            Controls.Add(pnlMealBreakdown);
            Controls.Add(pnlNutritionHighlights);
            Controls.Add(pnlDailySummary);
            Controls.Add(lblCalorieTitle);
            Location = new Point(14, 15);
            MinimumSize = new Size(1055, 690);
            Name = "CalorieTrackerControl";
            Size = new Size(1170, 690);
            pnlDailySummary.ResumeLayout(false);
            pnlDailySummary.PerformLayout();
            pnlNutritionHighlights.ResumeLayout(false);
            pnlNutritionHighlights.PerformLayout();
            pnlMealBreakdown.ResumeLayout(false);
            pnlMealBreakdown.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMealBreakdown).EndInit();
            pnlAddCalorieIntake.ResumeLayout(false);
            pnlAddCalorieIntake.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numServingQuantity).EndInit();
            pnlWeeklySummary.ResumeLayout(false);
            pnlWeeklySummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWeeklySummary).EndInit();
            pnlNutritionTips.ResumeLayout(false);
            pnlNutritionTips.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblCalorieTitle;
        private Panel pnlDailySummary;
        private Label lblSubmitFeedback;
        private Label label1;
        private Label lblCalorieGoal;
        private Label lblKcalConsumed;
        private Label lblCaloriesConsumed;
        private ProgressBar progressDailyCalories;
        private Label lblCaloriesRemaining;
        private Label lblDailyPercentage;
        private Panel pnlNutritionHighlights;
        private Label lblHighlightCalories;
        private Label lblTrackStatus;
        private Label label2;
        private Panel pnlMealBreakdown;
        private ComboBox cmbMealType;
        private Label label4;
        private Label label3;
        private DataGridView dgvMealBreakdown;
        private Label lblTotalCalories;
        private Label label6;
        private Label lblTotalLogged;
        private Label label5;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colServingQty;
        private DataGridViewTextBoxColumn colCalories;
        private Panel pnlAddCalorieIntake;
        private NumericUpDown numServingQuantity;
        private Label label9;
        private ComboBox cmbCanteenItem;
        private Label label8;
        private Label label7;
        private Button btnAddItem;
        private Panel pnlWeeklySummary;
        private Label label10;
        private DataGridView dgvWeeklySummary;
        private DataGridViewTextBoxColumn colDay;
        private DataGridViewTextBoxColumn colCaloriesIntake;
        private DataGridViewTextBoxColumn colGoal;
        private Panel pnlNutritionTips;
        private Label label12;
        private Label label13;
        private Label label14;
        private PictureBox pictureBox1;
        private Label label11;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}
