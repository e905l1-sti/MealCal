using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
        }
        private void SetActiveCategory(Button activeButton)
        {
            Button[] categoryButtons =
            {
                btnAll,
                btnRiceMeals,
                btnBeverages,
                btnSnacks
            };

            // reset all category buttons
            foreach (Button btn in categoryButtons)
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.DarkSlateGray;
                btn.Font = new Font("Segoe UI", 9F);
            }

            // highlight selected category
            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void SetActiveActionButton(Button activeButton)
        {
            Button[] actionButtons =
            {
                btnRedeemReward,
                btnClearOrder
            };

            foreach (Button btn in actionButtons)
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
        }

        private void btnRiceMeals_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnRiceMeals);
        }

        private void btnSnacks_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnSnacks);
        }

        private void btnBeverages_Click(object sender, EventArgs e)
        {
            SetActiveCategory(btnBeverages);
        }

        private void btnRedeemReward_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnRedeemReward);
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnClearOrder);
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            SetActiveActionButton(btnPlaceOrder);
            MessageBox.Show("Your order is being processed!");
        }
    }
}
