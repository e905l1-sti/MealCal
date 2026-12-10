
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
        private readonly Dictionary<string, int> pointsByFoodName = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<int, int> pointsByMenuItemId = new Dictionary<int, int>();

        public UserFoodControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            SizeChanged += UserFoodControl_SizeChanged;
            LayoutOrderPage();

            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;

            SetActiveCategory(btnAll);
            FilterFoodItems("All");

            timePickUp.Format = DateTimePickerFormat.Time;
            timePickUp.Value = DateTime.Now;
            timePickUp.ShowUpDown = true;

            ConnectAddButtons();
            LoadPointBalance();
            UpdateTotals();
        }

        // FOOD NAMES AND CALORIES


        // CONNECT ADD BUTTONS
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

        private static bool IsPointsLabel(string? text)
        {
            string value = text?.Trim() ?? "";
            return value.EndsWith("pt", StringComparison.OrdinalIgnoreCase)
                || value.EndsWith("pts", StringComparison.OrdinalIgnoreCase);
        }

        private static int ReadPoints(string? text)
        {
            string firstWord = (text ?? "").Trim().Split(' ')[0];
            return int.TryParse(firstWord, out int points) ? points : 0;
        }

        private void AddButton(Button button, string foodName)
        {
            button.Tag = foodName;
            button.Click += AddFood_Click;
        }

        private void UserFoodControl_SizeChanged(object? sender, EventArgs e) => LayoutOrderPage();

        private void LayoutOrderPage()
        {
            int layoutWidth = Math.Max(1156, Width);
            int layoutHeight = Math.Max(560, Height);
            AutoScroll = true;
            AutoScrollMinSize = new Size(layoutWidth > Width ? layoutWidth : 0, 0);

            pnlOrderSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
            pnlOrderSummary.Location = new Point(layoutWidth - pnlOrderSummary.Width - 20, 69);
            pnlOrderSummary.Height = Math.Max(540, layoutHeight - 82);

            flpFoodItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flpFoodItems.AutoScroll = true;
            flpFoodItems.Size = new Size(
                Math.Max(655, pnlOrderSummary.Left - 42),
                Math.Max(300, layoutHeight - 170));
        }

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

        // WHEN + ADD IS CLICKED
        private void AddFood_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not string foodName)
                return;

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
                        WHERE m.item_name = @name";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", foodName);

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
                        lowStock = Convert.ToInt32(reader["low_stock_level"]);

                        if (!string.Equals(Convert.ToString(reader.GetValue(3)), "Available", StringComparison.Ordinal))
                            stock = 0;
                    }

                    // CHECK STOCK
                    if (stock == 0)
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

        // SHOW TOAST
        private void ShowToast(string title, string message,
            bool isOutOfStock = false)
        {
            UserHomePage? home = FindForm() as UserHomePage;

            if (home != null)
                home.ShowToast(title, message, isOutOfStock);
        }

        // UPDATE ORDER TOTALS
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

        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colRemove.Index)
            {
                dgvOrderSummary.Rows.RemoveAt(e.RowIndex);
                UpdateTotals();
            }
        }
        // CATEGORY BUTTONS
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

        private void btnAll_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnAll);
            FilterFoodItems("All");
        }

        private void btnRiceMeals_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnRiceMeals);
            FilterFoodItems("Rice Meals");
        }

        private void btnSnacks_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnSnacks);
            FilterFoodItems("Snacks");
        }

        private void btnBeverages_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnBeverages);
            FilterFoodItems("Beverages");
        }

        private void btnRedeemReward_Click(object sender, EventArgs e)
            => SetActiveActionButton(btnRedeemReward);

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnClearOrder);
            dgvOrderSummary.Rows.Clear();
            UpdateTotals();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderSummary.Rows.Count == 0)
            {
                MessageBox.Show("Please add food first.");
                return;
            }

            int pointsEarned = GetPointsForOrder();

            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();

                    // Keep order records and stock changes together.
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int totalAmount = 0;
                            int totalCalories = 0;

                            foreach (DataGridViewRow row in dgvOrderSummary.Rows)
                            {
                                int quantity = Convert.ToInt32(row.Cells["colQty"].Value);
                                totalAmount += Convert.ToInt32(row.Cells["colPrice"].Value) * quantity;
                                totalCalories += Convert.ToInt32(row.Cells["colCalories"].Value) * quantity;
                            }

                            // Add the order and get its new ID.
                            string orderSql = @"
                                DECLARE @id INT;
                                SELECT @id = ISNULL(MAX(order_id), 0) + 1
                                FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK);

                                INSERT INTO dbo.Orders
                                    (order_id, user_id, order_date, pickup_time,
                                     total_amount, total_calories, order_status)
                                VALUES
                                    (@id, @userId, @date, @pickupTime,
                                     @amount, @calories, 'Pending');

                                SELECT @id;";

                            int orderId;
                            using (SqlCommand cmd = new SqlCommand(orderSql, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@userId", userId);
                                cmd.Parameters.AddWithValue("@date", DateTime.Today);
                                cmd.Parameters.AddWithValue("@pickupTime",
                                    timePickUp.Value.ToString("hh:mm tt"));
                                cmd.Parameters.AddWithValue("@amount", totalAmount);
                                cmd.Parameters.AddWithValue("@calories", totalCalories);
                                orderId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            if (pointsEarned > 0)
                            {
                                string pointsSql = @"
                                    DECLARE @transactionId INT;
                                    SELECT @transactionId = ISNULL(MAX(transaction_id), 0) + 1
                                    FROM dbo.PointTransactions WITH (UPDLOCK, HOLDLOCK);
                                    INSERT INTO dbo.PointTransactions
                                        (transaction_id, user_id, reward_id, points,
                                         transaction_type, transaction_date)
                                    VALUES
                                        (@transactionId, @userId, NULL, @points,
                                         'Earned', @date);";

                                using (SqlCommand cmd = new SqlCommand(pointsSql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@userId", userId);
                                    cmd.Parameters.AddWithValue("@points", pointsEarned);
                                    cmd.Parameters.AddWithValue("@date", DateTime.Today);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Add each item and reduce its inventory stock.
                            foreach (DataGridViewRow row in dgvOrderSummary.Rows)
                            {
                                int menuItemId = Convert.ToInt32(row.Tag);
                                int quantity = Convert.ToInt32(row.Cells["colQty"].Value);
                                int price = Convert.ToInt32(row.Cells["colPrice"].Value);
                                int calories = Convert.ToInt32(row.Cells["colCalories"].Value);

                                string stockSql = @"
                                    UPDATE dbo.Inventory
                                    SET stock_quantity = stock_quantity - @quantity
                                    WHERE menu_item_id = @menuItemId
                                      AND stock_quantity >= @quantity
                                      AND EXISTS (
                                          SELECT 1 FROM dbo.MenuItems
                                          WHERE menu_item_id = @menuItemId
                                            AND availability = 'Available'
                                      );";

                                using (SqlCommand cmd = new SqlCommand(stockSql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@menuItemId", menuItemId);
                                    cmd.Parameters.AddWithValue("@quantity", quantity);
                                    if (cmd.ExecuteNonQuery() != 1)
                                        throw new Exception("Not enough stock for one of the items.");
                                }

                                string itemSql = @"
                                    DECLARE @itemId INT;
                                    SELECT @itemId = ISNULL(MAX(order_item_id), 0) + 1
                                    FROM dbo.OrderItems WITH (UPDLOCK, HOLDLOCK);

                                    INSERT INTO dbo.OrderItems
                                        (order_item_id, order_id, menu_item_id,
                                         quantity, price, calories)
                                    VALUES
                                        (@itemId, @orderId, @menuItemId,
                                         @quantity, @price, @calories);";

                                using (SqlCommand cmd = new SqlCommand(itemSql, con, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@orderId", orderId);
                                    cmd.Parameters.AddWithValue("@menuItemId", menuItemId);
                                    cmd.Parameters.AddWithValue("@quantity", quantity);
                                    cmd.Parameters.AddWithValue("@price", price);
                                    cmd.Parameters.AddWithValue("@calories", calories);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                currentPointBalance += pointsEarned;
                dgvOrderSummary.Rows.Clear();
                UpdateTotals();
                MessageBox.Show("Order placed and inventory updated. You earned " + pointsEarned + " points.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Order was not placed: " + ex.Message);
            }
        }

        private void FilterFoodItems(string category)
        {
            string searchText = txtSearchMenu.Text.Trim();

            foreach (Control control in flpFoodItems.Controls)
            {
                if (control is Panel foodCard)
                {
                    Label? foodNameLabel = foodCard.Controls
                        .OfType<Label>()
                        .Where(label => !IsPointsLabel(label.Text))
                        .OrderBy(label => label.Top)
                        .FirstOrDefault();

                    bool matchesCategory =
                        category == "All" ||
                        string.Equals(
                            foodCard.Tag?.ToString(),
                            category,
                            StringComparison.OrdinalIgnoreCase);

                    bool matchesSearch =
                        foodNameLabel != null &&
                        foodNameLabel.Text.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase);

                    foodCard.Visible = matchesCategory && matchesSearch;
                }
            }
        }
        
        private void txtSearchMenu_TextChanged(object? sender, EventArgs e)
        {
            FilterFoodItems(
                btnAll.BackColor == Color.OrangeRed ? "All" :
                btnRiceMeals.BackColor == Color.OrangeRed ? "Rice Meals" :
                btnSnacks.BackColor == Color.OrangeRed ? "Snacks" :
                "Beverages"
                );
        }

        private void label112_Click(object sender, EventArgs e)
        {

        }

        private void label109_Click(object sender, EventArgs e)
        {

        }

        private void label107_Click(object sender, EventArgs e)
        {

        }
    }
}
        
    


