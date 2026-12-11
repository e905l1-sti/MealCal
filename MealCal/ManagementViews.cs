using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

internal static class ManagementUi
{
    public static bool IsDesigner => System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;

    public static readonly Color Ink = Color.FromArgb(48, 53, 60);
    public static readonly Color Accent = Color.FromArgb(239, 124, 39);
    public static readonly Color Canvas = Color.FromArgb(245, 246, 248);
    public static readonly Color Green = Color.FromArgb(18, 63, 38);

    // Creates a standard dashboard heading for the legacy code-built views.
    public static Label Heading(string text) => new()
    {
        Text = text, AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold),
        ForeColor = Ink, Location = new Point(24, 20)
    };

    // Creates a standard action button for the legacy views.
    public static Button Action(string text) => new()
    {
        Text = text, Height = 36, Width = 120, BackColor = Accent, ForeColor = Color.White,
        FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand
    };

    // Creates and styles a read-only grid for the legacy views.
    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false,
            AllowUserToDeleteRows = false, ReadOnly = true, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9),
            GridColor = Color.FromArgb(214, 222, 231), CellBorderStyle = DataGridViewCellBorderStyle.Single,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            ColumnHeadersHeight = 38, EnableHeadersVisualStyles = false,
            ColumnHeadersDefaultCellStyle = { BackColor = Green, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) },
            AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(247, 248, 249) }
        };
        grid.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.Single;
        ConfigureStatusFormatting(grid);
        return grid;
    }

    // Adds optional sample rows in the Designer; grid styling and columns are configured in the Designer.
    public static void PrepareDataGrid(DataGridView grid, bool showDesignPreview = false)
    {
        if (!showDesignPreview || grid.Columns.Count == 0 || grid.Rows.Count > 0) return;
        object[] sample = grid.Columns.Cast<DataGridViewColumn>()
            .Select(column => DesignPreviewValue(column.HeaderText))
            .ToArray();
        grid.Rows.Add(sample);
    }

    // Binds the SQL results to existing columns without generating new ones.
    public static void BindDataGrid(DataGridView grid, DataTable table)
    {
        grid.SuspendLayout();
        try
        {
            grid.DataSource = null;
            grid.AutoGenerateColumns = false;

            grid.DataSource = table;
        }
        finally
        {
            grid.ResumeLayout();
        }
    }
    // Returns a sample value for a column header in the Designer only.
    private static object DesignPreviewValue(string header)
    {
        string key = header.Trim().ToLowerInvariant();
        return key switch
        {
            "item #" or "user id" or "user #" or "feedback #" or "order #" or "role id" => "1",
            "order id" => "MC-000123",
            "order key" => "123",
            "date" or "date / time" or "submitted" => "Dec 11, 2026",
            "student" or "full name" => "Sample Student",
            "student id" => "1",
            "username / email" or "email" or "account" => "student@example.com",
            "role" => "Student",
            "item" or "meal" => "Pork Tonkatsu",
            "items ordered" => "Pork Tonkatsu × 1",
            "calories" or "total calories" => "620 kcal",
            "price" or "unit price" => "₱85.00",
            "total" or "total amount" => "₱85.00",
            "stock" => "20",
            "threshold" => "5",
            "status" or "pick-up status" => "Ready",
            "qty" or "items" or "lines" => "1",
            "pick-up" => "12:30 PM",
            "rating" => "5.0 / 5",
            "food" or "portion" => "5",
            "comment" => "Great meal!",
            "response" => "Thank you for your feedback.",
            _ => "Sample"
        };
    }

    // Colors status cells according to the record state.
    public static void ConfigureStatusFormatting(DataGridView grid)
    {
        grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex < 0 || e.Value is null || (grid.Columns[e.ColumnIndex].DataPropertyName is not ("Status" or "Pick-Up Status") && grid.Columns[e.ColumnIndex].Name is not ("Status" or "Pick-Up Status"))) return;
            string value = Convert.ToString(e.Value) ?? string.Empty;
            if (value is "In Stock" or "Available" or "Completed" or "Acknowledged" or "Paid") { e.CellStyle.BackColor = Color.FromArgb(225, 244, 232); e.CellStyle.ForeColor = Color.FromArgb(35, 132, 75); }
            else if (value is "Low Stock" or "Pending" or "Unread" or "Preparing") { e.CellStyle.BackColor = Color.FromArgb(255, 244, 215); e.CellStyle.ForeColor = Color.FromArgb(171, 112, 0); }
            else if (value is "Sold Out" or "Cancelled" or "Flagged" or "Refunded") { e.CellStyle.BackColor = Color.FromArgb(255, 231, 229); e.CellStyle.ForeColor = Color.Firebrick; }
            else if (value == "Ready") { e.CellStyle.BackColor = Color.FromArgb(226, 239, 255); e.CellStyle.ForeColor = Color.FromArgb(44, 108, 177); }
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        };
    }

    // Creates a text box with a specified placeholder.
    public static TextBox Input(string placeholder = "") => new()
    {
        PlaceholderText = placeholder, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), Width = 180
    };

    // Displays database failures to the user.
    public static void ShowDbError(Control owner, Exception ex) => MessageBox.Show(owner,
        "Could not load data. Check that the MealCal SQL Server database is available and its tables are set up.\n\n" + ex.Message,
        "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);

    // Builds a reusable legacy metric panel with a caption, value and accent color.
    public static Panel Metric(string caption, string value, Color accent)
    {
        return Metric(caption, new Label { Text = value }, accent);
    }

    // Builds a reusable legacy metric panel with a caption, value and accent color.
    public static Panel Metric(string caption, Label number, Color accent)
    {
        var card = new Panel { BackColor = Color.White, Dock = DockStyle.Fill, Margin = new Padding(5), Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };
        var stripe = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 7 };
        var title = new Label { Text = caption.ToUpperInvariant(), AutoSize = false, Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.Gray };
        number.AutoSize = false; number.Dock = DockStyle.Top; number.Height = 40; number.Font = new Font("Segoe UI", 19, FontStyle.Bold); number.ForeColor = accent;
        card.Controls.Add(number); card.Controls.Add(title); card.Controls.Add(stripe);
        card.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(100, 100, 100) });
        return card;
    }

    // Keeps the legacy split layout at the requested width ratio.
    public static void ConfigureSplit(SplitContainer split, double leftPercent)
    {
        split.Panel1MinSize = 0; split.Panel2MinSize = 0; split.SplitterDistance = 100;
        // Recalculates the divider position when the split container resizes.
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

    // Initializes the legacy sales view (not used by the current Admin sidebar).
    public SalesManagementView()
    {
        BackColor = ManagementUi.Canvas;
        Controls.Add(ManagementUi.Heading("Sales Management"));
        status.Items.AddRange(new object[] { "Paid", "Pending", "Refunded" }); status.SelectedIndex = 0;
        var form = new FlowLayoutPanel { Location = new Point(24, 94), Height = 44, Width = 1100, WrapContents = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(6, 3, 3, 3) };
        form.Controls.AddRange(new Control[] { customer, item, quantity, price, status });
        var add = ManagementUi.Action("Add sale"); add.Click += (_, _) => AddSale(); form.Controls.Add(add);
        var delete = ManagementUi.Action("Delete selected"); delete.BackColor = ManagementUi.Ink; delete.Click += (_, _) => DeleteSale(); form.Controls.Add(delete);
        Controls.Add(form);
        var box = new Panel { Location = new Point(24, 150), Size = new Size(1100, 430), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Padding = new Padding(1), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        box.Controls.Add(grid); Controls.Add(box);
        total.Location = new Point(28, 590); total.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(total);
        Load += (_, _) => RefreshSales();
    }

    // Queries sales and displays the results and gross total.
    private void RefreshSales()
    {
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT s.sale_id AS [Sale #], s.order_id AS [Order #], s.sale_date AS [Date], COALESCE(u.full_name,s.customer_name) AS [Customer], u.email AS [Account], s.item_name AS [Item], s.quantity AS [Qty], s.unit_price AS [Unit price], s.quantity * s.unit_price AS [Total], s.payment_status AS [Status] FROM dbo.Sales s LEFT JOIN dbo.Users u ON u.user_id=s.user_id ORDER BY s.sale_date DESC", c); var table = new DataTable(); a.Fill(table); ManagementUi.BindDataGrid(grid, table); total.Text = $"Sales recorded: {table.Rows.Count}     Gross total: ₱{table.AsEnumerable().Sum(r => r.Field<decimal>("Total")):N2}"; }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Validates fields and inserts a sales record into the database.
    private void AddSale()
    {
        if (string.IsNullOrWhiteSpace(customer.Text) || string.IsNullOrWhiteSpace(item.Text)) { MessageBox.Show(this, "Enter the customer and item name.", "MealCal"); return; }
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("INSERT dbo.Sales(customer_name,item_name,quantity,unit_price,payment_status) VALUES(@customer,@item,@qty,@price,@status)", c); cmd.Parameters.AddWithValue("@customer", customer.Text.Trim()); cmd.Parameters.AddWithValue("@item", item.Text.Trim()); cmd.Parameters.AddWithValue("@qty", quantity.Value); cmd.Parameters.AddWithValue("@price", price.Value); cmd.Parameters.AddWithValue("@status", status.Text); cmd.ExecuteNonQuery(); customer.Clear(); item.Clear(); quantity.Value = 1; price.Value = 0; RefreshSales(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Confirms and deletes the selected sales record.
    private void DeleteSale()
    {
        if (grid.CurrentRow?.Cells["Sale #"].Value is null) return;
        if (MessageBox.Show(this, "Delete this sale record?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("DELETE dbo.Sales WHERE sale_id=@id", c); cmd.Parameters.AddWithValue("@id", grid.CurrentRow.Cells["Sale #"].Value); cmd.ExecuteNonQuery(); RefreshSales(); } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

public sealed class UsersManagementView : UserControl
{
    private readonly DataGridView grid = ManagementUi.Grid();
    private readonly TextBox name = ManagementUi.Input("Full name");
    private readonly TextBox email = ManagementUi.Input("Email");
    private readonly ComboBox role = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private int? selectedId;
    // Initializes the legacy accounts view (not used by the current Admin sidebar).
    public UsersManagementView()
    {
        BackColor = ManagementUi.Canvas; Controls.Add(ManagementUi.Heading("Users / Accounts"));
        role.Items.AddRange(new object[] { "Student", "Staff", "Admin" }); role.SelectedIndex = 0;
        var form = new FlowLayoutPanel { Location = new Point(24, 94), Height = 42, Width = 1100, WrapContents = false, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(6, 2, 3, 2) };
        form.Controls.AddRange(new Control[] { name, email, role });
        var save = ManagementUi.Action("Save changes"); save.Click += (_, _) => SaveUser(); form.Controls.Add(save);
        var delete = ManagementUi.Action("Delete user"); delete.BackColor = ManagementUi.Ink; delete.Click += (_, _) => DeleteUser(); form.Controls.Add(delete); Controls.Add(form);
        var box = new Panel { Location = new Point(24, 150), Size = new Size(1100, 430), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, Padding = new Padding(1), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle }; box.Controls.Add(grid); Controls.Add(box);
        grid.SelectionChanged += (_, _) => SelectUser(); Load += (_, _) => RefreshUsers();
    }
    // Queries accounts and binds the resulting rows to the grid.
    private void RefreshUsers()
    {
        try { using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT user_id AS [User #], full_name AS [Full name], email AS [Email], role_id AS [Role ID], CASE role_id WHEN 1 THEN 'Student' WHEN 2 THEN 'Staff' WHEN 3 THEN 'Admin' ELSE 'Other' END AS [Role] FROM dbo.Users ORDER BY full_name", c); var t = new DataTable(); a.Fill(t); ManagementUi.BindDataGrid(grid, t); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Copies the selected account into the editing fields.
    private void SelectUser()
    {
        if (grid.CurrentRow?.Cells["User #"].Value is null) return;
        selectedId = Convert.ToInt32(grid.CurrentRow.Cells["User #"].Value); name.Text = Convert.ToString(grid.CurrentRow.Cells["Full name"].Value); email.Text = Convert.ToString(grid.CurrentRow.Cells["Email"].Value); role.SelectedIndex = Math.Clamp(Convert.ToInt32(grid.CurrentRow.Cells["Role ID"].Value) - 1, 0, 2);
    }
    // Validates and saves changes to the selected account.
    private void SaveUser()
    {
        if (selectedId is null) { MessageBox.Show(this, "Select an account first.", "MealCal"); return; }
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Name and email are required.", "MealCal"); return; }
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role WHERE user_id=@id", c); cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); RefreshUsers(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Confirms and deletes the selected account.
    private void DeleteUser()
    {
        if (selectedId is null) return;
        if (MessageBox.Show(this, "Delete this account?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try { using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("DELETE dbo.Users WHERE user_id=@id", c); cmd.Parameters.AddWithValue("@id", selectedId.Value); cmd.ExecuteNonQuery(); selectedId = null; name.Clear(); email.Clear(); RefreshUsers(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}


