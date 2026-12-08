using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

internal static class ManagementUi
{
    public static readonly Color Ink = Color.FromArgb(48, 53, 60);
    public static readonly Color Accent = Color.FromArgb(239, 124, 39);
    public static readonly Color Canvas = Color.FromArgb(245, 246, 248);
    public static readonly Color Green = Color.FromArgb(18, 63, 38);

    public static Label Heading(string text) => new()
    {
        Text = text, AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold),
        ForeColor = Ink, Location = new Point(24, 20)
    };

    public static Button Action(string text) => new()
    {
        Text = text, Height = 36, Width = 120, BackColor = Accent, ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand
    };

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, ReadOnly = true, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9),
            ColumnHeadersHeight = 38, EnableHeadersVisualStyles = false,
            ColumnHeadersDefaultCellStyle = { BackColor = Green, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) },
            AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(247, 248, 249) }
        };
        grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex < 0 || e.Value is null || grid.Columns[e.ColumnIndex].Name is not ("Status" or "Pick-Up Status")) return;
            string value = Convert.ToString(e.Value) ?? string.Empty;
            if (value is "In Stock" or "Available" or "Completed" or "Acknowledged" or "Paid") { e.CellStyle.BackColor = Color.FromArgb(225, 244, 232); e.CellStyle.ForeColor = Color.FromArgb(35, 132, 75); }
            else if (value is "Low Stock" or "Pending" or "Unread" or "Preparing") { e.CellStyle.BackColor = Color.FromArgb(255, 244, 215); e.CellStyle.ForeColor = Color.FromArgb(171, 112, 0); }
            else if (value is "Sold Out" or "Cancelled" or "Flagged" or "Refunded") { e.CellStyle.BackColor = Color.FromArgb(255, 231, 229); e.CellStyle.ForeColor = Color.Firebrick; }
            else if (value == "Ready") { e.CellStyle.BackColor = Color.FromArgb(226, 239, 255); e.CellStyle.ForeColor = Color.FromArgb(44, 108, 177); }
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        };
        return grid;
    }

    public static TextBox Input(string placeholder = "") => new()
    {
        PlaceholderText = placeholder, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), Width = 180
    };

    public static void ShowDbError(Control owner, Exception ex) => MessageBox.Show(owner,
        "Could not load data. Check that the MealCal SQL Server database is available and its tables are set up.\n\n" + ex.Message,
        "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static Panel Metric(string caption, string value, Color accent)
    {
        return Metric(caption, new Label { Text = value }, accent);
    }

    public static Panel Metric(string caption, Label number, Color accent)
    {
        var card = new Panel { BackColor = Color.White, Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };
        var stripe = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 7 };
        var title = new Label { Text = caption.ToUpperInvariant(), AutoSize = false, Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray };
        number.AutoSize = false; number.Dock = DockStyle.Top; number.Height = 40; number.Font = new Font("Segoe UI", 19, FontStyle.Bold); number.ForeColor = accent;
        card.Controls.Add(number); card.Controls.Add(title); card.Controls.Add(stripe);
        return card;
    }

    public static Control StaffTabs(string active, Action<string> navigate)
    {
        var tabs = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = ManagementUi.Canvas, Padding = new Padding(0, 3, 0, 0) };
        foreach (var tab in new[] { ("Inventory", "Inventory"), ("Pick-Up Orders", "Orders"), ("Feedback", "Feedback"), ("Settings", "Settings") })
        {
            var button = new Button { Text = tab.Item1, Width = 150, Height = 36, FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 0, 8, 0), BackColor = tab.Item1 == active ? Color.FromArgb(255, 239, 226) : Color.FromArgb(239, 241, 244), ForeColor = tab.Item1 == active ? ManagementUi.Accent : Color.Gray };
            button.Click += (_, _) => navigate(tab.Item2);
            tabs.Controls.Add(button);
        }
        return tabs;
    }

    public static void ConfigureSplit(SplitContainer split, double leftPercent)
    {
        split.Panel1MinSize = 0; split.Panel2MinSize = 0; split.SplitterDistance = 100;
        void ResizeSplit()
        {
            int available = split.ClientSize.Width - split.SplitterWidth;
            if (available < 2) return;
            split.SplitterDistance = Math.Clamp((int)(available * leftPercent), 1, available - 1);
        }
        split.SizeChanged += (_, _) => ResizeSplit();
        split.HandleCreated += (_, _) => ResizeSplit();
    }
}

