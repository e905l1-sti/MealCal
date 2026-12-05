
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace MealCal
{
    public partial class UserFoodControl : UserControl
    {
        private readonly int userId;

        public UserFoodControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();

            txtSearchMenu.TextChanged += txtSearchMenu_TextChanged;

            SetActiveCategory(btnAll);
            FilterFoodItems("All");

            timePickUp.Format = DateTimePickerFormat.Time;
            timePickUp.Value = DateTime.Now;
            timePickUp.ShowUpDown = true;

            ConnectAddButtons();
        }

        // FOOD NAMES AND CALORIES


        // CONNECT ADD BUTTONS
        private void ConnectAddButtons()
        {
            foreach (Control card in flpFoodItems.Controls)
            {
                if (card is Panel panel)
                {
                    Button addButton = panel.Controls
                        .OfType<Button>()
                        .FirstOrDefault();

                    Label foodLabel = panel.Controls
                        .OfType<Label>()
                        .OrderBy(label => label.Top)
                        .FirstOrDefault();

                    if (addButton != null && foodLabel != null)
                    {
                        AddButton(addButton, foodLabel.Text.Trim());
                    }
                }
            }
        }

        private void AddButton(Button button, string foodName)
        {
            button.Tag = foodName;
            button.Click += AddFood_Click;
        }

        // WHEN + ADD IS CLICKED
        private void AddFood_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string foodName = button.Tag.ToString();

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
                        price = Convert.ToDecimal(reader["price"]);
                        calories = Convert.ToInt32(reader["calories"]);
                        stock = Convert.ToInt32(reader["stock_quantity"]);
                        lowStock = Convert.ToInt32(reader["low_stock_level"]);

                        if (reader["availability"].ToString() != "Available")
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
                    DataGridViewRow existingRow = null;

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
            UserHomePage home = FindForm() as UserHomePage;

            if (home != null)
                home.ShowToast(title, message, isOutOfStock);
        }

        // UPDATE ORDER TOTALS
        private void UpdateTotals()
        {
            int items = 0, calories = 0;
            decimal subtotal = 0;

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

                dgvOrderSummary.Rows.Clear();
                UpdateTotals();
                MessageBox.Show("Order placed and inventory updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Order was not placed: " + ex.Message);
            }
        }
        private void dgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvOrderSummary.Columns[e.ColumnIndex].Name == "colRemove")
            {
                dgvOrderSummary.Rows.RemoveAt(e.RowIndex);
                UpdateTotals();
            }
        }

            private void FilterFoodItems(string category)
        {
            string searchText = txtSearchMenu.Text.Trim().ToLower();

            foreach (Control control in flpFoodItems.Controls)
            {
                if (control is Panel foodCard)
                {
                    Label foodNameLabel = foodCard.Controls
                        .OfType<Label>()
                        .OrderBy(label => label.Top)
                        .FirstOrDefault();

                    bool matchesCategory =
                        category == "All" ||
                        foodCard.Tag?.ToString() == category;

                    bool matchesSearch =
                        foodNameLabel != null &&
                        foodNameLabel.Text.ToLower().Contains(searchText);

                    foodCard.Visible = matchesCategory && matchesSearch;
                }
            }
        }
        
        private void txtSearchMenu_TextChanged(object sender, EventArgs e)
        {
            FilterFoodItems(
                btnAll.BackColor == Color.OrangeRed ? "All" :
                btnRiceMeals.BackColor == Color.OrangeRed ? "Rice Meals" :
                btnSnacks.BackColor == Color.OrangeRed ? "Snacks" :
                "Beverages"
                );
        }
    }
}
        
    


