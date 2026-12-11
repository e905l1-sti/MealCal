using System;
using System.Drawing;
using System.Windows.Forms;

namespace MealCal
{
    public partial class UserHomePage : Form
    {
        private Color toastBorderColor = Color.DarkOrange;
        private readonly int userId;

        // Keeps the Order Food page and Order Summary alive.
        private UserFoodControl? orderFoodPage;

        private DateTime calorieToastDate = DateTime.Today;
        private int lastCalorieToastStage;

        // Initializes student navigation, notifications and the Home page.
        public UserHomePage(int userId)
        {
            this.userId = userId;

            InitializeComponent();
            btnLogout.Click += btnLogout_Click;

            lblUserName.Text = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Student" : UserSession.FullName;

            lblUserRole.Text = UserSession.RoleId == 1
                ? "Student" : "Role";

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

        // Displays a timed notification with the appropriate urgency color.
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

        // Shows a notification when the configured calorie status changes.
        public void NotifyDailyCalorieStatus(
            int consumedCalories,
            int dailyGoal)
        {
            if (dailyGoal <= 0 || userId <= 0 ||
                !IsCalorieGoalWarningEnabled())
                return;

            if (calorieToastDate != DateTime.Today)
            {
                calorieToastDate = DateTime.Today;
                lastCalorieToastStage = 0;
            }

            int stage = consumedCalories > dailyGoal ? 3
                : consumedCalories >= dailyGoal ? 2
                : consumedCalories >= dailyGoal * 0.8 ? 1
                : 0;

            if (stage == 0 || stage <= lastCalorieToastStage)
                return;

            lastCalorieToastStage = stage;

            if (stage == 1)
            {
                ShowToast(
                    "Almost at your daily goal",
                    $"You've had {consumedCalories:N0} of {dailyGoal:N0} kcal today. You're getting close.");
            }
            else if (stage == 2)
            {
                ShowToast(
                    "Daily calorie goal reached",
                    $"You've reached your daily target of {dailyGoal:N0} kcal.");
            }
            else
            {
                ShowToast(
                    "Daily goal exceeded",
                    $"You're {consumedCalories - dailyGoal:N0} kcal over your {dailyGoal:N0} kcal target today.",
                    isUrgent: true);
            }
        }

        // Queries the current calorie status and passes it
        // to the notification check.
        public void RefreshDailyCalorieStatus()
        {
            if (userId <= 0)
                return;

            try
            {
                Database.EnsureManagementTables();

                using var connection = Database.GetConnection();
                connection.Open();

                int dailyGoal =
                    Database.GetDailyCalorieTarget(connection, userId);

                using var command =
                    new Microsoft.Data.SqlClient.SqlCommand(@"
                    SELECT
                        ISNULL((SELECT SUM(i.calories * i.quantity)
                            FROM dbo.PickupOrders o
                            INNER JOIN dbo.PickupOrderItems i
                                ON i.order_id = o.order_id
                            WHERE o.user_id = @userId
                              AND CONVERT(date, o.order_date) =
                                  CONVERT(date, GETDATE())
                              AND o.order_status <> 'Cancelled'), 0)
                        +
                        ISNULL((SELECT SUM(
                            c.calories_per_serving *
                            c.serving_quantity)
                            FROM dbo.CalorieLogs c
                            WHERE c.user_id = @userId
                              AND CONVERT(date, c.logged_at) =
                                  CONVERT(date, GETDATE())), 0)",
                        connection);

                command.Parameters.AddWithValue("@userId", userId);

                int consumedCalories =
                    Convert.ToInt32(command.ExecuteScalar());

                NotifyDailyCalorieStatus(
                    consumedCalories,
                    dailyGoal);
            }
            catch
            {
                // The dashboard remains usable if the
                // calorie summary is unavailable.
            }
        }

        // Reads whether the signed-in student enabled
        // calorie notifications.
        private bool IsCalorieGoalWarningEnabled()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                using var command =
                    new Microsoft.Data.SqlClient.SqlCommand(
                        "SELECT warn_calorie_goal FROM dbo.UserPreferences WHERE user_id=@userId",
                        connection);

                command.Parameters.AddWithValue("@userId", userId);

                object? value = command.ExecuteScalar();

                return value is null ||
                       value == DBNull.Value ||
                       Convert.ToBoolean(value);
            }
            catch
            {
                return false;
            }
        }

