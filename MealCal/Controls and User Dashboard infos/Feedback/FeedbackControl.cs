using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MealCal
{
    public partial class FeedbackControl : UserControl
    {
        private int foodRating = 0;
        private int portionRating = 0;
        private int pickupRating = 0;
        public FeedbackControl()
        {
            InitializeComponent();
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
