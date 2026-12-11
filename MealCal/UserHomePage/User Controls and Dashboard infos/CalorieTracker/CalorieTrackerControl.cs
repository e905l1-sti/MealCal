using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class CalorieTrackerControl : UserControl
    {
        private readonly int userId;
        private int dailyGoal = 2000;

        private sealed class MenuItemOption
        {
            public int Id { get; init; }
            public string Name { get; init; } = string.Empty;
            public int Calories { get; init; }
            public override string ToString() => Name + " · " + Calories + " kcal";
        }

        private sealed record CalorieEntry(DateTime When, string Name, string Category, int Quantity, int CaloriesPerServing);

        public CalorieTrackerControl() : this(UserSession.UserId ?? 0) { }

        public CalorieTrackerControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            AutoScroll = true;
            cmbMealType.SelectedIndex = 0;
            cmbMealType.SelectedIndexChanged += (_, _) => RefreshTracker();
            btnAddItem.Click += AddCalorieLog_Click;
            Resize += (_, _) => ApplyResponsiveLayout();
            Load += (_, _) =>
            {
                LoadMenuItems();
                RefreshTracker();
            };
            ApplyResponsiveLayout();
        }

        private void LoadMenuItems()
        {
            if (userId <= 0) return;
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new(@"
                    SELECT menu_item_id,item_name,calories FROM dbo.MenuItems
                    WHERE ISNULL(availability,'Available') <> 'Sold Out'
                    ORDER BY item_name", connection);
                using SqlDataReader reader = command.ExecuteReader();
                cmbCanteenItem.Items.Clear();
                while (reader.Read())
                    cmbCanteenItem.Items.Add(new MenuItemOption
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Calories = reader.IsDBNull(2) ? 0 : reader.GetInt32(2)
                    });
                if (cmbCanteenItem.Items.Count > 0) cmbCanteenItem.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load menu items: " + ex.Message, "Calorie Tracker",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddCalorieLog_Click(object? sender, EventArgs e)
        {
            if (userId <= 0)
            {
                MessageBox.Show(this, "Sign in again to log calories for your account.", "Calorie Tracker",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cmbCanteenItem.SelectedItem is not MenuItemOption item)
            {
                MessageBox.Show(this, "Choose a menu item first.", "Calorie Tracker",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new(@"
                    INSERT dbo.CalorieLogs(user_id,item_name,meal_type,serving_quantity,calories_per_serving)
                    VALUES(@user,@item,@type,@quantity,@calories)", connection);
                command.Parameters.AddWithValue("@user", userId);
                command.Parameters.AddWithValue("@item", item.Name);
                command.Parameters.AddWithValue("@type", GuessMealType(item.Name));
                command.Parameters.AddWithValue("@quantity", Convert.ToInt32(numServingQuantity.Value));
                command.Parameters.AddWithValue("@calories", item.Calories);
                command.ExecuteNonQuery();
                RefreshTracker();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save calorie intake: " + ex.Message, "Calorie Tracker",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshTracker()
        {
            if (userId <= 0) return;
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                dailyGoal = Database.GetDailyCalorieTarget(connection, userId);

                DateTime today = DateTime.Today;
                DateTime weekStart = today.AddDays(-6);
                var entries = new List<CalorieEntry>();
                using (SqlCommand command = new(@"
                    SELECT o.user_id,o.order_date,i.item_name,i.quantity,i.calories
                    FROM dbo.PickupOrders o
                    INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                    WHERE o.order_status <> 'Cancelled' AND o.order_date >= @start AND o.order_date < @end
                    UNION ALL
                    SELECT user_id,logged_at,item_name,serving_quantity,calories_per_serving
                    FROM dbo.CalorieLogs WHERE logged_at >= @start AND logged_at < @end
                    ORDER BY 2 DESC", connection))
                {
                    command.Parameters.AddWithValue("@start", weekStart);
                    command.Parameters.AddWithValue("@end", today.AddDays(1));
                    using SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        if (reader.GetInt32(0) != userId) continue;
                        DateTime when = reader.GetDateTime(1);
                        string name = reader.GetString(2);
                        int quantity = Convert.ToInt32(reader[3]);
                        int calories = reader.IsDBNull(4) ? 0 : Convert.ToInt32(reader[4]);
                        entries.Add(new CalorieEntry(when, name, GuessMealType(name), quantity, calories));
                    }
                }

                string selectedType = cmbMealType.SelectedItem?.ToString() ?? "All Meals";
                var visibleEntries = entries.FindAll(entry => selectedType == "All Meals"
                    || string.Equals(entry.Category, selectedType, StringComparison.OrdinalIgnoreCase));
                dgvMealBreakdown.Rows.Clear();
                foreach (CalorieEntry entry in visibleEntries.FindAll(entry => entry.When.Date == today))
                    dgvMealBreakdown.Rows.Add(entry.When.ToString("h:mm tt"), entry.Name, entry.Category,
                        entry.Quantity, entry.Quantity * entry.CaloriesPerServing);

                int todayCalories = 0;
                var weekly = new Dictionary<DateTime, int>();
                for (int day = 0; day < 7; day++) weekly[today.AddDays(-day)] = 0;
                foreach (CalorieEntry entry in entries)
                {
                    int total = entry.Quantity * entry.CaloriesPerServing;
                    if (entry.When.Date == today) todayCalories += total;
                    if (weekly.ContainsKey(entry.When.Date)) weekly[entry.When.Date] += total;
                }

                lblCaloriesConsumed.Text = todayCalories.ToString("N0");
                lblCalorieGoal.Text = dailyGoal.ToString("N0") + " kcal";
                lblCaloriesRemaining.Text = Math.Max(0, dailyGoal - todayCalories).ToString("N0") + " kcal remaining";
                lblDailyPercentage.Text = Math.Round(todayCalories * 100d / dailyGoal).ToString("N0") + "% of daily goal";
                lblHighlightCalories.Text = Math.Max(0, dailyGoal - todayCalories).ToString("N0") + " kcal left for today";
                lblTrackStatus.Text = todayCalories > dailyGoal ? "OVER GOAL" : todayCalories >= dailyGoal * 0.75 ? "ON TRACK" : "IN PROGRESS";
                lblTotalCalories.Text = todayCalories.ToString("N0") + " kcal";
                lblTotalLogged.Text = dgvMealBreakdown.Rows.Count.ToString("N0") + " items";
                progressDailyCalories.Maximum = Math.Max(dailyGoal, todayCalories);
                progressDailyCalories.Value = Math.Min(todayCalories, progressDailyCalories.Maximum);

                dgvWeeklySummary.Rows.Clear();
                for (int day = 6; day >= 0; day--)
                {
                    DateTime date = today.AddDays(-day);
                    dgvWeeklySummary.Rows.Add(date.ToString("ddd, MMM d"), weekly[date].ToString("N0") + " kcal", dailyGoal.ToString("N0") + " kcal");
                }
                if (FindForm() is UserHomePage userHome)
                    userHome.NotifyDailyCalorieStatus(todayCalories, dailyGoal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load calorie history. Check the database tables.\n\n" + ex.Message,
                    "Calorie Tracker", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GuessMealType(string name)
        {
            string value = name.ToLowerInvariant();
            if (value.Contains("water") || value.Contains("tea") || value.Contains("coke")
                || value.Contains("cola") || value.Contains("dew") || value.Contains("sprite")
                || value.Contains("juice") || value.Contains("nova")) return "Beverages";
            if (value.Contains("chips") || value.Contains("cracker") || value.Contains("mobys")
                || value.Contains("pillows") || value.Contains("cheese") || value.Contains("snack")) return "Snacks";
            return "Rice Meals";
        }

        private void ApplyResponsiveLayout()
        {
            int width = Math.Max(Width, 1055);
            int height = Math.Max(Height, 690);
            int margin = 20;
            int gap = 18;
            int leftWidth = Math.Max(600, (width - 2 * margin - gap) * 2 / 3);
            int rightWidth = Math.Max(320, width - 2 * margin - gap - leftWidth);
            int rightX = margin + leftWidth + gap;

            pnlDailySummary.Location = new Point(margin, 85);
            pnlDailySummary.Width = (width - 2 * margin - gap) / 2;
            pnlNutritionHighlights.Location = new Point(pnlDailySummary.Right + gap, 85);
            pnlNutritionHighlights.Width = width - margin - pnlNutritionHighlights.Left;
            progressDailyCalories.Width = Math.Max(180, pnlDailySummary.Width - 30);

            pnlMealBreakdown.Location = new Point(margin, 225);
            pnlMealBreakdown.Size = new Size(leftWidth, 230);
            dgvMealBreakdown.Width = leftWidth - 76;
            pnlAddCalorieIntake.Location = new Point(rightX, 225);
            pnlAddCalorieIntake.Size = new Size(rightWidth, 230);
            cmbCanteenItem.Width = rightWidth - 30;
            btnAddItem.Location = new Point(rightWidth - btnAddItem.Width - 16, btnAddItem.Top);

            pnlWeeklySummary.Location = new Point(margin, 470);
            pnlWeeklySummary.Size = new Size(leftWidth, Math.Max(200, height - 490));
            dgvWeeklySummary.Width = leftWidth - 30;
            dgvWeeklySummary.Height = Math.Max(145, pnlWeeklySummary.ClientSize.Height - 44);
            dgvWeeklySummary.ColumnHeadersHeight = 24;
            dgvWeeklySummary.RowTemplate.Height = 18;
            pnlNutritionTips.Location = new Point(rightX, 470);
            pnlNutritionTips.Size = new Size(rightWidth, Math.Max(200, height - 490));
        }
    }
}
