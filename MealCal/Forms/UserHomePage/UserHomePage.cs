using System;
using System.Drawing;
using System.Windows.Forms;

namespace MealCal
{
    public partial class UserHomePage : Form
    {
        private Color toastBorderColor = Color.DarkOrange;
        private readonly int userId;

        public UserHomePage(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            AutoSize = false;
            Resize += UserHomePage_Resize;
            pnlFoodContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ResizeFoodContent();
            btnLogout.Click += btnLogout_Click;

            lblUserName.Text = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Student" : UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 1 ? "Student" : "Role";
            LayoutProfileLabels();

            pnlToastNotifications.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            pnlToastNotifications.Location = new Point(
                this.ClientSize.Width - pnlToastNotifications.Width - 15,
                pnlProfile.Bottom + 8
            );

            pnlToastNotifications.Visible = false;
            pnlToastNotifications.BackColor = Color.White;
            pnlToastNotifications.BorderStyle = BorderStyle.None;

            toastTimer.Interval = 3500;
            toastTimer.Stop();

            pnlToastNotifications.Paint -= pnlToastNotifications_Paint;
            pnlToastNotifications.Paint += pnlToastNotifications_Paint;

            toastTimer.Tick -= toastTimer_Tick;
            toastTimer.Tick += toastTimer_Tick;

            btnToastClose.Click -= btnToastClose_Click;
            btnToastClose.Click += btnToastClose_Click;

            LoadPage(new HomeControl(userId));
            SetActiveButton(btnHome);

            pnlToastNotifications.BringToFront();
        }

        // SHOW TOAST NOTIFICATION
        public void ShowToast(
            string title,
            string message,
            bool isOutOfStock = false)
        {
            lblToastTitle.Text = title;
            lblToastMessage.Text = message;

            toastBorderColor = isOutOfStock
                ? Color.Firebrick
                : Color.DarkOrange;

            lblToastTitle.ForeColor = toastBorderColor;

            pnlToastNotifications.Visible = true;
            pnlToastNotifications.BringToFront();
            pnlToastNotifications.Invalidate();

            toastTimer.Stop();
            toastTimer.Start();
        }

        // DRAW TOAST BORDER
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

        // HIDE TOAST AFTER 3.5 SECONDS
        private void toastTimer_Tick(object? sender, EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // CLOSE TOAST
        private void btnToastClose_Click(object? sender, EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // SWITCH PAGES
        private void UserHomePage_Resize(object? sender, EventArgs e) => ResizeFoodContent();

        private void ResizeFoodContent()
        {
            int left = pnlSidebar.Right;
            int top = pnlProfile.Bottom;
            pnlFoodContent.Location = new Point(left, top);
            pnlFoodContent.Size = new Size(
                Math.Max(1, ClientSize.Width - left),
                Math.Max(1, ClientSize.Height - top));
            LayoutProfileLabels();
            pnlToastNotifications.Location = new Point(
                Math.Max(left + 10, ClientSize.Width - pnlToastNotifications.Width - 15),
                top + 8);
        }

        private void LayoutProfileLabels()
        {
            int right = pnlProfile.ClientSize.Width - 24;
            lblUserName.Location = new Point(Math.Max(8, right - lblUserName.Width), 8);
            lblUserRole.Location = new Point(Math.Max(8, right - lblUserRole.Width), 27);
        }

        public void RefreshUserIdentity()
        {
            lblUserName.Text = string.IsNullOrWhiteSpace(UserSession.FullName) ? "Student" : UserSession.FullName;
            lblUserRole.Text = "Student";
            LayoutProfileLabels();
        }

        private void LoadPage(UserControl page)
        {
            pnlFoodContent.SuspendLayout();
            pnlFoodContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlFoodContent.Controls.Add(page);
            pnlFoodContent.Visible = true;

            pnlFoodContent.ResumeLayout();
        }

        // HOME
        private void btnHome_Click(object sender, EventArgs e)
        {
            LoadPage(new HomeControl());
            SetActiveButton(btnHome);
        }

        // ORDER FOOD
        private void btnOrderFood_Click_1(object sender, EventArgs e)
        {
            LoadPage(new UserFoodControl(userId));
            SetActiveButton(btnOrderFood);
        }

        // SIDEBAR BUTTON STYLING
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
                bool isActive = btn == activeButton;

                btn.BackColor = Color.White;
                btn.ForeColor = Color.DarkSlateGray;

                btn.Font = new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Regular
                );
            }


            // Highlight selected button
            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;

            activeButton.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold
            );
            }

        // MY ORDERS
        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            LoadPage(new MyOrdersControl());
            SetActiveButton(btnMyOrders);
        }

        // CALORIE TRACKER
        private void btnCalorieTracker_Click(object sender, EventArgs e)
        {
            LoadPage(new CalorieTrackerControl(userId));
            SetActiveButton(btnCalorieTracker);
        }

        // REWARDS
        private void btnRewards_Click(object sender, EventArgs e)
        {
            LoadPage(new RewardsControl(userId));
            SetActiveButton(btnRewards);
        }

        // FEEDBACK
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            LoadPage(new FeedbackControl());
            SetActiveButton(btnFeedback);
        }

        // PROFILE
        private void btnProfile_Click(object sender, EventArgs e)
        {
            LoadPage(new ProfileControl());
            SetActiveButton(btnProfile);
        }

        // SETTINGS
        private void btnSettings_Click(object sender, EventArgs e)
        {
            LoadPage(new SettingsControl());
            SetActiveButton(btnSettings);
        }

        // LOGOUT
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // LoginForm owns the app lifetime and is shown by its dashboard FormClosed handler.
                // Reuse that existing instance instead of opening a second login window here.
                this.Close();
            }
        }

        public void NavigateToOrderFood() => btnOrderFood_Click_1(btnOrderFood, EventArgs.Empty);
        public void NavigateToCalories() => btnCalorieTracker_Click(btnCalorieTracker, EventArgs.Empty);
        public void NavigateToRewards() => btnRewards_Click(btnRewards, EventArgs.Empty);
        public void NavigateToFeedback() => btnFeedback_Click(btnFeedback, EventArgs.Empty);

        private void lblToastTittle_Click(object sender, EventArgs e)
        {
        }

        private void menuStripOrder_ItemClicked(
            object sender, ToolStripItemClickedEventArgs e)
        {
        }
    }
}
