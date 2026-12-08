using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;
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
            LoadPoints();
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
