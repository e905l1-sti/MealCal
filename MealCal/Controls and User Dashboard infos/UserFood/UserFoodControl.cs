
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Linq;

namespace MealCal
{
    public partial class UserFoodControl : UserControl
    {
        public UserFoodControl()
        {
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

            SetActiveActionButton(btnPlaceOrder);
            MessageBox.Show("Your order is being processed!");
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
        
    


