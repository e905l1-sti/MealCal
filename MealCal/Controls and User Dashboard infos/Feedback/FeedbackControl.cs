using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class FeedbackControl : UserControl
    {
        private int foodRating = 0;
        private int portionRating = 0;
        private int pickupRating = 0;

        private sealed class FeedbackOrderOption
        {
            public int OrderId { get; init; }
            public string ItemName { get; init; } = string.Empty;
            public bool Completed { get; init; }
            public override string ToString() => Completed
                ? $"Order #{OrderId} · {ItemName} · Completed ✓"
                : $"Order #{OrderId} · {ItemName} · Feedback needed";
        }

        public FeedbackControl()
        {
            InitializeComponent();
            AutoScroll = true;
            button1.Click += SubmitFeedback_Click;
            button2.Click += (_, _) => ClearFeedback();
            cmbOrderItem.SelectedIndexChanged += (_, _) =>
            {
                ClearFeedback();
                UpdateFeedbackAvailability();
            };
            Resize += (_, _) => ApplyResponsiveLayout();
            Load += (_, _) => LoadOrderItems();
            ApplyResponsiveLayout();
        }

        private void LoadOrderItems()
        {
            cmbOrderItem.Items.Clear();
            if (UserSession.UserId is null) return;
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlCommand command = new(@"
                    SELECT DISTINCT o.order_id,i.item_name,
                        CAST(CASE WHEN EXISTS (
                            SELECT 1 FROM dbo.Feedback f
                            WHERE f.user_id=o.user_id
                              AND f.order_id=o.order_id
                              AND LTRIM(RTRIM(f.order_item))=LTRIM(RTRIM(i.item_name))
                        ) THEN 1 ELSE 0 END AS bit) AS feedback_completed
                    FROM dbo.PickupOrders o
                    INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                    WHERE o.user_id=@user AND o.order_status NOT IN ('Cancelled')
                    ORDER BY o.order_id DESC,i.item_name", connection);
                command.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read()) cmbOrderItem.Items.Add(new FeedbackOrderOption
                {
                    OrderId = reader.GetInt32(0),
                    ItemName = reader.GetString(1),
                    Completed = reader.GetBoolean(2)
                });
            }
            catch
            {
                // Keep the form usable on installations where the menu is not configured yet.
            }
            if (cmbOrderItem.Items.Count > 0)
            {
                cmbOrderItem.SelectedIndex = 0;
                cmbOrderItem.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            UpdateFeedbackAvailability();
        }

        private void UpdateFeedbackAvailability()
        {
            bool completed = cmbOrderItem.SelectedItem is FeedbackOrderOption option && option.Completed;
            Button[] stars =
            {
                btnFoodStar1, btnFoodStar2, btnFoodStar3, btnFoodStar4, btnFoodStar5,
                btnPortionStar1, btnPortionStar2, btnPortionStar3, btnPortionStar4, btnPortionStar5,
                btnPickupStar1, btnPickupStar2, btnPickupStar3, btnPickupStar4, btnPickupStar5
            };
            foreach (Button star in stars) star.Enabled = !completed;
            txtComments.ReadOnly = completed;
            button1.Enabled = !completed;
            button1.Text = completed ? "Feedback Completed" : "Submit Feedback";
            button2.Enabled = !completed;
        }

        private void SubmitFeedback_Click(object? sender, EventArgs e)
        {
            if (foodRating == 0 || portionRating == 0 || pickupRating == 0)
            {
                MessageBox.Show(this, "Please rate the food, portion size, and pick-up experience.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cmbOrderItem.SelectedItem is not FeedbackOrderOption selectedOrder)
            {
                MessageBox.Show(this, "Place a pick-up order before submitting food feedback.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (UserSession.UserId is null)
            {
                MessageBox.Show(this, "Sign in again to submit feedback for your account.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                using (SqlCommand existingFeedback = new(@"
                    SELECT TOP (1) 1
                    FROM dbo.Feedback WITH (UPDLOCK, HOLDLOCK)
                    WHERE user_id=@user AND order_id=@order
                      AND LTRIM(RTRIM(order_item))=LTRIM(RTRIM(@item))", connection, transaction))
                {
                    existingFeedback.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                    existingFeedback.Parameters.AddWithValue("@order", selectedOrder.OrderId);
                    existingFeedback.Parameters.AddWithValue("@item", selectedOrder.ItemName);
                    if (existingFeedback.ExecuteScalar() is not null)
                    {
                        transaction.Commit();
                        LoadOrderItems();
                        SelectOrderOption(selectedOrder.OrderId, selectedOrder.ItemName);
                        MessageBox.Show(this, "Feedback for this order item was already submitted.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                using SqlCommand command = new(@"
                    IF COLUMNPROPERTY(OBJECT_ID('dbo.Feedback'),'feedback_id','IsIdentity') = 1
                    BEGIN
                        INSERT dbo.Feedback(user_id,order_id,order_item,food_rating,portion_rating,pickup_rating,comments,feedback_status,submitted_at)
                        VALUES(@user,@order,@item,@food,@portion,@pickup,@comments,'Unread',SYSDATETIME());
                    END
                    ELSE
                    BEGIN
                        DECLARE @feedbackId INT;
                        SELECT @feedbackId=ISNULL(MAX(feedback_id),0)+1
                        FROM dbo.Feedback WITH (UPDLOCK,HOLDLOCK);
                        INSERT dbo.Feedback(feedback_id,user_id,order_id,order_item,food_rating,portion_rating,pickup_rating,comments,feedback_status,submitted_at)
                        VALUES(@feedbackId,@user,@order,@item,@food,@portion,@pickup,@comments,'Unread',SYSDATETIME());
                    END", connection, transaction);
                command.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                command.Parameters.AddWithValue("@order", selectedOrder.OrderId);
                command.Parameters.AddWithValue("@item", selectedOrder.ItemName);
                command.Parameters.AddWithValue("@food", foodRating);
                command.Parameters.AddWithValue("@portion", portionRating);
                command.Parameters.AddWithValue("@pickup", pickupRating);
                command.Parameters.AddWithValue("@comments", string.IsNullOrWhiteSpace(txtComments.Text) ? DBNull.Value : txtComments.Text.Trim());
                command.ExecuteNonQuery();
                transaction.Commit();
                foodRating = portionRating = pickupRating = 0;
                UpdateStars(new[] { btnFoodStar1, btnFoodStar2, btnFoodStar3, btnFoodStar4, btnFoodStar5 }, 0);
                UpdateStars(new[] { btnPortionStar1, btnPortionStar2, btnPortionStar3, btnPortionStar4, btnPortionStar5 }, 0);
                UpdateStars(new[] { btnPickupStar1, btnPickupStar2, btnPickupStar3, btnPickupStar4, btnPickupStar5 }, 0);
                lblFoodRating.Text = lblPortionRating.Text = lblPickupRating.Text = "0/5";
                txtComments.Clear();
                LoadOrderItems();
                SelectOrderOption(selectedOrder.OrderId, selectedOrder.ItemName);
                MessageBox.Show(this, "Thank you. Your feedback has been submitted.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Feedback could not be submitted. Check the database connection.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectOrderOption(int orderId, string itemName)
        {
            for (int i = 0; i < cmbOrderItem.Items.Count; i++)
            {
                if (cmbOrderItem.Items[i] is FeedbackOrderOption option
                    && option.OrderId == orderId
                    && string.Equals(option.ItemName, itemName, StringComparison.OrdinalIgnoreCase))
                {
                    cmbOrderItem.SelectedIndex = i;
                    return;
                }
            }
        }

        private void UpdateStars(Button[] stars, int rating)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                if (i < rating)
                {
                    stars[i].Text = "★";
                    stars[i].ForeColor = Color.Goldenrod;
                }
                else
                {
                    stars[i].Text = "☆";
                    stars[i].ForeColor = Color.DarkGray;
                }
            }
        }

        private void ClearFeedback()
        {
            foodRating = portionRating = pickupRating = 0;
            UpdateStars(new[] { btnFoodStar1, btnFoodStar2, btnFoodStar3, btnFoodStar4, btnFoodStar5 }, 0);
            UpdateStars(new[] { btnPortionStar1, btnPortionStar2, btnPortionStar3, btnPortionStar4, btnPortionStar5 }, 0);
            UpdateStars(new[] { btnPickupStar1, btnPickupStar2, btnPickupStar3, btnPickupStar4, btnPickupStar5 }, 0);
            lblFoodRating.Text = lblPortionRating.Text = lblPickupRating.Text = "0/5";
            txtComments.Clear();
        }

        private void ApplyResponsiveLayout()
        {
            int width = Math.Max(Width, 1060);
            int height = Math.Max(Height, 701);
            int panelWidth = width - 40;
            pnlSubmitFeedback.Location = new Point(20, 83);
            pnlSubmitFeedback.Size = new Size(panelWidth, Math.Max(574, height - 103));
            cmbOrderItem.Width = Math.Max(455, panelWidth - 42);
            txtComments.Width = Math.Max(446, panelWidth - 60);
            button1.Location = new Point(panelWidth - button1.Width - 30, 509);
            button2.Location = new Point(30, 509);
            AutoScrollMinSize = new Size(width > Width ? width : 0, Math.Max(height, 701));
        }

        private void btnFoodStar_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            foodRating = int.Parse(clickedButton.Name.Replace("btnFoodStar", ""));

            UpdateStars(
                new Button[] {
            btnFoodStar1, btnFoodStar2, btnFoodStar3,
            btnFoodStar4, btnFoodStar5
                },
                foodRating
            );

            lblFoodRating.Text = foodRating + "/5";
        }

        private void btnPortionStar_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            portionRating = int.Parse(clickedButton.Name.Replace("btnPortionStar", ""));

            UpdateStars(
                new Button[] {
            btnPortionStar1, btnPortionStar2, btnPortionStar3,
            btnPortionStar4, btnPortionStar5
                },
                portionRating
            );

            lblPortionRating.Text = portionRating + "/5";
        }

        private void btnPickupStar_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            pickupRating = int.Parse(clickedButton.Name.Replace("btnPickupStar", ""));

            UpdateStars(
                new Button[] {
            btnPickupStar1, btnPickupStar2, btnPickupStar3,
            btnPickupStar4, btnPickupStar5
                },
                pickupRating
            );

            lblPickupRating.Text = pickupRating + "/5";
        }
    }
}
