using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminSalesManagement
{
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        designSalesMetric0Card = new Panel();
        designSalesMetric0Caption = new Label();
        salesValue = new Label();
        salesMetricAccent0 = new Panel();
        salesMetricRule0 = new Panel();
        designSalesMetric1Card = new Panel();
        designSalesMetric1Caption = new Label();
        ordersValue = new Label();
        salesMetricAccent1 = new Panel();
        salesMetricRule1 = new Panel();
        designSalesMetric2Card = new Panel();
        designSalesMetric2Caption = new Label();
        averageValue = new Label();
        salesMetricAccent2 = new Panel();
        salesMetricRule2 = new Panel();
        designSalesMetric3Card = new Panel();
        designSalesMetric3Caption = new Label();
        topValue = new Label();
        salesMetricAccent3 = new Panel();
        salesMetricRule3 = new Panel();
        designFilters = new Panel();
        designFromCaption = new Label();
        from = new DateTimePicker();
        designToCaption = new Label();
        to = new DateTimePicker();
        status = new ComboBox();
        search = new TextBox();
        refreshButton = new Button();
        exportButton = new Button();
        designRecordsPanel = new Panel();
        designRecordsTitle = new Label();
        grid = new DataGridView();
        colOrderID = new DataGridViewTextBoxColumn();
        colDateTime = new DataGridViewTextBoxColumn();
        colStudent = new DataGridViewTextBoxColumn();
        colStudentID = new DataGridViewTextBoxColumn();
        colItemsOrdered = new DataGridViewTextBoxColumn();
        colTotalCalories = new DataGridViewTextBoxColumn();
        colPickUpStatus = new DataGridViewTextBoxColumn();
        colTotalAmount = new DataGridViewTextBoxColumn();
        colOrderKey = new DataGridViewTextBoxColumn();
        designPageTitle = new Label();
        designSalesMetric0Card.SuspendLayout();
        designSalesMetric1Card.SuspendLayout();
        designSalesMetric2Card.SuspendLayout();
        designSalesMetric3Card.SuspendLayout();
        designFilters.SuspendLayout();
        designRecordsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // designSalesMetric0Card
        // 
        designSalesMetric0Card.BackColor = Color.White;
        designSalesMetric0Card.BorderStyle = BorderStyle.FixedSingle;
        designSalesMetric0Card.Controls.Add(designSalesMetric0Caption);
        designSalesMetric0Card.Controls.Add(salesValue);
        designSalesMetric0Card.Controls.Add(salesMetricAccent0);
        designSalesMetric0Card.Controls.Add(salesMetricRule0);
        designSalesMetric0Card.Location = new Point(22, 62);
        designSalesMetric0Card.Name = "designSalesMetric0Card";
        designSalesMetric0Card.Size = new Size(274, 82);
        designSalesMetric0Card.TabIndex = 0;
        // 
        // designSalesMetric0Caption
        // 
        designSalesMetric0Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designSalesMetric0Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designSalesMetric0Caption.Location = new Point(14, 10);
        designSalesMetric0Caption.Name = "designSalesMetric0Caption";
        designSalesMetric0Caption.Size = new Size(246, 22);
        designSalesMetric0Caption.TabIndex = 0;
        designSalesMetric0Caption.Text = "TOTAL SALES";
        designSalesMetric0Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // salesValue
        // 
        salesValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        salesValue.ForeColor = Color.FromArgb(239, 124, 39);
        salesValue.Location = new Point(14, 34);
        salesValue.Name = "salesValue";
        salesValue.Size = new Size(246, 38);
        salesValue.TabIndex = 1;
        salesValue.Text = "₱820.00";
        salesValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // salesMetricAccent0
        // 
        salesMetricAccent0.BackColor = Color.FromArgb(239, 124, 39);
        salesMetricAccent0.Location = new Point(0, 0);
        salesMetricAccent0.Name = "salesMetricAccent0";
        salesMetricAccent0.Size = new Size(7, 82);
        salesMetricAccent0.TabIndex = 2;
        // 
        // salesMetricRule0
        // 
        salesMetricRule0.BackColor = Color.FromArgb(100, 100, 100);
        salesMetricRule0.Location = new Point(14, 75);
        salesMetricRule0.Name = "salesMetricRule0";
        salesMetricRule0.Size = new Size(246, 1);
        salesMetricRule0.TabIndex = 3;
        // 
        // designSalesMetric1Card
        // 
        designSalesMetric1Card.BackColor = Color.White;
        designSalesMetric1Card.BorderStyle = BorderStyle.FixedSingle;
        designSalesMetric1Card.Controls.Add(designSalesMetric1Caption);
        designSalesMetric1Card.Controls.Add(ordersValue);
        designSalesMetric1Card.Controls.Add(salesMetricAccent1);
        designSalesMetric1Card.Controls.Add(salesMetricRule1);
        designSalesMetric1Card.Location = new Point(308, 62);
        designSalesMetric1Card.Name = "designSalesMetric1Card";
        designSalesMetric1Card.Size = new Size(274, 82);
        designSalesMetric1Card.TabIndex = 1;
        // 
        // designSalesMetric1Caption
        // 
        designSalesMetric1Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designSalesMetric1Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designSalesMetric1Caption.Location = new Point(14, 10);
        designSalesMetric1Caption.Name = "designSalesMetric1Caption";
        designSalesMetric1Caption.Size = new Size(246, 22);
        designSalesMetric1Caption.TabIndex = 0;
        designSalesMetric1Caption.Text = "TOTAL PICK-UP ORDERS";
        designSalesMetric1Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ordersValue
        // 
        ordersValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        ordersValue.ForeColor = Color.FromArgb(56, 119, 190);
        ordersValue.Location = new Point(14, 34);
        ordersValue.Name = "ordersValue";
        ordersValue.Size = new Size(246, 38);
        ordersValue.TabIndex = 1;
        ordersValue.Text = "3";
        ordersValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // salesMetricAccent1
        // 
        salesMetricAccent1.BackColor = Color.FromArgb(56, 119, 190);
        salesMetricAccent1.Location = new Point(0, 0);
        salesMetricAccent1.Name = "salesMetricAccent1";
        salesMetricAccent1.Size = new Size(7, 82);
        salesMetricAccent1.TabIndex = 2;
        // 
        // salesMetricRule1
        // 
        salesMetricRule1.BackColor = Color.FromArgb(100, 100, 100);
        salesMetricRule1.Location = new Point(14, 75);
        salesMetricRule1.Name = "salesMetricRule1";
        salesMetricRule1.Size = new Size(246, 1);
        salesMetricRule1.TabIndex = 3;
        // 
        // designSalesMetric2Card
        // 
        designSalesMetric2Card.BackColor = Color.White;
        designSalesMetric2Card.BorderStyle = BorderStyle.FixedSingle;
        designSalesMetric2Card.Controls.Add(designSalesMetric2Caption);
        designSalesMetric2Card.Controls.Add(averageValue);
        designSalesMetric2Card.Controls.Add(salesMetricAccent2);
        designSalesMetric2Card.Controls.Add(salesMetricRule2);
        designSalesMetric2Card.Location = new Point(594, 62);
        designSalesMetric2Card.Name = "designSalesMetric2Card";
        designSalesMetric2Card.Size = new Size(274, 82);
        designSalesMetric2Card.TabIndex = 2;
        // 
        // designSalesMetric2Caption
        // 
        designSalesMetric2Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designSalesMetric2Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designSalesMetric2Caption.Location = new Point(14, 10);
        designSalesMetric2Caption.Name = "designSalesMetric2Caption";
        designSalesMetric2Caption.Size = new Size(246, 22);
        designSalesMetric2Caption.TabIndex = 0;
        designSalesMetric2Caption.Text = "AVERAGE ORDER VALUE";
        designSalesMetric2Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // averageValue
        // 
        averageValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        averageValue.ForeColor = Color.FromArgb(190, 133, 18);
        averageValue.Location = new Point(14, 34);
        averageValue.Name = "averageValue";
        averageValue.Size = new Size(246, 38);
        averageValue.TabIndex = 1;
        averageValue.Text = "₱273.33";
        averageValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // salesMetricAccent2
        // 
        salesMetricAccent2.BackColor = Color.FromArgb(190, 133, 18);
        salesMetricAccent2.Location = new Point(0, 0);
        salesMetricAccent2.Name = "salesMetricAccent2";
        salesMetricAccent2.Size = new Size(7, 82);
        salesMetricAccent2.TabIndex = 2;
        // 
        // salesMetricRule2
        // 
        salesMetricRule2.BackColor = Color.FromArgb(100, 100, 100);
        salesMetricRule2.Location = new Point(14, 75);
        salesMetricRule2.Name = "salesMetricRule2";
        salesMetricRule2.Size = new Size(246, 1);
        salesMetricRule2.TabIndex = 3;
        // 
        // designSalesMetric3Card
        // 
        designSalesMetric3Card.BackColor = Color.White;
        designSalesMetric3Card.BorderStyle = BorderStyle.FixedSingle;
        designSalesMetric3Card.Controls.Add(designSalesMetric3Caption);
        designSalesMetric3Card.Controls.Add(topValue);
        designSalesMetric3Card.Controls.Add(salesMetricAccent3);
        designSalesMetric3Card.Controls.Add(salesMetricRule3);
        designSalesMetric3Card.Location = new Point(880, 62);
        designSalesMetric3Card.Name = "designSalesMetric3Card";
        designSalesMetric3Card.Size = new Size(274, 82);
        designSalesMetric3Card.TabIndex = 3;
        // 
        // designSalesMetric3Caption
        // 
        designSalesMetric3Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designSalesMetric3Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designSalesMetric3Caption.Location = new Point(14, 10);
        designSalesMetric3Caption.Name = "designSalesMetric3Caption";
        designSalesMetric3Caption.Size = new Size(246, 22);
        designSalesMetric3Caption.TabIndex = 0;
        designSalesMetric3Caption.Text = "TOP-SELLING ITEM";
        designSalesMetric3Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // topValue
        // 
        topValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        topValue.ForeColor = Color.FromArgb(45, 145, 92);
        topValue.Location = new Point(14, 34);
        topValue.Name = "topValue";
        topValue.Size = new Size(246, 38);
        topValue.TabIndex = 1;
        topValue.Text = "Hamonado-silog";
        topValue.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // salesMetricAccent3
        // 
        salesMetricAccent3.BackColor = Color.FromArgb(45, 145, 92);
        salesMetricAccent3.Location = new Point(0, 0);
        salesMetricAccent3.Name = "salesMetricAccent3";
        salesMetricAccent3.Size = new Size(7, 82);
        salesMetricAccent3.TabIndex = 2;
        // 
        // salesMetricRule3
        // 
        salesMetricRule3.BackColor = Color.FromArgb(100, 100, 100);
        salesMetricRule3.Location = new Point(14, 75);
        salesMetricRule3.Name = "salesMetricRule3";
        salesMetricRule3.Size = new Size(246, 1);
        salesMetricRule3.TabIndex = 3;
        // 
        // designFilters
        // 
        designFilters.BackColor = Color.White;
        designFilters.BorderStyle = BorderStyle.FixedSingle;
        designFilters.Controls.Add(designFromCaption);
        designFilters.Controls.Add(from);
        designFilters.Controls.Add(designToCaption);
        designFilters.Controls.Add(to);
        designFilters.Controls.Add(status);
        designFilters.Controls.Add(search);
        designFilters.Controls.Add(refreshButton);
        designFilters.Controls.Add(exportButton);
        designFilters.Location = new Point(22, 154);
        designFilters.Name = "designFilters";
        designFilters.Size = new Size(1133, 70);
        designFilters.TabIndex = 4;
        // 
        // designFromCaption
        // 
        designFromCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designFromCaption.ForeColor = Color.FromArgb(110, 115, 122);
        designFromCaption.Location = new Point(14, 5);
        designFromCaption.Name = "designFromCaption";
        designFromCaption.Size = new Size(60, 20);
        designFromCaption.TabIndex = 0;
        designFromCaption.Text = "From";
        designFromCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // from
        // 
        from.BackColor = Color.White;
        from.Font = new Font("Segoe UI", 9F);
        from.ForeColor = Color.FromArgb(48, 53, 60);
        from.Format = DateTimePickerFormat.Short;
        from.Location = new Point(14, 28);
        from.Name = "from";
        from.Size = new Size(150, 23);
        from.TabIndex = 1;
        from.Value = new DateTime(2026, 11, 10, 0, 0, 0, 0);
        // 
        // designToCaption
        // 
        designToCaption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designToCaption.ForeColor = Color.FromArgb(110, 115, 122);
        designToCaption.Location = new Point(180, 5);
        designToCaption.Name = "designToCaption";
        designToCaption.Size = new Size(60, 20);
        designToCaption.TabIndex = 2;
        designToCaption.Text = "To";
        designToCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // to
        // 
        to.BackColor = Color.White;
        to.Font = new Font("Segoe UI", 9F);
        to.ForeColor = Color.FromArgb(48, 53, 60);
        to.Format = DateTimePickerFormat.Short;
        to.Location = new Point(180, 28);
        to.Name = "to";
        to.Size = new Size(150, 23);
        to.TabIndex = 3;
        to.Value = new DateTime(2026, 12, 10, 0, 0, 0, 0);
        // 
        // status
        // 
        status.BackColor = Color.White;
        status.DropDownStyle = ComboBoxStyle.DropDownList;
        status.Font = new Font("Segoe UI", 9F);
        status.ForeColor = Color.FromArgb(48, 53, 60);
        status.Location = new Point(350, 28);
        status.Name = "status";
        status.Size = new Size(160, 23);
        status.TabIndex = 4;
        // 
        // search
        // 
        search.BackColor = Color.White;
        search.BorderStyle = BorderStyle.FixedSingle;
        search.Font = new Font("Segoe UI", 9F);
        search.ForeColor = Color.FromArgb(48, 53, 60);
        search.Location = new Point(532, 28);
        search.Name = "search";
        search.PlaceholderText = "Search order ID or student";
        search.Size = new Size(220, 23);
        search.TabIndex = 5;
        search.TextChanged += search_TextChanged;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.FromArgb(239, 124, 39);
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(858, 21);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(100, 34);
        refreshButton.TabIndex = 6;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        // 
        // exportButton
        // 
        exportButton.BackColor = Color.White;
        exportButton.Cursor = Cursors.Hand;
        exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        exportButton.ForeColor = Color.FromArgb(48, 53, 60);
        exportButton.Location = new Point(995, 21);
        exportButton.Name = "exportButton";
        exportButton.Size = new Size(100, 34);
        exportButton.TabIndex = 7;
        exportButton.Text = "Export";
        exportButton.UseVisualStyleBackColor = false;
        // 
        // designRecordsPanel
        // 
        designRecordsPanel.BackColor = Color.White;
        designRecordsPanel.BorderStyle = BorderStyle.FixedSingle;
        designRecordsPanel.Controls.Add(designRecordsTitle);
        designRecordsPanel.Controls.Add(grid);
        designRecordsPanel.Location = new Point(22, 244);
        designRecordsPanel.Name = "designRecordsPanel";
        designRecordsPanel.Size = new Size(1133, 426);
        designRecordsPanel.TabIndex = 5;
        // 
        // designRecordsTitle
        // 
        designRecordsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designRecordsTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designRecordsTitle.Location = new Point(14, 6);
        designRecordsTitle.Name = "designRecordsTitle";
        designRecordsTitle.Size = new Size(400, 32);
        designRecordsTitle.TabIndex = 0;
        designRecordsTitle.Text = "Sales Records";
        designRecordsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 248, 249);
        grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 63, 38);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { colOrderID, colDateTime, colStudent, colStudentID, colItemsOrdered, colTotalCalories, colPickUpStatus, colTotalAmount, colOrderKey });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 53, 60);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 120, 215);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle = dataGridViewCellStyle3;
        grid.EnableHeadersVisualStyles = false;
        grid.Font = new Font("Segoe UI", 9F);
        grid.GridColor = Color.FromArgb(214, 222, 231);
        grid.Location = new Point(14, 41);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 53, 60);
        grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1104, 371);
        grid.TabIndex = 1;
        // 
        // colOrderID
        // 
        colOrderID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colOrderID.HeaderText = "Order ID";
        colOrderID.Name = "colOrderID";
        colOrderID.ReadOnly = true;
        colOrderID.Resizable = DataGridViewTriState.True;
        colOrderID.Width = 95;
        // 
        // colDateTime
        // 
        colDateTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colDateTime.HeaderText = "Date / Time";
        colDateTime.Name = "colDateTime";
        colDateTime.ReadOnly = true;
        colDateTime.Resizable = DataGridViewTriState.True;
        colDateTime.Width = 125;
        // 
        // colStudent
        // 
        colStudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStudent.HeaderText = "Student";
        colStudent.Name = "colStudent";
        colStudent.ReadOnly = true;
        colStudent.Resizable = DataGridViewTriState.True;
        colStudent.Width = 115;
        // 
        // colStudentID
        // 
        colStudentID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStudentID.HeaderText = "Student ID";
        colStudentID.Name = "colStudentID";
        colStudentID.ReadOnly = true;
        colStudentID.Resizable = DataGridViewTriState.True;
        colStudentID.Width = 85;
        // 
        // colItemsOrdered
        // 
        colItemsOrdered.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colItemsOrdered.HeaderText = "Items Ordered";
        colItemsOrdered.Name = "colItemsOrdered";
        colItemsOrdered.ReadOnly = true;
        colItemsOrdered.Resizable = DataGridViewTriState.True;
        colItemsOrdered.Width = 180;
        // 
        // colTotalCalories
        // 
        colTotalCalories.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colTotalCalories.HeaderText = "Total Calories";
        colTotalCalories.Name = "colTotalCalories";
        colTotalCalories.ReadOnly = true;
        colTotalCalories.Resizable = DataGridViewTriState.True;
        colTotalCalories.Width = 95;
        // 
        // colPickUpStatus
        // 
        colPickUpStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colPickUpStatus.HeaderText = "Pick-Up Status";
        colPickUpStatus.Name = "colPickUpStatus";
        colPickUpStatus.ReadOnly = true;
        colPickUpStatus.Resizable = DataGridViewTriState.True;
        colPickUpStatus.Width = 110;
        // 
        // colTotalAmount
        // 
        colTotalAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colTotalAmount.HeaderText = "Total Amount";
        colTotalAmount.Name = "colTotalAmount";
        colTotalAmount.ReadOnly = true;
        colTotalAmount.Resizable = DataGridViewTriState.True;
        // 
        // colOrderKey
        // 
        colOrderKey.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colOrderKey.HeaderText = "Order Key";
        colOrderKey.Name = "colOrderKey";
        colOrderKey.ReadOnly = true;
        colOrderKey.Resizable = DataGridViewTriState.True;
        colOrderKey.Visible = false;
        colOrderKey.Width = 90;
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(315, 40);
        designPageTitle.TabIndex = 6;
        designPageTitle.Text = "Sales Management";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminSalesManagement
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designSalesMetric0Card);
        Controls.Add(designSalesMetric1Card);
        Controls.Add(designSalesMetric2Card);
        Controls.Add(designSalesMetric3Card);
        Controls.Add(designFilters);
        Controls.Add(designRecordsPanel);
        Controls.Add(designPageTitle);
        Name = "AdminSalesManagement";
        Size = new Size(1170, 690);
        designSalesMetric0Card.ResumeLayout(false);
        designSalesMetric1Card.ResumeLayout(false);
        designSalesMetric2Card.ResumeLayout(false);
        designSalesMetric3Card.ResumeLayout(false);
        designFilters.ResumeLayout(false);
        designFilters.PerformLayout();
        designRecordsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designSalesMetric0Card;
    private System.Windows.Forms.Label designSalesMetric0Caption;
    private System.Windows.Forms.Label salesValue;
    private System.Windows.Forms.Panel designSalesMetric1Card;
    private System.Windows.Forms.Label designSalesMetric1Caption;
    private System.Windows.Forms.Label ordersValue;
    private System.Windows.Forms.Panel designSalesMetric2Card;
    private System.Windows.Forms.Label designSalesMetric2Caption;
    private System.Windows.Forms.Label averageValue;
    private System.Windows.Forms.Panel designSalesMetric3Card;
    private System.Windows.Forms.Label designSalesMetric3Caption;
    private System.Windows.Forms.Label topValue;
    private System.Windows.Forms.Panel designFilters;
    private System.Windows.Forms.Label designFromCaption;
    private System.Windows.Forms.DateTimePicker from;
    private System.Windows.Forms.Label designToCaption;
    private System.Windows.Forms.DateTimePicker to;
    private System.Windows.Forms.ComboBox status;
    private System.Windows.Forms.TextBox search;
    private System.Windows.Forms.Button refreshButton;
    private System.Windows.Forms.Button exportButton;
    private System.Windows.Forms.Panel designRecordsPanel;
    private System.Windows.Forms.Label designRecordsTitle;
    private DataGridViewTextBoxColumn colOrderID;
    private DataGridViewTextBoxColumn colDateTime;
    private DataGridViewTextBoxColumn colStudent;
    private DataGridViewTextBoxColumn colStudentID;
    private DataGridViewTextBoxColumn colItemsOrdered;
    private DataGridViewTextBoxColumn colTotalCalories;
    private DataGridViewTextBoxColumn colPickUpStatus;
    private DataGridViewTextBoxColumn colTotalAmount;
    private DataGridViewTextBoxColumn colOrderKey;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Label designPageTitle;
    private System.Windows.Forms.Panel salesMetricAccent0;
    private System.Windows.Forms.Panel salesMetricRule0;
    private System.Windows.Forms.Panel salesMetricAccent1;
    private System.Windows.Forms.Panel salesMetricRule1;
    private System.Windows.Forms.Panel salesMetricAccent2;
    private System.Windows.Forms.Panel salesMetricRule2;
    private System.Windows.Forms.Panel salesMetricAccent3;
    private System.Windows.Forms.Panel salesMetricRule3;
}
