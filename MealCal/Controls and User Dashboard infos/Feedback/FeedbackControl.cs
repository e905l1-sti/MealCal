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
            public override string ToString() => $"Order #{OrderId} · {ItemName}";
        }

        public FeedbackControl()
        {
            InitializeComponent();
            button1.Click += SubmitFeedback_Click;
            Load += (_, _) => LoadOrderItems();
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
                using SqlCommand command = new("SELECT DISTINCT o.order_id,i.item_name FROM dbo.PickupOrders o INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id WHERE o.user_id=@user AND o.order_status NOT IN ('Cancelled') ORDER BY o.order_id DESC,i.item_name", connection);
                command.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                using SqlDataReader reader = command.ExecuteReader();
                while (reader.Read()) cmbOrderItem.Items.Add(new FeedbackOrderOption { OrderId = reader.GetInt32(0), ItemName = reader.GetString(1) });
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
                using SqlCommand command = new("INSERT dbo.Feedback(user_id,order_id,order_item,food_rating,portion_rating,pickup_rating,comments) VALUES(@user,@order,@item,@food,@portion,@pickup,@comments)", connection);
                command.Parameters.AddWithValue("@user", UserSession.UserId.Value);
                command.Parameters.AddWithValue("@order", selectedOrder.OrderId);
                command.Parameters.AddWithValue("@item", selectedOrder.ItemName);
                command.Parameters.AddWithValue("@food", foodRating);
                command.Parameters.AddWithValue("@portion", portionRating);
                command.Parameters.AddWithValue("@pickup", pickupRating);
                command.Parameters.AddWithValue("@comments", string.IsNullOrWhiteSpace(txtComments.Text) ? DBNull.Value : txtComments.Text.Trim());
                command.ExecuteNonQuery();
                foodRating = portionRating = pickupRating = 0;
                UpdateStars(new[] { btnFoodStar1, btnFoodStar2, btnFoodStar3, btnFoodStar4, btnFoodStar5 }, 0);
                UpdateStars(new[] { btnPortionStar1, btnPortionStar2, btnPortionStar3, btnPortionStar4, btnPortionStar5 }, 0);
                UpdateStars(new[] { btnPickupStar1, btnPickupStar2, btnPickupStar3, btnPickupStar4, btnPickupStar5 }, 0);
                lblFoodRating.Text = lblPortionRating.Text = lblPickupRating.Text = "0/5";
                txtComments.Clear();
                MessageBox.Show(this, "Thank you. Your feedback has been submitted.", "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Feedback could not be submitted. Check the database connection.\n\n" + ex.Message, "MealCal", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
