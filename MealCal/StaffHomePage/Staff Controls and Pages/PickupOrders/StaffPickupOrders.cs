using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class StaffPickupOrders : UserControl
{
    private DataTable allOrders = new();

    // Initializes order and item grids, filters and order-status actions.
    public StaffPickupOrders()
    {
        InitializeComponent();
        ManagementUi.PrepareDataGrid(orders, ManagementUi.IsDesigner);
        ManagementUi.PrepareDataGrid(items, ManagementUi.IsDesigner);
        if (ManagementUi.IsDesigner) return;
        // Bind the Designer columns to the SQL query aliases at runtime.
        ordersColOrderID.DataPropertyName = "Order #";
        ordersColDate.DataPropertyName = "Date";
        ordersColUserID.DataPropertyName = "User #";
        ordersColStudent.DataPropertyName = "Student";
        ordersColAccount.DataPropertyName = "Account";
        ordersColPickUp.DataPropertyName = "Pick-Up";
        ordersColLines.DataPropertyName = "Lines";
        ordersColItems.DataPropertyName = "Items";
        ordersColTotal.DataPropertyName = "Total";
        ordersColCalories.DataPropertyName = "Calories";
        ordersColStatus.DataPropertyName = "Status";
        itemsColItem.DataPropertyName = "Item";
        itemsColQty.DataPropertyName = "Qty";
        itemsColCalories.DataPropertyName = "Calories";
        itemsColPrice.DataPropertyName = "Price";
        itemsColTotal.DataPropertyName = "Total";
        filter.Items.AddRange(new object[] { "All Orders", "Pending", "Preparing", "Ready", "Completed", "Cancelled" });
        filter.SelectedIndex = 0;
        refreshButton.Click += (_, _) => RefreshOrders();
        prepareButton.Click += (_, _) => UpdateStatus("Preparing");
        readyButton.Click += (_, _) => UpdateStatus("Ready");
        completeButton.Click += (_, _) => UpdateStatus("Completed");
        cancelButton.Click += (_, _) => UpdateStatus("Cancelled");
        ManagementUi.ConfigureStatusFormatting(orders);
        ManagementUi.ConfigureStatusFormatting(items);
        orders.SelectionChanged += (_, _) => LoadSelectedItems();
        filter.SelectedIndexChanged += (_, _) => ApplyFilter();
        search.TextChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshOrders();
    }

    // Queries pickup orders and updates the grid and status counts.
    private void RefreshOrders()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var adapter = new SqlDataAdapter(@"SELECT o.order_id AS [Order #],o.order_date AS [Date],o.user_id AS [User #],COALESCE(u.full_name,o.customer_name) AS [Student],COALESCE(u.email,o.customer_email,'') AS [Account],o.pickup_time AS [Pick-Up],COUNT(i.order_item_id) AS [Lines],SUM(i.quantity) AS [Items],SUM(i.quantity*i.unit_price) AS [Total],SUM(i.quantity*i.calories) AS [Calories],o.order_status AS [Status]
FROM dbo.PickupOrders o LEFT JOIN dbo.Users u ON u.user_id=o.user_id LEFT JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
GROUP BY o.order_id,o.order_date,o.user_id,u.full_name,o.customer_name,u.email,o.customer_email,o.pickup_time,o.order_status ORDER BY CASE o.order_status WHEN 'Pending' THEN 0 WHEN 'Preparing' THEN 1 WHEN 'Ready' THEN 2 ELSE 3 END,o.order_date DESC", c);
            allOrders = new DataTable(); adapter.Fill(allOrders); ManagementUi.BindDataGrid(orders, allOrders);
            orderCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Pending").ToString();
            preparingCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Preparing").ToString();
            readyCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Ready").ToString();
            completedCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Completed" && Convert.ToDateTime(r["Date"]).Date == DateTime.Today).ToString();
            ApplyFilter(); LoadSelectedItems();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    // Filters the loaded records according to the search and selected filter controls.
    private void ApplyFilter()
    {
        if (allOrders.Columns.Count == 0) return;
        var clauses = new List<string>();
        if (filter.SelectedItem?.ToString() is string status && status != "All Orders") clauses.Add($"[Status] = '{status}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Student] LIKE '%{term}%' OR [Account] LIKE '%{term}%' OR CONVERT([Order #], 'System.String') LIKE '%{term}%'"); }
        allOrders.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(c => $"({c})"));
    }

    // Loads the food items for the selected order.
    private void LoadSelectedItems()
    {
        if (orders.CurrentRow?.Cells[ordersColOrderID.Index].Value is not object orderId) return;
        selectedInfo.Text = $"Order #{orderId}  ·  {orders.CurrentRow.Cells[ordersColStudent.Index].Value}\r\n{orders.CurrentRow.Cells[ordersColAccount.Index].Value}";
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var adapter = new SqlDataAdapter("SELECT item_name AS [Item],quantity AS [Qty],calories AS [Calories],unit_price AS [Price],quantity*unit_price AS [Total] FROM dbo.PickupOrderItems WHERE order_id=@order", c);
            adapter.SelectCommand!.Parameters.AddWithValue("@order", orderId); var table = new DataTable(); adapter.Fill(table); ManagementUi.BindDataGrid(items, table);
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    // Changes an allowed order status and updates stock or points when required.
    private void UpdateStatus(string newStatus)
    {
        if (orders.CurrentRow?.Cells[ordersColOrderID.Index].Value is not object orderId) { MessageBox.Show(this, "Select an order first.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            string oldStatus;
            using (var read = new SqlCommand("SELECT order_status FROM dbo.PickupOrders WITH (UPDLOCK,HOLDLOCK) WHERE order_id=@id", c, tx)) { read.Parameters.AddWithValue("@id", orderId); oldStatus = Convert.ToString(read.ExecuteScalar()) ?? "Pending"; }
            if (oldStatus == "Completed" && newStatus != "Completed") throw new InvalidOperationException("Completed hand-offs cannot be changed.");
            if (oldStatus == "Cancelled" && newStatus != "Cancelled")
            {
                using var restore = new SqlCommand("SELECT menu_item_id,quantity FROM dbo.PickupOrderItems WHERE order_id=@id AND menu_item_id IS NOT NULL", c, tx); restore.Parameters.AddWithValue("@id", orderId);
                using var r = restore.ExecuteReader(); var stockItems = new List<(int Id, int Qty)>(); while (r.Read()) stockItems.Add((r.GetInt32(0), r.GetInt32(1))); r.Close();
                foreach (var item in stockItems) { using (var update = new SqlCommand("UPDATE dbo.Inventory SET stock_quantity=stock_quantity-@qty WHERE menu_item_id=@id AND stock_quantity>=@qty", c, tx)) { update.Parameters.AddWithValue("@qty", item.Qty); update.Parameters.AddWithValue("@id", item.Id); if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("There is not enough stock to reopen this cancelled order."); } using (var availability = new SqlCommand("UPDATE dbo.MenuItems SET availability=CASE WHEN (SELECT stock_quantity FROM dbo.Inventory WHERE menu_item_id=@id)=0 THEN 'Sold Out' ELSE 'Available' END WHERE menu_item_id=@id", c, tx)) { availability.Parameters.AddWithValue("@id", item.Id); availability.ExecuteNonQuery(); } }
            }
            if (oldStatus != "Cancelled" && newStatus == "Cancelled")
            {
                using var getItems = new SqlCommand("SELECT menu_item_id,quantity FROM dbo.PickupOrderItems WHERE order_id=@id AND menu_item_id IS NOT NULL", c, tx); getItems.Parameters.AddWithValue("@id", orderId);
                using var r = getItems.ExecuteReader(); var stockItems = new List<(int Id, int Qty)>(); while (r.Read()) stockItems.Add((r.GetInt32(0), r.GetInt32(1))); r.Close();
                foreach (var item in stockItems) { using (var update = new SqlCommand("UPDATE dbo.Inventory SET stock_quantity=stock_quantity+@qty WHERE menu_item_id=@id", c, tx)) { update.Parameters.AddWithValue("@qty", item.Qty); update.Parameters.AddWithValue("@id", item.Id); update.ExecuteNonQuery(); } using (var availability = new SqlCommand("UPDATE dbo.MenuItems SET availability='Available' WHERE menu_item_id=@id", c, tx)) { availability.Parameters.AddWithValue("@id", item.Id); availability.ExecuteNonQuery(); } }
            }
            using (var updateOrder = new SqlCommand("UPDATE dbo.PickupOrders SET order_status=@status WHERE order_id=@id; UPDATE dbo.Sales SET payment_status=CASE WHEN @status='Completed' THEN 'Paid' WHEN @status='Cancelled' THEN 'Cancelled' ELSE 'Pending' END WHERE order_id=@id", c, tx)) { updateOrder.Parameters.AddWithValue("@status", newStatus); updateOrder.Parameters.AddWithValue("@id", orderId); updateOrder.ExecuteNonQuery(); }
            if (newStatus == "Completed") Database.AwardPickupPoints(c,tx,Convert.ToInt32(orderId));
            tx.Commit(); RefreshOrders();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    // Reserved click handler for the pickup items heading.
    private void designPickupItemsTitle_Click(object sender, EventArgs e)
    {

    }
}

