using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MealCal
{
    public partial class OrderingForm : Form
    {
        // when a new ordering form is created
        public OrderingForm()
        {
            InitializeComponent();

            // loads the food ordering page
            LoadPage(new UserFoodControl());
            SetActiveButton(btnHome);
        }

        // when switching between pages inside the ordering form
        private void LoadPage(UserControl page)
        {
            pnlFoodContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlFoodContent.Controls.Add(page);
        }

        // loads the food ordering page when the order food button is clicked
        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadPage(new HomeControl());
            SetActiveButton(btnHome);
        }

        private void btnOrderFood_Click_1(object sender, EventArgs e)
        {
            LoadPage(new UserFoodControl());
            SetActiveButton(btnOrderFood);
        }


        private void SetActiveButton(Button activeButton)
        {
            // reset all sidebar buttons
            Button[] buttons =
            {
                btnHome,
                btnOrderFood,
                btnMyOrders,
                btnCalorieTracker,
                btnRewards,
                btnFeedback,
                btnProfile,
                btnSettings
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.WhiteSmoke;
                btn.ForeColor = Color.DarkSlateGray;
                btn.Font = new Font("Segoe UI", 9.5F);
            }

            // highlight the selected button
            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            LoadPage(new MyOrdersControl());
            SetActiveButton(btnMyOrders);
        }

        private void btnCalorieTracker_Click(object sender, EventArgs e)
        {
            LoadPage(new CalorieTrackerControl());
            SetActiveButton(btnCalorieTracker);
        }

        private void btnRewards_Click(object sender, EventArgs e)
        {
            LoadPage(new RewardsControl());
            SetActiveButton(btnRewards);
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            LoadPage(new FeedbackControl());
            SetActiveButton(btnFeedback);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadPage(new ProfileControl());
            SetActiveButton(btnProfile);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            LoadPage(new SettingsControl());
            SetActiveButton(btnSettings);
        }
    }
}

