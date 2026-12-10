using System;
using System.Data;
using System.Drawing;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class SettingsControl : UserControl
    {
        private static readonly Color Ink = Color.FromArgb(37, 66, 78);
        private static readonly Color Accent = Color.FromArgb(255, 72, 0);
        private static readonly Color Muted = Color.FromArgb(112, 126, 137);

        private readonly TextBox fullName = new();
        private readonly TextBox email = new();
        private readonly TextBox accountId = new();
        private readonly TextBox roleName = new();
        private readonly TextBox currentPassword = new();
        private readonly TextBox newPassword = new();
        private readonly TextBox confirmPassword = new();
        private readonly ComboBox calorieTarget = new();
        private readonly ComboBox pickupWindow = new();
        private readonly CheckBox warnOnCalories = new() { Text = "Warn me when an order exceeds my daily calorie target", AutoSize = true };
        private readonly CheckBox vegetarian = new() { Text = "Vegetarian", AutoSize = true };
        private readonly CheckBox halal = new() { Text = "Halal", AutoSize = true };
        private readonly CheckBox lowSugar = new() { Text = "Low-sugar", AutoSize = true };
        private readonly CheckBox nutFree = new() { Text = "Nut-free", AutoSize = true };
        private readonly CheckBox orderReady = new() { Text = "Order ready for pick-up", AutoSize = true };
        private readonly CheckBox stockAlerts = new() { Text = "Low stock / sold out alerts", AutoSize = true };
        private readonly CheckBox rewardAlerts = new() { Text = "Reward points earned alerts", AutoSize = true };

        public SettingsControl()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(245, 246, 248);
            AutoScroll = true;
            BuildSettingsLayout();
            Load += (_, _) => LoadSettings();
        }

        private void BuildSettingsLayout()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BackColor,
                Padding = new Padding(18, 14, 18, 14),
                ColumnCount = 1,
                RowCount = 4
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

            var header = new Panel { Dock = DockStyle.Fill };
            header.Controls.Add(new Label
            {
                Text = "Settings", AutoSize = true, Location = new Point(2, 0),
                Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Ink
            });
            header.Controls.Add(new Label
            {
                Text = "Manage your account, calorie preferences, and ordering notifications.",
                AutoSize = true, Location = new Point(4, 40), ForeColor = Muted,
                Font = new Font("Segoe UI", 9)
            });
            layout.Controls.Add(header, 0, 0);

            var upper = TwoColumnRow();
            upper.Controls.Add(BuildAccountCard(), 0, 0);
            upper.Controls.Add(BuildSecurityCard(), 1, 0);
            layout.Controls.Add(upper, 0, 1);

            var lower = TwoColumnRow();
            lower.Controls.Add(BuildCalorieCard(), 0, 0);
            lower.Controls.Add(BuildOrderingCard(), 1, 0);
            layout.Controls.Add(lower, 0, 2);

            var actions = new Panel { Dock = DockStyle.Fill };
            actions.Controls.Add(new Label
            {
                Text = "System and role controls are available to staff and administrators.",
                AutoSize = true, ForeColor = Muted, Font = new Font("Segoe UI", 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top, Location = new Point(360, 18)
            });
            var reset = MakeButton("Reset Defaults", filled: false);
            reset.Size = new Size(132, 38);
            reset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            reset.Location = new Point(Width - 300, 5);
            reset.Click += (_, _) => ResetDefaults();
            actions.Controls.Add(reset);
            var save = MakeButton("Save Settings", filled: true);
            save.Size = new Size(150, 38);
            save.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            save.Location = new Point(Width - 156, 5);
            save.Click += (_, _) => SaveSettings();
            actions.Controls.Add(save);
            actions.Resize += (_, _) =>
            {
                reset.Location = new Point(actions.ClientSize.Width - 300, 5);
                save.Location = new Point(actions.ClientSize.Width - 156, 5);
            };
            layout.Controls.Add(actions, 0, 3);
            Controls.Add(layout);

            calorieTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            calorieTarget.Items.AddRange(new object[] { "1,500 kcal", "2,000 kcal", "2,500 kcal", "3,000 kcal" });
            pickupWindow.DropDownStyle = ComboBoxStyle.DropDownList;
            pickupWindow.Items.AddRange(new object[] { "11:00 AM - 12:00 PM", "12:00 PM - 1:00 PM", "1:00 PM - 2:00 PM", "2:00 PM - 3:00 PM", "3:00 PM - 4:00 PM" });
            foreach (TextBox box in new[] { accountId, roleName, currentPassword, newPassword, confirmPassword }) box.Font = new Font("Segoe UI", 9);
            accountId.ReadOnly = roleName.ReadOnly = true;
            currentPassword.UseSystemPasswordChar = newPassword.UseSystemPasswordChar = confirmPassword.UseSystemPasswordChar = true;
        }

        private static TableLayoutPanel TwoColumnRow()
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.FromArgb(245, 246, 248), Padding = new Padding(0, 5, 0, 5) };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            return row;
        }

        private Panel MakeCard(string title, out TableLayoutPanel body)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Padding = new Padding(16), Margin = new Padding(4) };
            card.Controls.Add(new Label { Text = title, AutoSize = true, Location = new Point(16, 12), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Ink });
            body = new TableLayoutPanel { Location = new Point(16, 44), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.White, ColumnCount = 2, RowCount = 2, Padding = new Padding(0, 4, 0, 0) };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            card.Controls.Add(body);
            TableLayoutPanel bodyPanel = body;
            card.Resize += (_, _) => bodyPanel.Size = new Size(Math.Max(0, card.ClientSize.Width - 34), Math.Max(0, card.ClientSize.Height - 58));
            return card;
        }

        private Control BuildAccountCard()
        {
            var card = MakeCard("Account & Profile", out var body);
            body.Controls.Add(Field("Full Name", fullName), 0, 0);
            body.Controls.Add(Field("Account ID", accountId), 1, 0);
            body.Controls.Add(Field("Email Address", email), 0, 1);
            body.Controls.Add(Field("Role", roleName), 1, 1);
            return card;
        }

        private Control BuildSecurityCard()
        {
            var card = MakeCard("Password & Security", out var body);
            body.ColumnStyles[0].SizeType = SizeType.Percent;
            body.ColumnStyles[0].Width = 50;
            body.ColumnStyles[1].SizeType = SizeType.Percent;
            body.ColumnStyles[1].Width = 50;
            body.RowCount = 3;
            body.RowStyles.Clear();
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 32));
            body.Controls.Add(Field("Current Password", currentPassword), 0, 0);
            body.Controls.Add(Field("New Password", newPassword), 1, 0);
            body.Controls.Add(Field("Confirm Password", confirmPassword), 0, 1);
            var change = MakeButton("Change Password", filled: false);
            change.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            change.Size = new Size(150, 34);
            change.Click += (_, _) => ChangePassword();
            body.Controls.Add(change, 1, 1);
            return card;
        }

        private Control BuildCalorieCard()
        {
            var card = MakeCard("Calorie & Dietary Preferences", out var body);
            body.Controls.Add(Field("Daily Calorie Target", calorieTarget), 0, 0);
            body.Controls.Add(warnOnCalories, 1, 0);
            var diets = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, BackColor = Color.White };
            diets.Controls.Add(vegetarian);
            diets.Controls.Add(halal);
            diets.Controls.Add(lowSugar);
            diets.Controls.Add(nutFree);
            body.Controls.Add(diets, 0, 1);
            body.SetColumnSpan(diets, 2);
            return card;
        }

        private Control BuildOrderingCard()
        {
            var card = MakeCard("Ordering & Notification Preferences", out var body);
            body.Controls.Add(Field("Default Pick-Up Window", pickupWindow), 0, 0);
            var notifications = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White };
            notifications.Controls.Add(orderReady);
            notifications.Controls.Add(stockAlerts);
            notifications.Controls.Add(rewardAlerts);
            body.Controls.Add(notifications, 1, 0);
            body.SetRowSpan(notifications, 2);
            return card;
        }

        private static Control Field(string caption, Control input)
        {
            input.Dock = DockStyle.Fill;
            input.Font = new Font("Segoe UI", 9);
            if (input is TextBox textBox) textBox.BorderStyle = BorderStyle.FixedSingle;
            if (input is ComboBox combo) combo.Margin = new Padding(0, 2, 8, 4);
            var field = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 0, 8, 3), BackColor = Color.White };
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            field.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Muted }, 0, 0);
            field.Controls.Add(input, 0, 1);
            return field;
        }

        private static Button MakeButton(string text, bool filled)
        {
            var button = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = filled ? Accent : Color.White,
                ForeColor = filled ? Color.White : Ink,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = filled ? Accent : Color.Silver;
            return button;
        }

        private void LoadSettings()
        {
            if (UserSession.UserId is not int userId) return;
            try
            {
                Database.EnsureManagementTables();
                using var connection = Database.GetConnection();
                connection.Open();
                using (var init = new SqlCommand("IF NOT EXISTS(SELECT 1 FROM dbo.UserPreferences WHERE user_id=@id) INSERT dbo.UserPreferences(user_id) VALUES(@id)", connection))
                {
                    init.Parameters.AddWithValue("@id", userId);
                    init.ExecuteNonQuery();
                }
                using var command = new SqlCommand(@"
                    SELECT u.full_name,u.email,u.role_id,p.daily_calorie_target,p.warn_calorie_goal,
                           p.vegetarian,p.halal,p.low_sugar,p.nut_free,p.pickup_window,
                           p.notify_order_ready,p.notify_stock_alert,p.notify_reward_points
                    FROM dbo.Users u
                    INNER JOIN dbo.UserPreferences p ON p.user_id=u.user_id
                    WHERE u.user_id=@id", connection);
                command.Parameters.AddWithValue("@id", userId);
                using var reader = command.ExecuteReader();
                if (!reader.Read()) return;
                fullName.Text = Convert.ToString(reader["full_name"]) ?? string.Empty;
                email.Text = Convert.ToString(reader["email"]) ?? string.Empty;
                accountId.Text = userId.ToString();
                roleName.Text = Convert.ToInt32(reader["role_id"]) switch { 1 => "Student", 2 => "Canteen Staff", 3 => "Admin", _ => "User" };
                SelectCalorieTarget(Convert.ToInt32(reader["daily_calorie_target"]));
                warnOnCalories.Checked = Convert.ToBoolean(reader["warn_calorie_goal"]);
                vegetarian.Checked = Convert.ToBoolean(reader["vegetarian"]);
                halal.Checked = Convert.ToBoolean(reader["halal"]);
                lowSugar.Checked = Convert.ToBoolean(reader["low_sugar"]);
                nutFree.Checked = Convert.ToBoolean(reader["nut_free"]);
                pickupWindow.SelectedItem = Convert.ToString(reader["pickup_window"]);
                if (pickupWindow.SelectedIndex < 0) pickupWindow.SelectedIndex = 1;
                orderReady.Checked = Convert.ToBoolean(reader["notify_order_ready"]);
                stockAlerts.Checked = Convert.ToBoolean(reader["notify_stock_alert"]);
                rewardAlerts.Checked = Convert.ToBoolean(reader["notify_reward_points"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Settings could not be loaded.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveSettings()
        {
            if (UserSession.UserId is not int userId) return;
            if (string.IsNullOrWhiteSpace(fullName.Text) || string.IsNullOrWhiteSpace(email.Text))
            {
                MessageBox.Show(this, "Enter your name and email address.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try { _ = new MailAddress(email.Text.Trim()); }
            catch
            {
                MessageBox.Show(this, "Enter a valid email address.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using (var profile = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email WHERE user_id=@id", connection, transaction))
                {
                    profile.Parameters.AddWithValue("@name", fullName.Text.Trim());
                    profile.Parameters.AddWithValue("@email", email.Text.Trim());
                    profile.Parameters.AddWithValue("@id", userId);
                    if (profile.ExecuteNonQuery() != 1) throw new InvalidOperationException("Your account could not be found.");
                }
                using (var preferences = new SqlCommand(@"
                    UPDATE dbo.UserPreferences
                    SET daily_calorie_target=@target,warn_calorie_goal=@warn,vegetarian=@vegetarian,
                        halal=@halal,low_sugar=@lowSugar,nut_free=@nutFree,pickup_window=@window,
                        notify_order_ready=@orderReady,notify_stock_alert=@stockAlerts,notify_reward_points=@rewardAlerts
                    WHERE user_id=@id", connection, transaction))
                {
                    preferences.Parameters.AddWithValue("@target", CalorieTargetValue());
                    preferences.Parameters.AddWithValue("@warn", warnOnCalories.Checked);
                    preferences.Parameters.AddWithValue("@vegetarian", vegetarian.Checked);
                    preferences.Parameters.AddWithValue("@halal", halal.Checked);
                    preferences.Parameters.AddWithValue("@lowSugar", lowSugar.Checked);
                    preferences.Parameters.AddWithValue("@nutFree", nutFree.Checked);
                    preferences.Parameters.AddWithValue("@window", pickupWindow.SelectedItem?.ToString() ?? "12:00 PM - 1:00 PM");
                    preferences.Parameters.AddWithValue("@orderReady", orderReady.Checked);
                    preferences.Parameters.AddWithValue("@stockAlerts", stockAlerts.Checked);
                    preferences.Parameters.AddWithValue("@rewardAlerts", rewardAlerts.Checked);
                    preferences.Parameters.AddWithValue("@id", userId);
                    if (preferences.ExecuteNonQuery() != 1) throw new InvalidOperationException("Your preferences could not be saved.");
                }
                transaction.Commit();
                UserSession.Start(userId, UserSession.RoleId, fullName.Text.Trim(), email.Text.Trim());
                if (FindForm() is UserHomePage userHome) userHome.RefreshUserIdentity();
                MessageBox.Show(this, "Your settings have been saved.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Settings could not be saved.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangePassword()
        {
            if (UserSession.UserId is not int userId) return;
            if (string.IsNullOrWhiteSpace(currentPassword.Text) || string.IsNullOrWhiteSpace(newPassword.Text))
            {
                MessageBox.Show(this, "Enter your current password and a new password.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (newPassword.Text != confirmPassword.Text)
            {
                MessageBox.Show(this, "The new password and confirmation do not match.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                using var command = new SqlCommand("UPDATE dbo.Users SET password_hash=@new WHERE user_id=@id AND password_hash=@current", connection);
                command.Parameters.AddWithValue("@new", newPassword.Text);
                command.Parameters.AddWithValue("@id", userId);
                command.Parameters.AddWithValue("@current", currentPassword.Text);
                if (command.ExecuteNonQuery() != 1)
                {
                    MessageBox.Show(this, "The current password is incorrect.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                currentPassword.Clear(); newPassword.Clear(); confirmPassword.Clear();
                MessageBox.Show(this, "Your password has been changed.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Password could not be changed.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetDefaults()
        {
            SelectCalorieTarget(2000);
            warnOnCalories.Checked = true;
            vegetarian.Checked = halal.Checked = lowSugar.Checked = nutFree.Checked = false;
            pickupWindow.SelectedItem = "12:00 PM - 1:00 PM";
            orderReady.Checked = stockAlerts.Checked = rewardAlerts.Checked = true;
        }

        private void SelectCalorieTarget(int target)
        {
            string text = target switch
            {
                <= 1750 => "1,500 kcal",
                <= 2250 => "2,000 kcal",
                <= 2750 => "2,500 kcal",
                _ => "3,000 kcal"
            };
            calorieTarget.SelectedItem = text;
        }

        private int CalorieTargetValue() => calorieTarget.SelectedItem?.ToString() switch
        {
            "1,500 kcal" => 1500,
            "2,500 kcal" => 2500,
            "3,000 kcal" => 3000,
            _ => 2000
        };
    }
}
