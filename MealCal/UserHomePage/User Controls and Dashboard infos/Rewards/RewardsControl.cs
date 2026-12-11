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
        private readonly List<Panel> extraRewardCards = new();
        private Image? defaultRewardImage;
        // Represents a database reward offer with point cost, linked item and stock status.
        private sealed record RewardOffer(int Id, string Name, int Cost, int? MenuId, int? Calories, bool Available);

        // Initializes the reward catalog, reward button and student point balance.
        public RewardsControl(int userId)
        {
            this.userId = userId;
            InitializeComponent();
            if (ManagementUi.IsDesigner) return;
            defaultRewardImage = pictureBox5.Image;
            btnRedeem.Click += (_, _) => RedeemReward(panel6);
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
            foreach (Panel card in extraRewardCards) { pnlRewardsCatalog.Controls.Remove(card); card.Dispose(); }
            extraRewardCards.Clear();
            panel6.Visible = offers.Count > 0;
            for(int i=0;i<offers.Count;i++)
            {
                Panel card=i==0?panel6:CreateRewardCard();
                if(i>0){card.Location=new Point(panel6.Left+(i%2)*(panel6.Width+6),panel6.Top+(i/2)*(panel6.Height+6));pnlRewardsCatalog.Controls.Add(card);extraRewardCards.Add(card);}
                RenderOffer(card,offers[i]);
            }
        }

        // Copies the template controls for an additional database reward offer.
        private Panel CreateRewardCard()
        {
            var card = new Panel { Size=panel6.Size, BackColor=panel6.BackColor, BorderStyle=panel6.BorderStyle };
            foreach(Control original in panel6.Controls)
            {
                Control? child=original switch
                {
                    Label label => new Label { Name=label.Name,Text=label.Text,TextAlign=label.TextAlign,AutoSize=label.AutoSize },
                    PictureBox => new PictureBox { Name=original.Name,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.WhiteSmoke },
                    Button button => new Button { Name=button.Name,Text=button.Text,FlatStyle=FlatStyle.Flat,UseVisualStyleBackColor=false },
                    _=>null
                };
                if(child==null)continue;
                child.Location=original.Location;child.Size=original.Size;child.Font=original.Font;child.ForeColor=original.ForeColor;child.BackColor=original.BackColor;
                if(child is Button action)action.Click+=(_,_)=>RedeemReward(card);
                card.Controls.Add(child);
            }
            return card;
        }

        // Fills the reward card with the real offer, cost and availability.
        private void RenderOffer(Panel card,RewardOffer offer)
        {
            card.Tag=offer;
            Label name=(Label)card.Controls["label8"]!;
            name.AutoSize=false;name.Size=new Size(124,26);name.AutoEllipsis=true;name.Text=offer.Name;
            ((Label)card.Controls["label9"]!).Text=offer.Calories.HasValue?$"{offer.Calories} kcal":"";
            Label stock=(Label)card.Controls["label7"]!;stock.Text=offer.Available?"In Stock":"Sold Out";stock.ForeColor=offer.Available?Color.ForestGreen:Color.Firebrick;
            ((Label)card.Controls["label10"]!).Text=$"{offer.Cost} pts";
            Button button=card.Controls.OfType<Button>().Single();button.Enabled=offer.Available&&offer.Cost>0;
            if(card.Controls["pictureBox5"] is PictureBox picture)
                picture.Image=offer.Name.Equals("Pork Tonkatsu",StringComparison.OrdinalIgnoreCase)?defaultRewardImage:null;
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
