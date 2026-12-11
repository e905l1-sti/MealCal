using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class StaffPickupOrders
{
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        designPickupMetric0Card = new Panel();
        designPickupMetric0Caption = new Label();
        orderCount = new Label();
        designPickupMetric1Card = new Panel();
        designPickupMetric1Caption = new Label();
        preparingCount = new Label();
        designPickupMetric2Card = new Panel();
        designPickupMetric2Caption = new Label();
        readyCount = new Label();
        designPickupMetric3Card = new Panel();
        designPickupMetric3Caption = new Label();
        completedCount = new Label();
        designPickupFilters = new Panel();
        designQueueTitle = new Label();
        filter = new ComboBox();
        search = new TextBox();
        refreshButton = new Button();
        designPickupQueue = new Panel();
        designPickupQueueTitle = new Label();
        orders = new DataGridView();
        ordersColOrderID = new DataGridViewTextBoxColumn();
        ordersColDate = new DataGridViewTextBoxColumn();
        ordersColUserID = new DataGridViewTextBoxColumn();
        ordersColStudent = new DataGridViewTextBoxColumn();
        ordersColAccount = new DataGridViewTextBoxColumn();
        ordersColPickUp = new DataGridViewTextBoxColumn();
        ordersColLines = new DataGridViewTextBoxColumn();
        ordersColItems = new DataGridViewTextBoxColumn();
        ordersColTotal = new DataGridViewTextBoxColumn();
        ordersColCalories = new DataGridViewTextBoxColumn();
        ordersColStatus = new DataGridViewTextBoxColumn();
        designPickupDetails = new Panel();
        designPickupDetailTitle = new Label();
        selectedInfo = new Label();
        designPickupItemsTitle = new Label();
        items = new DataGridView();
        itemsColItem = new DataGridViewTextBoxColumn();
        itemsColQty = new DataGridViewTextBoxColumn();
        itemsColCalories = new DataGridViewTextBoxColumn();
        itemsColPrice = new DataGridViewTextBoxColumn();
        itemsColTotal = new DataGridViewTextBoxColumn();
        prepareButton = new Button();
        readyButton = new Button();
        completeButton = new Button();
        cancelButton = new Button();
        designPickupStatusLabel = new Label();
        designPickupStatusEditor = new ComboBox();
        designUpdatePickup = new Button();
        designPageTitle = new Label();
        designPickupMetric0Card.SuspendLayout();
        designPickupMetric1Card.SuspendLayout();
        designPickupMetric2Card.SuspendLayout();
        designPickupMetric3Card.SuspendLayout();
        designPickupFilters.SuspendLayout();
        designPickupQueue.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)orders).BeginInit();
        designPickupDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)items).BeginInit();
        SuspendLayout();
        // 
        // designPickupMetric0Card
        // 
        designPickupMetric0Card.BackColor = Color.White;
        designPickupMetric0Card.BorderStyle = BorderStyle.FixedSingle;
        designPickupMetric0Card.Controls.Add(designPickupMetric0Caption);
        designPickupMetric0Card.Controls.Add(orderCount);
        designPickupMetric0Card.Location = new Point(22, 62);
        designPickupMetric0Card.Name = "designPickupMetric0Card";
        designPickupMetric0Card.Size = new Size(274, 82);
        designPickupMetric0Card.TabIndex = 0;
        // 
        // designPickupMetric0Caption
        // 
        designPickupMetric0Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designPickupMetric0Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designPickupMetric0Caption.Location = new Point(14, 10);
        designPickupMetric0Caption.Name = "designPickupMetric0Caption";
        designPickupMetric0Caption.Size = new Size(246, 22);
        designPickupMetric0Caption.TabIndex = 0;
        designPickupMetric0Caption.Text = "PENDING ORDERS";
        designPickupMetric0Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // orderCount
        // 
        orderCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        orderCount.ForeColor = Color.FromArgb(239, 124, 39);
        orderCount.Location = new Point(14, 34);
        orderCount.Name = "orderCount";
        orderCount.Size = new Size(246, 38);
        orderCount.TabIndex = 1;
        orderCount.Text = "3";
        orderCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupMetric1Card
        // 
        designPickupMetric1Card.BackColor = Color.White;
        designPickupMetric1Card.BorderStyle = BorderStyle.FixedSingle;
        designPickupMetric1Card.Controls.Add(designPickupMetric1Caption);
        designPickupMetric1Card.Controls.Add(preparingCount);
        designPickupMetric1Card.Location = new Point(308, 62);
        designPickupMetric1Card.Name = "designPickupMetric1Card";
        designPickupMetric1Card.Size = new Size(274, 82);
        designPickupMetric1Card.TabIndex = 1;
        // 
        // designPickupMetric1Caption
        // 
        designPickupMetric1Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designPickupMetric1Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designPickupMetric1Caption.Location = new Point(14, 10);
        designPickupMetric1Caption.Name = "designPickupMetric1Caption";
        designPickupMetric1Caption.Size = new Size(246, 22);
        designPickupMetric1Caption.TabIndex = 0;
        designPickupMetric1Caption.Text = "PREPARING";
        designPickupMetric1Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // preparingCount
        // 
        preparingCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        preparingCount.ForeColor = Color.FromArgb(239, 124, 39);
        preparingCount.Location = new Point(14, 34);
        preparingCount.Name = "preparingCount";
        preparingCount.Size = new Size(246, 38);
        preparingCount.TabIndex = 1;
        preparingCount.Text = "1";
        preparingCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupMetric2Card
        // 
        designPickupMetric2Card.BackColor = Color.White;
        designPickupMetric2Card.BorderStyle = BorderStyle.FixedSingle;
        designPickupMetric2Card.Controls.Add(designPickupMetric2Caption);
        designPickupMetric2Card.Controls.Add(readyCount);
        designPickupMetric2Card.Location = new Point(594, 62);
        designPickupMetric2Card.Name = "designPickupMetric2Card";
        designPickupMetric2Card.Size = new Size(274, 82);
        designPickupMetric2Card.TabIndex = 2;
        // 
        // designPickupMetric2Caption
        // 
        designPickupMetric2Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designPickupMetric2Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designPickupMetric2Caption.Location = new Point(14, 10);
        designPickupMetric2Caption.Name = "designPickupMetric2Caption";
        designPickupMetric2Caption.Size = new Size(246, 22);
        designPickupMetric2Caption.TabIndex = 0;
        designPickupMetric2Caption.Text = "READY FOR PICK-UP";
        designPickupMetric2Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // readyCount
        // 
        readyCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        readyCount.ForeColor = Color.FromArgb(239, 124, 39);
        readyCount.Location = new Point(14, 34);
        readyCount.Name = "readyCount";
        readyCount.Size = new Size(246, 38);
        readyCount.TabIndex = 1;
        readyCount.Text = "2";
        readyCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupMetric3Card
        // 
        designPickupMetric3Card.BackColor = Color.White;
        designPickupMetric3Card.BorderStyle = BorderStyle.FixedSingle;
        designPickupMetric3Card.Controls.Add(designPickupMetric3Caption);
        designPickupMetric3Card.Controls.Add(completedCount);
        designPickupMetric3Card.Location = new Point(880, 62);
        designPickupMetric3Card.Name = "designPickupMetric3Card";
        designPickupMetric3Card.Size = new Size(274, 82);
        designPickupMetric3Card.TabIndex = 3;
        // 
        // designPickupMetric3Caption
        // 
        designPickupMetric3Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designPickupMetric3Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designPickupMetric3Caption.Location = new Point(14, 10);
        designPickupMetric3Caption.Name = "designPickupMetric3Caption";
        designPickupMetric3Caption.Size = new Size(246, 22);
        designPickupMetric3Caption.TabIndex = 0;
        designPickupMetric3Caption.Text = "COMPLETED TODAY";
        designPickupMetric3Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // completedCount
        // 
        completedCount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        completedCount.ForeColor = Color.FromArgb(239, 124, 39);
        completedCount.Location = new Point(14, 34);
        completedCount.Name = "completedCount";
        completedCount.Size = new Size(246, 38);
        completedCount.TabIndex = 1;
        completedCount.Text = "7";
        completedCount.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupFilters
        // 
        designPickupFilters.BackColor = Color.White;
        designPickupFilters.BorderStyle = BorderStyle.FixedSingle;
        designPickupFilters.Controls.Add(designQueueTitle);
        designPickupFilters.Controls.Add(filter);
        designPickupFilters.Controls.Add(search);
        designPickupFilters.Controls.Add(refreshButton);
        designPickupFilters.Location = new Point(22, 154);
        designPickupFilters.Name = "designPickupFilters";
        designPickupFilters.Size = new Size(1132, 52);
        designPickupFilters.TabIndex = 4;
        // 
        // designQueueTitle
        // 
        designQueueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        designQueueTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designQueueTitle.Location = new Point(12, 8);
        designQueueTitle.Name = "designQueueTitle";
        designQueueTitle.Size = new Size(195, 32);
        designQueueTitle.TabIndex = 0;
        designQueueTitle.Text = "Pick-Up Order Queue";
        designQueueTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // filter
        // 
        filter.BackColor = Color.White;
        filter.DropDownStyle = ComboBoxStyle.DropDownList;
        filter.Font = new Font("Segoe UI", 9F);
        filter.ForeColor = Color.FromArgb(48, 53, 60);
        filter.Location = new Point(220, 12);
        filter.Name = "filter";
        filter.Size = new Size(170, 23);
        filter.TabIndex = 1;
        // 
        // search
        // 
        search.BackColor = Color.White;
        search.BorderStyle = BorderStyle.FixedSingle;
        search.Font = new Font("Segoe UI", 9F);
        search.ForeColor = Color.FromArgb(48, 53, 60);
        search.Location = new Point(410, 12);
        search.Name = "search";
        search.PlaceholderText = "Search order ID or student";
        search.Size = new Size(280, 23);
        search.TabIndex = 2;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.FromArgb(239, 124, 39);
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(720, 9);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(105, 34);
        refreshButton.TabIndex = 3;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        // 
        // designPickupQueue
        // 
        designPickupQueue.BackColor = Color.White;
        designPickupQueue.BorderStyle = BorderStyle.FixedSingle;
        designPickupQueue.Controls.Add(designPickupQueueTitle);
        designPickupQueue.Controls.Add(orders);
        designPickupQueue.Location = new Point(22, 220);
        designPickupQueue.Name = "designPickupQueue";
        designPickupQueue.Size = new Size(730, 450);
        designPickupQueue.TabIndex = 5;
        // 
        // designPickupQueueTitle
        // 
        designPickupQueueTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designPickupQueueTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPickupQueueTitle.Location = new Point(14, 6);
        designPickupQueueTitle.Name = "designPickupQueueTitle";
        designPickupQueueTitle.Size = new Size(400, 28);
        designPickupQueueTitle.TabIndex = 0;
        designPickupQueueTitle.Text = "Orders";
        designPickupQueueTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // orders
        // 
        orders.AllowUserToAddRows = false;
        orders.AllowUserToDeleteRows = false;
        orders.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 248, 249);
        orders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        orders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        orders.BackgroundColor = Color.White;
        orders.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 63, 38);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        orders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        orders.ColumnHeadersHeight = 38;
        orders.Columns.AddRange(new DataGridViewColumn[] { ordersColOrderID, ordersColDate, ordersColUserID, ordersColStudent, ordersColAccount, ordersColPickUp, ordersColLines, ordersColItems, ordersColTotal, ordersColCalories, ordersColStatus });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 53, 60);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 120, 215);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        orders.DefaultCellStyle = dataGridViewCellStyle3;
        orders.EnableHeadersVisualStyles = false;
        orders.Font = new Font("Segoe UI", 9F);
        orders.Location = new Point(12, 40);
        orders.MultiSelect = false;
        orders.Name = "orders";
        orders.ReadOnly = true;
        orders.RowHeadersVisible = false;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 53, 60);
        orders.RowsDefaultCellStyle = dataGridViewCellStyle4;
        orders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        orders.Size = new Size(704, 397);
        orders.TabIndex = 1;
        // 
        // ordersColOrderID
        // 
        ordersColOrderID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColOrderID.HeaderText = "Order #";
        ordersColOrderID.Name = "ordersColOrderID";
        ordersColOrderID.ReadOnly = true;
        ordersColOrderID.Resizable = DataGridViewTriState.True;
        ordersColOrderID.Width = 75;
        // 
        // ordersColDate
        // 
        ordersColDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColDate.HeaderText = "Date";
        ordersColDate.Name = "ordersColDate";
        ordersColDate.ReadOnly = true;
        ordersColDate.Resizable = DataGridViewTriState.True;
        ordersColDate.Width = 115;
        // 
        // ordersColUserID
        // 
        ordersColUserID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColUserID.HeaderText = "User #";
        ordersColUserID.Name = "ordersColUserID";
        ordersColUserID.ReadOnly = true;
        ordersColUserID.Resizable = DataGridViewTriState.True;
        ordersColUserID.Width = 65;
        // 
        // ordersColStudent
        // 
        ordersColStudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColStudent.HeaderText = "Student";
        ordersColStudent.Name = "ordersColStudent";
        ordersColStudent.ReadOnly = true;
        ordersColStudent.Resizable = DataGridViewTriState.True;
        ordersColStudent.Width = 120;
        // 
        // ordersColAccount
        // 
        ordersColAccount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColAccount.HeaderText = "Account";
        ordersColAccount.Name = "ordersColAccount";
        ordersColAccount.ReadOnly = true;
        ordersColAccount.Resizable = DataGridViewTriState.True;
        ordersColAccount.Width = 150;
        // 
        // ordersColPickUp
        // 
        ordersColPickUp.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColPickUp.HeaderText = "Pick-Up";
        ordersColPickUp.Name = "ordersColPickUp";
        ordersColPickUp.ReadOnly = true;
        ordersColPickUp.Resizable = DataGridViewTriState.True;
        ordersColPickUp.Width = 110;
        // 
        // ordersColLines
        // 
        ordersColLines.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColLines.HeaderText = "Lines";
        ordersColLines.Name = "ordersColLines";
        ordersColLines.ReadOnly = true;
        ordersColLines.Resizable = DataGridViewTriState.True;
        ordersColLines.Width = 55;
        // 
        // ordersColItems
        // 
        ordersColItems.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColItems.HeaderText = "Items";
        ordersColItems.Name = "ordersColItems";
        ordersColItems.ReadOnly = true;
        ordersColItems.Resizable = DataGridViewTriState.True;
        ordersColItems.Width = 55;
        // 
        // ordersColTotal
        // 
        ordersColTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColTotal.HeaderText = "Total";
        ordersColTotal.Name = "ordersColTotal";
        ordersColTotal.ReadOnly = true;
        ordersColTotal.Resizable = DataGridViewTriState.True;
        ordersColTotal.Width = 75;
        // 
        // ordersColCalories
        // 
        ordersColCalories.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColCalories.HeaderText = "Calories";
        ordersColCalories.Name = "ordersColCalories";
        ordersColCalories.ReadOnly = true;
        ordersColCalories.Resizable = DataGridViewTriState.True;
        ordersColCalories.Width = 80;
        // 
        // ordersColStatus
        // 
        ordersColStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        ordersColStatus.HeaderText = "Status";
        ordersColStatus.Name = "ordersColStatus";
        ordersColStatus.ReadOnly = true;
        ordersColStatus.Resizable = DataGridViewTriState.True;
        ordersColStatus.Width = 95;
        // 
        // designPickupDetails
        // 
        designPickupDetails.BackColor = Color.White;
        designPickupDetails.BorderStyle = BorderStyle.FixedSingle;
        designPickupDetails.Controls.Add(designPickupDetailTitle);
        designPickupDetails.Controls.Add(selectedInfo);
        designPickupDetails.Controls.Add(designPickupItemsTitle);
        designPickupDetails.Controls.Add(items);
        designPickupDetails.Controls.Add(prepareButton);
        designPickupDetails.Controls.Add(readyButton);
        designPickupDetails.Controls.Add(completeButton);
        designPickupDetails.Controls.Add(cancelButton);
        designPickupDetails.Location = new Point(770, 220);
        designPickupDetails.Name = "designPickupDetails";
        designPickupDetails.Size = new Size(384, 450);
        designPickupDetails.TabIndex = 6;
        // 
        // designPickupDetailTitle
        // 
        designPickupDetailTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designPickupDetailTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPickupDetailTitle.Location = new Point(16, 10);
        designPickupDetailTitle.Name = "designPickupDetailTitle";
        designPickupDetailTitle.Size = new Size(360, 30);
        designPickupDetailTitle.TabIndex = 0;
        designPickupDetailTitle.Text = "Order Details";
        designPickupDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // selectedInfo
        // 
        selectedInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        selectedInfo.ForeColor = Color.FromArgb(48, 53, 60);
        selectedInfo.Location = new Point(10, 40);
        selectedInfo.Name = "selectedInfo";
        selectedInfo.Size = new Size(360, 28);
        selectedInfo.TabIndex = 1;
        selectedInfo.Text = "Order #  ·  Student Name";
        selectedInfo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupItemsTitle
        // 
        designPickupItemsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        designPickupItemsTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPickupItemsTitle.Location = new Point(9, 120);
        designPickupItemsTitle.Name = "designPickupItemsTitle";
        designPickupItemsTitle.Size = new Size(116, 25);
        designPickupItemsTitle.TabIndex = 2;
        designPickupItemsTitle.Text = "Items in order";
        designPickupItemsTitle.TextAlign = ContentAlignment.MiddleLeft;
        designPickupItemsTitle.Click += designPickupItemsTitle_Click;
        // 
        // items
        // 
        items.AllowUserToAddRows = false;
        items.AllowUserToDeleteRows = false;
        items.AllowUserToResizeRows = false;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(247, 248, 249);
        items.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        items.BackgroundColor = Color.White;
        items.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.FromArgb(18, 63, 38);
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = Color.White;
        dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        items.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        items.ColumnHeadersHeight = 38;
        items.Columns.AddRange(new DataGridViewColumn[] { itemsColItem, itemsColQty, itemsColCalories, itemsColPrice, itemsColTotal });
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = Color.White;
        dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle7.ForeColor = Color.FromArgb(48, 53, 60);
        dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(0, 120, 215);
        dataGridViewCellStyle7.SelectionForeColor = Color.White;
        dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
        items.DefaultCellStyle = dataGridViewCellStyle7;
        items.EnableHeadersVisualStyles = false;
        items.Font = new Font("Segoe UI", 9F);
        items.Location = new Point(9, 148);
        items.MultiSelect = false;
        items.Name = "items";
        items.ReadOnly = true;
        items.RowHeadersVisible = false;
        dataGridViewCellStyle8.BackColor = Color.White;
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(48, 53, 60);
        items.RowsDefaultCellStyle = dataGridViewCellStyle8;
        items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        items.Size = new Size(370, 170);
        items.TabIndex = 3;
        // 
        // itemsColItem
        // 
        itemsColItem.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        itemsColItem.HeaderText = "Item";
        itemsColItem.Name = "itemsColItem";
        itemsColItem.ReadOnly = true;
        itemsColItem.Resizable = DataGridViewTriState.True;
        itemsColItem.Width = 120;
        // 
        // itemsColQty
        // 
        itemsColQty.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        itemsColQty.HeaderText = "Qty";
        itemsColQty.Name = "itemsColQty";
        itemsColQty.ReadOnly = true;
        itemsColQty.Resizable = DataGridViewTriState.True;
        itemsColQty.Width = 55;
        // 
        // itemsColCalories
        // 
        itemsColCalories.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        itemsColCalories.HeaderText = "Calories";
        itemsColCalories.Name = "itemsColCalories";
        itemsColCalories.ReadOnly = true;
        itemsColCalories.Resizable = DataGridViewTriState.True;
        itemsColCalories.Width = 75;
        // 
        // itemsColPrice
        // 
        itemsColPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        itemsColPrice.HeaderText = "Price";
        itemsColPrice.Name = "itemsColPrice";
        itemsColPrice.ReadOnly = true;
        itemsColPrice.Resizable = DataGridViewTriState.True;
        itemsColPrice.Width = 75;
        // 
        // itemsColTotal
        // 
        itemsColTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        itemsColTotal.HeaderText = "Total";
        itemsColTotal.Name = "itemsColTotal";
        itemsColTotal.ReadOnly = true;
        itemsColTotal.Resizable = DataGridViewTriState.True;
        itemsColTotal.Width = 75;
        // 
        // prepareButton
        // 
        prepareButton.BackColor = Color.FromArgb(239, 124, 39);
        prepareButton.FlatStyle = FlatStyle.Flat;
        prepareButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        prepareButton.ForeColor = Color.White;
        prepareButton.Location = new Point(16, 346);
        prepareButton.Name = "prepareButton";
        prepareButton.Size = new Size(165, 36);
        prepareButton.TabIndex = 4;
        prepareButton.Text = "Preparing";
        prepareButton.UseVisualStyleBackColor = false;
        // 
        // readyButton
        // 
        readyButton.BackColor = Color.FromArgb(239, 124, 39);
        readyButton.FlatStyle = FlatStyle.Flat;
        readyButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        readyButton.ForeColor = Color.White;
        readyButton.Location = new Point(195, 346);
        readyButton.Name = "readyButton";
        readyButton.Size = new Size(175, 36);
        readyButton.TabIndex = 5;
        readyButton.Text = "Ready for Pick-Up";
        readyButton.UseVisualStyleBackColor = false;
        // 
        // completeButton
        // 
        completeButton.BackColor = Color.FromArgb(239, 124, 39);
        completeButton.FlatStyle = FlatStyle.Flat;
        completeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        completeButton.ForeColor = Color.White;
        completeButton.Location = new Point(16, 388);
        completeButton.Name = "completeButton";
        completeButton.Size = new Size(165, 36);
        completeButton.TabIndex = 6;
        completeButton.Text = "Complete Hand-Off";
        completeButton.UseVisualStyleBackColor = false;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.FromArgb(255, 235, 233);
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cancelButton.ForeColor = Color.Firebrick;
        cancelButton.Location = new Point(195, 388);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(175, 36);
        cancelButton.TabIndex = 7;
        cancelButton.Text = "Cancel Order";
        cancelButton.UseVisualStyleBackColor = false;
        // 
        // designPickupStatusLabel
        // 
        designPickupStatusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designPickupStatusLabel.ForeColor = Color.FromArgb(110, 115, 122);
        designPickupStatusLabel.Location = new Point(16, 310);
        designPickupStatusLabel.Name = "designPickupStatusLabel";
        designPickupStatusLabel.Size = new Size(360, 22);
        designPickupStatusLabel.TabIndex = 0;
        designPickupStatusLabel.Text = "Update order status";
        designPickupStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPickupStatusEditor
        // 
        designPickupStatusEditor.BackColor = Color.White;
        designPickupStatusEditor.DropDownStyle = ComboBoxStyle.DropDownList;
        designPickupStatusEditor.Font = new Font("Segoe UI", 9F);
        designPickupStatusEditor.ForeColor = Color.FromArgb(48, 53, 60);
        designPickupStatusEditor.Location = new Point(16, 335);
        designPickupStatusEditor.Name = "designPickupStatusEditor";
        designPickupStatusEditor.Size = new Size(220, 23);
        designPickupStatusEditor.TabIndex = 0;
        // 
        // designUpdatePickup
        // 
        designUpdatePickup.BackColor = Color.FromArgb(239, 124, 39);
        designUpdatePickup.Cursor = Cursors.Hand;
        designUpdatePickup.FlatStyle = FlatStyle.Flat;
        designUpdatePickup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designUpdatePickup.ForeColor = Color.White;
        designUpdatePickup.Location = new Point(16, 385);
        designUpdatePickup.Name = "designUpdatePickup";
        designUpdatePickup.Size = new Size(160, 36);
        designUpdatePickup.TabIndex = 0;
        designUpdatePickup.Text = "Update Status";
        designUpdatePickup.UseVisualStyleBackColor = false;
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(346, 40);
        designPageTitle.TabIndex = 7;
        designPageTitle.Text = "Student Pick-Up Orders";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // StaffPickupOrders
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designPickupMetric0Card);
        Controls.Add(designPickupMetric1Card);
        Controls.Add(designPickupMetric2Card);
        Controls.Add(designPickupMetric3Card);
        Controls.Add(designPickupFilters);
        Controls.Add(designPickupQueue);
        Controls.Add(designPickupDetails);
        Controls.Add(designPageTitle);
        Name = "StaffPickupOrders";
        Size = new Size(1170, 690);
        designPickupMetric0Card.ResumeLayout(false);
        designPickupMetric1Card.ResumeLayout(false);
        designPickupMetric2Card.ResumeLayout(false);
        designPickupMetric3Card.ResumeLayout(false);
        designPickupFilters.ResumeLayout(false);
        designPickupFilters.PerformLayout();
        designPickupQueue.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)orders).EndInit();
        designPickupDetails.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)items).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designPickupMetric0Card;
    private System.Windows.Forms.Label designPickupMetric0Caption;
    private System.Windows.Forms.Label orderCount;
    private System.Windows.Forms.Panel designPickupMetric1Card;
    private System.Windows.Forms.Label designPickupMetric1Caption;
    private System.Windows.Forms.Label preparingCount;
    private System.Windows.Forms.Panel designPickupMetric2Card;
    private System.Windows.Forms.Label designPickupMetric2Caption;
    private System.Windows.Forms.Label readyCount;
    private System.Windows.Forms.Panel designPickupMetric3Card;
    private System.Windows.Forms.Label designPickupMetric3Caption;
    private System.Windows.Forms.Label completedCount;
    private System.Windows.Forms.Panel designPickupFilters;
    private System.Windows.Forms.Label designQueueTitle;
    private System.Windows.Forms.ComboBox filter;
    private System.Windows.Forms.TextBox search;
    private System.Windows.Forms.Button refreshButton;
    private System.Windows.Forms.Panel designPickupQueue;
    private System.Windows.Forms.Label designPickupQueueTitle;
    private DataGridViewTextBoxColumn ordersColOrderID;
    private DataGridViewTextBoxColumn ordersColDate;
    private DataGridViewTextBoxColumn ordersColUserID;
    private DataGridViewTextBoxColumn ordersColStudent;
    private DataGridViewTextBoxColumn ordersColAccount;
    private DataGridViewTextBoxColumn ordersColPickUp;
    private DataGridViewTextBoxColumn ordersColLines;
    private DataGridViewTextBoxColumn ordersColItems;
    private DataGridViewTextBoxColumn ordersColTotal;
    private DataGridViewTextBoxColumn ordersColCalories;
    private DataGridViewTextBoxColumn ordersColStatus;
    private System.Windows.Forms.DataGridView orders;
    private System.Windows.Forms.Panel designPickupDetails;
    private System.Windows.Forms.Label designPickupDetailTitle;
    private System.Windows.Forms.Label selectedInfo;
    private System.Windows.Forms.Label designPickupItemsTitle;
    private DataGridViewTextBoxColumn itemsColItem;
    private DataGridViewTextBoxColumn itemsColQty;
    private DataGridViewTextBoxColumn itemsColCalories;
    private DataGridViewTextBoxColumn itemsColPrice;
    private DataGridViewTextBoxColumn itemsColTotal;
    private System.Windows.Forms.DataGridView items;
    private System.Windows.Forms.Label designPickupStatusLabel;
    private System.Windows.Forms.ComboBox designPickupStatusEditor;
    private System.Windows.Forms.Button designUpdatePickup;
    private System.Windows.Forms.Label designPageTitle;
    private System.Windows.Forms.Button prepareButton;
    private System.Windows.Forms.Button readyButton;
    private System.Windows.Forms.Button completeButton;
    private System.Windows.Forms.Button cancelButton;
}
