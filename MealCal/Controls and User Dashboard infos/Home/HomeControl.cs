using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MealCal
{
    public partial class HomeControl : UserControl
    {
        private readonly int userId;

        public HomeControl() : this(UserSession.UserId ?? 0) { }

        public HomeControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            RemoveUnusedFeaturedContainer();
            AutoSize = false;
            AutoScroll = false;
            BackColor = Color.WhiteSmoke;
            Resize += (_, _) => ApplyResponsiveLayout();
            Load += (_, _) => LoadDashboardData();

            btnOrderFood.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToOrderFood();
            btnRewardsPoints.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToRewards();
            btnViewRewards.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToRewards();
            btnFeedback.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToFeedback();
            foreach (Panel card in GetFeaturedCards())
                foreach (Button button in card.Controls.OfType<Button>())
                    button.Click += (_, _) => (FindForm() as UserHomePage)?.NavigateToOrderFood();

            lblWelcomeBack.Text = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Student!" : UserSession.FullName + "!";
            ApplyResponsiveLayout();
        }

        private void RemoveUnusedFeaturedContainer()
        {
            // panel5 is a stale outer card from the old designer layout. The
            // intended Pork Tonkatsu card (panel6) was nested inside it, making
            // the old and current card contents render on top of each other.
            if (panel6.Parent == panel5) panel5.Controls.Remove(panel6);
            panel4.Controls.Remove(panel5);
            panel5.Dispose();
            panel6.Location = new Point(10, 59);
            panel4.Controls.Add(panel6);
            panel6.Visible = true;
        }

        private Panel[] GetFeaturedCards() => new[] { panel6, panel7, panel8, panel9, panel10, panel11 };

        private void LoadDashboardData()
        {
            if (userId <= 0) return;
            try
            {
                Database.EnsureManagementTables();
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using (SqlCommand points = new(@"
                    SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed')
                        THEN -ISNULL(points,0) ELSE ISNULL(points,0) END),0)
                    FROM dbo.PointTransactions WHERE user_id=@userId", connection))
                {
                    points.Parameters.AddWithValue("@userId", userId);
                    lblAvailablePoints.Text = Convert.ToInt32(points.ExecuteScalar()).ToString("N0") + " pts";
                }

                int goal = Database.GetDailyCalorieTarget(connection, userId);

                int calories;
                using (SqlCommand intake = new(@"
                    SELECT
                        ISNULL((SELECT SUM(i.calories * i.quantity)
                            FROM dbo.PickupOrders o
                            INNER JOIN dbo.PickupOrderItems i ON i.order_id=o.order_id
                            WHERE o.user_id=@userId AND CONVERT(date,o.order_date)=CONVERT(date,GETDATE())
                              AND o.order_status <> 'Cancelled'),0)
                        + ISNULL((SELECT SUM(c.calories_per_serving * c.serving_quantity)
                            FROM dbo.CalorieLogs c
                            WHERE c.user_id=@userId AND CONVERT(date,c.logged_at)=CONVERT(date,GETDATE())),0)", connection))
                {
                    intake.Parameters.AddWithValue("@userId", userId);
                    calories = Convert.ToInt32(intake.ExecuteScalar());
                }

                prgRewardProgress.Maximum = Math.Max(goal, calories);
                prgRewardProgress.Value = Math.Min(calories, prgRewardProgress.Maximum);
                lblCalorieConsumed.Text = $"{calories:N0}/{goal:N0} kcal";
                lblCaloriePercent.Text = Math.Round(calories * 100d / goal) + "%";
                LayoutSummaryCards();
            }
            catch
            {
                // Keep the home page usable if the database is temporarily unavailable.
            }
        }

        private void ApplyResponsiveLayout()
        {
            int width = Math.Max(Width, 900);
            int height = Math.Max(Height, 714);
            int margin = 10;
            int gap = 16;
            int rightWidth = Math.Max(300, Math.Min(380, (int)(width * 0.27)));
            int leftWidth = Math.Max(560, width - margin * 2 - gap - rightWidth);
            int rightX = margin + leftWidth + gap;

            panel1.Location = new Point(margin, 75);
            panel1.Size = new Size(leftWidth, 124);
            pnlRewardPoints.Location = new Point(10, 13);
            pnlRewardPoints.Size = new Size((leftWidth - 39) / 2, 100);
            pnlDailyCalorieCounter.Location = new Point(pnlRewardPoints.Right + 6, 13);
            pnlDailyCalorieCounter.Size = new Size(leftWidth - pnlDailyCalorieCounter.Left - 20, 100);

            pictureBox16.Location = new Point(margin, 205);
            pictureBox16.Size = new Size(leftWidth, 131);
            pictureBox16.SizeMode = PictureBoxSizeMode.StretchImage;

            panel4.Location = new Point(margin, 342);
            panel4.Size = new Size(leftWidth, Math.Max(341, height - 352));
            panel4.AutoSize = false;
            panel4.AutoScroll = true;
            Panel[] cards = GetFeaturedCards();
            int cardGap = 6;
            const int cardWidth = 250;
            for (int i = 0; i < cards.Length; i++)
            {
                Panel card = cards[i];
                card.Location = new Point(10 + (i % 3) * (cardWidth + cardGap), 59 + (i / 3) * 133);
                card.Size = new Size(cardWidth, 127);
            }

            pnlQuickActions.Location = new Point(rightX, 75);
            pnlQuickActions.Size = new Size(rightWidth, 197);
            foreach (Control child in pnlQuickActions.Controls)
                if (child is Button button) button.Width = rightWidth - 30;

            pnlAnnouncements.Location = new Point(rightX, 278);
            pnlAnnouncements.Size = new Size(rightWidth, Math.Max(405, height - 288));
            foreach (Control child in pnlAnnouncements.Controls)
                if (child is Panel panel && panel != pnlAnnouncements)
                    panel.Width = rightWidth - 30;
            // Keep announcement text inside its panel
            foreach (Control child in pnlAnnouncements.Controls)
            {
                if (child is Panel panel && panel != pnlAnnouncements)
                {
                    foreach (Control item in panel.Controls)
                    {
                        if (item is Label lbl)
                        {
                            lbl.MaximumSize = new Size(panel.Width - 90, 0);
                            lbl.AutoSize = true;
                        }
                    }
                }
            }
            if (pnlLowStockAlert.Controls.OfType<Label>().FirstOrDefault() is Label stockLabel)
                stockLabel.Width = rightWidth - 78;
            if (pnlAnnouncement.Controls.OfType<Label>().FirstOrDefault() is Label announcementLabel)
                announcementLabel.Width = rightWidth - 90;

            LayoutSummaryCards();
        }

        private void LayoutSummaryCards()
        {
            int rewardWidth = pnlRewardPoints.Width;
            btnViewRewards.Location = new Point(Math.Max(180, rewardWidth - btnViewRewards.Width - 16), 27);
            int calorieWidth = pnlDailyCalorieCounter.Width;
            lblCalorieConsumed.Location = new Point(Math.Max(200, calorieWidth - lblCalorieConsumed.Width - 10), 11);
            prgRewardProgress.Width = Math.Max(160, calorieWidth - 110);
            lblCaloriePercent.Location = new Point(prgRewardProgress.Right + 6, 52);
        }
    }
}
