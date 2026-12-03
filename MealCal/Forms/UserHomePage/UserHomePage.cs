
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MealCal
{
    public partial class UserHomePage : Form
    {
        // Controls the toast notification border color
        private Color toastBorderColor = Color.DarkOrange;

        // Constructor
        public UserHomePage()
        {
            InitializeComponent();

            pnlToastNotifications.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            pnlToastNotifications.Location = new Point(
                this.ClientSize.Width - pnlToastNotifications.Width - 15,
                pnlProfile.Bottom + 8
            );

            // Hide notification when the application starts
            pnlToastNotifications.Visible = false;

            // Toast panel appearance
            pnlToastNotifications.BackColor = Color.White;
            pnlToastNotifications.BorderStyle = BorderStyle.None;

            // Configure notification timer
            toastTimer.Interval = 3500;
            toastTimer.Stop();

            // Connect notification events
            pnlToastNotifications.Paint -= pnlToastNotifications_Paint;
            pnlToastNotifications.Paint += pnlToastNotifications_Paint;

            toastTimer.Tick -= toastTimer_Tick;
            toastTimer.Tick += toastTimer_Tick;

            btnToastClose.Click -= btnToastClose_Click;
            btnToastClose.Click += btnToastClose_Click;

            // Load the food ordering page
            LoadPage(new UserFoodControl());
            SetActiveButton(btnHome);

            // Keep notification above other controls
            pnlToastNotifications.BringToFront();
        }

        // Displays the toast notification
        public void ShowToast(
            string title,
            string message,
            bool isOutOfStock = false)
        {
            // Set notification text
            lblToastTitle.Text = title;
            lblToastMessage.Text = message;

            // Change notification color
            if (isOutOfStock)
            {
                toastBorderColor = Color.Firebrick;
            }
            else
            {
                toastBorderColor = Color.DarkOrange;
            }

            lblToastTitle.ForeColor = toastBorderColor;

            // Display notification
            pnlToastNotifications.Visible = true;
            pnlToastNotifications.BringToFront();

            // Redraw the colored border
            pnlToastNotifications.Invalidate();

            // Restart timer
            toastTimer.Stop();
            toastTimer.Start();
        }

        // Draws the colored notification border
        private void pnlToastNotifications_Paint(
            object? sender, PaintEventArgs e)
        {
            Rectangle border =
                pnlToastNotifications.ClientRectangle;

            border.Width -= 1;
            border.Height -= 1;

            using (Pen pen = new Pen(toastBorderColor, 2))
            {
                e.Graphics.DrawRectangle(pen, border);
            }
        }

        // Automatically hides notification after 3.5 seconds
        private void toastTimer_Tick(object? sender, EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // Closes notification when X is clicked
        private void btnToastClose_Click(object? sender, EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // Switches between dashboard pages
        private void LoadPage(UserControl page)
        {
            pnlFoodContent.SuspendLayout();

            pnlFoodContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlFoodContent.Controls.Add(page);

            // Make the content panel visible
            pnlFoodContent.Visible = true;

            pnlFoodContent.ResumeLayout();
        }

        // Loads the home page
        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadPage(new HomeControl());
            SetActiveButton(btnHome);
        }

        // Loads the food ordering page
        private void btnOrderFood_Click_1(object sender, EventArgs e)
        {
            LoadPage(new UserFoodControl());
            SetActiveButton(btnOrderFood);
        }

        // Highlights the selected sidebar button
        private void SetActiveButton(Button activeButton)
        {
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

            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font(
                "Segoe UI", 9.5F, FontStyle.Bold);
        }

        // Loads My Orders
        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            LoadPage(new MyOrdersControl());
            SetActiveButton(btnMyOrders);
        }

        // Loads Calorie Tracker
        private void btnCalorieTracker_Click(object sender, EventArgs e)
        {
            LoadPage(new CalorieTrackerControl());
            SetActiveButton(btnCalorieTracker);
        }

        // Loads Rewards
        private void btnRewards_Click(object sender, EventArgs e)
        {
            LoadPage(new RewardsControl());
            SetActiveButton(btnRewards);
        }

        // Loads Feedback
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            LoadPage(new FeedbackControl());
            SetActiveButton(btnFeedback);
        }

        // Loads Profile
        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadPage(new ProfileControl());
            SetActiveButton(btnProfile);
        }

        // Loads Settings
        private void btnSettings_Click(object sender, EventArgs e)
        {
            LoadPage(new SettingsControl());
            SetActiveButton(btnSettings);
        }

        // Existing label click event
        private void lblToastTittle_Click(object sender, EventArgs e)
        {
        }

        private void menuStripOrder_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
