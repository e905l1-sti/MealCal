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
            Load += (_, _) => LoadDashboardData();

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
            var catalog = new Dictionary<string, (decimal Price, int Calories, int Stock, int Low, bool Available)>(StringComparer.OrdinalIgnoreCase);
            using var command = new SqlCommand(@"
                SELECT m.item_name,m.price,m.calories,ISNULL(i.stock_quantity,0),ISNULL(i.low_stock_level,5),m.availability
                FROM dbo.MenuItems m LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id ORDER BY m.item_name", connection);
            using (var reader = command.ExecuteReader())
                while (reader.Read()) catalog[Convert.ToString(reader[0]) ?? ""] = (
                    reader.IsDBNull(1)?0:Convert.ToDecimal(reader[1]), reader.IsDBNull(2)?0:Convert.ToInt32(reader[2]),
                    Convert.ToInt32(reader[3]), Convert.ToInt32(reader[4]),
                    string.Equals(Convert.ToString(reader[5]),"Available",StringComparison.OrdinalIgnoreCase));
            foreach (Panel card in GetFeaturedCards())
            {
                string? name = FeaturedName(card);
                bool found = name != null && catalog.TryGetValue(name, out _);
                var data = found ? catalog[name!] : default;
                bool inStock = found && data.Available && data.Stock > 0;
                foreach (Button button in card.Controls.OfType<Button>()) button.Enabled = inStock;
                foreach (Label label in card.Controls.OfType<Label>())
                {
                    if (found && label.Text.StartsWith("₱", StringComparison.Ordinal)) label.Text = $"₱{data.Price:N2}";
                    else if (found && label.Text.Contains("kcal", StringComparison.OrdinalIgnoreCase)) label.Text = $"{data.Calories} kcal";
                    else if (label.Text is "In Stock" or "Low Stock" or "Sold Out" or "Unavailable")
                    {
                        label.Text = !found ? "Unavailable" : !inStock ? "Sold Out" : data.Stock <= data.Low ? "Low Stock" : "In Stock";
                        label.ForeColor = inStock ? (data.Stock <= data.Low ? Color.DarkOrange : Color.ForestGreen) : Color.Firebrick;
                    }
                }
            }
            var low = catalog.Where(x => x.Value.Available && x.Value.Stock > 0 && x.Value.Stock <= x.Value.Low).OrderBy(x => x.Value.Stock).ToArray();
            var sold = catalog.Where(x => !x.Value.Available || x.Value.Stock == 0).ToArray();
            lbl.Text = low.Length == 0 ? "No low-stock items" : $"Low stock: {low[0].Key} ({low[0].Value.Stock} left)";
            label33.Text = sold.Length == 0 ? "No sold-out items" : $"Sold out: {sold[0].Key}";
        }

        // Loads the current student points, calorie summary and inventory alerts.
        private void LoadDashboardData()
        {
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

                RefreshFeaturedInventory(connection);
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
