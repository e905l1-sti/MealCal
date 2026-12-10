using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace MealCal
{
    public partial class RewardsControl : UserControl
    {
        private readonly int userId;

        public RewardsControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            AutoScroll = true;
            Resize += (_, _) => ApplyResponsiveLayout();
            WireRedemptionButtons();
            ApplyResponsiveLayout();
            LoadPoints();
        }

        private void WireRedemptionButtons()
        {
            Panel[] cards = { panel6, panel1, panel2, panel3, panel4, panel5 };
            foreach (Panel card in cards)
            {
                foreach (Button button in card.Controls.OfType<Button>())
                    button.Click += (_, _) => RedeemReward(card);
            }
        }

        private void RedeemReward(Panel card)
        {
            if (userId <= 0)
            {
                MessageBox.Show(this, "Sign in again to use reward points.", "Rewards",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Label[] labels = card.Controls.OfType<Label>().ToArray();
            Label? costLabel = labels.FirstOrDefault(label => label.Text.Contains("pts", StringComparison.OrdinalIgnoreCase));
            Label? nameLabel = labels.Where(label => !label.Text.Contains("pts", StringComparison.OrdinalIgnoreCase)
                    && !label.Text.Contains("kcal", StringComparison.OrdinalIgnoreCase)
                    && !label.Text.Contains("stock", StringComparison.OrdinalIgnoreCase))
                .OrderBy(label => label.Top).FirstOrDefault();
            int cost = int.TryParse(new string((costLabel?.Text ?? string.Empty).Where(char.IsDigit).ToArray()), out int parsed)
                ? parsed : 0;
            string rewardName = nameLabel?.Text.Trim() ?? "Reward";
            if (cost <= 0)
            {
                MessageBox.Show(this, "This reward has no valid point cost configured.", "Rewards",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(this, $"Redeem {rewardName} for {cost:N0} points?", "Confirm Reward",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using SqlConnection connection = Database.GetConnection();
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction();
                int balance;
                using (SqlCommand balanceCommand = new(@"
                    SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed')
                        THEN -ISNULL(points,0) ELSE ISNULL(points,0) END),0)
                    FROM dbo.PointTransactions WITH (UPDLOCK,HOLDLOCK) WHERE user_id=@userId", connection, transaction))
                {
                    balanceCommand.Parameters.AddWithValue("@userId", userId);
                    balance = Convert.ToInt32(balanceCommand.ExecuteScalar());
                }
                if (balance < cost)
                {
                    transaction.Rollback();
                    MessageBox.Show(this, $"You need {cost:N0} points, but your balance is {balance:N0}.",
                        "Not Enough Points", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int? rewardId = null;
                using (SqlCommand rewardCommand = new("SELECT TOP 1 reward_id FROM dbo.Rewards WHERE reward_name=@name", connection, transaction))
                {
                    rewardCommand.Parameters.AddWithValue("@name", rewardName);
                    object? result = rewardCommand.ExecuteScalar();
                    if (result != null && result != DBNull.Value) rewardId = Convert.ToInt32(result);
                }
                Database.RecordPointTransaction(connection, transaction, userId, cost, "Redeem", rewardId);
                transaction.Commit();
                LoadPoints();
                MessageBox.Show(this, $"{rewardName} redeemed successfully.", "Rewards",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not redeem this reward.\n\n" + ex.Message, "Rewards",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyResponsiveLayout()
        {
            int width = Math.Max(Width, 1153);
            int height = Math.Max(Height, 690);
            const int overviewWidth = 611;
            const int historyWidth = 490;

            // Keep the original two-column summary and compact reward catalog.
            // The previous responsive stretch made each reward card excessively wide.
            pnlPointsOverview.Location = new Point(20, 85);
            pnlPointsOverview.Size = new Size(overviewWidth, 205);
            prgRewardProgress.Width = 491;
            lblPointsProgress.Width = 511;
            pnlPointsHistory.Location = new Point(647, 85);
            pnlPointsHistory.Size = new Size(historyWidth, 350);
            dgvPointsHistory.Width = historyWidth - 20;
            dgvPointsHistory.Height = 285;

            int catalogWidth = overviewWidth;
            pnlRewardsCatalog.Location = new Point(20, 305);
            pnlRewardsCatalog.Size = new Size(catalogWidth, 518);
            pnlRewardsCatalog.AutoScroll = true;
            Panel[] cards = { panel6, panel1, panel2, panel3, panel4, panel5 };
            const int cardWidth = 259;
            const int cardGap = 6;
            for (int i = 0; i < cards.Length; i++)
            {
                Panel card = cards[i];
                card.Location = new Point(24 + (i % 2) * (cardWidth + cardGap), 45 + (i / 2) * 152);
                card.Size = new Size(cardWidth, 146);
            }
            AutoScrollMinSize = new Size(width > Width ? width : 0, Math.Max(height, pnlRewardsCatalog.Bottom + 20));
        }

        private void LoadPoints()
        {
            try
            {
                using (SqlConnection con = Database.GetConnection())
                {
                    con.Open();
                    string totalsSql = @"
                        SELECT
                            ISNULL(SUM(CASE WHEN transaction_type = 'Earned' THEN ISNULL(points, 0) ELSE 0 END), 0),
                            ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem', 'Redeemed') THEN ISNULL(points, 0) ELSE 0 END), 0),
                            ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem', 'Redeemed') THEN -ISNULL(points, 0) ELSE ISNULL(points, 0) END), 0)
                        FROM dbo.PointTransactions WHERE user_id = @userId;";

                    int earned, redeemed, balance;
                    using (SqlCommand cmd = new SqlCommand(totalsSql, con))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            reader.Read();
                            earned = Convert.ToInt32(reader[0]);
                            redeemed = Convert.ToInt32(reader[1]);
                            balance = Convert.ToInt32(reader[2]);
                        }
                    }

                    lblAvailablePoints.Text = balance.ToString("N0") + " pts";
                    lblLifetimeEarned.Text = earned.ToString("N0") + " pts";
                    lblTotalRedeemed.Text = redeemed.ToString("N0") + " pts";
                    prgRewardProgress.Value = Math.Min(Math.Max(balance, 0), prgRewardProgress.Maximum);
                    lblPointsProgress.Text = Math.Max(balance, 0).ToString("N0")
                        + " / " + prgRewardProgress.Maximum.ToString("N0") + " pts";

                    string historySql = @"
                        SELECT TOP 100 t.transaction_date, t.transaction_type, t.points,
                               COALESCE(r.reward_name,
                                   CASE WHEN t.transaction_type = 'Earned'
                                        THEN 'Points from order' ELSE 'Reward redemption' END)
                        FROM dbo.PointTransactions t
                        LEFT JOIN dbo.Rewards r ON r.reward_id = t.reward_id
                        WHERE t.user_id = @userId
                        ORDER BY t.transaction_id DESC;";

                    using (SqlCommand cmd = new SqlCommand(historySql, con))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dgvPointsHistory.Rows.Clear();
                            while (reader.Read())
                            {
                                string date = reader.IsDBNull(0) ? "" : Convert.ToDateTime(reader[0]).ToString("MMM d, yyyy");
                                string type = Convert.ToString(reader[1]) ?? "";
                                string points = reader.IsDBNull(2) ? "0" : Convert.ToString(reader[2]) ?? "0";
                                string details = Convert.ToString(reader[3]) ?? "";
                                dgvPointsHistory.Rows.Add(date, type, points, details);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load points: " + ex.Message);
            }
        }
    }
}
