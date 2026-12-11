
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;

namespace MealCal
{
    public partial class UserFoodControl : UserControl
    {
        private readonly int userId;
        private int currentPointBalance;
        private HashSet<string>? liveMenuNames;
        private readonly Dictionary<string, int> pointsByFoodName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int, int> pointsByMenuItemId = new Dictionary<int, int>();

        // Initializes ordering, pickup time, menu cards, categories and point balance.
        public UserFoodControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            if (ManagementUi.IsDesigner) return;

            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;

            SetActiveCategory(btnAll);
            timePickUp.Value = DateTime.Now;
            timePickUp.ValueChanged += timePickUp_ValueChanged;
            lblPickUpTime.Text = timePickUp.Value.ToString("hh:mm tt");

            ConnectAddButtons();
            LoadMenuCatalog();
            FilterFoodItems("All");
            LoadPointBalance();
            UpdateTotals();
        }

        // Associates existing Designer menu-card buttons with food names and point values.
        private void ConnectAddButtons()
        {
            foreach (Control card in flpFoodItems.Controls)
            {
                if (card is not Panel panel) continue;

                Button? addButton = panel.Controls.OfType<Button>().FirstOrDefault();
                Label? foodLabel = panel.Controls.OfType<Label>()
                    .Where(label => !IsPointsLabel(label.Text))
                    .OrderBy(label => label.Top).FirstOrDefault();
                Label? pointsLabel = panel.Controls.OfType<Label>()
                    .FirstOrDefault(label => IsPointsLabel(label.Text));

                if (addButton != null && foodLabel != null)
                {
                    string foodName = foodLabel.Text.Trim();
                    pointsByFoodName[foodName] = ReadPoints(pointsLabel?.Text);
                    AddButton(addButton, foodName);
                }
            }
        }

