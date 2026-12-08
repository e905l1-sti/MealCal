using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed class AdminSalesView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly DataTable allRows = new();
    private readonly DateTimePicker from = new() { Format = DateTimePickerFormat.Short, Width = 135 };
    private readonly DateTimePicker to = new() { Format = DateTimePickerFormat.Short, Width = 135 };
    private readonly ComboBox status = new() { Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox search = ManagementUi.Input("Search order ID or student");
    private readonly Label salesValue = new(); private readonly Label ordersValue = new(); private readonly Label averageValue = new(); private readonly Label topValue = new();

    public AdminSalesView()
    {
        BackColor = ManagementUi.Canvas;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 12, 18, 14), ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("Sales Management"); title.Location = new Point(2, 0); header.Controls.Add(title); header.Controls.Add(new Label { Text = "Monitor pick-up orders, track sales revenue, and view best-selling menu items.", AutoSize = true, Location = new Point(4, 43), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = ManagementUi.Canvas }; for (int i = 0; i < 4; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        cards.Controls.Add(ManagementUi.Metric("Total sales", salesValue, ManagementUi.Accent), 0, 0); cards.Controls.Add(ManagementUi.Metric("Total pick-up orders", ordersValue, Color.FromArgb(56, 119, 190)), 1, 0); cards.Controls.Add(ManagementUi.Metric("Average order value", averageValue, Color.FromArgb(190, 133, 18)), 2, 0); cards.Controls.Add(ManagementUi.Metric("Top-selling item", topValue, Color.FromArgb(45, 145, 92)), 3, 0); layout.Controls.Add(cards, 0, 1);
        var filterPanel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 6, 8, 6), ColumnCount = 7, RowCount = 2 };
        filterPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); filterPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        for (int i = 0; i < 7; i++) filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, i == 6 ? 12 : 14.66F));
        AddFilter(filterPanel, "From", from, 0); AddFilter(filterPanel, "To", to, 1); status.Items.AddRange(new object[] { "All Statuses", "Pending", "Preparing", "Ready", "Completed", "Cancelled", "Paid" }); status.SelectedIndex = 0; AddFilter(filterPanel, "Pick-Up Status", status, 2); AddFilter(filterPanel, "Search", search, 3);
        var refresh = ManagementUi.Action("Refresh"); refresh.Width = 95; refresh.Click += (_, _) => RefreshRows(); filterPanel.Controls.Add(refresh, 5, 1);
        var export = ManagementUi.Action("Export"); export.Width = 90; export.BackColor = Color.White; export.ForeColor = ManagementUi.Ink; export.Click += (_, _) => ExportRows(); filterPanel.Controls.Add(export, 6, 1); layout.Controls.Add(filterPanel, 0, 2);
        var records = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White, Padding = new Padding(10) }; records.RowStyles.Add(new RowStyle(SizeType.Absolute, 36)); records.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); records.Controls.Add(new Label { Text = "Sales Records", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0); records.Controls.Add(grid, 0, 1); layout.Controls.Add(records, 0, 3);
        Controls.Add(layout); from.Value = DateTime.Today.AddDays(-30); to.Value = DateTime.Today; status.SelectedIndexChanged += (_, _) => ApplyFilter(); from.ValueChanged += (_, _) => ApplyFilter(); to.ValueChanged += (_, _) => ApplyFilter(); search.TextChanged += (_, _) => ApplyFilter(); Load += (_, _) => RefreshRows();
    }

    private static void AddFilter(TableLayoutPanel parent, string caption, Control input, int column)
    {
        parent.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold) }, column, 0); input.Dock = DockStyle.Fill; parent.Controls.Add(input, column, 1);
    }
    private void RefreshRows()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var a = new SqlDataAdapter(@"SELECT CASE WHEN s.order_id IS NULL THEN CONCAT('S-',s.sale_id) ELSE CONCAT('MC-',RIGHT('000000'+CONVERT(VARCHAR(6),s.order_id),6)) END AS [Order ID],MIN(s.sale_date) AS [Date / Time],COALESCE(u.full_name,s.customer_name) AS [Student],COALESCE(CONVERT(VARCHAR(20),s.user_id),'Walk-in') AS [Student ID],STRING_AGG(CONCAT(s.item_name,' × ',s.quantity),', ') AS [Items Ordered],SUM(s.calories*s.quantity) AS [Total Calories],COALESCE(o.order_status,s.payment_status) AS [Pick-Up Status],SUM(s.quantity*s.unit_price) AS [Total Amount],MAX(s.order_id) AS [Order Key]
FROM dbo.Sales s LEFT JOIN dbo.Users u ON u.user_id=s.user_id LEFT JOIN dbo.PickupOrders o ON o.order_id=s.order_id
GROUP BY s.order_id,s.sale_id,u.full_name,s.customer_name,s.user_id,o.order_status,s.payment_status ORDER BY MIN(s.sale_date) DESC", c);
            allRows.Clear(); a.Fill(allRows); grid.DataSource = allRows; if (grid.Columns["Order Key"] is DataGridViewColumn orderKeyColumn) orderKeyColumn.Visible = false; UpdateMetrics(); ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void UpdateMetrics()
    {
        var activeSales = allRows.AsEnumerable().Where(r => Convert.ToString(r["Pick-Up Status"]) != "Cancelled");
        decimal total = activeSales.Sum(r => r.Field<decimal?>("Total Amount") ?? 0); int count = activeSales.Where(r => !r.IsNull("Order Key")).Select(r => Convert.ToInt32(r["Order Key"])).Distinct().Count();
        salesValue.Text = $"₱{total:N2}"; ordersValue.Text = count.ToString(); averageValue.Text = count == 0 ? "₱0.00" : $"₱{total / count:N2}";
        using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("SELECT TOP 1 s.item_name FROM dbo.Sales s LEFT JOIN dbo.PickupOrders o ON o.order_id=s.order_id WHERE COALESCE(o.order_status,s.payment_status)<>'Cancelled' GROUP BY s.item_name ORDER BY SUM(s.quantity) DESC", c); topValue.Text = Convert.ToString(cmd.ExecuteScalar()) ?? "—";
    }
    private void ApplyFilter()
    {
        if (allRows.Columns.Count == 0) return; var clauses = new List<string>();
        clauses.Add($"[Date / Time] >= #{from.Value.Date:MM/dd/yyyy}# AND [Date / Time] < #{to.Value.Date.AddDays(1):MM/dd/yyyy}#");
        string selected = status.SelectedItem?.ToString() ?? "All Statuses"; if (selected != "All Statuses") clauses.Add($"[Pick-Up Status] = '{selected.Replace("'", "''")}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Order ID] LIKE '%{term}%' OR [Student] LIKE '%{term}%' OR [Items Ordered] LIKE '%{term}%'"); }
        allRows.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(q => $"({q})"));
    }
    private void ExportRows()
    {
        using var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "MealCal-Sales.csv" }; if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { using var writer = new StreamWriter(dialog.FileName); string[] headers = allRows.Columns.Cast<DataColumn>().Where(c => c.ColumnName != "Order Key").Select(c => c.ColumnName).ToArray(); writer.WriteLine(string.Join(",", headers.Select(Csv))); foreach (DataRow row in allRows.DefaultView.ToTable().Rows) writer.WriteLine(string.Join(",", headers.Select(h => Csv(Convert.ToString(row[h]) ?? "")))); }
        catch (Exception ex) { MessageBox.Show(this, "Could not export sales: " + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}

public sealed class AdminUsersView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly TextBox search = ManagementUi.Input("Search name, user ID, or email");
    private readonly ComboBox roleFilter = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox name = ManagementUi.Input("Full name"); private readonly TextBox email = ManagementUi.Input("Email"); private readonly TextBox password = ManagementUi.Input("Initial / reset password");
    private readonly ComboBox role = new() { Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label count = new() { AutoSize = true, ForeColor = Color.Gray };
    private DataTable allUsers = new(); private int? selectedId;
    public AdminUsersView()
    {
        BackColor = ManagementUi.Canvas; var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 12, 18, 14), ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("User & Account Management"); title.Location = new Point(2, 0); header.Controls.Add(title); header.Controls.Add(new Label { Text = "View, search, and manage student and staff accounts.", AutoSize = true, Location = new Point(4, 43), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), ColumnCount = 4, RowCount = 2 }; filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45)); filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15)); filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        var filterTitle = new Label { Text = "Search & Filter Accounts", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ManagementUi.Ink }; filters.Controls.Add(filterTitle, 0, 0); filters.SetColumnSpan(filterTitle, 4);
        filters.Controls.Add(search, 0, 1); roleFilter.Items.AddRange(new object[] { "All Roles", "Student", "Canteen Staff", "Admin" }); roleFilter.SelectedIndex = 0; filters.Controls.Add(roleFilter, 1, 1); filters.Controls.Add(count, 2, 1);
        var add = ManagementUi.Action("+ Add New Account"); add.Width = 185; add.Click += (_, _) => NewUser(); filters.Controls.Add(add, 3, 1); layout.Controls.Add(filters, 0, 1);
        var records = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), ColumnCount = 1, RowCount = 2 }; records.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); records.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); records.Controls.Add(new Label { Text = "User Accounts", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0); records.Controls.Add(grid, 0, 1); layout.Controls.Add(records, 0, 2);
        var editor = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), WrapContents = false };
        editor.Controls.Add(Field("Full name", name, 200)); editor.Controls.Add(Field("Username / Email", email, 240)); editor.Controls.Add(Field("Password (new/reset)", password, 190)); role.Items.AddRange(new object[] { "Student", "Staff", "Admin" }); role.SelectedIndex = 0; editor.Controls.Add(Field("Role", role, 120));
        var save = ManagementUi.Action("Save / Update"); save.Width = 140; save.Click += (_, _) => SaveUser(); editor.Controls.Add(save); var delete = ManagementUi.Action("Delete Account"); delete.Width = 140; delete.BackColor = Color.White; delete.ForeColor = Color.Firebrick; delete.FlatAppearance.BorderColor = Color.LightCoral; delete.Click += (_, _) => DeleteUser(); editor.Controls.Add(delete); layout.Controls.Add(editor, 0, 3); Controls.Add(layout);
        grid.SelectionChanged += (_, _) => SelectUser(); search.TextChanged += (_, _) => ApplyFilter(); roleFilter.SelectedIndexChanged += (_, _) => ApplyFilter(); Load += (_, _) => RefreshUsers();
    }
    private static Control Field(string caption, Control input, int width) { var p = new Panel { Width = width, Height = 95, Margin = new Padding(4) }; p.Controls.Add(new Label { Text = caption, AutoSize = true, Location = new Point(0, 8), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold) }); input.Location = new Point(0, 32); input.Width = width - 8; input.Height = 30; p.Controls.Add(input); return p; }
    private void RefreshUsers()
    {
        try { using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT user_id AS [User ID],full_name AS [Full Name],email AS [Username / Email],role_id AS [Role ID],CASE role_id WHEN 1 THEN 'Student' WHEN 2 THEN 'Canteen Staff' WHEN 3 THEN 'Admin' ELSE 'Other' END AS [Role] FROM dbo.Users ORDER BY full_name", c); allUsers = new DataTable(); a.Fill(allUsers); grid.DataSource = allUsers; count.Text = $"{allUsers.Rows.Count} accounts shown"; ApplyFilter(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void ApplyFilter()
    {
        if (allUsers.Columns.Count == 0) return; var f = new List<string>(); string selected = roleFilter.SelectedItem?.ToString() ?? "All Roles"; if (selected != "All Roles") f.Add($"[Role] = '{selected}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string s = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); f.Add($"[Full Name] LIKE '%{s}%' OR [Username / Email] LIKE '%{s}%' OR CONVERT([User ID], 'System.String') LIKE '%{s}%'"); }
        allUsers.DefaultView.RowFilter = string.Join(" AND ", f.Select(x => $"({x})")); count.Text = $"{allUsers.DefaultView.Count} accounts shown";
    }
    private void NewUser() { selectedId = null; name.Clear(); email.Clear(); password.Clear(); role.SelectedIndex = 0; name.Focus(); }
    private void SelectUser()
    {
        if (grid.CurrentRow?.Cells["User ID"].Value is not object id) return; selectedId = Convert.ToInt32(id); name.Text = Convert.ToString(grid.CurrentRow.Cells["Full Name"].Value); email.Text = Convert.ToString(grid.CurrentRow.Cells["Username / Email"].Value); password.Clear(); role.SelectedIndex = Math.Clamp(Convert.ToInt32(grid.CurrentRow.Cells["Role ID"].Value) - 1, 0, 2);
    }
    private void SaveUser()
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Full name and email are required.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open();
            if (selectedId is int id)
            {
                using var cmd = string.IsNullOrWhiteSpace(password.Text) ? new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role WHERE user_id=@id", c) : new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role,password_hash=@password WHERE user_id=@id", c);
                cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@id", id); if (cmd.CommandText.Contains("@password")) { if (password.Text.Length < 8) { MessageBox.Show(this, "Password must be at least 8 characters.", "MealCal"); return; } cmd.Parameters.AddWithValue("@password", password.Text); } cmd.ExecuteNonQuery();
            }
            else
            {
                if (password.Text.Length < 8) { MessageBox.Show(this, "Enter an initial password of at least 8 characters.", "MealCal"); return; }
                using var cmd = new SqlCommand("DECLARE @id INT; SELECT @id=ISNULL(MAX(user_id),0)+1 FROM dbo.Users WITH (UPDLOCK,HOLDLOCK); INSERT dbo.Users(user_id,role_id,full_name,email,password_hash) VALUES(@id,@role,@name,@email,@password)", c);
                cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@password", password.Text); cmd.ExecuteNonQuery();
            }
            RefreshUsers(); NewUser();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void DeleteUser()
    {
        if (selectedId is null) return; if (selectedId == UserSession.UserId) { MessageBox.Show(this, "You cannot delete the account currently signed in.", "MealCal"); return; }
        if (MessageBox.Show(this, "Delete this account? Existing order and feedback history will remain saved.", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            using (var u = new SqlCommand("UPDATE dbo.PickupOrders SET user_id=NULL WHERE user_id=@id; UPDATE dbo.Feedback SET user_id=NULL WHERE user_id=@id; UPDATE dbo.Sales SET user_id=NULL WHERE user_id=@id", c, tx)) { u.Parameters.AddWithValue("@id", selectedId.Value); u.ExecuteNonQuery(); }
            using (var d = new SqlCommand("DELETE dbo.Users WHERE user_id=@id", c, tx)) { d.Parameters.AddWithValue("@id", selectedId.Value); d.ExecuteNonQuery(); } tx.Commit(); NewUser(); RefreshUsers();
        } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class AdminProfileView : UserControl
{
    private readonly TextBox name = ManagementUi.Input("Full name"); private readonly TextBox email = ManagementUi.Input("Email address");
    private readonly TextBox currentPassword = ManagementUi.Input("Current password"); private readonly TextBox newPassword = ManagementUi.Input("New password"); private readonly TextBox confirmPassword = ManagementUi.Input("Confirm password");
    public AdminProfileView()
    {
        BackColor = ManagementUi.Canvas; currentPassword.UseSystemPasswordChar = newPassword.UseSystemPasswordChar = confirmPassword.UseSystemPasswordChar = true;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24, 18, 24, 20), ColumnCount = 2, RowCount = 4 }; layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 46)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("Admin Profile"); title.Location = Point.Empty; header.Controls.Add(title); header.Controls.Add(new Label { Text = "Manage your personal details and account security.", AutoSize = true, Location = new Point(2, 44), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0); layout.SetColumnSpan(header, 2);
        var overview = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(22) }; overview.Controls.Add(new Label { Text = "Profile Overview", Dock = DockStyle.Top, Height = 38, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink });
        overview.Controls.Add(new Label { Text = "●", Font = new Font("Segoe UI", 65, FontStyle.Bold), ForeColor = ManagementUi.Accent, AutoSize = true, Location = new Point(82, 80) }); overview.Controls.Add(new Label { Text = UserSession.FullName, AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(14, 210), Width = 270, Height = 32 }); overview.Controls.Add(new Label { Text = "Administrator Account", AutoSize = false, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gray, Location = new Point(14, 244), Width = 270, Height = 26 });
        overview.Controls.Add(new Label { Text = $"ADMIN ID\r\n\r\n{UserSession.UserId:000000}\r\n\r\nROLE\r\n\r\nAdministrator\r\n\r\nACCOUNT STATUS\r\n\r\nActive", AutoSize = false, Location = new Point(24, 300), Width = 250, Height = 190, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ManagementUi.Ink }); layout.Controls.Add(overview, 0, 1); layout.SetRowSpan(overview, 2);
        var account = Card("Account Information"); AddLabeled(account, "Full Name", name, 24, 48, 300); AddLabeled(account, "Email Address", email, 350, 48, 300); account.Controls.Add(new Label { Text = "MealCal stores account details that are present in your current Users table.", AutoSize = true, Location = new Point(24, 128), ForeColor = Color.Gray }); layout.Controls.Add(account, 1, 1);
        var security = Card("Security / Password Update"); AddLabeled(security, "Current Password", currentPassword, 24, 48, 190); AddLabeled(security, "New Password", newPassword, 230, 48, 190); AddLabeled(security, "Confirm Password", confirmPassword, 436, 48, 190); security.Controls.Add(new Label { Text = "Leave password fields blank to keep the current password.", AutoSize = true, Location = new Point(24, 126), ForeColor = Color.Gray }); layout.Controls.Add(security, 1, 2);
        var action = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) }; var save = ManagementUi.Action("Save Changes"); save.Width = 165; save.Click += (_, _) => Save(); action.Controls.Add(save); var cancel = ManagementUi.Action("Cancel"); cancel.Width = 130; cancel.BackColor = Color.White; cancel.ForeColor = ManagementUi.Ink; cancel.Click += (_, _) => LoadProfile(); action.Controls.Add(cancel); layout.Controls.Add(action, 1, 3); Controls.Add(layout); Load += (_, _) => LoadProfile();
    }
    private static Panel Card(string title) { var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(18) }; panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }); return panel; }
    private static void AddLabeled(Control p, string label, Control input, int x, int y, int width) { p.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.Gray }); input.Location = new Point(x, y + 24); input.Width = width; p.Controls.Add(input); }
    private void LoadProfile() { name.Text = UserSession.FullName; email.Text = UserSession.Email; currentPassword.Clear(); newPassword.Clear(); confirmPassword.Clear(); }
    private void Save()
    {
        if (UserSession.UserId is null) return; if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Name and email are required.", "MealCal"); return; }
        bool change = currentPassword.Text.Length > 0 || newPassword.Text.Length > 0 || confirmPassword.Text.Length > 0; if (change && (currentPassword.Text.Length == 0 || newPassword.Text.Length < 8 || newPassword.Text != confirmPassword.Text)) { MessageBox.Show(this, "Enter your current password and a matching new password of at least 8 characters.", "MealCal"); return; }
        try { using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var u = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", c, tx)) { u.Parameters.AddWithValue("@name", name.Text.Trim()); u.Parameters.AddWithValue("@email", email.Text.Trim()); u.Parameters.AddWithValue("@id", UserSession.UserId.Value); u.ExecuteNonQuery(); }
            if (change) using (var p = new SqlCommand("UPDATE dbo.Users SET password_hash=@new WHERE user_id=@id AND password_hash=@current", c, tx)) { p.Parameters.AddWithValue("@new", newPassword.Text); p.Parameters.AddWithValue("@id", UserSession.UserId.Value); p.Parameters.AddWithValue("@current", currentPassword.Text); if (p.ExecuteNonQuery() != 1) throw new InvalidOperationException("The current password is incorrect."); }
            tx.Commit(); UserSession.Start(UserSession.UserId.Value, UserSession.RoleId, name.Text.Trim(), email.Text.Trim()); if (FindForm() is MealCal.Forms.AdminHomePage.AdminHomePage adminHome) adminHome.RefreshUserIdentity(); LoadProfile(); MessageBox.Show(this, "Profile updated.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class AdminSystemSettingsView : UserControl
{
    private readonly TextBox status = ManagementUi.Input("Open / Closed"); private readonly TextBox hours = ManagementUi.Input("Operating hours");
    private readonly TextBox adminName = ManagementUi.Input("Admin display name"); private readonly TextBox adminEmail = ManagementUi.Input("Admin email");
    private readonly TextBox currentPassword = ManagementUi.Input("Current password"); private readonly TextBox newPassword = ManagementUi.Input("New password");
    private readonly NumericUpDown prep = new() { Minimum = 1, Maximum = 240, Width = 160 }; private readonly NumericUpDown threshold = new() { Minimum = 0, Maximum = 1000, Width = 160 };
    private readonly NumericUpDown points = new() { Minimum = 0, Maximum = 1000, Width = 150 }; private readonly NumericUpDown redemption = new() { Minimum = 1, Maximum = 100000, Width = 150 }; private readonly NumericUpDown calories = new() { Minimum = 100, Maximum = 10000, Width = 150 };
    private readonly CheckBox soldAlert = new() { Text = "Notify when an item is sold out", AutoSize = true }; private readonly CheckBox orderAlert = new() { Text = "Send pick-up order alerts", AutoSize = true }; private readonly CheckBox stockAlert = new() { Text = "Notify when stock reaches threshold", AutoSize = true };
    public AdminSystemSettingsView()
    {
        BackColor = ManagementUi.Canvas; currentPassword.UseSystemPasswordChar = newPassword.UseSystemPasswordChar = true; prep.Value = 15; threshold.Value = 5; points.Value = 10; redemption.Value = 100; calories.Value = 2000;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22, 16, 22, 18), ColumnCount = 1, RowCount = 4 }; layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 31)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("System Settings"); title.Location = Point.Empty; header.Controls.Add(title); header.Controls.Add(new Label { Text = "Configure canteen operations, reward rules, calorie targets, and system alerts.", AutoSize = true, Location = new Point(2, 44), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 }; top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var operations = Card("Canteen & Pick-Up Settings"); AddLabeled(operations, "Operating Status", status, 18, 44, 170); AddLabeled(operations, "Operating Hours", hours, 210, 44, 260); AddLabeled(operations, "Default Pick-Up Prep Time (minutes)", prep, 18, 116, 200); AddLabeled(operations, "Low-Stock Alert Threshold", threshold, 250, 116, 200); top.Controls.Add(operations, 0, 0);
        var rewards = Card("Reward Points & Calorie Rules"); AddLabeled(rewards, "Points per ₱100", points, 18, 54, 145); AddLabeled(rewards, "Redemption Cost", redemption, 185, 54, 145); AddLabeled(rewards, "Daily Calorie Target", calories, 350, 54, 145); top.Controls.Add(rewards, 1, 0); layout.Controls.Add(top, 0, 1);
        var account = Card("Account & System Options"); AddLabeled(account, "Admin Display Name", adminName, 20, 48, 250); AddLabeled(account, "Admin Email", adminEmail, 290, 48, 270); AddLabeled(account, "Current Password", currentPassword, 20, 106, 250); AddLabeled(account, "New Password", newPassword, 290, 106, 270); var divider = new Panel { BackColor = Color.LightGray, Location = new Point(590, 48), Width = 1, Height = 165 }; account.Controls.Add(divider); soldAlert.Location = new Point(620, 68); orderAlert.Location = new Point(620, 104); stockAlert.Location = new Point(620, 140); account.Controls.Add(new Label { Text = "Notification Preferences", AutoSize = true, Location = new Point(620, 42), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ManagementUi.Ink }); account.Controls.Add(soldAlert); account.Controls.Add(orderAlert); account.Controls.Add(stockAlert); layout.Controls.Add(account, 0, 2);
        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 12, 0, 0) }; var save = ManagementUi.Action("Save Changes"); save.Width = 170; save.Click += (_, _) => Save(); footer.Controls.Add(save); var reset = ManagementUi.Action("Reset Defaults"); reset.Width = 150; reset.BackColor = Color.White; reset.ForeColor = ManagementUi.Ink; reset.Click += (_, _) => ResetValues(); footer.Controls.Add(reset); layout.Controls.Add(footer, 0, 3); Controls.Add(layout); Load += (_, _) => LoadValues();
    }
    private static Panel Card(string title) { var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(16), Margin = new Padding(5) }; p.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }); return p; }
    private static void AddLabeled(Control p, string label, Control c, int x, int y, int width) { p.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }); c.Location = new Point(x, y + 22); c.Width = width; p.Controls.Add(c); }
    private void LoadValues()
    {
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("SELECT setting_key,setting_value FROM dbo.SystemSettings", c); using var r = cmd.ExecuteReader(); var v = new Dictionary<string,string>(); while (r.Read()) v[Convert.ToString(r[0])!] = Convert.ToString(r[1])!;
            adminName.Text = UserSession.FullName; adminEmail.Text = UserSession.Email; currentPassword.Clear(); newPassword.Clear();
            status.Text = Get(v,"OperatingStatus","Open"); hours.Text = Get(v,"OperatingHours","7:00 AM - 5:00 PM"); prep.Value = Number(v,"PreparationMinutes",15); threshold.Value = Number(v,"LowStockThreshold",5); points.Value = Number(v,"PointsPer100",10); redemption.Value = Number(v,"RedemptionCost",100); calories.Value = Number(v,"DailyCalorieTarget",2000); soldAlert.Checked = Flag(v,"SoldOutAlerts",true); orderAlert.Checked = Flag(v,"OrderAlerts",true); stockAlert.Checked = Flag(v,"StockAlerts",true);
        } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void Save()
    {
        if (UserSession.UserId is null || string.IsNullOrWhiteSpace(adminName.Text) || string.IsNullOrWhiteSpace(adminEmail.Text)) { MessageBox.Show(this,"Enter the admin name and email.","MealCal"); return; }
        bool changePassword = currentPassword.Text.Length > 0 || newPassword.Text.Length > 0;
        if (changePassword && (currentPassword.Text.Length == 0 || newPassword.Text.Length < 8)) { MessageBox.Show(this,"Enter the current password and a new password of at least 8 characters.","MealCal"); return; }
        var values = new Dictionary<string,string> { ["OperatingStatus"]=status.Text,["OperatingHours"]=hours.Text,["PreparationMinutes"]=prep.Value.ToString(),["LowStockThreshold"]=threshold.Value.ToString(),["PointsPer100"]=points.Value.ToString(),["RedemptionCost"]=redemption.Value.ToString(),["DailyCalorieTarget"]=calories.Value.ToString(),["SoldOutAlerts"]=soldAlert.Checked.ToString(),["OrderAlerts"]=orderAlert.Checked.ToString(),["StockAlerts"]=stockAlert.Checked.ToString() };
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var profile = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", c, tx)) { profile.Parameters.AddWithValue("@name",adminName.Text.Trim()); profile.Parameters.AddWithValue("@email",adminEmail.Text.Trim()); profile.Parameters.AddWithValue("@id",UserSession.UserId.Value); profile.ExecuteNonQuery(); } if (changePassword) using (var password = new SqlCommand("UPDATE dbo.Users SET password_hash=@new WHERE user_id=@id AND password_hash=@current",c,tx)) { password.Parameters.AddWithValue("@new",newPassword.Text); password.Parameters.AddWithValue("@id",UserSession.UserId.Value); password.Parameters.AddWithValue("@current",currentPassword.Text); if(password.ExecuteNonQuery()!=1) throw new InvalidOperationException("The current password is incorrect."); } foreach (var kv in values) using (var cmd = new SqlCommand("IF EXISTS(SELECT 1 FROM dbo.SystemSettings WHERE setting_key=@key) UPDATE dbo.SystemSettings SET setting_value=@value WHERE setting_key=@key ELSE INSERT dbo.SystemSettings(setting_key,setting_value) VALUES(@key,@value)", c, tx)) { cmd.Parameters.AddWithValue("@key",kv.Key); cmd.Parameters.AddWithValue("@value",kv.Value); cmd.ExecuteNonQuery(); } tx.Commit(); UserSession.Start(UserSession.UserId.Value,UserSession.RoleId,adminName.Text.Trim(),adminEmail.Text.Trim()); if (FindForm() is MealCal.Forms.AdminHomePage.AdminHomePage adminHome) adminHome.RefreshUserIdentity(); currentPassword.Clear(); newPassword.Clear(); MessageBox.Show(this,"System settings saved.","MealCal",MessageBoxButtons.OK,MessageBoxIcon.Information); }
        catch(Exception ex){ManagementUi.ShowDbError(this,ex);}
    }
    private void ResetValues() { status.Text="Open"; hours.Text="7:00 AM - 5:00 PM"; prep.Value=15; threshold.Value=5; points.Value=10; redemption.Value=100; calories.Value=2000; soldAlert.Checked=orderAlert.Checked=stockAlert.Checked=true; }
    private static string Get(Dictionary<string,string> d,string k,string fallback)=>d.TryGetValue(k,out var v)?v:fallback;
    private static decimal Number(Dictionary<string,string> d,string k,decimal fallback)=>decimal.TryParse(Get(d,k,fallback.ToString()),out var v)?v:fallback;
    private static bool Flag(Dictionary<string,string> d,string k,bool fallback)=>bool.TryParse(Get(d,k,fallback.ToString()),out var v)?v:fallback;
}
