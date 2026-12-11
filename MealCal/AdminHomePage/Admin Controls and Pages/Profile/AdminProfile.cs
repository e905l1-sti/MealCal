using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminProfile : UserControl
{
    public AdminProfile()
    {
        InitializeComponent();
        if (ManagementUi.IsDesigner) return;
        saveButton.Click += (_, _) => Save();
        cancelButton.Click += (_, _) => LoadProfile();
        Load += (_, _) => LoadProfile();
    }
    private static Panel Card(string title) { var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(18) }; panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = ManagementUi.Ink }); return panel; }
    private static void AddLabeled(Control p, string label, Control input, int x, int y, int width) { p.Controls.Add(new Label { Text = label, AutoSize = true, Location = new Point(x, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.Gray }); input.Location = new Point(x, y + 24); input.Width = width; p.Controls.Add(input); }
    private void LoadProfile()
    {
        name.Text = UserSession.FullName;
        email.Text = UserSession.Email;
        profileDisplayName.Text = UserSession.FullName;
        profileSummary.Text = $"ADMIN ID: {UserSession.UserId:000000}  |  ROLE: Administrator  |  ACCOUNT STATUS: Active";
        currentPassword.Clear();
        newPassword.Clear();
        confirmPassword.Clear();
    }
    private void Save()
    {
        if (UserSession.UserId is null) return; if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(email.Text)) { MessageBox.Show(this, "Name and email are required.", "MealCal"); return; }
        bool change = currentPassword.Text.Length > 0 || newPassword.Text.Length > 0 || confirmPassword.Text.Length > 0; if (change && (currentPassword.Text.Length == 0 || newPassword.Text.Length < 8 || newPassword.Text != confirmPassword.Text)) { MessageBox.Show(this, "Enter your current password and a matching new password of at least 8 characters.", "MealCal"); return; }
        try { using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var u = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", c, tx)) { u.Parameters.AddWithValue("@name", name.Text.Trim()); u.Parameters.AddWithValue("@email", email.Text.Trim()); u.Parameters.AddWithValue("@id", UserSession.UserId.Value); u.ExecuteNonQuery(); }
            if (change && !PasswordSecurity.ChangePassword(c, tx, UserSession.UserId.Value, currentPassword.Text, newPassword.Text)) throw new InvalidOperationException("The current password is incorrect.");
            tx.Commit(); UserSession.Start(UserSession.UserId.Value, UserSession.RoleId, name.Text.Trim(), email.Text.Trim()); if (FindForm() is MealCal.Forms.AdminHomePage.AdminHomePage adminHome) adminHome.RefreshUserIdentity(); LoadProfile(); MessageBox.Show(this, "Profile updated.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } catch (Exception ex) { ManagementUi.ShowDbError(this, ex); }
    }
}