        // Synchronizes menu cards with database prices, availability, category and inventory.
        private void LoadMenuCatalog()
        {
            using var connection = Database.GetConnection();
            connection.Open();
            int pointsPer100 = 10;
            using (var rate = new SqlCommand("SELECT TRY_CONVERT(INT,setting_value) FROM dbo.SystemSettings WHERE setting_key='PointsPer100'", connection))
                if (rate.ExecuteScalar() is int configured) pointsPer100 = Math.Max(0, configured);
            using var command = new SqlCommand(@"
                SELECT m.menu_item_id,m.item_name,m.price,m.calories,m.availability,
                       ISNULL(i.stock_quantity,0),c.category_name
                FROM dbo.MenuItems m LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id
                LEFT JOIN dbo.Categories c ON c.category_id=m.category_id ORDER BY m.menu_item_id", connection);
            using var reader = command.ExecuteReader();
            var cards = flpFoodItems.Controls.OfType<Panel>().Select(card => (Card: card, Button: card.Controls.OfType<Button>().FirstOrDefault()))
                .Where(x => x.Button?.Tag is string)
                .GroupBy(x => FoodImages.Key((string)x.Button!.Tag!))
                .ToDictionary(group => group.Key, group => group.First().Card);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            flpFoodItems.SuspendLayout();
            try
            {
                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader[0]);
                    string name = Convert.ToString(reader[1]) ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    decimal price = reader[2] == DBNull.Value ? 0 : Convert.ToDecimal(reader[2]);
                    int calories = reader[3] == DBNull.Value ? 0 : Convert.ToInt32(reader[3]);
                    bool available = string.Equals(Convert.ToString(reader[4]), "Available", StringComparison.OrdinalIgnoreCase) && Convert.ToInt32(reader[5]) > 0;
                    int points = decimal.ToInt32(Math.Floor(Math.Max(0, price) * pointsPer100 / 100));
                    string category = Convert.ToString(reader[6]) ?? string.Empty;
                    names.Add(name); pointsByFoodName[name] = points; pointsByMenuItemId[id] = points;
                    if (!cards.Remove(FoodImages.Key(name), out Panel? card))
                    {
                        card = CreateMenuCard(name);
                        flpFoodItems.Controls.Add(card);
                    }
                    // Keep the actual database name for ordering, while reusing its correctly matched photo.
                    var foodLabel = card.Controls.OfType<Label>().Where(label => !IsPointsLabel(label.Text)).OrderBy(label => label.Top).FirstOrDefault();
                    if (foodLabel != null) foodLabel.Text = name;
                    var picture = card.Controls.OfType<PictureBox>().FirstOrDefault();
                    if (picture != null) picture.Image = FoodImages.FindPhoto(name) ?? picture.Image ?? FoodImages.GetPhoto(name);
                    string? normalized = NormalizeCategory(category);
                    if (normalized != null) card.Tag = normalized;
                    foreach (Label label in card.Controls.OfType<Label>())
                    {
                        if (label.Text.StartsWith("₱", StringComparison.Ordinal)) label.Text = $"₱{price:N2}";
                        else if (label.Text.Contains("kcal", StringComparison.OrdinalIgnoreCase)) label.Text = $"{calories} kcal";
                        else if (IsPointsLabel(label.Text)) label.Text = $"{points} pts";
                    }
                    Button? button = card.Controls.OfType<Button>().FirstOrDefault();
                    if (button != null) { button.Tag = name; button.Enabled = available; button.Text = available ? "+ Add" : "Sold Out"; }
                }
                liveMenuNames = names;
            }
            finally { flpFoodItems.ResumeLayout(); }
        }

        // Maps database category names to the supported menu filters.
        private static string? NormalizeCategory(string category)
        {
            if (category.Contains("rice", StringComparison.OrdinalIgnoreCase) || category.Contains("meal", StringComparison.OrdinalIgnoreCase)) return "Rice Meals";
            if (category.Contains("snack", StringComparison.OrdinalIgnoreCase) || category.Contains("bread", StringComparison.OrdinalIgnoreCase)) return "Snacks";
            if (category.Contains("beverage", StringComparison.OrdinalIgnoreCase) || category.Contains("drink", StringComparison.OrdinalIgnoreCase)) return "Beverages";
            return null;
        }

        // Creates a matching card for food added in the database after design time.
        private Panel CreateMenuCard(string name)
        {
            var card = new Panel { Size = panel2.Size, Margin = panel2.Margin, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(new PictureBox { Location = new Point(2,0), Size = new Size(150,84), BackColor = Color.WhiteSmoke, SizeMode = PictureBoxSizeMode.Zoom, Image = FoodImages.GetPhoto(name) });
            card.Controls.Add(new Label { Text = name, Location = new Point(9,87), Size = new Size(94,17), AutoEllipsis = true, Font = new Font("Segoe UI",8.25F,FontStyle.Bold), ForeColor = Color.Black });
            card.Controls.Add(new Label { Text = "₱0.00", Location = new Point(9,104), AutoSize = true, Font = new Font("Segoe UI",9F,FontStyle.Bold), ForeColor = Color.Brown });
            card.Controls.Add(new Label { Text = "0 kcal", Location = new Point(9,119), Size = new Size(68,20), BackColor = Color.LemonChiffon, ForeColor = Color.Brown });
            card.Controls.Add(new Label { Text = "0 pts", Location = new Point(103,91), Size = new Size(48,20), BackColor = Color.Honeydew, ForeColor = Color.DarkSlateGray, TextAlign = ContentAlignment.MiddleCenter });
            var button = new Button { Text = "+ Add", Location = new Point(81,114), Size = new Size(71,25), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI",9F,FontStyle.Bold) };
            card.Controls.Add(button);
            AddButton(button,name);
            return card;
        }

        // Identifies labels displaying reward points rather than the food name.
        private static bool IsPointsLabel(string? text)
        {
            string value = text?.Trim() ?? "";
            return value.EndsWith("pt", StringComparison.OrdinalIgnoreCase)
                || value.EndsWith("pts", StringComparison.OrdinalIgnoreCase);
        }

        // Extracts a numeric points value from a label.
        private static int ReadPoints(string? text)
        {
            string firstWord = (text ?? "").Trim().Split(' ')[0];
            return int.TryParse(firstWord, out int points) ? points : 0;
        }

        // Connects an Add button to a food item and records its identifying tag.
        private void AddButton(Button button, string foodName)
        {
            button.Tag = foodName;
            button.Click += AddFood_Click;
        }

        // Adds a meal selected on the Home dashboard to the cart.
        public void AddFeaturedFoodToOrder(string foodName)
        {
            AddFoodToOrder(foodName);
        }

        // Queries the student's current earned-minus-redeemed points balance.
        private void LoadPointBalance()
        {
            using (SqlConnection con = Database.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT ISNULL(SUM(CASE
                    WHEN transaction_type IN ('Redeem', 'Redeemed') THEN -ISNULL(points, 0)
                    ELSE ISNULL(points, 0) END), 0)
                FROM dbo.PointTransactions WHERE user_id = @userId;", con))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                con.Open();
                currentPointBalance = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Shows cards that match the selected category and search text.
        private void FilterFoodItems(string category)
        {
            string searchText = txtSearchMenu.Text.Trim();

            foreach (Control control in flpFoodItems.Controls)
            {
                if (control is not Panel foodCard) continue;

                string? name = foodCard.Controls.OfType<Button>().FirstOrDefault()?.Tag as string;
                bool matchesCategory = category == "All"
                    || string.Equals(foodCard.Tag?.ToString(), category, StringComparison.OrdinalIgnoreCase);
                bool matchesSearch = name != null && name.Contains(searchText, StringComparison.OrdinalIgnoreCase);
                bool exists = name != null && (liveMenuNames == null || liveMenuNames.Contains(name));
                foodCard.Visible = exists && matchesCategory && matchesSearch;
            }
        }

        // Refreshes the food list when the search text changes.
        private void txtSearchMenu_TextChanged(object? sender, EventArgs e)
        {
            string category = btnAll.BackColor == Color.OrangeRed ? "All"
                : btnRiceMeals.BackColor == Color.OrangeRed ? "Rice Meals"
                : btnSnacks.BackColor == Color.OrangeRed ? "Snacks"
                : "Beverages";
            FilterFoodItems(category);
        }

        // Reserved Designer label click handler; no additional action.
        private void label112_Click(object sender, EventArgs e) { }
        // Reserved Designer label click handler; no additional action.
        private void label109_Click(object sender, EventArgs e) { }
        // Reserved Designer label click handler; no additional action.
        private void label107_Click(object sender, EventArgs e) { }

        // Calculates the reward points represented by the current cart.
        private int GetPointsForOrder()
        {
            int totalPoints = 0;
            foreach (DataGridViewRow row in dgvOrderSummary.Rows)
            {
                int menuItemId = Convert.ToInt32(row.Tag);
                int quantity = Convert.ToInt32(row.Cells["colQty"].Value);
                if (pointsByMenuItemId.TryGetValue(menuItemId, out int points))
                    totalPoints += points * quantity;
            }
            return totalPoints;
        }

        // Updates the pickup time shown in the order summary.
        private void timePickUp_ValueChanged(object? sender, EventArgs e)
        {
            lblPickUpTime.Text = timePickUp.Value.ToString("hh:mm tt");
        }

        // Adds the chosen food to the cart or increments its quantity.
        private void AddFood_Click(object? sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is string foodName)
                AddFoodToOrder(foodName);
        }

        // Adds one portion using the same live stock validation for the menu button and the cart's plus button.
        private void AddFoodToOrder(string foodName, int? menuItemId = null)
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT m.menu_item_id, m.price, m.calories,
                               m.availability,
                               i.stock_quantity, i.low_stock_level
                        FROM MenuItems m
                        LEFT JOIN Inventory i
                        ON m.menu_item_id = i.menu_item_id
                        WHERE (@id IS NOT NULL AND m.menu_item_id = @id)
                           OR (@id IS NULL AND m.item_name = @name)";

                    using SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", foodName);
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = (object?)menuItemId ?? DBNull.Value;

                    int id, stock, lowStock, calories;
                    decimal price;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ShowToast("Food Not Found",
                                foodName + " was not found.", true);
                            return;
                        }

                        if (reader.IsDBNull(4) || reader.IsDBNull(1))
                        {
                            ShowToast("Food Unavailable",
                                "Stock or price is not set.", true);
                            return;
                        }

                        id = Convert.ToInt32(reader["menu_item_id"]);
                        if (pointsByFoodName.TryGetValue(foodName, out int itemPoints))
                            pointsByMenuItemId[id] = itemPoints;
                        price = Convert.ToDecimal(reader["price"]);
                        calories = Convert.ToInt32(reader["calories"]);
                        stock = Convert.ToInt32(reader["stock_quantity"]);
                        lowStock = reader.IsDBNull(5) ? 5 : Convert.ToInt32(reader["low_stock_level"]);

                        if (!string.Equals(Convert.ToString(reader.GetValue(3)), "Available", StringComparison.OrdinalIgnoreCase))
                            stock = 0;
                    }

                    // CHECK STOCK
                    if (stock <= 0)
                    {
                        ShowToast("Out of Stock",
                            foodName + " is currently unavailable.", true);
                        return;
                    }

                    // CHECK IF ALREADY IN ORDER
                    DataGridViewRow? existingRow = null;

                    foreach (DataGridViewRow row in dgvOrderSummary.Rows)
                    {
                        if (Convert.ToInt32(row.Tag) == id)
                        {
                            existingRow = row;
                            break;
                        }
                    }

                    if (existingRow != null)
                    {
                        int quantity = Convert.ToInt32(
                            existingRow.Cells["colQty"].Value);

                        if (quantity >= stock)
                        {
                            ShowToast("Stock Limit Reached",
                                "No more portions of " + foodName + " are available.", true);
                            return;
                        }

                        existingRow.Cells["colQty"].Value = quantity + 1;
                    }
                    else
                    {
                        int row = dgvOrderSummary.Rows.Add(
                            foodName, 1, price, calories);

                        dgvOrderSummary.Rows[row].Tag = id;
                    }

                    UpdateTotals();

                    // LOW STOCK WARNING
                    if (stock <= lowStock)
                    {
                        ShowToast("Low Stock Alert",
                            "Only " + stock + " portions of " +
                            foodName + " are left!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking stock: " + ex.Message);
            }
        }

        // Delegates an ordering notification to the student dashboard.
        private void ShowToast(string title, string message,
            bool isOutOfStock = false)
        {
            UserHomePage? home = FindForm() as UserHomePage;

            if (home != null)
                home.ShowToast(title, message, isOutOfStock);
        }

        // Recalculates order quantity, price, calories and potential reward points.
        private void UpdateTotals()
        {
            int items = 0, calories = 0;
            decimal subtotal = 0;
            int pendingPoints = GetPointsForOrder();

            foreach (DataGridViewRow row in dgvOrderSummary.Rows)
            {
                int qty = Convert.ToInt32(row.Cells["colQty"].Value);

                items += qty;
                subtotal += Convert.ToDecimal(row.Cells["colPrice"].Value) * qty;
                calories += Convert.ToInt32(row.Cells["colCalories"].Value) * qty;
            }

            lblTotalItems.Text = items.ToString();
            lblSubtotal.Text = "₱" + subtotal.ToString("N2");
            lblTotalCalories.Text = calories + " kcal";
            lblCalorieCount.Text = calories + " kcal";
            lblPoints.Text = currentPointBalance.ToString("N0") + " pts | +"
                + pendingPoints + " this order";

            prgCalories.Value = Math.Min(calories, prgCalories.Maximum);
        }

        // Changes one portion at a time; minus removes a row only when its quantity reaches zero.
        private void dgvOrderItems_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvOrderSummary.Rows.Count || e.ColumnIndex < 0) return;
            var row = dgvOrderSummary.Rows[e.RowIndex];
            if (e.ColumnIndex == colIncrease.Index)
            {
                string name = Convert.ToString(row.Cells["colItem"].Value) ?? string.Empty;
                AddFoodToOrder(name, Convert.ToInt32(row.Tag));
            }
            else if (e.ColumnIndex == colDecrease.Index)
            {
                int quantity = Convert.ToInt32(row.Cells["colQty"].Value);
                if (quantity <= 1) dgvOrderSummary.Rows.RemoveAt(e.RowIndex);
                else row.Cells["colQty"].Value = quantity - 1;
                UpdateTotals();
            }
        }
        // Highlights the currently selected menu category.
        private void SetActiveCategory(Button activeButton)
        {
            Button[] buttons =
            {
                btnAll, btnRiceMeals, btnBeverages, btnSnacks
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.DarkSlateGray;
                btn.Font = new Font("Segoe UI", 9F);
            }

            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        // Highlights the most recently selected order action button.
        private void SetActiveActionButton(Button activeButton)
        {
            Button[] buttons = { btnRedeemReward, btnClearOrder };

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.DarkSlateGray;
            }

            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;
        }

        // Shows all available menu categories.
        private void btnAll_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnAll);
            FilterFoodItems("All");
        }

        // Filters the menu to rice meals.
        private void btnRiceMeals_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnRiceMeals);
            FilterFoodItems("Rice Meals");
        }

        // Filters the menu to snacks.
        private void btnSnacks_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnSnacks);
            FilterFoodItems("Snacks");
        }

        // Filters the menu to beverages.
        private void btnBeverages_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnBeverages);
            FilterFoodItems("Beverages");
        }

        // Opens the rewards dialog without discarding the current cart.
        private void btnRedeemReward_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnRedeemReward);
            using var dialog = new Form
            {
                Text = "Rewards and Points", StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(1170, 690), MinimizeBox = false
            };
            dialog.Controls.Add(new RewardsControl(userId) { Dock = DockStyle.Fill });
            dialog.ShowDialog(FindForm() ?? (IWin32Window)this);
            LoadPointBalance();
            UpdateTotals();
        }

        // Clears cart items and recalculates the summary.
        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnClearOrder);
            dgvOrderSummary.Rows.Clear();
            UpdateTotals();
        }

        // Validates the cart and atomically saves the pickup order, items and inventory deductions.
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderSummary.Rows.Count == 0)
            {
                MessageBox.Show("Please add food first.");
                return;
            }

            SetActiveActionButton(btnPlaceOrder);
            int pointsEarned = GetPointsForOrder();
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                if (UserSession.UserId is null)
                    throw new InvalidOperationException("Your account session expired. Sign in again before placing an order.");

                int orderId;
                using (SqlCommand createOrder = new(
                    "INSERT dbo.PickupOrders(user_id,customer_name,customer_email,pickup_time,order_status,reward_points,reward_awarded) OUTPUT INSERTED.order_id VALUES(@user,@name,@email,@pickup,'Pending',@points,0)", connection, transaction))
                {
                    createOrder.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                    createOrder.Parameters.AddWithValue("@name", UserSession.FullName);
                    createOrder.Parameters.AddWithValue("@email", UserSession.Email);
                    createOrder.Parameters.AddWithValue("@pickup", timePickUp.Value);
                    createOrder.Parameters.AddWithValue("@points", pointsEarned);
                    orderId = Convert.ToInt32(createOrder.ExecuteScalar());
                }
                foreach (DataGridViewRow row in dgvOrderSummary.Rows)
                {
                    int menuItemId = Convert.ToInt32(row.Tag);
                    string itemName = Convert.ToString(row.Cells["colItem"].Value) ?? "Meal";
                    int quantity = Convert.ToInt32(row.Cells["colQty"].Value);
                    decimal unitPrice = Convert.ToDecimal(row.Cells["colPrice"].Value);

                    using (SqlCommand updateStock = new(
                        "UPDATE dbo.Inventory SET stock_quantity=stock_quantity-@qty WHERE menu_item_id=@id AND stock_quantity>=@qty", connection, transaction))
                    {
                        updateStock.Parameters.AddWithValue("@qty", quantity);
                        updateStock.Parameters.AddWithValue("@id", menuItemId);
                        if (updateStock.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException($"There is not enough stock for {itemName}. Please review your order.");
                    }
                    using (SqlCommand updateAvailability = new("UPDATE dbo.MenuItems SET availability=CASE WHEN (SELECT stock_quantity FROM dbo.Inventory WHERE menu_item_id=@id)=0 THEN 'Sold Out' ELSE 'Available' END WHERE menu_item_id=@id", connection, transaction))
                    {
                        updateAvailability.Parameters.AddWithValue("@id", menuItemId);
                        updateAvailability.ExecuteNonQuery();
                    }

                    using (SqlCommand saveItem = new(
                        "INSERT dbo.PickupOrderItems(order_id,menu_item_id,item_name,quantity,unit_price,calories) VALUES(@order,@menu,@item,@qty,@price,@calories)", connection, transaction))
                    {
                        saveItem.Parameters.AddWithValue("@order", orderId);
                        saveItem.Parameters.AddWithValue("@menu", menuItemId);
                        saveItem.Parameters.AddWithValue("@item", itemName);
                        saveItem.Parameters.AddWithValue("@qty", quantity);
                        saveItem.Parameters.AddWithValue("@price", unitPrice);
                        saveItem.Parameters.AddWithValue("@calories", Convert.ToInt32(row.Cells["colCalories"].Value));
                        saveItem.ExecuteNonQuery();
                    }

                    using SqlCommand saveSale = new(
                        "INSERT dbo.Sales(user_id,order_id,customer_name,item_name,quantity,unit_price,calories,payment_status) VALUES(@user,@order,@customer,@item,@qty,@price,@calories,'Pending')", connection, transaction);
                    saveSale.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                    saveSale.Parameters.AddWithValue("@order", orderId);
                    saveSale.Parameters.AddWithValue("@customer", UserSession.FullName);
                    saveSale.Parameters.AddWithValue("@item", itemName);
                    saveSale.Parameters.AddWithValue("@qty", quantity);
                    saveSale.Parameters.AddWithValue("@price", unitPrice);
                    saveSale.Parameters.AddWithValue("@calories", Convert.ToInt32(row.Cells["colCalories"].Value));
                    saveSale.ExecuteNonQuery();
                }
                transaction.Commit();
                dgvOrderSummary.Rows.Clear();
                UpdateTotals();
                MessageBox.Show(this, $"Order #{orderId} has been sent to the pick-up queue.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (FindForm() is UserHomePage userHome)
                    userHome.RefreshDailyCalorieStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Order was not placed: " + ex.Message);
            }
        }

    }
}
        
    


