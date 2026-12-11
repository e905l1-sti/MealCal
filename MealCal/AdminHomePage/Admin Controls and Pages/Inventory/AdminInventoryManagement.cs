using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminInventoryManagement : UserControl
{
    private int? selectedId;
    private DataTable allItems = new();
    // Initializes inventory controls, category filters and action buttons.
    public AdminInventoryManagement()
    {
        InitializeComponent();
        ManagementUi.PrepareDataGrid(grid, ManagementUi.IsDesigner);
        if (ManagementUi.IsDesigner) return;
        // Bind the Designer columns to the SQL query aliases at runtime.
        colItemID.DataPropertyName = "Item #";
        colItem.DataPropertyName = "Item";
        colCalories.DataPropertyName = "Calories";
        colPrice.DataPropertyName = "Price";
        colStock.DataPropertyName = "Stock";
        colThreshold.DataPropertyName = "Threshold";
        colStatus.DataPropertyName = "Status";
        ManagementUi.ConfigureStatusFormatting(grid);
        stockFilter.Items.AddRange(new object[] { "All stock statuses", "In Stock", "Low Stock", "Sold Out" });
        stockFilter.SelectedIndex = 0;
        addButton.Click += (_, _) => { selectedId = null; ClearEditor(); item.Focus(); };
        saveButton.Click += (_, _) => SaveItem();
        deleteButton.Click += (_, _) => DeleteItem();
        restockButton.Click += (_, _) => RestockSelected();
        grid.SelectionChanged += (_, _) => SelectItem();
        search.TextChanged += (_, _) => ApplyFilter();
        stockFilter.SelectedIndexChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshItems();
    }

    // Loads menu and inventory records and refreshes the item grid.
    private void RefreshItems()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT m.menu_item_id AS [Item #],m.item_name AS [Item],m.calories AS [Calories],m.price AS [Price],COALESCE(i.stock_quantity,0) AS [Stock],COALESCE(i.low_stock_level,5) AS [Threshold],CASE WHEN COALESCE(i.stock_quantity,0)=0 THEN 'Sold Out' WHEN COALESCE(i.stock_quantity,0)<=COALESCE(i.low_stock_level,5) THEN 'Low Stock' ELSE 'In Stock' END AS [Status] FROM dbo.MenuItems m LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id ORDER BY m.item_name", c);
            allItems = new DataTable(); a.Fill(allItems); ManagementUi.BindDataGrid(grid, allItems);
            countItems.Text = allItems.Rows.Count.ToString(); countLow.Text = allItems.AsEnumerable().Count(r => Convert.ToInt32(r["Stock"]) > 0 && Convert.ToInt32(r["Stock"]) <= Convert.ToInt32(r["Threshold"])).ToString(); countSold.Text = allItems.AsEnumerable().Count(r => Convert.ToInt32(r["Stock"]) == 0).ToString();
            alertText.Text = $"Sold out: {countSold.Text}\r\n\r\nBelow threshold: {countLow.Text}\r\n\r\nItems at or below their low-stock level appear here.";
            ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Filters the loaded records according to the search and selected filter controls.
    private void ApplyFilter()
    {
        if (allItems.Columns.Count == 0) return;
        var clauses = new List<string>();
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Item] LIKE '%{term}%' OR CONVERT([Item #], 'System.String') LIKE '%{term}%'"); }
        if (stockFilter.SelectedItem?.ToString() is string filter && filter != "All stock statuses") clauses.Add($"[Status] = '{filter}'");
        allItems.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(c => $"({c})"));
    }
    // Copies the selected inventory record into the editing controls.
    private void SelectItem()
    {
        if (grid.CurrentRow?.Cells[colItemID.Index].Value is null) return;
        selectedId = Convert.ToInt32(grid.CurrentRow.Cells[colItemID.Index].Value); item.Text = Convert.ToString(grid.CurrentRow.Cells[colItem.Index].Value); price.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells[colPrice.Index].Value), out var p) ? Math.Clamp(p, 0, price.Maximum) : 0; calories.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells[colCalories.Index].Value), out var cal) ? Math.Clamp(cal, 0, calories.Maximum) : 0; stock.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells[colStock.Index].Value), out var s) ? Math.Clamp(s, 0, stock.Maximum) : 0; low.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells[colThreshold.Index].Value), out var l) ? Math.Clamp(l, 0, low.Maximum) : 0;
    }
    // Clears inventory inputs and restores their default values.
    private void ClearEditor() { item.Clear(); price.Value = 0; calories.Value = 0; stock.Value = 0; low.Value = 5; }
    // Increases stock for the selected item and refreshes the inventory data.
    private void RestockSelected()
    {
        if (selectedId is null) { MessageBox.Show(this, "Select an item to restock.", "MealCal"); return; }
        stock.Value = Math.Min(stock.Maximum, stock.Value + 10); SaveItem();
    }
    // Validates and saves menu item and stock data using a transaction.
    private void SaveItem()
    {
        if (string.IsNullOrWhiteSpace(item.Text)) { MessageBox.Show(this, "Enter an item name.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            if (selectedId.HasValue)
            {
                using var update = new SqlCommand("UPDATE dbo.MenuItems SET item_name=@name,price=@price,calories=@cal,availability=@availability WHERE menu_item_id=@id", c, tx);
                update.Parameters.AddWithValue("@id", selectedId.Value); update.Parameters.AddWithValue("@name", item.Text.Trim()); update.Parameters.AddWithValue("@price", price.Value); update.Parameters.AddWithValue("@cal", calories.Value); update.Parameters.AddWithValue("@availability", stock.Value == 0 ? "Sold Out" : "Available"); update.ExecuteNonQuery();
                Database.SaveInventory(c, tx, selectedId.Value, decimal.ToInt32(stock.Value), decimal.ToInt32(low.Value));
            }
            else
            {
                using var insert = new SqlCommand("DECLARE @newId INT; SELECT @newId=ISNULL(MAX(menu_item_id),0)+1 FROM dbo.MenuItems WITH (UPDLOCK,HOLDLOCK); INSERT dbo.MenuItems(menu_item_id,item_name,price,calories,availability) OUTPUT INSERTED.menu_item_id VALUES(@newId,@name,@price,@cal,@availability);", c, tx);
                insert.Parameters.AddWithValue("@name", item.Text.Trim()); insert.Parameters.AddWithValue("@price", price.Value); insert.Parameters.AddWithValue("@cal", calories.Value); insert.Parameters.AddWithValue("@availability", stock.Value == 0 ? "Sold Out" : "Available"); int menuId = Convert.ToInt32(insert.ExecuteScalar());
                Database.SaveInventory(c, tx, menuId, decimal.ToInt32(stock.Value), decimal.ToInt32(low.Value));
            }
            tx.Commit(); selectedId = null; ClearEditor(); RefreshItems();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Confirms deletion of the selected menu and inventory item.
    private void DeleteItem()
    {
        if (!selectedId.HasValue) return;
        if (MessageBox.Show(this, "Delete this menu item and its stock record?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var cmd = new SqlCommand("DELETE dbo.Inventory WHERE menu_item_id=@id; DELETE dbo.MenuItems WHERE menu_item_id=@id", c, tx)) { cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); } tx.Commit(); selectedId = null; ClearEditor(); RefreshItems(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

