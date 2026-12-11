using System;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class HomeControl : UserControl
    {
        private readonly int userId;

        // Initializes the Home dashboard and connects featured meal and shortcut buttons.
        public HomeControl() : this(UserSession.UserId ?? 0) { }

        // Initializes the Home dashboard and connects featured meal and shortcut buttons.
        public HomeControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            if (ManagementUi.IsDesigner) return;
            Load += (_, _) =>
            {
                LoadDashboardData();
                UpdateInventoryPolling();
            };
            // Stop polling when this page is hidden or detached from the dashboard.
            VisibleChanged += (_, _) => UpdateInventoryPolling();
            ParentChanged += (_, _) => UpdateInventoryPolling();

            btnOrderFood.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToOrderFood();
            btnRewardsPoints.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToRewards();
            btnViewRewards.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToRewards();
            btnFeedback.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToFeedback();
            foreach (Panel card in GetFeaturedCards())
            {
                string? featuredFoodName = FeaturedName(card);

                if (string.IsNullOrWhiteSpace(featuredFoodName)) continue;
                foreach (Button button in card.Controls.OfType<Button>())
                    button.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToOrderFood(featuredFoodName);
            }

            lblWelcomeBack.Text = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Student!" : UserSession.FullName + "!";
        }

        // Returns the existing Designer-created featured meal cards.
        private Panel[] GetFeaturedCards() => new[] { panel6, panel7, panel8, panel9, panel10, panel11 };

        // Reads the meal name from a featured card.
        private static string? FeaturedName(Panel card) => card.Controls.OfType<Label>()
            .Where(label => label.Top <= 25 && !label.Text.Contains("kcal", StringComparison.OrdinalIgnoreCase)
                && !label.Text.StartsWith("₱", StringComparison.Ordinal))
            .OrderBy(label => label.Top).Select(label => label.Text.Trim()).FirstOrDefault();

        // Synchronizes featured prices, calories and availability with the live database.
        private void RefreshFeaturedInventory(SqlConnection connection)
        {
            var catalog = new Dictionary<string, (decimal Price, int Calories, int Stock, int Low, string Status)>(StringComparer.OrdinalIgnoreCase);
            using var command = new SqlCommand(@"
                SELECT m.item_name,m.price,m.calories,ISNULL(i.stock_quantity,0),
                       COALESCE(i.low_stock_level,(SELECT TRY_CONVERT(INT,setting_value) FROM dbo.SystemSettings WHERE setting_key='LowStockThreshold'),5),m.availability
                FROM dbo.MenuItems m LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id ORDER BY m.item_name", connection);
            using (var reader = command.ExecuteReader())
                while (reader.Read()) catalog[Convert.ToString(reader[0]) ?? ""] = (
                    reader.IsDBNull(1)?0:Convert.ToDecimal(reader[1]), reader.IsDBNull(2)?0:Convert.ToInt32(reader[2]),
                    Convert.ToInt32(reader[3]), Convert.ToInt32(reader[4]),
                    Convert.ToString(reader[5]) ?? "");
            foreach (Panel card in GetFeaturedCards())
            {
                string? name = FeaturedName(card);
                bool found = name != null && catalog.TryGetValue(name, out _);
                var data = found ? catalog[name!] : default;
                bool inStock = found && IsAvailable(data.Status) && data.Stock > 0;
                bool soldOut = found && IsSoldOut(data.Stock, data.Status);
                foreach (Button button in card.Controls.OfType<Button>()) button.Enabled = inStock;
                foreach (Label label in card.Controls.OfType<Label>())
                {
                    if (found && label.Text.StartsWith("₱", StringComparison.Ordinal)) label.Text = $"₱{data.Price:N2}";
                    else if (found && label.Text.Contains("kcal", StringComparison.OrdinalIgnoreCase)) label.Text = $"{data.Calories} kcal";
                    else if (label.Text is "In Stock" or "Low Stock" or "Sold Out" or "Unavailable")
                    {
                        label.Text = !found ? "Unavailable" : soldOut ? "Sold Out" : !inStock ? "Unavailable" : data.Stock <= data.Low ? "Low Stock" : "In Stock";
                        label.ForeColor = inStock ? (data.Stock <= data.Low ? Color.DarkOrange : Color.ForestGreen) : Color.Firebrick;
                    }
                }
            }
            // Show every matching item, not just the first one. Unavailable items are distinct from zero stock.
            var low = catalog.Where(x => IsAvailable(x.Value.Status) && x.Value.Stock > 0 && x.Value.Stock <= x.Value.Low)
                .OrderBy(x => x.Value.Stock).ThenBy(x => x.Key).ToArray();
            var sold = catalog.Where(x => IsSoldOut(x.Value.Stock, x.Value.Status)).OrderBy(x => x.Key).ToArray();
            var unavailable = catalog.Where(x => !IsAvailable(x.Value.Status) && !IsSoldOut(x.Value.Stock, x.Value.Status))
                .OrderBy(x => x.Key).ToArray();
            SetAlertText(txtLowStockAlerts, low.Length == 0 ? "No low-stock items" :
                $"Low stock ({low.Length})\r\n" + string.Join("\r\n", low.Select(x => $"{x.Key} ({x.Value.Stock} left)")));
            var soldLines = new List<string>();
            soldLines.Add(sold.Length == 0 ? "No sold-out items" : $"Sold out ({sold.Length})");
            soldLines.AddRange(sold.Select(x => x.Key));
            if (unavailable.Length > 0)
            {
                soldLines.Add($"Unavailable ({unavailable.Length})");
                soldLines.AddRange(unavailable.Select(x => x.Key));
            }
            SetAlertText(txtSoldOutAlerts, string.Join("\r\n", soldLines));

            // The blue announcement reflects the real operating status, hours and menu availability.
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var settingCommand = new SqlCommand("SELECT setting_key,setting_value FROM dbo.SystemSettings WHERE setting_key IN ('OperatingStatus','OperatingHours')", connection))
            using (var reader = settingCommand.ExecuteReader())
                while (reader.Read()) settings[Convert.ToString(reader[0]) ?? ""] = Convert.ToString(reader[1]) ?? "";
            string status = settings.TryGetValue("OperatingStatus", out var savedStatus) && !string.IsNullOrWhiteSpace(savedStatus) ? savedStatus : "Not set";
            string hours = settings.TryGetValue("OperatingHours", out var savedHours) && !string.IsNullOrWhiteSpace(savedHours) ? savedHours : "Not set";
            int available = catalog.Count(x => IsAvailable(x.Value.Status) && x.Value.Stock > 0);
            lblCanteenAnnouncement.Text = $"Canteen: {status}\nHours: {hours}\n{available} of {catalog.Count} menu items available\nUpdated {DateTime.Now:h:mm:ss tt}";
        }

        // Classifies the database status consistently with the order menu.
        private static bool IsAvailable(string status) => string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase);

        // Zero stock or an explicit sold-out status makes the item unavailable for purchase.
        private static bool IsSoldOut(int stock, string status) => stock <= 0 || string.Equals(status, "Sold Out", StringComparison.OrdinalIgnoreCase);

        // Change the alert only when its content changes, so the user's scroll position remains usable.
        private static void SetAlertText(TextBox field, string message)
        {
            if (field.Text != message) field.Text = message;
        }

        // Refresh stock data independently of calorie and points queries; never display static sample alerts as live data.
        private void RefreshInventoryAlerts()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                RefreshFeaturedInventory(connection);
            }
            catch
            {
                SetAlertText(txtLowStockAlerts, "Stock information unavailable");
                SetAlertText(txtSoldOutAlerts, "Sold-out information unavailable");
                lblCanteenAnnouncement.Text = "Cannot connect to inventory. Retrying automatically.";
            }
        }

        // Refresh inventory periodically only while Home is displayed.
        private void InventoryRefreshTimer_Tick(object? sender, EventArgs e) => RefreshInventoryAlerts();

        // Stop the Designer timer when navigating away, and resume when the page is shown again.
        private void UpdateInventoryPolling()
        {
            if (IsDisposed || Disposing) return;
            if (Visible && Parent != null) inventoryRefreshTimer.Start();
            else inventoryRefreshTimer.Stop();
        }

        // Loads the current student points, calorie summary and inventory alerts.
        private void LoadDashboardData()
        {
            RefreshInventoryAlerts();
            if (userId <= 0) return;
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using (SqlCommand points = new(@"
                    SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed')
                        THEN -ISNULL(points,0) ELSE ISNULL(points,0) END),0)
                    FROM dbo.PointTransactions WHERE user_id=@userId", connection))
                {
                    points.Parameters.AddWithValue("@userId", userId);
                    lblAvailablePoints.Text = Convert.ToInt32(points.ExecuteScalar()).ToString("N0") + " pts";
                }

                int goal = Database.GetDailyCalorieTarget(connection, userId);

                int calories;
                using (SqlCommand intake = new(@"
                    SELECT
                        ISNULL((SELECT SUM(i.calories * i.quantity)
                            FROM dbo.PickupOrders o
                            INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                            WHERE o.user_id=@userId AND CONVERT(date,o.order_date)=CONVERT(date,GETDATE())
                              AND o.order_status <> 'Cancelled'),0)
                        + ISNULL((SELECT SUM(c.calories_per_serving * c.serving_quantity)
                            FROM dbo.CalorieLogs c
                            WHERE c.user_id=@userId AND CONVERT(date,c.logged_at)=CONVERT(date,GETDATE())),0)", connection))
                {
                    intake.Parameters.AddWithValue("@userId", userId);
                    calories = Convert.ToInt32(intake.ExecuteScalar());
                }

                prgRewardProgress.Maximum = Math.Max(goal, calories);
                prgRewardProgress.Value = Math.Min(calories, prgRewardProgress.Maximum);
                lblCalorieConsumed.Text = $"{calories:N0}/{goal:N0} kcal";
                lblCaloriePercent.Text = Math.Round(calories * 100d / goal) + "%";
                if (FindForm() is UserHomePage userHome)
                    userHome.NotifyDailyCalorieStatus(calories, goal);
            }
            catch
            {
                // Keep the home page usable if the database is temporarily unavailable.
            }
        }

    }
}
