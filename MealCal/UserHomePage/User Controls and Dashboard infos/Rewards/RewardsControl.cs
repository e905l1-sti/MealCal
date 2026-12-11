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
        private readonly List<RewardCard> designerCards = new();
        private readonly List<RewardCard> extraRewardCards = new();
        // Keeps the controls together so all six Designer cards can be edited independently.
        private sealed record RewardCard(Panel Panel, Label Name, Label Calories, Label Stock, Label Points, Button Action, PictureBox Picture, string OriginalKey, Image? OriginalPhoto);
        // Represents a database reward offer with point cost, linked item and stock status.
        private sealed record RewardOffer(int Id, string Name, int Cost, int? MenuId, int? Calories, bool Available);

        // Initializes the reward catalog, reward button and student point balance.
        public RewardsControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            if (ManagementUi.IsDesigner) return;
            RegisterCard(panel6, label8, label9, label7, label10, btnRedeem, pictureBox5);
            RegisterCard(panel1, label13, label14, label12, label11, button1, pictureBox4);
            RegisterCard(panel2, label17, label18, label16, label15, button2, pictureBox6);
            RegisterCard(panel3, label21, label22, label20, label19, button3, pictureBox7);
            RegisterCard(panel4, label25, label26, label24, label23, button4, pictureBox8);
            RegisterCard(panel5, label29, label30, label28, label27, button5, pictureBox9);
            LoadCatalog();
            LoadPoints();
        }

        // Queries actual reward records and renders available offers using the Designer template.
        private void LoadCatalog()
        {
            using var connection = Database.GetConnection();
            connection.Open();
            Database.EnsureRewardCatalog(connection);
            var offers = new List<RewardOffer>();
            using (var command = new SqlCommand(@"
                SELECT r.reward_id,r.reward_name,r.points_required,m.menu_item_id,m.calories,
                    CASE WHEN m.menu_item_id IS NULL THEN 1 WHEN m.availability='Available' AND ISNULL(i.stock_quantity,0)>0 THEN 1 ELSE 0 END
                FROM dbo.Rewards r
                OUTER APPLY (SELECT TOP 1 menu_item_id,calories,availability FROM dbo.MenuItems WHERE item_name=r.reward_name ORDER BY menu_item_id) m
                LEFT JOIN dbo.Inventory i ON i.menu_item_id=m.menu_item_id ORDER BY r.reward_id", connection))
            using (var reader = command.ExecuteReader())
                while (reader.Read()) offers.Add(new RewardOffer(Convert.ToInt32(reader[0]),Convert.ToString(reader[1])??"Reward",Convert.ToInt32(reader[2]),
                    reader.IsDBNull(3)?null:Convert.ToInt32(reader[3]),reader.IsDBNull(4)?null:Convert.ToInt32(reader[4]),Convert.ToInt32(reader[5])==1));
            foreach (var card in extraRewardCards) { pnlRewardsCatalog.Controls.Remove(card.Panel); card.Panel.Dispose(); }
            extraRewardCards.Clear();
            foreach (var card in designerCards) { card.Panel.Visible = false; card.Panel.Tag = null; }

            // Preserve the position of each matching Designer card; assign additional offers to unused slots first.
            var remaining = new List<RewardOffer>(offers);
            foreach (var card in designerCards)
            {
                var offer = remaining.FirstOrDefault(x => FoodImages.Key(x.Name) == card.OriginalKey);
                if (offer == null) continue;
                RenderOffer(card, offer);
                remaining.Remove(offer);
            }
            // Visible is inherited from the parent, so use the stored offer tag to track which slot is assigned.
            var free = new Queue<RewardCard>(designerCards.Where(x => x.Panel.Tag == null));
            int i = 0;
            foreach (var offer in remaining)
            {
                RewardCard card;
                if (free.Count > 0) card = free.Dequeue();
                else
                {
                    card = CreateRewardCard();
                    int bottom = designerCards.Max(x => x.Panel.Bottom);
                    card.Panel.Location = new Point(panel6.Left + (i % 2) * (panel6.Width + 6), bottom + 6 + (i / 2) * (panel6.Height + 6));
                    pnlRewardsCatalog.Controls.Add(card.Panel);
                    extraRewardCards.Add(card);
                    i++;
                }
                RenderOffer(card, offer);
            }
        }

        // Registers each existing Designer card with its original label and redemption handler.
        private void RegisterCard(Panel panel, Label name, Label calories, Label stock, Label points, Button action, PictureBox picture)
        {
            var card = new RewardCard(panel, name, calories, stock, points, action, picture, FoodImages.Key(name.Text), picture.Image);
            action.Click += (_, _) => RedeemReward(panel);
            designerCards.Add(card);
        }

        // Copies the editable Designer template when the database has more rewards than designed cards.
        private RewardCard CreateRewardCard()
        {
            var template = designerCards[0];
            var panel = new Panel { Size = template.Panel.Size, BackColor = template.Panel.BackColor, BorderStyle = template.Panel.BorderStyle };
            T Copy<T>(T original, T target) where T : Control
            {
                target.Location = original.Location; target.Size = original.Size; target.Font = original.Font;
                target.ForeColor = original.ForeColor; target.BackColor = original.BackColor;
                panel.Controls.Add(target);
                return target;
            }
            Label LabelCopy(Label original) => Copy(original, new Label { TextAlign = original.TextAlign, AutoSize = original.AutoSize, AutoEllipsis = true });
            var card = new RewardCard(panel, LabelCopy(template.Name), LabelCopy(template.Calories), LabelCopy(template.Stock), LabelCopy(template.Points),
                Copy(template.Action, new Button { Text = template.Action.Text, FlatStyle = template.Action.FlatStyle, UseVisualStyleBackColor = false }),
                Copy(template.Picture, new PictureBox { SizeMode = PictureBoxSizeMode.Zoom }), "", null);
            card.Action.Click += (_, _) => RedeemReward(panel);
            return card;
        }

        // Displays the exact database offer and the same authentic image used by the order menu.
        private void RenderOffer(RewardCard card, RewardOffer offer)
        {
            card.Panel.Tag = offer;
            card.Name.Text = offer.Name;
            card.Calories.Text = offer.Calories.HasValue ? $"{offer.Calories} kcal" : "";
            card.Stock.Text = offer.Available ? "In Stock" : "Sold Out";
            card.Stock.ForeColor = offer.Available ? Color.ForestGreen : Color.Firebrick;
            card.Points.Text = $"{offer.Cost} pts";
            card.Action.Enabled = offer.Available && offer.Cost > 0;
            card.Picture.Image = FoodImages.FindPhoto(offer.Name) ?? (card.OriginalKey == FoodImages.Key(offer.Name) ? card.OriginalPhoto : null) ?? FoodImages.GetPhoto(offer.Name);
            card.Panel.Visible = true;
        }

        // Validates balance and availability, then records redemption and adjusts stock atomically.
        private void RedeemReward(Panel card)
        {
            if (userId<=0 || card.Tag is not RewardOffer offer || !offer.Available || offer.Cost<=0) return;
            if (MessageBox.Show(this,$"Redeem {offer.Name} for {offer.Cost:N0} points?","Confirm Reward",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            try
            {
                using var connection=Database.GetConnection();connection.Open();using var transaction=connection.BeginTransaction();
                int currentCost;
                using(var reward=new SqlCommand("SELECT points_required FROM dbo.Rewards WITH (UPDLOCK,HOLDLOCK) WHERE reward_id=@id",connection,transaction))
                {reward.Parameters.AddWithValue("@id",offer.Id);object? v=reward.ExecuteScalar();if(v==null||v==DBNull.Value)throw new InvalidOperationException("This reward is no longer available.");currentCost=Convert.ToInt32(v);}
                if(currentCost!=offer.Cost || currentCost<=0)throw new InvalidOperationException("Reward point cost has changed. Refresh and try again.");
                int balance;
                using(var points=new SqlCommand(@"SELECT ISNULL(SUM(CASE WHEN transaction_type IN ('Redeem','Redeemed') THEN -ISNULL(points,0) ELSE ISNULL(points,0) END),0)
                    FROM dbo.PointTransactions WITH (UPDLOCK,HOLDLOCK) WHERE user_id=@id",connection,transaction))
                {points.Parameters.AddWithValue("@id",userId);balance=Convert.ToInt32(points.ExecuteScalar());}
                if(balance<currentCost){transaction.Rollback();MessageBox.Show(this,$"You need {currentCost:N0} points, but your balance is {balance:N0}.","Not Enough Points");return;}
                if(offer.MenuId is int menuId)
                {
                    using(var stock=new SqlCommand(@"UPDATE i SET stock_quantity=stock_quantity-1 FROM dbo.Inventory i JOIN dbo.MenuItems m ON m.menu_item_id=i.menu_item_id
                        WHERE i.menu_item_id=@id AND i.stock_quantity>0 AND m.availability='Available'",connection,transaction))
                    {stock.Parameters.AddWithValue("@id",menuId);if(stock.ExecuteNonQuery()!=1)throw new InvalidOperationException("This reward is out of stock.");}
                    using(var availability=new SqlCommand("UPDATE dbo.MenuItems SET availability=CASE WHEN (SELECT stock_quantity FROM dbo.Inventory WHERE menu_item_id=@id)=0 THEN 'Sold Out' ELSE 'Available' END WHERE menu_item_id=@id",connection,transaction))
                    {availability.Parameters.AddWithValue("@id",menuId);availability.ExecuteNonQuery();}
                }
                Database.RecordPointTransaction(connection,transaction,userId,currentCost,"Redeem",offer.Id);
                transaction.Commit();LoadCatalog();LoadPoints();
                MessageBox.Show(this,$"{offer.Name} redeemed successfully.","Rewards",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            catch(Exception ex){MessageBox.Show(this,"Could not redeem this reward.\n\n"+ex.Message,"Rewards",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }

        // Loads the student's point balance, redemption totals and transaction history.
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
