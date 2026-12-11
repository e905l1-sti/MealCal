using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminUsersView : UserControl
{
    private DataTable allUsers = new(); private int? selectedId;
    // Initializes account management, role filters and account actions.
    public AdminUsersView()
    {
        InitializeComponent();
        ManagementUi.PrepareDataGrid(grid, ManagementUi.IsDesigner);
        if (ManagementUi.IsDesigner) return;
        // Bind the Designer columns to the SQL query aliases at runtime.
        colUserID.DataPropertyName = "User ID";
        colFullName.DataPropertyName = "Full Name";
        colUsernameEmail.DataPropertyName = "Username / Email";
        colRoleID.DataPropertyName = "Role ID";
        colRole.DataPropertyName = "Role";
        roleFilter.Items.AddRange(new object[] { "All Roles", "Student", "Canteen Staff", "Admin" });
        roleFilter.SelectedIndex = 0;
        role.Items.AddRange(new object[] { "Student", "Staff", "Admin" });
        role.SelectedIndex = 1;
        addButton.Click += (_, _) => NewUser();
        saveButton.Click += (_, _) => SaveUser();
        deleteButton.Click += (_, _) => DeleteUser();
        grid.SelectionChanged += (_, _) => SelectUser();
        search.TextChanged += (_, _) => ApplyFilter();
        roleFilter.SelectedIndexChanged += (_, _) => ApplyFilter();
        Load += (_, _) => RefreshUsers();
    }
    // Loads user account records from the database and applies the current filters.
    private void RefreshUsers()
    {
        try { using var c = Database.GetConnection(); c.Open(); using var a = new SqlDataAdapter("SELECT user_id AS [User ID],full_name AS [Full Name],email AS [Username / Email],role_id AS [Role ID],CASE role_id WHEN 1 THEN 'Student' WHEN 2 THEN 'Canteen Staff' WHEN 3 THEN 'Admin' ELSE 'Other' END AS [Role] FROM dbo.Users ORDER BY full_name", c); allUsers = new DataTable(); a.Fill(allUsers); ManagementUi.BindDataGrid(grid, allUsers); count.Text = $"{allUsers.Rows.Count} accounts shown"; ApplyFilter(); }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Filters the loaded records according to the search and selected filter controls.
    private void ApplyFilter()
    {
        if (allUsers.Columns.Count == 0) return; var f = new List<string>(); string selected = roleFilter.SelectedItem?.ToString() ?? "All Roles"; if (selected != "All Roles") f.Add($"[Role] = '{selected}'");
        if (!string.IsNullOrWhiteSpace(search.Text)) { string s = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]"); f.Add($"[Full Name] LIKE '%{s}%' OR [Username / Email] LIKE '%{s}%' OR CONVERT([User ID], 'System.String') LIKE '%{s}%'"); }
        allUsers.DefaultView.RowFilter = string.Join(" AND ", f.Select(x => $"({x})")); count.Text = $"{allUsers.DefaultView.Count} accounts shown";
    }
    // Clears the editor so a new account can be created.
    private void NewUser() { selectedId = null; name.Clear(); email.Clear(); password.Clear(); role.SelectedIndex = 0; name.Focus(); }
    // Copies the selected account details into the editing controls.
    private void SelectUser()
    {
        if (grid.CurrentRow?.Cells[colUserID.Index].Value is not object id) return; selectedId = Convert.ToInt32(id); name.Text = Convert.ToString(grid.CurrentRow.Cells[colFullName.Index].Value); email.Text = Convert.ToString(grid.CurrentRow.Cells[colUsernameEmail.Index].Value); password.Clear(); role.SelectedIndex = Math.Clamp(Convert.ToInt32(grid.CurrentRow.Cells[colRoleID.Index].Value) - 1, 0, 2);
    }
    // Validates fields and creates or updates an account using a hashed password.
    private void SaveUser()
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Full name and email are required.", "MealCal"); return; }
        try
        {
            using var c = Database.GetConnection(); c.Open();
            if (selectedId is int id)
            {
                using var cmd = string.IsNullOrWhiteSpace(password.Text) ? new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role WHERE user_id=@id", c) : new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,role_id=@role,password_hash=@password WHERE user_id=@id", c);
                cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@id", id); if (cmd.CommandText.Contains("@password")) { if (password.Text.Length < 8) { MessageBox.Show(this, "Password must be at least 8 characters.", "MealCal"); return; } cmd.Parameters.AddWithValue("@password", PasswordSecurity.Hash(password.Text)); } cmd.ExecuteNonQuery();
            }
            else
            {
                if (password.Text.Length < 8) { MessageBox.Show(this, "Enter an initial password of at least 8 characters.", "MealCal"); return; }
                using var cmd = new SqlCommand("DECLARE @id INT; SELECT @id=ISNULL(MAX(user_id),0)+1 FROM dbo.Users WITH (UPDLOCK,HOLDLOCK); INSERT dbo.Users(user_id,role_id,full_name,email,password_hash) VALUES(@id,@role,@name,@email,@password)", c);
                cmd.Parameters.AddWithValue("@role", role.SelectedIndex + 1); cmd.Parameters.AddWithValue("@name", name.Text.Trim()); cmd.Parameters.AddWithValue("@email", email.Text.Trim()); cmd.Parameters.AddWithValue("@password", PasswordSecurity.Hash(password.Text)); cmd.ExecuteNonQuery();
            }
            RefreshUsers(); NewUser();
        }
        catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
    // Confirms deletion and removes the selected account if allowed.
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

