
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class UserFoodControl : UserControl
    {
        public UserFoodControl()
        {
            InitializeComponent();

            SetActiveCategory(btnAll);

            timePickUp.Format = DateTimePickerFormat.Time;
            timePickUp.Value = DateTime.Now;
            timePickUp.ShowUpDown = true;

            SetFoodDetails();
            ConnectAddButtons();
        }

        // FOOD NAMES AND CALORIES
        private void SetFoodDetails()
        {
            label1.Text = "Sisigsilog";

            label3.Text = "Hotsilog";
            label4.Text = "470 kcal";

            label6.Text = "Porksilog";
            label7.Text = "620 kcal";

            label9.Text = "Hamonado-silog";
            label10.Text = "600 kcal";

            label21.Text = "Tocilog";
            label22.Text = "510 kcal";

            label30.Text = "Bangsilog";
            label31.Text = "560 kcal";

            label12.Text = "Tapsilog";
            label13.Text = "520 kcal";

            label15.Text = "Shanghaisilog";
            label16.Text = "540 kcal";

            label18.Text = "Longsilog";
            label19.Text = "500 kcal";

            label36.Text = "Cornsilog";
            label37.Text = "530 kcal";

            label48.Text = "Spamsilog";
            label49.Text = "590 kcal";

            label54.Text = "Maling-silog";
            label55.Text = "570 kcal";
        }

        // CONNECT ADD BUTTONS
        private void ConnectAddButtons()
        {
            AddButton(button79, "Sisigsilog");
            AddButton(button1, "Hotsilog");
            AddButton(button2, "Porksilog");
            AddButton(button3, "Hamonado-silog");
            AddButton(button7, "Tocilog");
            AddButton(button10, "Bangsilog");
            AddButton(button4, "Tapsilog");
            AddButton(button5, "Shanghaisilog");
            AddButton(button6, "Longsilog");
            AddButton(button12, "Cornsilog");
            AddButton(button16, "Spamsilog");
            AddButton(button18, "Maling-silog");
        }

        private void AddButton(Button button, string foodName)
        {
            button.Tag = foodName;
            button.Click += AddFood_Click;
        }

        // WHEN + ADD IS CLICKED
        private void AddFood_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button || button.Tag is not string foodName) return;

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

                        if (Convert.ToString(reader["availability"]) != "Available")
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
            => SetActiveCategory(btnAll);

        private void btnRiceMeals_Click(object sender, EventArgs e)
            => SetActiveCategory(btnRiceMeals);

        private void btnSnacks_Click(object sender, EventArgs e)
            => SetActiveCategory(btnSnacks);

        private void btnBeverages_Click(object sender, EventArgs e)
            => SetActiveCategory(btnBeverages);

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

            SetActiveActionButton(btnPlaceOrder);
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
                    "INSERT dbo.PickupOrders(user_id,customer_name,customer_email,pickup_time,order_status) OUTPUT INSERTED.order_id VALUES(@user,@name,@email,@pickup,'Pending')", connection, transaction))
                {
                    createOrder.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                    createOrder.Parameters.AddWithValue("@name", UserSession.FullName);
                    createOrder.Parameters.AddWithValue("@email", UserSession.Email);
                    createOrder.Parameters.AddWithValue("@pickup", timePickUp.Value);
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
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The order could not be saved.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrderItems_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dgvOrderSummary.Columns[e.ColumnIndex].Name != "colRemove") return;
            dgvOrderSummary.Rows.RemoveAt(e.RowIndex);
            UpdateTotals();
        }
    }
}