public sealed class SalesManagementView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly TextBox customer = ManagementUi.Input("Customer name");
    private readonly TextBox item = ManagementUi.Input("Item name");
    private readonly NumericUpDown quantity = new() { Minimum = 1, Maximum = 999, Width = 90 };
    private readonly NumericUpDown price = new() { Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Width = 110 };
    private readonly ComboBox status = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label total = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ManagementUi.Ink };

    public SalesManagementView()
    {
        BackColor = ManagementUi.Canvas;
        Controls.Add(ManagementUi.Heading("Sales Management"));
        var summary = new Label { Location = new Point(26, 58), AutoSize = true, ForeColor = Color.Gray, Text = "Record and review counter sales" };
        Controls.Add(summary);
        status.Items.AddRange(new object[] { "Paid", "Pending", "Refunded" }); status.SelectedIndex = 0;
        var form = new FlowLayoutPanel { Location = new Point(24, 94), Height = 44, Width = 1100, WrapContents = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        form.Controls.AddRange(new Control[] { customer, item, quantity, price, status });
        var add = ManagementUi.Action("Add sale"); add.Click += (_, _) => AddSale(); form.Controls.Add(add);
        var delete = ManagementUi.Action("Delete selected"); delete.BackColor = ManagementUi.Ink; delete.Click += (_, _) => DeleteSale(); form.Controls.Add(delete);
        Controls.Add(form);
        var box = new Panel { Location = new Point(24, 150), Size = new Size(1100, 430), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Padding = new Padding(1), BackColor = Color.White };
        box.Controls.Add(grid); Controls.Add(box);
        total.Location = new Point(28, 590); total.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(total);
        Load += (_, _) => RefreshSales();
    }

    private void RefreshSales()
    {
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT s.sale_id AS [Sale #], s.order_id AS [Order #], s.sale_date AS [Date], COALESCE(u.full_name,s.customer_name) AS [Customer], u.email AS [Account], s.item_name AS [Item], s.quantity AS [Qty], s.unit_price AS [Unit price], s.quantity * s.unit_price AS [Total], s.payment_status AS [Status] FROM dbo.Sales s LEFT JOIN dbo.Users u ON u.user_id=s.user_id ORDER BY s.sale_date DESC", c); var table = new DataTable(); a.Fill(table); grid.DataSource = table; total.Text = $"Sales recorded: {table.Rows.Count}     Gross total: ₱{table.AsEnumerable().Sum(r => r.Field<decimal>("Total")):N2}"; }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void AddSale()
    {
        if (string.IsNullOrWhiteSpace(customer.Text) || string.IsNullOrWhiteSpace(item.Text)) { MessageBox.Show(this, "Enter the customer and item name.", "MealCal"); return; }
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("INSERT dbo.Sales(customer_name,item_name,quantity,unit_price,payment_status) VALUES(@customer,@item,@qty,@price,@status)", c); cmd.Parameters.AddWithValue("@customer", customer.Text.Trim()); cmd.Parameters.AddWithValue("@item", item.Text.Trim()); cmd.Parameters.AddWithValue("@qty", quantity.Value); cmd.Parameters.AddWithValue("@price", price.Value); cmd.Parameters.AddWithValue("@status", status.Text); cmd.ExecuteNonQuery(); customer.Clear(); item.Clear(); quantity.Value = 1; price.Value = 0; RefreshSales(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void DeleteSale()
    {
        if (grid.CurrentRow?.Cells["Sale #"].Value is null) return;
        if (MessageBox.Show(this, "Delete this sale record?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("DELETE dbo.Sales WHERE sale_id=@id", c); cmd.Parameters.AddWithValue("@id", grid.CurrentRow.Cells["Sale #"].Value); cmd.ExecuteNonQuery(); RefreshSales(); } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class FeedbackManagementView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly ComboBox statusFilter = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox search = ManagementUi.Input("Search customer, meal, or comment");
    private readonly Label student = new() { AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ManagementUi.Ink };
    private readonly TextBox comment = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(246, 247, 249), Font = new Font("Segoe UI", 9) };
    private readonly TextBox response = ManagementUi.Input("Write a staff response or internal note");
    private DataTable allFeedback = new();
    private readonly Label averageValue = new();
    private readonly Label totalValue = new();
    private readonly Label pendingValue = new();

    public FeedbackManagementView(Action<string>? navigate = null)
    {
        BackColor = ManagementUi.Canvas;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 18), ColumnCount = 1, RowCount = navigate is null ? 4 : 5 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        if (navigate is not null) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new Panel { Dock = DockStyle.Fill };
        var title = ManagementUi.Heading("Customer Feedback"); title.Location = new Point(3, 0); header.Controls.Add(title);
        header.Controls.Add(new Label { Text = "Review student ratings, acknowledge feedback, and share responses.", AutoSize = true, Location = new Point(4, 43), ForeColor = Color.Gray });
        layout.Controls.Add(header, 0, 0);

        int row = 1;
        if (navigate is not null) { layout.Controls.Add(ManagementUi.StaffTabs("Feedback", navigate), 0, row); row++; }
        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = ManagementUi.Canvas };
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        cards.Controls.Add(CreateMetric("Average Rating", averageValue, Color.FromArgb(45, 145, 92)), 0, 0);
        cards.Controls.Add(CreateMetric("Total Feedback", totalValue, ManagementUi.Accent), 1, 0);
        cards.Controls.Add(CreateMetric("Pending Reviews", pendingValue, Color.FromArgb(56, 119, 190)), 2, 0);
        layout.Controls.Add(cards, 0, row++);

        var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 12, 0, 0) };
        statusFilter.Items.AddRange(new object[] { "All Statuses", "Unread", "Acknowledged", "Flagged" }); statusFilter.SelectedIndex = 0;
        filters.Controls.Add(new Label { Text = "Review status", Width = 90, Height = 30, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gray });
        filters.Controls.Add(statusFilter); filters.Controls.Add(search);
        var refresh = ManagementUi.Action("Refresh"); refresh.Width = 100; refresh.Click += (_, _) => RefreshFeedback(); filters.Controls.Add(refresh);
        layout.Controls.Add(filters, 0, row++);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, BackColor = ManagementUi.Canvas, BorderStyle = BorderStyle.None };
        ManagementUi.ConfigureSplit(split, 0.62);
        var listPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
        var listTitle = new Label { Text = "Feedback Records", Dock = DockStyle.Top, Height = 38, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink };
        listPanel.Controls.Add(grid); listPanel.Controls.Add(listTitle); split.Panel1.Controls.Add(listPanel);

        var detailPanel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), ColumnCount = 1, RowCount = 6 };
        detailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); detailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); detailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24)); detailPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); detailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); detailPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        detailPanel.Controls.Add(new Label { Text = "Selected Feedback", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0);
        detailPanel.Controls.Add(student, 0, 1);
        detailPanel.Controls.Add(new Label { Text = "Student comment", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }, 0, 2);
        detailPanel.Controls.Add(comment, 0, 3);
        detailPanel.Controls.Add(new Label { Text = "Staff response / internal note", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray }, 0, 4);
        var actionPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        actionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 52)); actionPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        actionPanel.Controls.Add(response, 0, 0);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var acknowledge = ManagementUi.Action("Acknowledge"); acknowledge.Width = 118; acknowledge.Click += (_, _) => SetFeedback("Acknowledged", keepResponse: true); buttons.Controls.Add(acknowledge);
        var reply = ManagementUi.Action("Send Reply"); reply.Width = 100; reply.Click += (_, _) => SendResponse(); buttons.Controls.Add(reply);
        var flag = ManagementUi.Action("Flag"); flag.Width = 75; flag.BackColor = Color.FromArgb(191, 67, 60); flag.Click += (_, _) => SetFeedback("Flagged", keepResponse: true); buttons.Controls.Add(flag);
        actionPanel.Controls.Add(buttons, 0, 1); detailPanel.Controls.Add(actionPanel, 0, 5); split.Panel2.Controls.Add(detailPanel);
        layout.Controls.Add(split, 0, row); Controls.Add(layout);

        grid.SelectionChanged += (_, _) => ShowSelectedFeedback();
        statusFilter.SelectedIndexChanged += (_, _) => ApplyFilter(); search.TextChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshFeedback();
    }

    private Control CreateMetric(string caption, Label value, Color color)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = Color.White, Padding = new Padding(16, 10, 10, 5) };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 7, BackColor = color };
        var title = new Label { Text = caption.ToUpperInvariant(), Dock = DockStyle.Top, Height = 20, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray };
        value.Dock = DockStyle.Top; value.Height = 42; value.Font = new Font("Segoe UI", 18, FontStyle.Bold); value.ForeColor = color;
        panel.Controls.Add(value); panel.Controls.Add(title); panel.Controls.Add(stripe); return panel;
    }

    private void RefreshFeedback()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var a = new SqlDataAdapter("SELECT f.feedback_id AS [Feedback #],f.order_id AS [Order #],f.user_id AS [User #],COALESCE(u.full_name,'Account unavailable') AS [Student],COALESCE(u.email,'') AS [Email],f.order_item AS [Meal],CAST((f.food_rating+f.portion_rating+f.pickup_rating)/3.0 AS DECIMAL(3,1)) AS [Rating],f.food_rating AS [Food],f.portion_rating AS [Portion],f.pickup_rating AS [Pick-Up],COALESCE(f.comments,'') AS [Comment],f.submitted_at AS [Submitted],f.feedback_status AS [Status],COALESCE(f.staff_response,'') AS [Response] FROM dbo.Feedback f LEFT JOIN dbo.Users u ON u.user_id=f.user_id ORDER BY f.submitted_at DESC", c);
            allFeedback = new DataTable(); a.Fill(allFeedback); grid.DataSource = allFeedback;
            int count = allFeedback.Rows.Count;
            double average = count == 0 ? 0 : allFeedback.AsEnumerable().Average(r => Convert.ToDouble(r["Rating"]));
            averageValue.Text = count == 0 ? "—" : $"{average:0.0} / 5"; totalValue.Text = count.ToString();
            pendingValue.Text = allFeedback.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Unread").ToString();
            ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    private void ApplyFilter()
    {
        if (allFeedback.DefaultView is null) return;
        var clauses = new List<string>();
        if (statusFilter.SelectedItem?.ToString() is string status && status != "All Statuses") clauses.Add($"[Status] = '{status.Replace("'", "''")}'");
        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]");
            clauses.Add($"[Student] LIKE '%{term}%' OR [Email] LIKE '%{term}%' OR [Meal] LIKE '%{term}%' OR [Comment] LIKE '%{term}%' OR CONVERT([Feedback #], 'System.String') LIKE '%{term}%'");
        }
        allFeedback.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(c => $"({c})"));
        ShowSelectedFeedback();
    }

    private void ShowSelectedFeedback()
    {
        if (grid.CurrentRow?.DataBoundItem is not DataRowView row) return;
        student.Text = $"{row["Student"]}  ·  Order #{row["Order #"]}  ·  {row["Rating"]}/5";
        comment.Text = Convert.ToString(row["Comment"]);
        response.Text = Convert.ToString(row["Response"]);
    }

    private void SetFeedback(string value, bool keepResponse)
    {
        if (grid.CurrentRow?.Cells["Feedback #"].Value is not object id) return;
        try
        {
            using var c = Database.GetConnection(); c.Open();
            string sql = keepResponse ? "UPDATE dbo.Feedback SET feedback_status=@status WHERE feedback_id=@id" : "UPDATE dbo.Feedback SET feedback_status=@status,staff_response=@response WHERE feedback_id=@id";
            using var cmd = new SqlCommand(sql, c); cmd.Parameters.AddWithValue("@status", value); cmd.Parameters.AddWithValue("@id", id);
            if (!keepResponse) cmd.Parameters.AddWithValue("@response", response.Text.Trim());
            cmd.ExecuteNonQuery(); RefreshFeedback();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    private void SendResponse()
    {
        if (string.IsNullOrWhiteSpace(response.Text)) { MessageBox.Show(this, "Write a response first.", "MealCal"); return; }
        SetFeedback("Acknowledged", keepResponse: false);
    }
}

public sealed class UsersManagementView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly TextBox name = ManagementUi.Input("Full name");
    private readonly TextBox email = ManagementUi.Input("Email");
    private readonly ComboBox role = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private int? selectedId;
    public UsersManagementView()
    {
        BackColor = ManagementUi.Canvas; Controls.Add(ManagementUi.Heading("Users / Accounts"));
        Controls.Add(new Label { Text = "Update account details and access roles", AutoSize = true, Location = new Point(26, 58), ForeColor = Color.Gray });
        role.Items.AddRange(new object[] { "Student", "Staff", "Admin" }); role.SelectedIndex = 0;
        var form = new FlowLayoutPanel { Location = new Point(24, 94), Height = 42, Width = 1100, WrapContents = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        form.Controls.AddRange(new Control[] { name, email, role });
        var save = ManagementUi.Action("Save changes"); save.Click += (_, _) => SaveUser(); form.Controls.Add(save);
        var delete = ManagementUi.Action("Delete user"); delete.BackColor = ManagementUi.Ink; delete.Click += (_, _) => DeleteUser(); form.Controls.Add(delete); Controls.Add(form);
        var box = new Panel { Location = new Point(24, 150), Size = new Size(1100, 430), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Padding = new Padding(1), BackColor = Color.White }; box.Controls.Add(grid); Controls.Add(box);
        grid.SelectionChanged += (_, _) => SelectUser(); Load += (_, _) => RefreshUsers();
    }
    private void RefreshUsers()
    {
        try { using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT user_id AS [User #], full_name AS [Full name], email AS [Email], role_id AS [Role ID], CASE role_id WHEN 1 THEN 'Student' WHEN 2 THEN 'Staff' WHEN 3 THEN 'Admin' ELSE 'Other' END AS [Role] FROM dbo.Users ORDER BY full_name", c); var t = new DataTable(); a.Fill(t); grid.DataSource = t; }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void SelectUser()
    {
        if (grid.CurrentRow?.Cells["User #"].Value is null) return;
        selectedId = Convert.ToInt32(grid.CurrentRow.Cells["User #"].Value); name.Text = Convert.ToString(grid.CurrentRow.Cells["Full name"].Value); email.Text = Convert.ToString(grid.CurrentRow.Cells["Email"].Value); role.SelectedIndex = Math.Clamp(Convert.ToInt32(grid.CurrentRow.Cells["Role ID"].Value) - 1, 0, 2);
    }
    private void SaveUser()
    {
        if (selectedId is null) { MessageBox.Show(this, "Select an account first.", "MealCal"); return; }
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Name and email are required.", "MealCal"); return; }
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role WHERE user_id=@id", c); cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); RefreshUsers(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void DeleteUser()
    {
        if (selectedId is null) return;
        if (MessageBox.Show(this, "Delete this account?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("DELETE dbo.Users WHERE user_id=@id", c); cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); selectedId = null; name.Clear(); email.Clear(); RefreshUsers(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class InventoryManagementView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly TextBox item = ManagementUi.Input("Item name");
    private readonly NumericUpDown price = new() { Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Width = 100 };
    private readonly NumericUpDown calories = new() { Minimum = 0, Maximum = 10000, Width = 90 };
    private readonly NumericUpDown stock = new() { Minimum = 0, Maximum = 100000, Width = 90 };
    private readonly NumericUpDown low = new() { Minimum = 0, Maximum = 100000, Width = 90 };
    private readonly TextBox search = ManagementUi.Input("Search item name or ID");
    private readonly ComboBox stockFilter = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label countItems = new();
    private readonly Label countLow = new();
    private readonly Label countSold = new();
    private readonly Label alertText = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9), ForeColor = ManagementUi.Ink };
    private readonly Label recentFeedback = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = ManagementUi.Ink, Font = new Font("Segoe UI", 9) };
    private readonly Action<string>? navigate;
    private int? selectedId;
    private DataTable allItems = new();
    public InventoryManagementView(Action<string>? navigate = null)
    {
        this.navigate = navigate; BackColor = ManagementUi.Canvas;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 12, 18, 14), ColumnCount = 1, RowCount = 6 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 65)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        var header = new Panel { Dock = DockStyle.Fill }; var title = ManagementUi.Heading("Inventory Management"); title.Location = new Point(2, 0); header.Controls.Add(title);
        header.Controls.Add(new Label { Text = "Manage menu items, monitor stock levels, and update inventory details.", AutoSize = true, Location = new Point(4, 42), ForeColor = Color.Gray }); layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(navigate is null ? new Panel() : ManagementUi.StaffTabs("Inventory", navigate), 0, 1);
        var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = ManagementUi.Canvas };
        for (int i = 0; i < 3; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        metrics.Controls.Add(ManagementUi.Metric("Total menu items", countItems, Color.FromArgb(56, 119, 190)), 0, 0);
        metrics.Controls.Add(ManagementUi.Metric("Low stock alerts", countLow, Color.FromArgb(190, 133, 18)), 1, 0);
        metrics.Controls.Add(ManagementUi.Metric("Sold out items", countSold, Color.FromArgb(197, 67, 60)), 2, 0);
        layout.Controls.Add(metrics, 0, 2);
        var filters = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 8, 8, 4), WrapContents = false };
        filters.Controls.Add(new Label { Text = "Search inventory", Width = 125, Height = 32, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.Gray });
        filters.Controls.Add(search); stockFilter.Items.AddRange(new object[] { "All stock statuses", "In Stock", "Low Stock", "Sold Out" }); stockFilter.SelectedIndex = 0; filters.Controls.Add(stockFilter);
        var add = ManagementUi.Action("+ Add Item"); add.Click += (_, _) => { selectedId = null; ClearEditor(); item.Focus(); }; filters.Controls.Add(add);
        layout.Controls.Add(filters, 0, 3);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, BorderStyle = BorderStyle.None };
        ManagementUi.ConfigureSplit(split, 0.70);
        var list = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White, Padding = new Padding(10) };
        list.RowStyles.Add(new RowStyle(SizeType.Absolute, 34)); list.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); list.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        list.Controls.Add(new Label { Text = "Inventory Items", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0); list.Controls.Add(grid, 0, 1);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        var save = ManagementUi.Action("Save Changes"); save.Click += (_, _) => SaveItem(); actions.Controls.Add(save);
        var delete = ManagementUi.Action("Delete"); delete.BackColor = Color.White; delete.ForeColor = Color.Firebrick; delete.FlatAppearance.BorderColor = Color.LightCoral; delete.Click += (_, _) => DeleteItem(); actions.Controls.Add(delete);
        list.Controls.Add(actions, 0, 2); split.Panel1.Controls.Add(list);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8), BackColor = ManagementUi.Canvas };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        var alerts = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) }; alerts.Controls.Add(new Label { Text = "Stock Alerts", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }); alerts.Controls.Add(alertText); right.Controls.Add(alerts, 0, 0);
        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), ColumnCount = 1, RowCount = 11 };
        editor.Controls.Add(new Label { Text = "Quick Item Editor", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }, 0, 0);
        editor.Controls.Add(Field("Item name", item), 0, 1); editor.Controls.Add(Field("Price (₱)", price), 0, 2); editor.Controls.Add(Field("Calories (kcal)", calories), 0, 3); editor.Controls.Add(Field("Stock quantity", stock), 0, 4); editor.Controls.Add(Field("Low stock threshold", low), 0, 5);
        var restock = ManagementUi.Action("+ Restock selected"); restock.Width = 190; restock.Click += (_, _) => RestockSelected(); editor.Controls.Add(restock, 0, 6);
        right.Controls.Add(editor, 0, 1); split.Panel2.Controls.Add(right); layout.Controls.Add(split, 0, 4);
        var recent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) }; recent.Controls.Add(new Label { Text = "RECENT FEEDBACK", Dock = DockStyle.Left, Width = 150, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }); recent.Controls.Add(recentFeedback); layout.Controls.Add(recent, 0, 5);
        Controls.Add(layout);
        grid.SelectionChanged += (_, _) => SelectItem(); search.TextChanged += (_, _) => ApplyFilter(); stockFilter.SelectedIndexChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshItems();
    }

    private static Control Field(string caption, Control input)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0, 2, 0, 2) };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 19)); panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, ForeColor = Color.Gray, Font = new Font("Segoe UI", 8, FontStyle.Bold) }, 0, 0); input.Dock = DockStyle.Fill; panel.Controls.Add(input, 0, 1); return panel;
    }

    private void RefreshItems()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT m.menu_item_id AS [Item #],m.item_name AS [Item],m.calories AS [Calories],m.price AS [Price],COALESCE(i.stock_quantity,0) AS [Stock],COALESCE(i.low_stock_level,5) AS [Threshold],CASE WHEN COALESCE(i.stock_quantity,0)=0 THEN 'Sold Out' WHEN COALESCE(i.stock_quantity,0)<=COALESCE(i.low_stock_level,5) THEN 'Low Stock' ELSE 'In Stock' END AS [Status] FROM dbo.MenuItems m LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id ORDER BY m.item_name", c);
            allItems = new DataTable(); a.Fill(allItems); grid.DataSource = allItems;
            countItems.Text = allItems.Rows.Count.ToString(); countLow.Text = allItems.AsEnumerable().Count(r => Convert.ToInt32(r["Stock"]) > 0 && Convert.ToInt32(r["Stock"]) <= Convert.ToInt32(r["Threshold"])).ToString(); countSold.Text = allItems.AsEnumerable().Count(r => Convert.ToInt32(r["Stock"]) == 0).ToString();
            alertText.Text = $"Sold out: {countSold.Text}\r\n\r\nBelow threshold: {countLow.Text}\r\n\r\nItems at or below their low-stock level appear here.";
            using var feedback = new SqlCommand("SELECT TOP 1 COALESCE(u.full_name,'Account unavailable'),f.order_item,CAST((f.food_rating+f.portion_rating+f.pickup_rating)/3.0 AS DECIMAL(3,1)),COALESCE(f.comments,'') FROM dbo.Feedback f LEFT JOIN dbo.Users u ON u.user_id=f.user_id ORDER BY f.submitted_at DESC", c);
            using var reader = feedback.ExecuteReader(); recentFeedback.Text = reader.Read() ? $"{reader.GetString(0)} · {reader.GetString(1)} · {reader.GetDecimal(2):0.0}/5 · {reader.GetString(3)}" : "No feedback has been submitted yet.";
            ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void ApplyFilter()
    {
        if (allItems.Columns.Count == 0) return;
        var clauses = new List<string>();
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Item] LIKE '%{term}%' OR CONVERT([Item #], 'System.String') LIKE '%{term}%'"); }
        if (stockFilter.SelectedItem?.ToString() is string filter && filter != "All stock statuses") clauses.Add($"[Status] = '{filter}'");
        allItems.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(c => $"({c})"));
    }
    private void SelectItem()
    {
        if (grid.CurrentRow?.Cells["Item #"].Value is null) return;
        selectedId = Convert.ToInt32(grid.CurrentRow.Cells["Item #"].Value); item.Text = Convert.ToString(grid.CurrentRow.Cells["Item"].Value); price.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells["Price"].Value), out var p) ? Math.Clamp(p, 0, price.Maximum) : 0; calories.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells["Calories"].Value), out var cal) ? Math.Clamp(cal, 0, calories.Maximum) : 0; stock.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells["Stock"].Value), out var s) ? Math.Clamp(s, 0, stock.Maximum) : 0; low.Value = decimal.TryParse(Convert.ToString(grid.CurrentRow.Cells["Threshold"].Value), out var l) ? Math.Clamp(l, 0, low.Maximum) : 0;
    }
    private void ClearEditor() { item.Clear(); price.Value = 0; calories.Value = 0; stock.Value = 0; low.Value = 5; }
    private void RestockSelected()
    {
        if (selectedId is null) { MessageBox.Show(this, "Select an item to restock.", "MealCal"); return; }
        stock.Value = Math.Min(stock.Maximum, stock.Value + 10); SaveItem();
    }
    private void SaveItem()
    {
        if (string.IsNullOrWhiteSpace(item.Text)) { MessageBox.Show(this, "Enter an item name.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction();
            if (selectedId.HasValue)
            {
                using var update = new SqlCommand("UPDATE dbo.MenuItems SET item_name=@name,price=@price,calories=@cal,availability=@availability WHERE menu_item_id=@id; IF EXISTS(SELECT 1 FROM dbo.Inventory WHERE menu_item_id=@id) UPDATE dbo.Inventory SET stock_quantity=@stock,low_stock_level=@low WHERE menu_item_id=@id ELSE INSERT dbo.Inventory(menu_item_id,stock_quantity,low_stock_level) VALUES(@id,@stock,@low)", c, tx);
                update.Parameters.AddWithValue("@id", selectedId.Value); update.Parameters.AddWithValue("@name", item.Text.Trim()); update.Parameters.AddWithValue("@price", price.Value); update.Parameters.AddWithValue("@cal", calories.Value); update.Parameters.AddWithValue("@stock", stock.Value); update.Parameters.AddWithValue("@low", low.Value); update.Parameters.AddWithValue("@availability", stock.Value == 0 ? "Sold Out" : "Available"); update.ExecuteNonQuery();
            }
            else
            {
                using var insert = new SqlCommand("DECLARE @newId INT; SELECT @newId=ISNULL(MAX(menu_item_id),0)+1 FROM dbo.MenuItems WITH (UPDLOCK,HOLDLOCK); INSERT dbo.MenuItems(menu_item_id,item_name,price,calories,availability) VALUES(@newId,@name,@price,@cal,@availability); INSERT dbo.Inventory(menu_item_id,stock_quantity,low_stock_level) VALUES(@newId,@stock,@low);", c, tx);
                insert.Parameters.AddWithValue("@name", item.Text.Trim()); insert.Parameters.AddWithValue("@price", price.Value); insert.Parameters.AddWithValue("@cal", calories.Value); insert.Parameters.AddWithValue("@stock", stock.Value); insert.Parameters.AddWithValue("@low", low.Value); insert.Parameters.AddWithValue("@availability", stock.Value == 0 ? "Sold Out" : "Available"); insert.ExecuteNonQuery();
            }
            tx.Commit(); selectedId = null; ClearEditor(); RefreshItems();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    private void DeleteItem()
    {
        if (!selectedId.HasValue) return;
        if (MessageBox.Show(this, "Delete this menu item and its stock record?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var cmd = new SqlCommand("DELETE dbo.Inventory WHERE menu_item_id=@id; DELETE dbo.MenuItems WHERE menu_item_id=@id", c, tx)) { cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); } tx.Commit(); selectedId = null; ClearEditor(); RefreshItems(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}
