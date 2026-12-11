using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminSalesManagement : UserControl
{
    private readonly DataTable allRows = new();

    // Initializes the sales grid, date filters and report actions.
    public AdminSalesManagement()
    {
        InitializeComponent();
        ManagementUi.PrepareDataGrid(grid, ManagementUi.IsDesigner);
        if (ManagementUi.IsDesigner) return;
        // Bind the Designer columns to the SQL query aliases at runtime.
        colOrderID.DataPropertyName = "Order ID";
        colDateTime.DataPropertyName = "Date / Time";
        colStudent.DataPropertyName = "Student";
        colStudentID.DataPropertyName = "Student ID";
        colItemsOrdered.DataPropertyName = "Items Ordered";
        colTotalCalories.DataPropertyName = "Total Calories";
        colPickUpStatus.DataPropertyName = "Pick-Up Status";
        colTotalAmount.DataPropertyName = "Total Amount";
        colOrderKey.DataPropertyName = "Order Key";
        ManagementUi.ConfigureStatusFormatting(grid);
        status.Items.AddRange(new object[] { "All Statuses", "Pending", "Preparing", "Ready", "Completed", "Cancelled", "Paid" });
        status.SelectedIndex = 0;
        from.Value = DateTime.Today.AddYears(-1);
        to.Value = DateTime.Today;
        refreshButton.Click += (_, _) => RefreshRows();
        exportButton.Click += (_, _) => ExportRows();
        status.SelectedIndexChanged += (_, _) => ApplyFilter();
        from.ValueChanged += (_, _) => ApplyFilter();
        to.ValueChanged += (_, _) => ApplyFilter();
        search.TextChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshRows();
    }

    // Queries sales for the chosen date range, then refreshes metrics and filters.
    private void RefreshRows()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var a = new SqlDataAdapter(@"SELECT CASE WHEN s.order_id IS NULL THEN CONCAT('S-',s.sale_id) ELSE CONCAT('MC-',RIGHT('000000'+CONVERT(VARCHAR(6),s.order_id),6)) END AS [Order ID],MIN(s.sale_date) AS [Date / Time],COALESCE(u.full_name,s.customer_name) AS [Student],COALESCE(CONVERT(VARCHAR(20),s.user_id),'Walk-in') AS [Student ID],STRING_AGG(CONCAT(s.item_name,' × ',s.quantity),', ') AS [Items Ordered],SUM(s.calories*s.quantity) AS [Total Calories],COALESCE(o.order_status,s.payment_status) AS [Pick-Up Status],SUM(s.quantity*s.unit_price) AS [Total Amount],MAX(s.order_id) AS [Order Key]
FROM dbo.Sales s LEFT JOIN dbo.Users u ON u.user_id=s.user_id LEFT JOIN dbo.PickupOrders o ON o.order_id=s.order_id
GROUP BY s.order_id,s.sale_id,u.full_name,s.customer_name,s.user_id,o.order_status,s.payment_status ORDER BY MIN(s.sale_date) DESC", c);
            allRows.Clear(); a.Fill(allRows); ManagementUi.BindDataGrid(grid, allRows); UpdateMetrics(); ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Calculates total sales, order count, average value and the top-selling item.
    private void UpdateMetrics()
    {
        var activeSales = allRows.AsEnumerable().Where(r => Convert.ToString(r["Pick-Up Status"]) != "Cancelled");
        decimal total = activeSales.Sum(r => r.Field<decimal?>("Total Amount") ?? 0); int count = activeSales.Where(r => !r.IsNull("Order Key")).Select(r => Convert.ToInt32(r["Order Key"])).Distinct().Count();
        salesValue.Text = $"₱{total:N2}"; ordersValue.Text = count.ToString(); averageValue.Text = count == 0 ? "₱0.00" : $"₱{total / count:N2}";
        using var c = Database.GetConnection(); c.Open(); using var cmd = new SqlCommand("SELECT TOP 1 s.item_name FROM dbo.Sales s LEFT JOIN dbo.PickupOrders o ON o.order_id=s.order_id WHERE COALESCE(o.order_status,s.payment_status)<>'Cancelled' GROUP BY s.item_name ORDER BY SUM(s.quantity) DESC", c); topValue.Text = Convert.ToString(cmd.ExecuteScalar()) ?? "—";
    }
    // Filters the loaded records according to the search and selected filter controls.
    private void ApplyFilter()
    {
        if (allRows.Columns.Count == 0) return; var clauses = new List<string>();
        clauses.Add($"[Date / Time] >= #{from.Value.Date:MM/dd/yyyy}# AND [Date / Time] < #{to.Value.Date.AddDays(1):MM/dd/yyyy}#");
        string selected = status.SelectedItem?.ToString() ?? "All Statuses"; if (selected != "All Statuses") clauses.Add($"[Pick-Up Status] = '{selected.Replace("'", "''")}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); clauses.Add($"[Order ID] LIKE '%{term}%' OR [Student] LIKE '%{term}%' OR [Items Ordered] LIKE '%{term}%'"); }
        allRows.DefaultView.RowFilter = string.Join(" AND ", clauses.Select(q => $"({q})"));
    }
    // Exports the displayed sales rows to a CSV file chosen by the user.
    private void ExportRows()
    {
        using var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "MealCal-Sales.csv" }; if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { using var writer = new StreamWriter(dialog.FileName); string[] headers = allRows.Columns.Cast<DataColumn>().Where(c => c.ColumnName != "Order Key").Select(c => c.ColumnName).ToArray(); writer.WriteLine(string.Join(",", headers.Select(Csv))); foreach (DataRow row in allRows.DefaultView.ToTable().Rows) writer.WriteLine(string.Join(",", headers.Select(h => Csv(Convert.ToString(row[h]) ?? "")))); }
        catch (Exception ex) { MessageBox.Show(this, "Could not export sales: " + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
    // Escapes quotes and surrounds a value with quotes for safe CSV output.
    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    // Handles the search box text change.
    private void search_TextChanged(object sender, EventArgs e)
    {

    }
}

