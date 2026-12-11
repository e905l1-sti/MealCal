using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminInventoryManagement
{
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        designInventoryMetric0Card = new Panel();
        designInventoryMetric0Caption = new Label();
        countItems = new Label();
        inventoryMetricAccent0 = new Panel();
        inventoryMetricRule0 = new Panel();
        designInventoryMetric1Card = new Panel();
        designInventoryMetric1Caption = new Label();
        countLow = new Label();
        inventoryMetricAccent1 = new Panel();
        inventoryMetricRule1 = new Panel();
        designInventoryMetric2Card = new Panel();
        designInventoryMetric2Caption = new Label();
        countSold = new Label();
        inventoryMetricAccent2 = new Panel();
        inventoryMetricRule2 = new Panel();
        designInventoryFilter = new Panel();
        designSearchCaption = new Label();
        search = new TextBox();
        stockFilter = new ComboBox();
        addButton = new Button();
        designInventoryPanel = new Panel();
        designInventoryTitle = new Label();
        saveButton = new Button();
        deleteButton = new Button();
        grid = new DataGridView();
        colItemID = new DataGridViewTextBoxColumn();
        colItem = new DataGridViewTextBoxColumn();
        colCalories = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colStock = new DataGridViewTextBoxColumn();
        colThreshold = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        designStockAlertsPanel = new Panel();
        designStockAlertsTitle = new Label();
        alertText = new Label();
        designQuickEditorPanel = new Panel();
        designQuickEditorTitle = new Label();
        designEditLabel0 = new Label();
        item = new TextBox();
        designEditLabel1 = new Label();
        price = new NumericUpDown();
        designEditLabel2 = new Label();
        calories = new NumericUpDown();
        designEditLabel3 = new Label();
        restockButton = new Button();
        stock = new NumericUpDown();
        designEditLabel4 = new Label();
        low = new NumericUpDown();
        designPageTitle = new Label();
        designInventoryMetric0Card.SuspendLayout();
        designInventoryMetric1Card.SuspendLayout();
        designInventoryMetric2Card.SuspendLayout();
        designInventoryFilter.SuspendLayout();
        designInventoryPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        designStockAlertsPanel.SuspendLayout();
        designQuickEditorPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)price).BeginInit();
        ((System.ComponentModel.ISupportInitialize)calories).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)low).BeginInit();
        SuspendLayout();
        // 
        // designInventoryMetric0Card
        // 
        designInventoryMetric0Card.BackColor = Color.White;
        designInventoryMetric0Card.BorderStyle = BorderStyle.FixedSingle;
        designInventoryMetric0Card.Controls.Add(designInventoryMetric0Caption);
        designInventoryMetric0Card.Controls.Add(countItems);
        designInventoryMetric0Card.Controls.Add(inventoryMetricAccent0);
        designInventoryMetric0Card.Controls.Add(inventoryMetricRule0);
        designInventoryMetric0Card.Location = new Point(22, 62);
        designInventoryMetric0Card.Name = "designInventoryMetric0Card";
        designInventoryMetric0Card.Size = new Size(370, 82);
        designInventoryMetric0Card.TabIndex = 0;
        // 
        // designInventoryMetric0Caption
        // 
        designInventoryMetric0Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designInventoryMetric0Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designInventoryMetric0Caption.Location = new Point(14, 10);
        designInventoryMetric0Caption.Name = "designInventoryMetric0Caption";
        designInventoryMetric0Caption.Size = new Size(342, 22);
        designInventoryMetric0Caption.TabIndex = 0;
        designInventoryMetric0Caption.Text = "TOTAL MENU ITEMS";
        designInventoryMetric0Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // countItems
        // 
        countItems.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        countItems.ForeColor = Color.FromArgb(56, 119, 190);
        countItems.Location = new Point(14, 34);
        countItems.Name = "countItems";
        countItems.Size = new Size(342, 38);
        countItems.TabIndex = 1;
        countItems.Text = "39";
        countItems.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // inventoryMetricAccent0
        // 
        inventoryMetricAccent0.BackColor = Color.FromArgb(56, 119, 190);
        inventoryMetricAccent0.Location = new Point(0, 0);
        inventoryMetricAccent0.Name = "inventoryMetricAccent0";
        inventoryMetricAccent0.Size = new Size(7, 82);
        inventoryMetricAccent0.TabIndex = 2;
        // 
        // inventoryMetricRule0
        // 
        inventoryMetricRule0.BackColor = Color.FromArgb(100, 100, 100);
        inventoryMetricRule0.Location = new Point(14, 75);
        inventoryMetricRule0.Name = "inventoryMetricRule0";
        inventoryMetricRule0.Size = new Size(246, 1);
        inventoryMetricRule0.TabIndex = 3;
        // 
        // designInventoryMetric1Card
        // 
        designInventoryMetric1Card.BackColor = Color.White;
        designInventoryMetric1Card.BorderStyle = BorderStyle.FixedSingle;
        designInventoryMetric1Card.Controls.Add(designInventoryMetric1Caption);
        designInventoryMetric1Card.Controls.Add(countLow);
        designInventoryMetric1Card.Controls.Add(inventoryMetricAccent1);
        designInventoryMetric1Card.Controls.Add(inventoryMetricRule1);
        designInventoryMetric1Card.Location = new Point(404, 62);
        designInventoryMetric1Card.Name = "designInventoryMetric1Card";
        designInventoryMetric1Card.Size = new Size(370, 82);
        designInventoryMetric1Card.TabIndex = 1;
        // 
        // designInventoryMetric1Caption
        // 
        designInventoryMetric1Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designInventoryMetric1Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designInventoryMetric1Caption.Location = new Point(14, 10);
        designInventoryMetric1Caption.Name = "designInventoryMetric1Caption";
        designInventoryMetric1Caption.Size = new Size(342, 22);
        designInventoryMetric1Caption.TabIndex = 0;
        designInventoryMetric1Caption.Text = "LOW STOCK ALERTS";
        designInventoryMetric1Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // countLow
        // 
        countLow.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        countLow.ForeColor = Color.FromArgb(190, 133, 18);
        countLow.Location = new Point(14, 34);
        countLow.Name = "countLow";
        countLow.Size = new Size(342, 38);
        countLow.TabIndex = 1;
        countLow.Text = "1";
        countLow.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // inventoryMetricAccent1
        // 
        inventoryMetricAccent1.BackColor = Color.FromArgb(190, 133, 18);
        inventoryMetricAccent1.Location = new Point(0, 0);
        inventoryMetricAccent1.Name = "inventoryMetricAccent1";
        inventoryMetricAccent1.Size = new Size(7, 82);
        inventoryMetricAccent1.TabIndex = 2;
        // 
        // inventoryMetricRule1
        // 
        inventoryMetricRule1.BackColor = Color.FromArgb(100, 100, 100);
        inventoryMetricRule1.Location = new Point(14, 75);
        inventoryMetricRule1.Name = "inventoryMetricRule1";
        inventoryMetricRule1.Size = new Size(246, 1);
        inventoryMetricRule1.TabIndex = 3;
        // 
        // designInventoryMetric2Card
        // 
        designInventoryMetric2Card.BackColor = Color.White;
        designInventoryMetric2Card.BorderStyle = BorderStyle.FixedSingle;
        designInventoryMetric2Card.Controls.Add(designInventoryMetric2Caption);
        designInventoryMetric2Card.Controls.Add(countSold);
        designInventoryMetric2Card.Controls.Add(inventoryMetricAccent2);
        designInventoryMetric2Card.Controls.Add(inventoryMetricRule2);
        designInventoryMetric2Card.Location = new Point(786, 62);
        designInventoryMetric2Card.Name = "designInventoryMetric2Card";
        designInventoryMetric2Card.Size = new Size(370, 82);
        designInventoryMetric2Card.TabIndex = 2;
        // 
        // designInventoryMetric2Caption
        // 
        designInventoryMetric2Caption.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designInventoryMetric2Caption.ForeColor = Color.FromArgb(110, 115, 122);
        designInventoryMetric2Caption.Location = new Point(14, 10);
        designInventoryMetric2Caption.Name = "designInventoryMetric2Caption";
        designInventoryMetric2Caption.Size = new Size(342, 22);
        designInventoryMetric2Caption.TabIndex = 0;
        designInventoryMetric2Caption.Text = "SOLD OUT ITEMS";
        designInventoryMetric2Caption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // countSold
        // 
        countSold.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        countSold.ForeColor = Color.FromArgb(197, 67, 60);
        countSold.Location = new Point(14, 34);
        countSold.Name = "countSold";
        countSold.Size = new Size(342, 38);
        countSold.TabIndex = 1;
        countSold.Text = "0";
        countSold.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // inventoryMetricAccent2
        // 
        inventoryMetricAccent2.BackColor = Color.FromArgb(197, 67, 60);
        inventoryMetricAccent2.Location = new Point(0, 0);
        inventoryMetricAccent2.Name = "inventoryMetricAccent2";
        inventoryMetricAccent2.Size = new Size(7, 82);
        inventoryMetricAccent2.TabIndex = 2;
        // 
        // inventoryMetricRule2
        // 
        inventoryMetricRule2.BackColor = Color.FromArgb(100, 100, 100);
        inventoryMetricRule2.Location = new Point(14, 75);
        inventoryMetricRule2.Name = "inventoryMetricRule2";
        inventoryMetricRule2.Size = new Size(246, 1);
        inventoryMetricRule2.TabIndex = 3;
        // 
        // designInventoryFilter
        // 
        designInventoryFilter.BackColor = Color.White;
        designInventoryFilter.BorderStyle = BorderStyle.FixedSingle;
        designInventoryFilter.Controls.Add(designSearchCaption);
        designInventoryFilter.Controls.Add(search);
        designInventoryFilter.Controls.Add(stockFilter);
        designInventoryFilter.Controls.Add(addButton);
        designInventoryFilter.Location = new Point(22, 152);
        designInventoryFilter.Name = "designInventoryFilter";
        designInventoryFilter.Size = new Size(1134, 48);
        designInventoryFilter.TabIndex = 3;
        // 
        // designSearchCaption
        // 
        designSearchCaption.Font = new Font("Segoe UI", 9F);
        designSearchCaption.ForeColor = Color.FromArgb(100, 105, 112);
        designSearchCaption.Location = new Point(14, 11);
        designSearchCaption.Name = "designSearchCaption";
        designSearchCaption.Size = new Size(125, 26);
        designSearchCaption.TabIndex = 0;
        designSearchCaption.Text = "Search inventory";
        designSearchCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // search
        // 
        search.BackColor = Color.White;
        search.BorderStyle = BorderStyle.FixedSingle;
        search.Font = new Font("Segoe UI", 9F);
        search.ForeColor = Color.FromArgb(48, 53, 60);
        search.Location = new Point(143, 14);
        search.Name = "search";
        search.PlaceholderText = "Search item name or ID";
        search.Size = new Size(220, 23);
        search.TabIndex = 1;
        // 
        // stockFilter
        // 
        stockFilter.BackColor = Color.White;
        stockFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        stockFilter.Font = new Font("Segoe UI", 9F);
        stockFilter.ForeColor = Color.FromArgb(48, 53, 60);
        stockFilter.Location = new Point(381, 14);
        stockFilter.Name = "stockFilter";
        stockFilter.Size = new Size(180, 23);
        stockFilter.TabIndex = 2;
        // 
        // addButton
        // 
        addButton.BackColor = Color.FromArgb(239, 124, 39);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(575, 7);
        addButton.Name = "addButton";
        addButton.Size = new Size(120, 34);
        addButton.TabIndex = 3;
        addButton.Text = "+ Add Item";
        addButton.UseVisualStyleBackColor = false;
        // 
        // designInventoryPanel
        // 
        designInventoryPanel.BackColor = Color.White;
        designInventoryPanel.BorderStyle = BorderStyle.FixedSingle;
        designInventoryPanel.Controls.Add(designInventoryTitle);
        designInventoryPanel.Controls.Add(saveButton);
        designInventoryPanel.Controls.Add(deleteButton);
        designInventoryPanel.Controls.Add(grid);
        designInventoryPanel.Location = new Point(22, 214);
        designInventoryPanel.Name = "designInventoryPanel";
        designInventoryPanel.Size = new Size(735, 456);
        designInventoryPanel.TabIndex = 4;
        // 
        // designInventoryTitle
        // 
        designInventoryTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designInventoryTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designInventoryTitle.Location = new Point(14, 5);
        designInventoryTitle.Name = "designInventoryTitle";
        designInventoryTitle.Size = new Size(400, 30);
        designInventoryTitle.TabIndex = 0;
        designInventoryTitle.Text = "Inventory Items";
        designInventoryTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(239, 124, 39);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(14, 411);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(130, 34);
        saveButton.TabIndex = 2;
        saveButton.Text = "Save Changes";
        saveButton.UseVisualStyleBackColor = false;
        // 
        // deleteButton
        // 
        deleteButton.BackColor = Color.White;
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.FlatAppearance.BorderColor = Color.Red;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        deleteButton.ForeColor = Color.Red;
        deleteButton.Location = new Point(150, 412);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(115, 34);
        deleteButton.TabIndex = 3;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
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
        grid.Columns.AddRange(new DataGridViewColumn[] { colItemID, colItem, colCalories, colPrice, colStock, colThreshold, colStatus });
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
        grid.Location = new Point(12, 40);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        dataGridViewCellStyle4.BackColor = Color.White;
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 53, 60);
        grid.RowsDefaultCellStyle = dataGridViewCellStyle4;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(708, 368);
        grid.TabIndex = 1;
        // 
        // colItemID
        // 
        colItemID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colItemID.HeaderText = "Item #";
        colItemID.Name = "colItemID";
        colItemID.ReadOnly = true;
        colItemID.Resizable = DataGridViewTriState.True;
        colItemID.Width = 70;
        // 
        // colItem
        // 
        colItem.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colItem.HeaderText = "Item";
        colItem.Name = "colItem";
        colItem.ReadOnly = true;
        colItem.Resizable = DataGridViewTriState.True;
        colItem.Width = 140;
        // 
        // colCalories
        // 
        colCalories.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colCalories.HeaderText = "Calories";
        colCalories.Name = "colCalories";
        colCalories.ReadOnly = true;
        colCalories.Resizable = DataGridViewTriState.True;
        colCalories.Width = 80;
        // 
        // colPrice
        // 
        colPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colPrice.HeaderText = "Price";
        colPrice.Name = "colPrice";
        colPrice.ReadOnly = true;
        colPrice.Resizable = DataGridViewTriState.True;
        colPrice.Width = 75;
        // 
        // colStock
        // 
        colStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStock.HeaderText = "Stock";
        colStock.Name = "colStock";
        colStock.ReadOnly = true;
        colStock.Resizable = DataGridViewTriState.True;
        colStock.Width = 75;
        // 
        // colThreshold
        // 
        colThreshold.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colThreshold.HeaderText = "Threshold";
        colThreshold.Name = "colThreshold";
        colThreshold.ReadOnly = true;
        colThreshold.Resizable = DataGridViewTriState.True;
        colThreshold.Width = 85;
        // 
        // colStatus
        // 
        colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colStatus.HeaderText = "Status";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Resizable = DataGridViewTriState.True;
        colStatus.Width = 95;
        // 
        // designStockAlertsPanel
        // 
        designStockAlertsPanel.BackColor = Color.White;
        designStockAlertsPanel.BorderStyle = BorderStyle.FixedSingle;
        designStockAlertsPanel.Controls.Add(designStockAlertsTitle);
        designStockAlertsPanel.Controls.Add(alertText);
        designStockAlertsPanel.Location = new Point(775, 214);
        designStockAlertsPanel.Name = "designStockAlertsPanel";
        designStockAlertsPanel.Size = new Size(381, 170);
        designStockAlertsPanel.TabIndex = 5;
        // 
        // designStockAlertsTitle
        // 
        designStockAlertsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designStockAlertsTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designStockAlertsTitle.Location = new Point(16, 10);
        designStockAlertsTitle.Name = "designStockAlertsTitle";
        designStockAlertsTitle.Size = new Size(350, 30);
        designStockAlertsTitle.TabIndex = 0;
        designStockAlertsTitle.Text = "Stock Alerts";
        designStockAlertsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // alertText
        // 
        alertText.Font = new Font("Segoe UI", 9F);
        alertText.ForeColor = Color.FromArgb(48, 53, 60);
        alertText.Location = new Point(16, 48);
        alertText.Name = "alertText";
        alertText.Size = new Size(350, 100);
        alertText.TabIndex = 1;
        alertText.Text = "Below threshold: 1. Items at or below their low-stock level appear here.";
        alertText.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designQuickEditorPanel
        // 
        designQuickEditorPanel.BackColor = Color.White;
        designQuickEditorPanel.BorderStyle = BorderStyle.FixedSingle;
        designQuickEditorPanel.Controls.Add(designQuickEditorTitle);
        designQuickEditorPanel.Controls.Add(designEditLabel0);
        designQuickEditorPanel.Controls.Add(item);
        designQuickEditorPanel.Controls.Add(designEditLabel1);
        designQuickEditorPanel.Controls.Add(price);
        designQuickEditorPanel.Controls.Add(designEditLabel2);
        designQuickEditorPanel.Controls.Add(calories);
        designQuickEditorPanel.Controls.Add(designEditLabel3);
        designQuickEditorPanel.Controls.Add(restockButton);
        designQuickEditorPanel.Controls.Add(stock);
        designQuickEditorPanel.Controls.Add(designEditLabel4);
        designQuickEditorPanel.Controls.Add(low);
        designQuickEditorPanel.Location = new Point(775, 394);
        designQuickEditorPanel.Name = "designQuickEditorPanel";
        designQuickEditorPanel.Size = new Size(381, 276);
        designQuickEditorPanel.TabIndex = 6;
        // 
        // designQuickEditorTitle
        // 
        designQuickEditorTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designQuickEditorTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designQuickEditorTitle.Location = new Point(16, 8);
        designQuickEditorTitle.Name = "designQuickEditorTitle";
        designQuickEditorTitle.Size = new Size(189, 30);
        designQuickEditorTitle.TabIndex = 0;
        designQuickEditorTitle.Text = "Quick Item Editor";
        designQuickEditorTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designEditLabel0
        // 
        designEditLabel0.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designEditLabel0.ForeColor = Color.FromArgb(110, 115, 122);
        designEditLabel0.Location = new Point(16, 42);
        designEditLabel0.Name = "designEditLabel0";
        designEditLabel0.Size = new Size(155, 14);
        designEditLabel0.TabIndex = 1;
        designEditLabel0.Text = "Item name";
        designEditLabel0.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // item
        // 
        item.BackColor = Color.White;
        item.Font = new Font("Segoe UI", 9F);
        item.ForeColor = Color.FromArgb(48, 53, 60);
        item.Location = new Point(16, 59);
        item.Name = "item";
        item.PlaceholderText = "Adobosilog";
        item.Size = new Size(355, 23);
        item.TabIndex = 2;
        item.Text = "Adobosilog";
        // 
        // designEditLabel1
        // 
        designEditLabel1.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designEditLabel1.ForeColor = Color.FromArgb(110, 115, 122);
        designEditLabel1.Location = new Point(16, 85);
        designEditLabel1.Name = "designEditLabel1";
        designEditLabel1.Size = new Size(155, 14);
        designEditLabel1.TabIndex = 3;
        designEditLabel1.Text = "Price (₱)";
        designEditLabel1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // price
        // 
        price.BackColor = Color.White;
        price.DecimalPlaces = 2;
        price.Font = new Font("Segoe UI", 9F);
        price.ForeColor = Color.FromArgb(48, 53, 60);
        price.Location = new Point(16, 102);
        price.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        price.Name = "price";
        price.Size = new Size(355, 23);
        price.TabIndex = 4;
        price.Value = new decimal(new int[] { 8000, 0, 0, 131072 });
        // 
        // designEditLabel2
        // 
        designEditLabel2.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designEditLabel2.ForeColor = Color.FromArgb(110, 115, 122);
        designEditLabel2.Location = new Point(16, 128);
        designEditLabel2.Name = "designEditLabel2";
        designEditLabel2.Size = new Size(155, 14);
        designEditLabel2.TabIndex = 5;
        designEditLabel2.Text = "Calories (kcal)";
        designEditLabel2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // calories
        // 
        calories.BackColor = Color.White;
        calories.Font = new Font("Segoe UI", 9F);
        calories.ForeColor = Color.FromArgb(48, 53, 60);
        calories.Location = new Point(16, 145);
        calories.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        calories.Name = "calories";
        calories.Size = new Size(355, 23);
        calories.TabIndex = 6;
        calories.Value = new decimal(new int[] { 580, 0, 0, 0 });
        // 
        // designEditLabel3
        // 
        designEditLabel3.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designEditLabel3.ForeColor = Color.FromArgb(110, 115, 122);
        designEditLabel3.Location = new Point(16, 171);
        designEditLabel3.Name = "designEditLabel3";
        designEditLabel3.Size = new Size(155, 14);
        designEditLabel3.TabIndex = 7;
        designEditLabel3.Text = "Stock quantity";
        designEditLabel3.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // restockButton
        // 
        restockButton.BackColor = Color.FromArgb(239, 124, 39);
        restockButton.FlatStyle = FlatStyle.Flat;
        restockButton.ForeColor = Color.White;
        restockButton.Location = new Point(263, 8);
        restockButton.Name = "restockButton";
        restockButton.Size = new Size(108, 30);
        restockButton.TabIndex = 11;
        restockButton.Text = "+ Restock selected";
        restockButton.UseVisualStyleBackColor = false;
        // 
        // stock
        // 
        stock.BackColor = Color.White;
        stock.Font = new Font("Segoe UI", 9F);
        stock.ForeColor = Color.FromArgb(48, 53, 60);
        stock.Location = new Point(16, 188);
        stock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        stock.Name = "stock";
        stock.Size = new Size(355, 23);
        stock.TabIndex = 8;
        stock.Value = new decimal(new int[] { 14, 0, 0, 0 });
        // 
        // designEditLabel4
        // 
        designEditLabel4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        designEditLabel4.ForeColor = Color.FromArgb(110, 115, 122);
        designEditLabel4.Location = new Point(16, 214);
        designEditLabel4.Name = "designEditLabel4";
        designEditLabel4.Size = new Size(155, 14);
        designEditLabel4.TabIndex = 9;
        designEditLabel4.Text = "Low stock threshold";
        designEditLabel4.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // low
        // 
        low.BackColor = Color.White;
        low.Font = new Font("Segoe UI", 9F);
        low.ForeColor = Color.FromArgb(48, 53, 60);
        low.Location = new Point(16, 231);
        low.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        low.Name = "low";
        low.Size = new Size(355, 23);
        low.TabIndex = 10;
        low.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(370, 40);
        designPageTitle.TabIndex = 7;
        designPageTitle.Text = "Inventory Management";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminInventoryManagement
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designInventoryMetric0Card);
        Controls.Add(designInventoryMetric1Card);
        Controls.Add(designInventoryMetric2Card);
        Controls.Add(designInventoryFilter);
        Controls.Add(designInventoryPanel);
        Controls.Add(designStockAlertsPanel);
        Controls.Add(designPageTitle);
        Controls.Add(designQuickEditorPanel);
        Name = "AdminInventoryManagement";
        Size = new Size(1170, 690);
        designInventoryMetric0Card.ResumeLayout(false);
        designInventoryMetric1Card.ResumeLayout(false);
        designInventoryMetric2Card.ResumeLayout(false);
        designInventoryFilter.ResumeLayout(false);
        designInventoryFilter.PerformLayout();
        designInventoryPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        designStockAlertsPanel.ResumeLayout(false);
        designQuickEditorPanel.ResumeLayout(false);
        designQuickEditorPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)price).EndInit();
        ((System.ComponentModel.ISupportInitialize)calories).EndInit();
        ((System.ComponentModel.ISupportInitialize)stock).EndInit();
        ((System.ComponentModel.ISupportInitialize)low).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designInventoryMetric0Card;
    private System.Windows.Forms.Label designInventoryMetric0Caption;
    private System.Windows.Forms.Label countItems;
    private System.Windows.Forms.Panel designInventoryMetric1Card;
    private System.Windows.Forms.Label designInventoryMetric1Caption;
    private System.Windows.Forms.Label countLow;
    private System.Windows.Forms.Panel designInventoryMetric2Card;
    private System.Windows.Forms.Label designInventoryMetric2Caption;
    private System.Windows.Forms.Label countSold;
    private System.Windows.Forms.Panel designInventoryFilter;
    private System.Windows.Forms.Label designSearchCaption;
    private System.Windows.Forms.TextBox search;
    private System.Windows.Forms.ComboBox stockFilter;
    private System.Windows.Forms.Button addButton;
    private System.Windows.Forms.Panel designInventoryPanel;
    private System.Windows.Forms.Label designInventoryTitle;
    private DataGridViewTextBoxColumn colItemID;
    private DataGridViewTextBoxColumn colItem;
    private DataGridViewTextBoxColumn colCalories;
    private DataGridViewTextBoxColumn colPrice;
    private DataGridViewTextBoxColumn colStock;
    private DataGridViewTextBoxColumn colThreshold;
    private DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Button restockButton;
    private System.Windows.Forms.Panel designStockAlertsPanel;
    private System.Windows.Forms.Label designStockAlertsTitle;
    private System.Windows.Forms.Label alertText;
    private System.Windows.Forms.Panel designQuickEditorPanel;
    private System.Windows.Forms.Label designQuickEditorTitle;
    private System.Windows.Forms.Label designEditLabel0;
    private System.Windows.Forms.TextBox item;
    private System.Windows.Forms.Label designEditLabel1;
    private System.Windows.Forms.NumericUpDown price;
    private System.Windows.Forms.Label designEditLabel2;
    private System.Windows.Forms.NumericUpDown calories;
    private System.Windows.Forms.Label designEditLabel3;
    private System.Windows.Forms.NumericUpDown stock;
    private System.Windows.Forms.Label designEditLabel4;
    private System.Windows.Forms.NumericUpDown low;
    private System.Windows.Forms.Label designPageTitle;
    private System.Windows.Forms.Panel inventoryMetricAccent0;
    private System.Windows.Forms.Panel inventoryMetricRule0;
    private System.Windows.Forms.Panel inventoryMetricAccent1;
    private System.Windows.Forms.Panel inventoryMetricRule1;
    private System.Windows.Forms.Panel inventoryMetricAccent2;
    private System.Windows.Forms.Panel inventoryMetricRule2;
}
