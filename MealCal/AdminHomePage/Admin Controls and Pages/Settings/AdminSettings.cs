using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminSettings : UserControl
{
    public AdminSettings()
    {
        InitializeComponent();
        if (ManagementUi.IsDesigner) return;
        saveButton.Click += (_, _) => Save();
        resetButton.Click += (_, _) => ResetValues();
        Load += (_, _) => LoadValues();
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
        try { Database.EnsureManagementTables(); using var c = Database.GetConnection(); c.Open(); using var tx = c.BeginTransaction(); using (var profile = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", c, tx)) { profile.Parameters.AddWithValue("@name",adminName.Text.Trim()); profile.Parameters.AddWithValue("@email",adminEmail.Text.Trim()); profile.Parameters.AddWithValue("@id",UserSession.UserId.Value); profile.ExecuteNonQuery(); } if (changePassword && !PasswordSecurity.ChangePassword(c, tx, UserSession.UserId.Value, currentPassword.Text, newPassword.Text)) throw new InvalidOperationException("The current password is incorrect."); foreach (var kv in values) using (var cmd = new SqlCommand("IF EXISTS(SELECT 1 FROM dbo.SystemSettings WHERE setting_key=@key) UPDATE dbo.SystemSettings SET setting_value=@value WHERE setting_key=@key ELSE INSERT dbo.SystemSettings(setting_key,setting_value) VALUES(@key,@value)", c, tx)) { cmd.Parameters.AddWithValue("@key",kv.Key); cmd.Parameters.AddWithValue("@value",kv.Value); cmd.ExecuteNonQuery(); } tx.Commit(); UserSession.Start(UserSession.UserId.Value,UserSession.RoleId,adminName.Text.Trim(),adminEmail.Text.Trim()); if (FindForm() is MealCal.Forms.AdminHomePage.AdminHomePage adminHome) adminHome.RefreshUserIdentity(); currentPassword.Clear(); newPassword.Clear(); MessageBox.Show(this,"System settings saved.","MealCal",MessageBoxButtons.OK,MessageBoxIcon.Information); }
        catch(Exception ex){ManagementUi.ShowDbError(this,ex);}
    }
    private void ResetValues() { status.Text="Open"; hours.Text="7:00 AM - 5:00 PM"; prep.Value=15; threshold.Value=5; points.Value=10; redemption.Value=100; calories.Value=2000; soldAlert.Checked=orderAlert.Checked=stockAlert.Checked=true; }
    private static string Get(Dictionary<string,string> d,string k,string fallback)=>d.TryGetValue(k,out var v)?v:fallback;
    private static decimal Number(Dictionary<string,string> d,string k,decimal fallback)=>decimal.TryParse(Get(d,k,fallback.ToString()),out var v)?v:fallback;
    private static bool Flag(Dictionary<string,string> d,string k,bool fallback)=>bool.TryParse(Get(d,k,fallback.ToString()),out var v)?v:fallback;
}

