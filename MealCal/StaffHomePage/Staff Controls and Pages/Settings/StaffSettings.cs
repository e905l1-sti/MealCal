using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class StaffSettings : UserControl
{
    public StaffSettings()
    {
        InitializeComponent();
        if (ManagementUi.IsDesigner) return;
        assignedRole.Text = UserSession.RoleId == 2 ? "Canteen Staff" : "Account";
        saveButton.Click += (_, _) => Save();
        resetButton.Click += (_, _) => ResetDefaults();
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
                if (!PasswordSecurity.ChangePassword(c, tx, UserSession.UserId.Value, currentPassword.Text, newPassword.Text)) throw new InvalidOperationException("The current password is incorrect.");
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

    private void StaffSettingsView_Load(object sender, EventArgs e)
    {

    }
}

