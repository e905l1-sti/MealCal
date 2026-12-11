using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Data;
using System.Drawing.Imaging;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class ProfileControl : UserControl
    {
        private int consumedCalories;

        // Initializes profile editing, photo upload, preferences and password actions.
        public ProfileControl()
        {
            InitializeComponent();
            if (ManagementUi.IsDesigner) return;

            cmbPickupWindow.SelectedIndex = 1;
            btnChangePhoto.Click += (_, _) => ChangePhoto();
            Disposed += (_, _) => picProfile.Image?.Dispose();
            btnEditProfile.Click += (_, _) => SetProfileEditing(true);
            btnSaveChanges.Click += (_, _) => SaveProfile();
            btnSaveCalorieGoal.Click += (_, _) => SavePreferences();
            btnUpdatePassword.Click += (_, _) => ChangePassword();
            btnViewRewards.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToRewards();
            Load += (_, _) => LoadProfile();
        }

        // Loads the student's profile, photo, preferences and account summaries.
        private void LoadProfile()
        {
            if (UserSession.UserId is not int userId) return;
            try
            {
                Database.EnsureManagementTables();
                using var connection = Database.GetConnection();
                connection.Open();
                int goal = Database.GetDailyCalorieTarget(connection, userId);
                using (var command = new SqlCommand(@"
                    SELECT u.full_name,u.email,u.contact_number,u.profile_photo,p.warn_calorie_goal,p.vegetarian,p.halal,p.low_sugar,p.nut_free,
                           p.pickup_window,p.notify_order_ready,p.notify_stock_alert,p.notify_reward_points
                    FROM dbo.Users u LEFT JOIN dbo.UserPreferences p ON p.user_id=u.user_id
                    WHERE u.user_id=@id", connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    using var reader = command.ExecuteReader();
                    if (!reader.Read()) return;
                    txtFullName.Text = Convert.ToString(reader["full_name"]) ?? string.Empty;
                    txtEmailAddress.Text = Convert.ToString(reader["email"]) ?? string.Empty;
                    txtID.Text = userId.ToString();
                    txtContactNum.Text = Convert.ToString(reader["contact_number"]) ?? string.Empty;
                    UpdateInitials();
                    DisplayPhoto(reader["profile_photo"] as byte[]);
                    chkWarnCalorieGoal.Checked = ReadFlag(reader, "warn_calorie_goal", true);
                    chkVegetarian.Checked = ReadFlag(reader, "vegetarian", false);
                    chkHalal.Checked = ReadFlag(reader, "halal", false);
                    chkLowSugar.Checked = ReadFlag(reader, "low_sugar", false);
                    chkNutFree.Checked = ReadFlag(reader, "nut_free", false);
                    chkOrderReady.Checked = ReadFlag(reader, "notify_order_ready", true);
                    chkStockAlerts.Checked = ReadFlag(reader, "notify_stock_alert", true);
                    chkRewardAlerts.Checked = ReadFlag(reader, "notify_reward_points", true);
                    string window = Convert.ToString(reader["pickup_window"]) ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(window) && !cmbPickupWindow.Items.Contains(window))
                        cmbPickupWindow.Items.Add(window);
                    cmbPickupWindow.SelectedItem = window;
                    if (cmbPickupWindow.SelectedIndex < 0) cmbPickupWindow.SelectedIndex = 1;
                }
                numDailyCalorieGoal.Value = Math.Clamp(goal, (int)numDailyCalorieGoal.Minimum, (int)numDailyCalorieGoal.Maximum);
                using (var intake = new SqlCommand(@"
                    SELECT ISNULL((SELECT SUM(i.calories*i.quantity)
                        FROM dbo.PickupOrders o INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                        WHERE o.user_id=@id AND CONVERT(date,o.order_date)=CONVERT(date,GETDATE())
                            AND o.order_status <> 'Cancelled'),0)
                         + ISNULL((SELECT SUM(c.calories_per_serving*c.serving_quantity)
                        FROM dbo.CalorieLogs c WHERE c.user_id=@id
                            AND CONVERT(date,c.logged_at)=CONVERT(date,GETDATE())),0)", connection))
                {
                    intake.Parameters.AddWithValue("@id", userId);
                    consumedCalories = Convert.ToInt32(intake.ExecuteScalar());
                }
                RefreshCalorieProgress(goal);
                using (var points = new SqlCommand(@"
                    SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed') THEN -ISNULL(points,0) ELSE ISNULL(points,0) END),0),
                        ISNULL(SUM(CASE WHEN transaction_type='Earned' AND YEAR(transaction_date)=YEAR(GETDATE())
                            AND MONTH(transaction_date)=MONTH(GETDATE()) THEN ISNULL(points,0) ELSE 0 END),0)
                    FROM dbo.PointTransactions WHERE user_id=@id", connection))
                {
                    points.Parameters.AddWithValue("@id", userId);
                    using var reader = points.ExecuteReader();
                    if (reader.Read())
                    {
                        lblRewardPoints.Text = $"{Convert.ToInt32(reader[0]):N0} pts";
                        label23.Text = $"{Convert.ToInt32(reader[1]):N0} pts";
                    }
                }
            }
            catch (Exception ex) { ShowError("Your profile could not be loaded.", ex); }
        }

        // Reads a database Boolean value or returns its supplied default.
        private static bool ReadFlag(SqlDataReader reader, string name, bool defaultValue) =>
            reader[name] == DBNull.Value ? defaultValue : Convert.ToBoolean(reader[name]);

        // Toggles whether personal profile fields can be edited and saved.
        private void SetProfileEditing(bool enabled)
        {
            txtFullName.ReadOnly = txtEmailAddress.ReadOnly = txtContactNum.ReadOnly = !enabled;
            btnSaveChanges.Enabled = enabled;
            btnEditProfile.Enabled = !enabled;
            if (enabled) txtFullName.Focus();
        }

        // Updates the fallback initials when a profile photo is not displayed.
        private void UpdateInitials()
        {
            string[] parts = txtFullName.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            lblInitials.Text = string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        }

        // Validates and saves personal information to the user's database record.
        private void SaveProfile()
        {
            if (UserSession.UserId is not int userId) return;
            string name = txtFullName.Text.Trim(), email = txtEmailAddress.Text.Trim(), contact = txtContactNum.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            { MessageBox.Show(this, "Enter your name and email address.", "MealCal"); return; }
            try { _ = new MailAddress(email); }
            catch { MessageBox.Show(this, "Enter a valid email address.", "MealCal"); return; }
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                using var command = new SqlCommand("UPDATE dbo.Users SET full_name=@name,email=@email,contact_number=@contact WHERE user_id=@id", connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.Add("@contact", SqlDbType.NVarChar, 40).Value = contact.Length == 0 ? DBNull.Value : contact;
                command.Parameters.AddWithValue("@id", userId);
                if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Your account could not be found.");
                UserSession.Start(userId, UserSession.RoleId, name, email);
                (FindForm() as UserHomePage)?.RefreshUserIdentity();
                UpdateInitials();
                SetProfileEditing(false);
                MessageBox.Show(this, "Your profile has been saved.", "MealCal");
            }
            catch (Exception ex) { ShowError("Your profile could not be saved.", ex); }
        }

        // Lets the user choose an image, validates it and saves a resized copy.
        private void ChangePhoto()
        {
            if (UserSession.UserId is not int userId) return;
            using var dialog = new OpenFileDialog { Title = "Choose your profile photo", Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                if (new FileInfo(dialog.FileName).Length > 5 * 1024 * 1024)
                    throw new InvalidOperationException("Choose an image smaller than 5 MB.");
                using var source = Image.FromFile(dialog.FileName);
                if (source.Width <= 0 || source.Height <= 0 || source.Width > 12000 || source.Height > 12000)
                    throw new InvalidOperationException("Choose an image with valid dimensions.");
                double scale = Math.Min(1d, 512d / Math.Max(source.Width, source.Height));
                using var thumbnail = new Bitmap(source, new Size(Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale))));
                using var stream = new MemoryStream();
                thumbnail.Save(stream, ImageFormat.Png);
                SaveProfilePhoto(userId, stream.ToArray());
                MessageBox.Show(this, "Your profile photo has been updated.", "MealCal");
            }
            catch (Exception ex) { ShowError("Your profile photo could not be updated.", ex); }
        }

        // Stores the processed image bytes in the student's database record.
        private void SaveProfilePhoto(int userId, byte[] photo)
        {
            using var connection = Database.GetConnection();
            connection.Open();
            using var command = new SqlCommand("UPDATE dbo.Users SET profile_photo=@photo WHERE user_id=@id", connection);
            command.Parameters.Add("@photo", SqlDbType.VarBinary, -1).Value = photo;
            command.Parameters.Add("@id", SqlDbType.Int).Value = userId;
            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Your account could not be found.");
            DisplayPhoto(photo);
        }

        // Decodes the saved picture and switches between photo and initials.
        private void DisplayPhoto(byte[]? bytes)
        {
            Image? photo = null;
            if (bytes is { Length: > 0 })
            {
                using var stream = new MemoryStream(bytes);
                using var loaded = Image.FromStream(stream);
                photo = new Bitmap(loaded);
            }
            var old = picProfile.Image;
            picProfile.Image = photo;
            lblInitials.Visible = photo is null;
            old?.Dispose();
        }

        // Saves personal dietary, pickup and notification preferences and the entered calorie target.
        private void SavePreferences()
        {
            if (UserSession.UserId is not int userId) return;
            int target = decimal.ToInt32(numDailyCalorieGoal.Value);
            try
            {
                Database.EnsureManagementTables();
                using var connection = Database.GetConnection();
                connection.Open();
                using var command = new SqlCommand(@"
                    IF NOT EXISTS(SELECT 1 FROM dbo.UserPreferences WHERE user_id=@id)
                        INSERT dbo.UserPreferences(user_id) VALUES(@id);
                    UPDATE dbo.UserPreferences
                    SET daily_calorie_target=@target,warn_calorie_goal=@warn,vegetarian=@vegetarian,
                        halal=@halal,low_sugar=@lowSugar,nut_free=@nutFree,pickup_window=@window,
                        notify_order_ready=@orderReady,notify_stock_alert=@stockAlerts,notify_reward_points=@rewardAlerts
                    WHERE user_id=@id;", connection);
                command.Parameters.AddWithValue("@id", userId);
                command.Parameters.AddWithValue("@target", target);
                command.Parameters.AddWithValue("@warn", chkWarnCalorieGoal.Checked);
                command.Parameters.AddWithValue("@vegetarian", chkVegetarian.Checked);
                command.Parameters.AddWithValue("@halal", chkHalal.Checked);
                command.Parameters.AddWithValue("@lowSugar", chkLowSugar.Checked);
                command.Parameters.AddWithValue("@nutFree", chkNutFree.Checked);
                command.Parameters.AddWithValue("@window", cmbPickupWindow.SelectedItem?.ToString() ?? "12:00 PM - 1:00 PM");
                command.Parameters.AddWithValue("@orderReady", chkOrderReady.Checked);
                command.Parameters.AddWithValue("@stockAlerts", chkStockAlerts.Checked);
                command.Parameters.AddWithValue("@rewardAlerts", chkRewardAlerts.Checked);
                command.ExecuteNonQuery();
                RefreshCalorieProgress(target);
                (FindForm() as UserHomePage)?.RefreshDailyCalorieStatus();
                MessageBox.Show(this, "Your daily calorie goal and preferences have been saved.", "MealCal");
            }
            catch (Exception ex) { ShowError("Your calorie goal and preferences could not be saved.", ex); }
        }

        // Updates the display of today's logged calories and the configured target.
        private void RefreshCalorieProgress(int goal)
        {
            lblCalorieIntake.Text = $"{consumedCalories:N0} / {goal:N0} kcal";
            prgDailyCalories.Maximum = Math.Max(1, goal);
            prgDailyCalories.Value = Math.Clamp(consumedCalories, 0, prgDailyCalories.Maximum);
        }

        // Verifies the current password and saves a secure hash of the new password.
        private void ChangePassword()
        {
            if (UserSession.UserId is not int userId) return;
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) || txtNewPassword.Text.Length < 8)
            { MessageBox.Show(this, "Enter your current password and a new password of at least 8 characters.", "MealCal"); return; }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            { MessageBox.Show(this, "The new password and confirmation do not match.", "MealCal"); return; }
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                if (!PasswordSecurity.ChangePassword(connection, null, userId, txtCurrentPassword.Text, txtNewPassword.Text))
                { MessageBox.Show(this, "The current password is incorrect.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                txtCurrentPassword.Clear(); txtNewPassword.Clear(); txtConfirmPassword.Clear();
                MessageBox.Show(this, "Your password has been changed.", "MealCal");
            }
            catch (Exception ex) { ShowError("Your password could not be changed.", ex); }
        }

        // Displays an explanatory error message when a profile action fails.
        private void ShowError(string message, Exception ex) => MessageBox.Show(this,
            message + "\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
