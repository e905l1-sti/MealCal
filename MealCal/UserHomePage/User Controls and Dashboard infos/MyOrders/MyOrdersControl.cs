using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class MyOrdersControl : UserControl
    {
        private int? selectedOrderId;
        private string selectedStatus = string.Empty;

        public MyOrdersControl()
        {
            InitializeComponent();
            AutoSize = false;
            AutoScroll = false;
            BackColor = Color.WhiteSmoke;
            historyGrid.CellClick += (_, e) => OpenSelectedHistoryOrder(e.RowIndex);

            btnActiveOrders.Click += (_, _) => ShowActiveOrder();
            btnOrderHistory.Click += (_, _) => ShowOrderHistory();
            button1.Click += ConfirmPickup_Click;
            Resize += (_, _) => ApplyResponsiveLayout();
            Load += (_, _) => ShowActiveOrder();
            ApplyResponsiveLayout();
        }

        private void ShowActiveOrder()
        {
            ShowOrderDetails();
            if (UserSession.UserId is not int userId)
            {
                ShowNoActiveOrder("Please sign in to view your orders.");
                return;
            }

            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new(@"
                    SELECT TOP (1) o.order_id,o.order_status,o.pickup_time
                    FROM dbo.PickupOrders o
                    WHERE o.user_id=@userId AND o.order_status NOT IN ('Completed','Picked Up','Cancelled')
                    ORDER BY o.order_date DESC,o.order_id DESC", connection);
                command.Parameters.AddWithValue("@userId", userId);
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    reader.Close();
                    selectedOrderId = null;
                    ShowNoActiveOrder("You do not have an active pick-up order.");
                    LoadCalorieAndPointsRecap(connection, userId, null);
                    return;
                }

                selectedOrderId = reader.GetInt32(0);
                selectedStatus = reader.IsDBNull(1) ? "Pending" : reader.GetString(1);
                lblOrderID.Text = "#MC-" + selectedOrderId.Value.ToString("000000");
                lblPickUpTime.Text = reader.IsDBNull(2) ? "Not scheduled" : reader.GetDateTime(2).ToString("h:mm tt");
                reader.Close();
                LoadOrderItems(connection, selectedOrderId.Value);
                UpdateProgress(selectedStatus);
                UpdateActionButtons();
                LoadCalorieAndPointsRecap(connection, userId, selectedOrderId);
                ApplyResponsiveLayout();
            }
            catch (Exception ex)
            {
                selectedOrderId = null;
                ShowNoActiveOrder("Could not load your orders: " + ex.Message);
            }
        }

        private void LoadOrderItems(SqlConnection connection, int orderId)
        {
            dgvOrderItems.Rows.Clear();
            decimal amount = 0;
            int itemCount = 0;
            int calorieCount = 0;
            using SqlCommand command = new(@"
                SELECT item_name,quantity,unit_price,calories
                FROM dbo.PickupOrderItems WHERE order_id=@orderId ORDER BY order_item_id", connection);
            command.Parameters.AddWithValue("@orderId", orderId);
            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string name = reader.IsDBNull(0) ? "Meal" : reader.GetString(0);
                int quantity = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                decimal price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                int calories = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                decimal lineTotal = price * quantity;
                dgvOrderItems.Rows.Add(name, quantity, price.ToString("₱#,##0.00"), (calories * quantity).ToString("N0") + " kcal", lineTotal.ToString("₱#,##0.00"));
                amount += lineTotal;
                itemCount += quantity;
                calorieCount += calories * quantity;
            }

            lblTotalItems.Text = itemCount.ToString("N0");
            lblTotalCalories.Text = calorieCount.ToString("N0") + " kcal";
            lblAmount.Text = amount.ToString("₱#,##0.00");
        }

        private void LoadCalorieAndPointsRecap(SqlConnection connection, int userId, int? orderId)
        {
            using SqlCommand calories = new(@"
                SELECT ISNULL(SUM(i.calories*i.quantity),0)
                FROM dbo.PickupOrders o INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                WHERE o.user_id=@userId AND o.order_status NOT IN ('Cancelled')
                  AND CONVERT(date,o.order_date)=CONVERT(date,GETDATE())", connection);
            calories.Parameters.AddWithValue("@userId", userId);
            int today = Convert.ToInt32(calories.ExecuteScalar());
            lblTodaysCalories.Text = today.ToString("N0") + " kcal";

            int goal = Database.GetDailyCalorieTarget(connection, userId);
            lblTargetCalories.Text = goal.ToString("N0") + " kcal";
            prgDailyCalories.Maximum = Math.Max(goal, today);
            prgDailyCalories.Value = Math.Min(today, prgDailyCalories.Maximum);

            if (orderId is null)
            {
                lblPointsFromOrder.Text = "+0 pts";
                return;
            }

            using SqlCommand points = new(@"
                SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed') THEN -points ELSE points END),0)
                FROM dbo.PointTransactions WHERE user_id=@userId AND transaction_type='Earned'
                  AND transaction_date >= (SELECT order_date FROM dbo.PickupOrders WHERE order_id=@orderId)", connection);
            points.Parameters.AddWithValue("@userId", userId);
            points.Parameters.AddWithValue("@orderId", orderId.Value);
            lblPointsFromOrder.Text = "+" + Convert.ToInt32(points.ExecuteScalar()).ToString("N0") + " pts";
        }

        private void ShowOrderHistory()
        {
            if (UserSession.UserId is not int userId)
            {
                MessageBox.Show(this, "Please sign in to view your orders.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new(@"
                    SELECT o.order_id,o.order_date,o.order_status,ISNULL(SUM(i.quantity*i.unit_price),0)
                    FROM dbo.PickupOrders o LEFT JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                    WHERE o.user_id=@userId
                    GROUP BY o.order_id,o.order_date,o.order_status
                    ORDER BY o.order_date DESC,o.order_id DESC", connection);
                command.Parameters.AddWithValue("@userId", userId);
                using SqlDataReader reader = command.ExecuteReader();
                historyGrid.Rows.Clear();
                while (reader.Read())
                {
                    int row = historyGrid.Rows.Add("#" + reader.GetInt32(0), reader.GetDateTime(1).ToString("MMM d, yyyy h:mm tt"), reader.GetString(2), reader.GetDecimal(3).ToString("₱#,##0.00"));
                    historyGrid.Rows[row].Tag = reader.GetInt32(0);
                }

                if (historyGrid.Rows.Count == 0)
                {
                    ShowNoActiveOrder("No orders have been placed on this account yet.");
                    return;
                }

                foreach (Control control in pnlOrderProgress.Controls)
                    if (control != historyGrid) control.Visible = false;
                historyGrid.Visible = true;
                historyGrid.BringToFront();
                label60.Visible = true;
                label60.Text = "Order History — select an order to view details";
                label60.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load your order history.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenSelectedHistoryOrder(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= historyGrid.Rows.Count || historyGrid.Rows[rowIndex].Tag is not int orderId) return;
            if (UserSession.UserId is not int userId) return;
            try
            {
                ShowOrderDetails();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new("SELECT order_status,pickup_time FROM dbo.PickupOrders WHERE order_id=@orderId AND user_id=@userId", connection);
                command.Parameters.AddWithValue("@orderId", orderId);
                command.Parameters.AddWithValue("@userId", userId);
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read()) return;
                selectedOrderId = orderId;
                selectedStatus = reader.GetString(0);
                lblOrderID.Text = "#MC-" + orderId.ToString("000000");
                lblPickUpTime.Text = reader.IsDBNull(1) ? "Not scheduled" : reader.GetDateTime(1).ToString("h:mm tt");
                reader.Close();
                LoadOrderItems(connection, orderId);
                UpdateProgress(selectedStatus);
                UpdateActionButtons();
                ApplyResponsiveLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not open this order.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowNoActiveOrder(string message)
        {
            ShowOrderDetails();
            selectedOrderId = null;
            selectedStatus = string.Empty;
            lblOrderID.Text = message;
            lblPickUpTime.Text = "—";
            dgvOrderItems.Rows.Clear();
            lblTotalItems.Text = "0";
            lblTotalCalories.Text = "0 kcal";
            lblAmount.Text = "₱0.00";
            lblPointsFromOrder.Text = "+0 pts";
            UpdateProgress(string.Empty);
            UpdateActionButtons();
        }

        private void ShowOrderDetails()
        {
            foreach (Control control in pnlOrderProgress.Controls) control.Visible = control != historyGrid;
            label60.Text = "Active Order";
            label60.Visible = true;
            historyGrid.Visible = false;
            historyGrid.SendToBack();
            label60.BringToFront();
        }

        private void UpdateProgress(string status)
        {
            int step = status switch
            {
                "Pending" => 1,
                "Preparing" => 2,
                "Ready" or "Ready for Pick-Up" => 3,
                "Completed" or "Picked Up" => 4,
                _ => 0
            };
            Label[] steps = { lblStep1, lblStep2, lblStep3, lblStep4 };
            Panel[] lines = { pnlLine1, pnlLine2, pnlLine3 };
            for (int i = 0; i < steps.Length; i++)
            {
                steps[i].BackColor = i < step ? Color.OrangeRed : Color.Gainsboro;
                steps[i].ForeColor = i < step ? Color.White : Color.DimGray;
            }
            for (int i = 0; i < lines.Length; i++) lines[i].BackColor = i + 1 < step ? Color.OrangeRed : Color.LightGray;
        }

        private void UpdateActionButtons()
        {
            bool active = selectedOrderId.HasValue && selectedStatus is not ("Completed" or "Picked Up" or "Cancelled");
            btnCancelOrder.Enabled = active && selectedStatus == "Pending";
            button1.Enabled = active && selectedStatus is "Ready" or "Ready for Pick-Up";
        }

        private void ConfirmPickup_Click(object? sender, EventArgs e)
        {
            if (selectedOrderId is not int orderId || UserSession.UserId is not int userId || selectedStatus is not ("Ready" or "Ready for Pick-Up")) return;
            try
            {
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                using (SqlCommand command = new("UPDATE dbo.PickupOrders SET order_status='Completed' WHERE order_id=@orderId AND user_id=@userId AND order_status IN ('Ready','Ready for Pick-Up')", connection, transaction))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);
                    command.Parameters.AddWithValue("@userId", userId);
                    if (command.ExecuteNonQuery() != 1) { transaction.Rollback(); ShowActiveOrder(); return; }
                }
                using (SqlCommand paid = new("UPDATE dbo.Sales SET payment_status='Paid' WHERE order_id=@orderId", connection, transaction))
                { paid.Parameters.AddWithValue("@orderId", orderId); paid.ExecuteNonQuery(); }
                Database.AwardPickupPoints(connection,transaction,orderId);
                transaction.Commit();
                ShowActiveOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not confirm pick-up.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId is not int orderId || UserSession.UserId is not int userId || selectedStatus != "Pending") return;
            if (MessageBox.Show(this, "Cancel this pending order?", "MealCal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                using (SqlCommand lockOrder = new("SELECT order_status FROM dbo.PickupOrders WITH (UPDLOCK,HOLDLOCK) WHERE order_id=@orderId AND user_id=@userId", connection, transaction))
                {
                    lockOrder.Parameters.AddWithValue("@orderId", orderId); lockOrder.Parameters.AddWithValue("@userId", userId);
                    if (!string.Equals(Convert.ToString(lockOrder.ExecuteScalar()), "Pending", StringComparison.Ordinal))
                    { transaction.Rollback(); ShowActiveOrder(); return; }
                }
                using (SqlCommand restoreStock = new(@"
                    UPDATE inv SET inv.stock_quantity=inv.stock_quantity+items.quantity
                    FROM dbo.Inventory inv
                    INNER JOIN (SELECT menu_item_id,SUM(quantity) AS quantity FROM dbo.PickupOrderItems
                                WHERE order_id=@orderId AND menu_item_id IS NOT NULL GROUP BY menu_item_id) items
                      ON items.menu_item_id=inv.menu_item_id", connection, transaction))
                {
                    restoreStock.Parameters.AddWithValue("@orderId", orderId);
                    restoreStock.ExecuteNonQuery();
                }
                using (SqlCommand updateAvailability = new(@"
                    UPDATE m SET availability=CASE WHEN inv.stock_quantity>0 THEN 'Available' ELSE 'Sold Out' END
                    FROM dbo.MenuItems m INNER JOIN dbo.Inventory inv ON inv.menu_item_id=m.menu_item_id
                    WHERE inv.menu_item_id IN (SELECT menu_item_id FROM dbo.PickupOrderItems WHERE order_id=@orderId AND menu_item_id IS NOT NULL)", connection, transaction))
                {
                    updateAvailability.Parameters.AddWithValue("@orderId", orderId);
                    updateAvailability.ExecuteNonQuery();
                }
                using SqlCommand cancel = new("UPDATE dbo.PickupOrders SET order_status='Cancelled' WHERE order_id=@orderId AND user_id=@userId AND order_status='Pending'; UPDATE dbo.Sales SET payment_status='Cancelled' WHERE order_id=@orderId", connection, transaction);
                cancel.Parameters.AddWithValue("@orderId", orderId);
                cancel.Parameters.AddWithValue("@userId", userId);
                cancel.ExecuteNonQuery();
                transaction.Commit();
                ShowActiveOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not cancel the order.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyResponsiveLayout()
        {
            int width = ClientSize.Width;
            int height = ClientSize.Height;

            int margin = 20;
            int gap = 20;

            int rightWidth = Math.Min(405, Math.Max(300, (int)(width * 0.30)));
            int leftWidth = width - (margin * 2) - gap - rightWidth;

            if (leftWidth < 300)
            {
                rightWidth = Math.Max(250, width - (margin * 2) - gap - 300);
                leftWidth = width - (margin * 2) - gap - rightWidth;
            }

            lblOrderTitle.Location = new Point(20, 14);
            lblOrderDescription.Location = new Point(20, 55);

            btnActiveOrders.Location = new Point(20, 95);
            btnOrderHistory.Location = new Point(206, 95);

            // Active Order
            pnlOrderProgress.Location = new Point(20, 143);
            pnlOrderProgress.Size = new Size(leftWidth, Math.Max(250, height - 243));

            // Pickup Reminder
            pnlPickupReminder.Location = new Point(20, pnlOrderProgress.Bottom + 6);
            pnlPickupReminder.Size = new Size(leftWidth, 75);
            label12.Width = leftWidth - 42;

            // Order items
            dgvOrderItems.Width = leftWidth - 52;

            // Order totals
            label8.Location = new Point(20, 308);
            lblTotalCalories.Location = new Point(label8.Right + 5, 308);

            label9.Location = new Point(leftWidth / 2 - 40, 308);
            lblTotalItems.Location = new Point(label9.Right + 5, 308);

            label10.Location = new Point(leftWidth - 125, 308);
            lblAmount.Location = new Point(label10.Right + 5, 308);

            // Action buttons
            btnCancelOrder.Location = new Point(leftWidth - 304, 352);
            button1.Location = new Point(leftWidth - 173, 352);

            // Calorie and Rewards Recap
            pnlCalorieRewards.Location = new Point(20 + leftWidth + gap, 143);
            pnlCalorieRewards.Size = new Size(rightWidth, Math.Max(250, height - 243));

            panel1.Width = rightWidth - 42;
            panel2.Width = rightWidth - 42;
            panel3.Width = rightWidth - 42;

            prgDailyCalories.Width = rightWidth - 76;

            // Today's Calories
            lblTodaysCalories.Location = new Point(
                panel1.ClientSize.Width - lblTodaysCalories.Width - 10, 8);

            // Points from this order
            lblPointsFromOrder.Location = new Point(
                panel2.ClientSize.Width - lblPointsFromOrder.Width - 10, 12);

            // Pickup reminder message
            label19.AutoSize = false;
            label19.Location = new Point(10, 16);
            label19.Width = panel3.ClientSize.Width - 20;
            label19.TextAlign = ContentAlignment.MiddleCenter;
            label19.AutoEllipsis = true;

            // Order history
            historyGrid.Location = new Point(12, 48);
            historyGrid.Size = new Size(
                leftWidth - 24,
                Math.Max(200, pnlOrderProgress.Height - 60)
            );

            if (IsHandleCreated)
                Invalidate();
        }
    }
}
