using System;
using System.Drawing;
using System.Windows.Forms;

namespace MealCal
{
    public partial class UserHomePage : Form
    {
        private Color toastBorderColor = Color.DarkOrange;
        private readonly int userId;
        private DateTime calorieToastDate = DateTime.Today;
        private int lastCalorieToastStage;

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
            lblToastTitle.Size = new Size(285, 28);
            lblToastMessage.Size = new Size(310, 35);

            toastTimer.Interval = 3500;
            toastTimer.Stop();

            pnlToastNotifications.Paint -= pnlToastNotifications_Paint;
            pnlToastNotifications.Paint += pnlToastNotifications_Paint;

            toastTimer.Tick -= toastTimer_Tick;
            toastTimer.Tick += toastTimer_Tick;

            btnToastClose.Click -= btnToastClose_Click;
            btnToastClose.Click += btnToastClose_Click;

            LoadPage(new HomeControl());
            SetActiveButton(btnHome);

            pnlToastNotifications.BringToFront();
        }

        // SHOW TOAST NOTIFICATION
        public void ShowToast(
            string title,
            string message,
            bool isUrgent = false)
        {
            lblToastTitle.Text = title;
            lblToastMessage.Text = message;

            toastBorderColor = isUrgent
                ? Color.Firebrick
                : Color.DarkOrange;

            lblToastTitle.ForeColor = toastBorderColor;

            pnlToastNotifications.Visible = true;
            pnlToastNotifications.BringToFront();
            pnlToastNotifications.Invalidate();

            toastTimer.Stop();
            toastTimer.Start();
        }

        public void NotifyDailyCalorieStatus(int consumedCalories, int dailyGoal)
        {
            if (dailyGoal <= 0 || userId <= 0 || !IsCalorieGoalWarningEnabled()) return;

            if (calorieToastDate != DateTime.Today)
            {
                calorieToastDate = DateTime.Today;
                lastCalorieToastStage = 0;
            }

            int stage = consumedCalories > dailyGoal ? 3
                : consumedCalories >= dailyGoal ? 2
                : consumedCalories >= dailyGoal * 0.8 ? 1
                : 0;
            if (stage == 0 || stage <= lastCalorieToastStage) return;

            lastCalorieToastStage = stage;
            if (stage == 1)
                ShowToast("Almost at your daily goal",
                    $"You've had {consumedCalories:N0} of {dailyGoal:N0} kcal today. You're getting close.");
            else if (stage == 2)
                ShowToast("Daily calorie goal reached",
                    $"You've reached your daily target of {dailyGoal:N0} kcal.");
            else
                ShowToast("Daily goal exceeded",
                    $"You're {consumedCalories - dailyGoal:N0} kcal over your {dailyGoal:N0} kcal target today.",
                    isUrgent: true);
        }

        public void RefreshDailyCalorieStatus()
        {
            if (userId <= 0) return;
            try
            {
                Database.EnsureManagementTables();
                using var connection = Database.GetConnection();
                connection.Open();
                int dailyGoal = Database.GetDailyCalorieTarget(connection, userId);
                using var command = new Microsoft.Data.SqlClient.SqlCommand(@"
                    SELECT
                        ISNULL((SELECT SUM(i.calories * i.quantity)
                            FROM dbo.PickupOrders o
                            INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                            WHERE o.user_id=@userId AND CONVERT(date,o.order_date)=CONVERT(date,GETDATE())
                              AND o.order_status <> 'Cancelled'),0)
                        + ISNULL((SELECT SUM(c.calories_per_serving * c.serving_quantity)
                            FROM dbo.CalorieLogs c
                            WHERE c.user_id=@userId AND CONVERT(date,c.logged_at)=CONVERT(date,GETDATE())),0)", connection);
                command.Parameters.AddWithValue("@userId", userId);
                int consumedCalories = Convert.ToInt32(command.ExecuteScalar());
                NotifyDailyCalorieStatus(consumedCalories, dailyGoal);
            }
            catch
            {
                // The dashboard remains usable if the calorie summary is unavailable.
            }
        }

        private bool IsCalorieGoalWarningEnabled()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();
                using var command = new Microsoft.Data.SqlClient.SqlCommand(
                    "SELECT warn_calorie_goal FROM dbo.UserPreferences WHERE user_id=@userId", connection);
                command.Parameters.AddWithValue("@userId", userId);
                object? value = command.ExecuteScalar();
                return value is null || value == DBNull.Value || Convert.ToBoolean(value);
            }
            catch
            {
                return false;
            }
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

            if (page is UserFoodControl or HomeControl or RewardsControl)
            {
                // Use the page size configured in its Designer.
                page.Dock = DockStyle.None;
                page.Location = Point.Empty;
            }
            else if (page is MyOrdersControl
                or CalorieTrackerControl or FeedbackControl or ProfileControl)
            {
                page.Dock = DockStyle.None;
                page.Size = new Size(1170, 690);
                page.Location = Point.Empty;
            }
            else
            {
                page.Dock = DockStyle.Fill;
            }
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
                btnProfile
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
        public void NavigateToOrderFood(string featuredFoodName)
        {
            var orderPage = new UserFoodControl(userId);
            LoadPage(orderPage);
            SetActiveButton(btnOrderFood);
            orderPage.AddFeaturedFoodToOrder(featuredFoodName);
        }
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