        // Draws the notification border using
        // the current urgency color.
        private void pnlToastNotifications_Paint(
            object? sender,
            PaintEventArgs e)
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

        // Stops the timer and hides the notification
        // after its display time.
        private void toastTimer_Tick(
            object? sender,
            EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // Dismisses the notification immediately.
        private void btnToastClose_Click(
            object? sender,
            EventArgs e)
        {
            toastTimer.Stop();
            pnlToastNotifications.Visible = false;
        }

        // Refreshes the username and role
        // from the current session.
        public void RefreshUserIdentity()
        {
            lblUserName.Text =
                string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Student"
                : UserSession.FullName;

            lblUserRole.Text = "Student";
        }

        // Replaces the visible student page while
        // preserving its intended layout.
        private void LoadPage(UserControl page)
        {
            pnlFoodContent.SuspendLayout();

            pnlFoodContent.Controls.Clear();

            // The size and layout of every student
            // page belong to its Designer.
            page.Location = Point.Empty;

            pnlFoodContent.Controls.Add(page);
            pnlFoodContent.Visible = true;

            pnlFoodContent.ResumeLayout();
        }

        // Opens the Home dashboard.
        private void btnHome_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new HomeControl());
            SetActiveButton(btnHome);
        }

        // Opens the food ordering page.
        // Reuses the existing instance to preserve the cart.
        private void btnOrderFood_Click_1(
            object sender,
            EventArgs e)
        {
            orderFoodPage ??= new UserFoodControl(userId);

            LoadPage(orderFoodPage);
            SetActiveButton(btnOrderFood);
        }

        // Highlights the active sidebar button and
        // restores the other buttons to normal.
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
                btn.BackColor = Color.White;
                btn.ForeColor = Color.DarkSlateGray;

                btn.Font = new Font(
                    "Segoe UI",
                    9.5F,
                    FontStyle.Regular
                );
            }

            // Highlight selected button.
            activeButton.BackColor = Color.OrangeRed;
            activeButton.ForeColor = Color.White;

            activeButton.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold
            );
        }

        // Opens the student's orders page.
        private void btnMyOrders_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new MyOrdersControl());
            SetActiveButton(btnMyOrders);
        }

        // Opens the calorie tracker page.
        private void btnCalorieTracker_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new CalorieTrackerControl(userId));
            SetActiveButton(btnCalorieTracker);
        }

        // Opens the rewards page.
        private void btnRewards_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new RewardsControl(userId));
            SetActiveButton(btnRewards);
        }

        // Opens the feedback page.
        private void btnFeedback_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new FeedbackControl());
            SetActiveButton(btnFeedback);
        }

        // Opens the student profile and preferences page.
        private void btnProfile_Click(
            object sender,
            EventArgs e)
        {
            LoadPage(new ProfileControl());
            SetActiveButton(btnProfile);
        }

        // Confirms logout and returns to the login screen.
        private void btnLogout_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // LoginForm owns the app lifetime and
                // is shown by its dashboard FormClosed handler.
                this.Close();
            }
        }

        // Opens the existing food ordering page.
        public void NavigateToOrderFood()
        {
            btnOrderFood_Click_1(
                btnOrderFood,
                EventArgs.Empty);
        }

        // Opens the existing food ordering page and
        // adds a featured meal without resetting the cart.
        public void NavigateToOrderFood(string featuredFoodName)
        {
            orderFoodPage ??= new UserFoodControl(userId);

            LoadPage(orderFoodPage);
            SetActiveButton(btnOrderFood);

            orderFoodPage.AddFeaturedFoodToOrder(featuredFoodName);
        }

        // Lets another student page open the calorie tracker.
        public void NavigateToCalories()
        {
            btnCalorieTracker_Click(
                btnCalorieTracker,
                EventArgs.Empty);
        }

        // Lets another student page open the rewards page.
        public void NavigateToRewards()
        {
            btnRewards_Click(
                btnRewards,
                EventArgs.Empty);
        }

        // Lets another student page open the feedback page.
        public void NavigateToFeedback()
        {
            btnFeedback_Click(
                btnFeedback,
                EventArgs.Empty);
        }

        // Reserved click handler for the notification title.
        private void lblToastTittle_Click(
            object sender,
            EventArgs e)
        {
        }

        // Reserved handler for the order menu item click.
        private void menuStripOrder_ItemClicked(
            object sender,
            ToolStripItemClickedEventArgs e)
        {
        }
    }
}