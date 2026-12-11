using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminFeedbackManagement : UserControl
{
    private DataTable allFeedback = new();

    // Initializes the feedback controls and connects actions and filters.
    public AdminFeedbackManagement()
    {
        InitializeComponent();
        ManagementUi.PrepareDataGrid(grid, ManagementUi.IsDesigner);
        if (ManagementUi.IsDesigner) return;
        // Bind the Designer columns to the SQL query aliases at runtime.
        colFeedbackID.DataPropertyName = "Feedback #";
        colOrderID.DataPropertyName = "Order #";
        colUserID.DataPropertyName = "User #";
        colStudent.DataPropertyName = "Student";
        colEmail.DataPropertyName = "Email";
        colMeal.DataPropertyName = "Meal";
        colRating.DataPropertyName = "Rating";
        colFood.DataPropertyName = "Food";
        colPortion.DataPropertyName = "Portion";
        colPickUp.DataPropertyName = "Pick-Up";
        colComment.DataPropertyName = "Comment";
        colSubmitted.DataPropertyName = "Submitted";
        colStatus.DataPropertyName = "Status";
        colResponse.DataPropertyName = "Response";
        statusFilter.Items.AddRange(new object[] { "All Statuses", "Unread", "Acknowledged", "Flagged" });
        statusFilter.SelectedIndex = 0;
        refreshButton.Click += (_, _) => RefreshFeedback();
        acknowledgeButton.Click += (_, _) => SetFeedback("Acknowledged", keepResponse: true);
        replyButton.Click += (_, _) => SendResponse();
        flagButton.Click += (_, _) => SetFeedback("Flagged", keepResponse: true);
        grid.SelectionChanged += (_, _) => ShowSelectedFeedback();
        statusFilter.SelectedIndexChanged += (_, _) => ApplyFilter();
        search.TextChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshFeedback();
    }

    // Queries feedback records, refreshes the summary and applies the current filters.
    private void RefreshFeedback()
    {
        try
        {
            Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open();
            using var a = new SqlDataAdapter("SELECT f.feedback_id AS [Feedback #],f.order_id AS [Order #],f.user_id AS [User #],COALESCE(u.full_name,'Account unavailable') AS [Student],COALESCE(u.email,'') AS [Email],f.order_item AS [Meal],CAST((f.food_rating+f.portion_rating+f.pickup_rating)/3.0 AS DECIMAL(3,1)) AS [Rating],f.food_rating AS [Food],f.portion_rating AS [Portion],f.pickup_rating AS [Pick-Up],COALESCE(f.comments,'') AS [Comment],f.submitted_at AS [Submitted],f.feedback_status AS [Status],COALESCE(f.staff_response,'') AS [Response] FROM dbo.Feedback f LEFT JOIN dbo.Users u ON u.user_id=f.user_id ORDER BY f.submitted_at DESC", c);
            allFeedback = new DataTable(); a.Fill(allFeedback); ManagementUi.BindDataGrid(grid, allFeedback);
            int count = allFeedback.Rows.Count;
            double average = count == 0 ? 0 : allFeedback.AsEnumerable().Average(r => Convert.ToDouble(r["Rating"]));
            averageValue.Text = count == 0 ? "—" : $"{average:0.0} / 5"; totalValue.Text = count.ToString();
            pendingValue.Text = allFeedback.AsEnumerable().Count(r => Convert.ToString(r["Status"]) == "Unread").ToString();
            ApplyFilter();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }

    // Filters the loaded records according to the search and selected filter controls.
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

    // Displays details for the feedback record selected in the grid.
    private void ShowSelectedFeedback()
    {
        if (grid.CurrentRow?.DataBoundItem is not DataRowView row) return;
        student.Text = $"{row["Student"]}  ·  Order #{row["Order #"]}  ·  {row["Rating"]}/5";
        comment.Text = Convert.ToString(row["Comment"]);
        response.Text = Convert.ToString(row["Response"]);
    }

    // Updates the selected feedback status and optionally preserves the response.
    private void SetFeedback(string value, bool keepResponse)
    {
        if (grid.CurrentRow?.Cells[colFeedbackID.Index].Value is not object id) return;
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

    // Validates and saves the response to the selected feedback record.
    private void SendResponse()
    {
        if (string.IsNullOrWhiteSpace(response.Text)) { MessageBox.Show(this, "Write a response first.", "MealCal"); return; }
        SetFeedback("Acknowledged", keepResponse: false);
    }
}

