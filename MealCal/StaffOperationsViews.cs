using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed class PickupOrdersView : UserControl
{
    private readonly DataGridView orders = ManagementUi.Grid();
    private readonly DataGridView items = ManagementUi.Grid();
    private readonly TextBox search = ManagementUi.Input("Search order ID or student");
    private readonly ComboBox filter = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label selectedInfo = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ManagementUi.Ink };
    private readonly Label orderCount = new();
    private readonly Label preparingCount = new();
    private readonly Label readyCount = new();
    private readonly Label completedCount = new();
    private readonly Action<string>? navigate;
    private DataTable allOrders = new();

    public PickupOrdersView(Action<string>? navigate = null)
    {
        this.navigate = navigate; BackColor = ManagementUi.Canvas;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 12, 18, 14), ColumnCount = 1, RowCount = 6 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("Student Pick-Up Orders"); title.Location = new Point(2, 0); header.Controls.Add(title);
        header.Controls.Add(new Label { Text = "Review incoming orders, prepare items, and verify student hand-offs.", AutoSize = true, Location = new Point(4, 42), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(navigate is null ? new Panel() : ManagementUi.StaffTabs("Pick-Up Orders", navigate), 0, 1);
        var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = ManagementUi.Canvas };
        for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        metrics.Controls.Add(ManagementUi.Metric("Pending orders", orderCount, Color.FromArgb(56, 119, 190)), 0, 0);
        metrics.Controls.Add(ManagementUi.Metric("Preparing", preparingCount, Color.FromArgb(190, 133, 18)), 1, 0);
        metrics.Controls.Add(ManagementUi.Metric("Ready for pick-up", readyCount, Color.FromArgb(45, 145, 92)), 2, 0);
        metrics.Controls.Add(ManagementUi.Metric("Completed today", completedCount, ManagementUi.Accent), 3, 0);
        layout.Controls.Add(metrics, 0, 2);
        var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 8, 8, 4), WrapContents = false };
        filters.Controls.Add(new Label { Text = "Pick-Up Order Queue", Width = 190, Height = 32, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ManagementUi.Ink });
        filter.Items.AddRange(new object[] { "All Orders", "Pending", "Preparing", "Ready", "Completed", "Cancelled" }); filter.SelectedIndex = 0;
        filters.Controls.Add(filter); filters.Controls.Add(search); var refresh = ManagementUi.Action("Refresh"); refresh.Width = 100; refresh.Click += (_, _) => RefreshOrders(); filters.Controls.Add(refresh);
        layout.Controls.Add(filters, 0, 3);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, BorderStyle = BorderStyle.None };
        ManagementUi.ConfigureSplit(split, 0.62);
        var queue = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) }; queue.Controls.Add(orders); split.Panel1.Controls.Add(queue);
        var detail = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), ColumnCount = 1, RowCount = 5 };
        detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 30)); detail.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); detail.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        detail.Controls.Add(new Label { Text = "Order Details", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0);
        detail.Controls.Add(selectedInfo, 0, 1);
        detail.Controls.Add(new Label { Text = "ITEM BREAKDOWN", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }, 0, 2);
        detail.Controls.Add(items, 0, 3);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, Padding = new Padding(0, 8, 0, 0) };
        AddStatusButton(actions, "Preparing", "Preparing"); AddStatusButton(actions, "Ready for Pick-Up", "Ready"); AddStatusButton(actions, "Complete Hand-Off", "Completed");
        var cancel = ManagementUi.Action("Cancel Order"); cancel.Width = 130; cancel.BackColor = Color.FromArgb(255, 235, 233); cancel.ForeColor = Color.Firebrick; cancel.Click += (_, _) => UpdateStatus("Cancelled"); actions.Controls.Add(cancel);
        detail.Controls.Add(actions, 0, 4); split.Panel2.Controls.Add(detail); layout.Controls.Add(split, 0, 4);
        layout.Controls.Add(new Label { Text = "Orders are connected to the account used at checkout. Select an order to view its items and update status.", Dock = DockStyle.Fill, ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleLeft }, 0, 5);
        Controls.Add(layout);
        orders.SelectionChanged += (_, _) => LoadSelectedItems(); filter.SelectedIndexChanged += (_, _) => ApplyFilter(); search.TextChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshOrders();
    }

    private void AddStatusButton(FlowLayoutPanel parent, string label, string value)
    {
        var button = ManagementUi.Action(label); button.Width = label.Length > 15 ? 158 : 112; button.Click += (_, _) => UpdateStatus(value); parent.Controls.Add(button);
    }

    private void RefreshOrders()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var adapter = new SqlDataAdapter(@"SELECT o.order_id AS [Order #],o.order_date AS [Date],o.user_id AS [User #],COALESCE(u.full_name,o.customer_name) AS [Student],COALESCE(u.email,o.customer_email,'') AS [Account],o.pickup_time AS [Pick-Up],COUNT(i.order_item_id) AS [Lines],SUM(i.quantity) AS [Items],SUM(i.quantity*i.unit_price) AS [Total],SUM(i.quantity*i.calories) AS [Calories],o.order_status AS [Status]
FROM dbo.PickupOrders o LEFT JOIN dbo.Users u ON u.user_id=o.user_id LEFT JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
GROUP BY o.order_id,o.order_date,o.user_id,u.full_name,o.customer_name,u.email,o.customer_email,o.pickup_time,o.order_status ORDER BY CASE o.order_status WHEN 'Pending' THEN 0 WHEN 'Preparing' THEN 1 WHEN 'Ready' THEN 2 ELSE 3 END,o.order_date DESC", c);
            allOrders = new DataTable(); adapter.Fill(allOrders); orders.DataSource = allOrders;
            orderCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Pending").ToString();
            preparingCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Preparing").ToString();
            readyCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Ready").ToString();
            completedCount.Text = allOrders.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Completed" && Convert.ToDateTime(r["Date"]).Date == DateTime.Today).ToString();
            ApplyFilter(); LoadSelectedItems();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    private void ApplyFilter()
    {
        if (allOrders.Columns.Count == 0) return;
        var clauses = new List<string>();
        if (filter.SelectedItem?.ToString() is string status && status != "All Orders") clauses.Add($"[Status] = '{status}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Student] LIKE '%{term}%' OR [Account] LIKE '%{term}%' OR CONVERT([Order #], 'System.String') LIKE '%{term}%'"); }
        allOrders.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(c => $"({c})"));
    }

    private void LoadSelectedItems()
    {
        if (orders.CurrentRow?.Cells["Order #"].Value is not object orderId) return;
        selectedInfo.Text = $"Order #{orderId}  ·  {orders.CurrentRow.Cells["Student"].Value}\r\n{orders.CurrentRow.Cells["Account"].Value}";
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var adapter = new SqlDataAdapter("SELECT item_name AS [Item],quantity AS [Qty],calories AS [Calories],unit_price AS [Price],quantity*unit_price AS [Total] FROM dbo.PickupOrderItems WHERE order_id=@order", c);
            adapter.SelectCommand!.Parameters.AddWithValue("@order", orderId); var table = new DataTable(); adapter.Fill(table); items.DataSource = table;
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    private void UpdateStatus(string newStatus)
    {
        if (orders.CurrentRow?.Cells["Order #"].Value is not object orderId) { MessageBox.Show(this, "Select an order first.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            string oldStatus;
            using (var read = new SqlCommand("SELECT order_status FROM dbo.PickupOrders WHERE order_id=@id", c, tx)) { read.Parameters.AddWithValue("@id", orderId); oldStatus = Convert.ToString(read.ExecuteScalar()) ?? "Pending"; }
            if (oldStatus == "Completed" && newStatus == "Cancelled") throw new InvalidOperationException("Completed hand-offs cannot be cancelled.");
            if (oldStatus == "Cancelled" && newStatus != "Cancelled")
            {
                using var restore = new SqlCommand("SELECT menu_item_id,quantity FROM dbo.PickupOrderItems WHERE order_id=@id AND menu_item_id IS NOT NULL", c, tx); restore.Parameters.AddWithValue("@id", orderId);
                using var r = restore.ExecuteReader(); var stockItems = new List<(int Id,int Qty)>(); while (r.Read()) stockItems.Add((r.GetInt32(0),r.GetInt32(1))); r.Close();
                foreach (var item in stockItems) { using (var update = new SqlCommand("UPDATE dbo.Inventory SET stock_quantity=stock_quantity-@qty WHERE menu_item_id=@id AND stock_quantity>=@qty", c, tx)) { update.Parameters.AddWithValue("@qty", item.Qty); update.Parameters.AddWithValue("@id", item.Id); if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("There is not enough stock to reopen this cancelled order."); } using (var availability = new SqlCommand("UPDATE dbo.MenuItems SET availability=CASE WHEN (SELECT stock_quantity FROM dbo.Inventory WHERE menu_item_id=@id)=0 THEN 'Sold Out' ELSE 'Available' END WHERE menu_item_id=@id", c, tx)) { availability.Parameters.AddWithValue("@id", item.Id); availability.ExecuteNonQuery(); } }
            }
            if (oldStatus != "Cancelled" && newStatus == "Cancelled")
            {
                using var getItems = new SqlCommand("SELECT menu_item_id,quantity FROM dbo.PickupOrderItems WHERE order_id=@id AND menu_item_id IS NOT NULL", c, tx); getItems.Parameters.AddWithValue("@id", orderId);
                using var r = getItems.ExecuteReader(); var stockItems = new List<(int Id,int Qty)>(); while (r.Read()) stockItems.Add((r.GetInt32(0),r.GetInt32(1))); r.Close();
                foreach (var item in stockItems) { using (var update = new SqlCommand("UPDATE dbo.Inventory SET stock_quantity=stock_quantity+@qty WHERE menu_item_id=@id", c, tx)) { update.Parameters.AddWithValue("@qty", item.Qty); update.Parameters.AddWithValue("@id", item.Id); update.ExecuteNonQuery(); } using (var availability = new SqlCommand("UPDATE dbo.MenuItems SET availability='Available' WHERE menu_item_id=@id", c, tx)) { availability.Parameters.AddWithValue("@id", item.Id); availability.ExecuteNonQuery(); } }
            }
            using (var updateOrder = new SqlCommand("UPDATE dbo.PickupOrders SET order_status=@status WHERE order_id=@id; UPDATE dbo.Sales SET payment_status=CASE WHEN @status='Completed' THEN 'Paid' WHEN @status='Cancelled' THEN 'Cancelled' ELSE 'Pending' END WHERE order_id=@id", c, tx)) { updateOrder.Parameters.AddWithValue("@status", newStatus); updateOrder.Parameters.AddWithValue("@id", orderId); updateOrder.ExecuteNonQuery(); }
            tx.Commit(); RefreshOrders();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class StaffSettingsView : UserControl
{
    private readonly Action<string> navigate;
    private readonly TextBox fullName = ManagementUi.Input("Staff name");
    private readonly TextBox email = ManagementUi.Input("Email / contact");
    private readonly TextBox currentPassword = ManagementUi.Input("Current password");
    private readonly TextBox newPassword = ManagementUi.Input("New password");
    private readonly TextBox confirmPassword = ManagementUi.Input("Confirm password");
    private readonly NumericUpDown threshold = new() { Minimum = 0, Maximum = 1000, Width = 120 };
    private readonly NumericUpDown prepMinutes = new() { Minimum = 1, Maximum = 240, Width = 120 };
    private readonly CheckBox lowAlert = new() { Text = "Enable low stock alerts", AutoSize = true };
    private readonly CheckBox soldAlert = new() { Text = "Automatically mark items sold out at 0 stock", AutoSize = true };
    private readonly CheckBox feedbackAlert = new() { Text = "Notify on new student feedback", AutoSize = true };
    private readonly CheckBox orderAlert = new() { Text = "Notify on new pick-up orders", AutoSize = true };

    public StaffSettingsView(Action<string> navigate)
    {
        this.navigate = navigate; BackColor = ManagementUi.Canvas;
        currentPassword.UseSystemPasswordChar = newPassword.UseSystemPasswordChar = confirmPassword.UseSystemPasswordChar = true;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 12, 18, 14), ColumnCount = 1, RowCount = 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("Settings"); title.Location = new Point(2, 0); header.Controls.Add(title); header.Controls.Add(new Label { Text = "Manage your staff account, inventory alerts, and pick-up preferences.", AutoSize = true, Location = new Point(4, 42), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(ManagementUi.StaffTabs("Settings", navigate), 0, 1);
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(0, 8, 0, 8) }; grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); grid.RowStyles.Add(new RowStyle(SizeType.Percent, 54)); grid.RowStyles.Add(new RowStyle(SizeType.Percent, 46));
        var profile = Card("Staff Profile & Account Details"); AddField(profile, "STAFF NAME", fullName, 24, 42, 300); AddField(profile, "EMAIL / CONTACT INFO", email, 24, 122, 300); AddField(profile, "ASSIGNED ROLE", new Label { Text = UserSession.RoleId == 2 ? "Canteen Staff" : "Account", AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = ManagementUi.Ink }, 350, 122, 180); grid.Controls.Add(profile, 0, 0);
        var inventory = Card("Inventory & Alert Preferences"); AddField(inventory, "LOW STOCK ALERT THRESHOLD", threshold, 22, 42, 140); inventory.Controls.Add(lowAlert); lowAlert.Location = new Point(22, 92); inventory.Controls.Add(soldAlert); soldAlert.Location = new Point(22, 124); inventory.Controls.Add(feedbackAlert); feedbackAlert.Location = new Point(22, 156); grid.Controls.Add(inventory, 1, 0);
        var security = Card("Change Password"); AddField(security, "CURRENT PASSWORD", currentPassword, 22, 42, 190); AddField(security, "NEW PASSWORD", newPassword, 230, 42, 190); AddField(security, "CONFIRM PASSWORD", confirmPassword, 22, 122, 190); security.Controls.Add(new Label { Text = "Leave password fields blank to keep your current password.", AutoSize = true, Location = new Point(230, 145), ForeColor = Color.Gray }); grid.Controls.Add(security, 0, 1);
        var operations = Card("Pick-Up & Operating Preferences"); AddField(operations, "PREPARATION TIME (MINUTES)", prepMinutes, 22, 42, 190); operations.Controls.Add(orderAlert); orderAlert.Location = new Point(22, 98); grid.Controls.Add(operations, 1, 1); layout.Controls.Add(grid, 0, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) }; var save = ManagementUi.Action("Save Changes"); save.Width = 150; save.Click += (_, _) => Save(); actions.Controls.Add(save); var reset = ManagementUi.Action("Reset to Default"); reset.Width = 150; reset.BackColor = Color.White; reset.ForeColor = ManagementUi.Ink; reset.Click += (_, _) => ResetDefaults(); actions.Controls.Add(reset); layout.Controls.Add(actions, 0, 3);
        layout.Controls.Add(new Label { Text = "Changes apply to this staff account and its workstation preferences.", Dock = DockStyle.Fill, ForeColor = Color.Gray }, 0, 4); Controls.Add(layout);
        Load += (_, _) => LoadPreferences();
    }

    private static Panel Card(string heading)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(5), Padding = new Padding(14), BorderStyle = BorderStyle.FixedSingle };
        panel.Controls.Add(new Label { Text = heading, Dock = DockStyle.Top, Height = 28, ForeColor = ManagementUi.Accent, Font = new Font("Segoe UI", 11, FontStyle.Bold) }); return panel;
    }
    private static void AddField(Control parent, string caption, Control input, int x, int y, int width)
    {
        parent.Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(x, y), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold) });
        input.Location = new Point(x, y + 22); input.Width = width; input.Height = 30; parent.Controls.Add(input);
    }
    private void LoadPreferences()
    {
        if (UserSession.UserId is null) return;
        fullName.Text = UserSession.FullName; email.Text = UserSession.Email;
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var init = new SqlCommand("IF NOT EXISTS(SELECT 1 FROM dbo.StaffPreferences WHERE user_id=@id) INSERT dbo.StaffPreferences(user_id) VALUES(@id); SELECT low_stock_threshold,low_stock_alerts,sold_out_alerts,feedback_alerts,order_alerts,preparation_minutes FROM dbo.StaffPreferences WHERE user_id=@id", c); init.Parameters.AddWithValue("@id", UserSession.UserId.Value);
            using var r = init.ExecuteReader(); if (r.Read()) { threshold.Value = Convert.ToDecimal(r[0]); lowAlert.Checked = Convert.ToBoolean(r[1]); soldAlert.Checked = Convert.ToBoolean(r[2]); feedbackAlert.Checked = Convert.ToBoolean(r[3]); orderAlert.Checked = Convert.ToBoolean(r[4]); prepMinutes.Value = Convert.ToDecimal(r[5]); }
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void Save()
    {
        if (UserSession.UserId is null) { MessageBox.Show(this, "Sign in again to update these settings.", "MealCal"); return; }
        if (string.IsNullOrWhiteSpace(fullName.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Name and email are required.", "MealCal"); return; }
        bool changePassword = currentPassword.Text.Length > 0 || newPassword.Text.Length > 0 || confirmPassword.Text.Length > 0;
        if (changePassword && (currentPassword.Text.Length == 0 || newPassword.Text.Length < 8 || newPassword.Text != confirmPassword.Text)) { MessageBox.Show(this, "Enter the current password and a matching new password of at least 8 characters.", "MealCal"); return; }
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            using (var update = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", c, tx)) { update.Parameters.AddWithValue("@name", fullName.Text.Trim()); update.Parameters.AddWithValue("@email", email.Text.Trim()); update.Parameters.AddWithValue("@id", UserSession.UserId.Value); update.ExecuteNonQuery(); }
            if (changePassword)
            {
                using var password = new SqlCommand("UPDATE dbo.Users SET password_hash=@new WHERE user_id=@id AND password_hash=@current", c, tx); password.Parameters.AddWithValue("@new", newPassword.Text); password.Parameters.AddWithValue("@id", UserSession.UserId.Value); password.Parameters.AddWithValue("@current", currentPassword.Text); if (password.ExecuteNonQuery() != 1) throw new InvalidOperationException("The current password is incorrect.");
            }
            using (var prefs = new SqlCommand("UPDATE dbo.StaffPreferences SET low_stock_threshold=@threshold,low_stock_alerts=@low,sold_out_alerts=@sold,feedback_alerts=@feedback,order_alerts=@orders,preparation_minutes=@prep WHERE user_id=@id", c, tx)) { prefs.Parameters.AddWithValue("@threshold", threshold.Value); prefs.Parameters.AddWithValue("@low", lowAlert.Checked); prefs.Parameters.AddWithValue("@sold", soldAlert.Checked); prefs.Parameters.AddWithValue("@feedback", feedbackAlert.Checked); prefs.Parameters.AddWithValue("@orders", orderAlert.Checked); prefs.Parameters.AddWithValue("@prep", prepMinutes.Value); prefs.Parameters.AddWithValue("@id", UserSession.UserId.Value); prefs.ExecuteNonQuery(); }
            tx.Commit(); UserSession.Start(UserSession.UserId.Value, UserSession.RoleId, fullName.Text.Trim(), email.Text.Trim()); if (FindForm() is MealCal.Forms.StaffHomePage.StaffHomePage staffHome) staffHome.RefreshUserIdentity(); currentPassword.Clear(); newPassword.Clear(); confirmPassword.Clear(); MessageBox.Show(this, "Your staff settings have been saved.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void ResetDefaults()
    {
        threshold.Value = 5; prepMinutes.Value = 15; lowAlert.Checked = true; soldAlert.Checked = true; feedbackAlert.Checked = true; orderAlert.Checked = true;
    }
}
