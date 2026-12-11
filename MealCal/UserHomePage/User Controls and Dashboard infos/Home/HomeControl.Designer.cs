namespace MealCal
{
    partial class HomeControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeControl));
            inventoryRefreshTimer = new System.Windows.Forms.Timer(components);
            lblCalorieDescription = new Label();
            lblWelcome = new Label();
            lblWelcomeBack = new Label();
            panel1 = new Panel();
            pnlDailyCalorieCounter = new Panel();
            lblCalorieConsumed = new Label();
            lblCaloriePercent = new Label();
            prgRewardProgress = new ProgressBar();
            label2 = new Label();
            pictureBox4 = new PictureBox();
            pnlRewardPoints = new Panel();
            btnViewRewards = new Button();
            lblAvailablePoints = new Label();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            panel4 = new Panel();
            panel11 = new Panel();
            button6 = new Button();
            label27 = new Label();
            pictureBox10 = new PictureBox();
            label28 = new Label();
            label29 = new Label();
            label30 = new Label();
            panel10 = new Panel();
            button5 = new Button();
            label23 = new Label();
            pictureBox9 = new PictureBox();
            label24 = new Label();
            label25 = new Label();
            label26 = new Label();
            panel9 = new Panel();
            button4 = new Button();
            label19 = new Label();
            pictureBox8 = new PictureBox();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            panel8 = new Panel();
            button3 = new Button();
            label15 = new Label();
            pictureBox7 = new PictureBox();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            panel7 = new Panel();
            label11 = new Label();
            pictureBox6 = new PictureBox();
            button2 = new Button();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            panel6 = new Panel();
            label7 = new Label();
            pictureBox5 = new PictureBox();
            button1 = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            pnlQuickActions = new Panel();
            btnFeedback = new Button();
            btnRewardsPoints = new Button();
            btnOrderFood = new Button();
            label31 = new Label();
            pictureBox11 = new PictureBox();
            pnlAnnouncements = new Panel();
            pictureBox15 = new PictureBox();
            panel3 = new Panel();
            pictureBox13 = new PictureBox();
            txtSoldOutAlerts = new TextBox();
            pnlAnnouncement = new Panel();
            pictureBox12 = new PictureBox();
            lblCanteenAnnouncement = new Label();
            pnlLowStockAlert = new Panel();
            pictureBox14 = new PictureBox();
            txtLowStockAlerts = new TextBox();
            label32 = new Label();
            pictureBox16 = new PictureBox();
            panel1.SuspendLayout();
            pnlDailyCalorieCounter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            pnlRewardPoints.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlQuickActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            pnlAnnouncements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            pnlAnnouncement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            pnlLowStockAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox14).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).BeginInit();
            SuspendLayout();
            // 
            // inventoryRefreshTimer
            // 
            inventoryRefreshTimer.Interval = 10000;
            inventoryRefreshTimer.Tick += InventoryRefreshTimer_Tick;
            // 
            // lblCalorieDescription
            // 
            lblCalorieDescription.AutoSize = true;
            lblCalorieDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCalorieDescription.ForeColor = Color.Gray;
            lblCalorieDescription.Location = new Point(20, 51);
            lblCalorieDescription.Name = "lblCalorieDescription";
            lblCalorieDescription.Size = new Size(499, 15);
            lblCalorieDescription.TabIndex = 7;
            lblCalorieDescription.Text = "Order your favorite canteen meals, track your calories, earn rewards, and share your feedback.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.DarkSlateGray;
            lblWelcome.Location = new Point(14, 14);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(218, 37);
            lblWelcome.TabIndex = 6;
            lblWelcome.Text = "Welcome back, ";
            // 
            // lblWelcomeBack
            // 
            lblWelcomeBack.AutoSize = true;
            lblWelcomeBack.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeBack.ForeColor = Color.DarkSlateGray;
            lblWelcomeBack.Location = new Point(216, 14);
            lblWelcomeBack.Name = "lblWelcomeBack";
            lblWelcomeBack.Size = new Size(102, 37);
            lblWelcomeBack.TabIndex = 8;
            lblWelcomeBack.Text = "Name!";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pnlDailyCalorieCounter);
            panel1.Controls.Add(pnlRewardPoints);
            panel1.Location = new Point(10, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(819, 124);
            panel1.TabIndex = 9;
            // 
            // pnlDailyCalorieCounter
            // 
            pnlDailyCalorieCounter.BackColor = Color.WhiteSmoke;
            pnlDailyCalorieCounter.Controls.Add(lblCalorieConsumed);
            pnlDailyCalorieCounter.Controls.Add(lblCaloriePercent);
            pnlDailyCalorieCounter.Controls.Add(prgRewardProgress);
            pnlDailyCalorieCounter.Controls.Add(label2);
            pnlDailyCalorieCounter.Controls.Add(pictureBox4);
            pnlDailyCalorieCounter.Location = new Point(406, 13);
            pnlDailyCalorieCounter.Name = "pnlDailyCalorieCounter";
            pnlDailyCalorieCounter.Size = new Size(393, 100);
            pnlDailyCalorieCounter.TabIndex = 1;
            // 
            // lblCalorieConsumed
            // 
            lblCalorieConsumed.BackColor = Color.Transparent;
            lblCalorieConsumed.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCalorieConsumed.ForeColor = Color.DarkSlateGray;
            lblCalorieConsumed.Location = new Point(253, 11);
            lblCalorieConsumed.Name = "lblCalorieConsumed";
            lblCalorieConsumed.Size = new Size(130, 20);
            lblCalorieConsumed.TabIndex = 51;
            lblCalorieConsumed.Text = "0000/0000 kcal";
            lblCalorieConsumed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCaloriePercent
            // 
            lblCaloriePercent.AutoSize = true;
            lblCaloriePercent.BackColor = Color.Transparent;
            lblCaloriePercent.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCaloriePercent.ForeColor = Color.DarkSlateGray;
            lblCaloriePercent.Location = new Point(349, 52);
            lblCaloriePercent.Name = "lblCaloriePercent";
            lblCaloriePercent.Size = new Size(31, 20);
            lblCaloriePercent.TabIndex = 50;
            lblCaloriePercent.Text = "0%";
            // 
            // prgRewardProgress
            // 
            prgRewardProgress.BackColor = Color.White;
            prgRewardProgress.Location = new Point(60, 51);
            prgRewardProgress.Maximum = 1000;
            prgRewardProgress.Name = "prgRewardProgress";
            prgRewardProgress.Size = new Size(283, 23);
            prgRewardProgress.Style = ProgressBarStyle.Continuous;
            prgRewardProgress.TabIndex = 25;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(60, 9);
            label2.Name = "label2";
            label2.Size = new Size(156, 20);
            label2.TabIndex = 13;
            label2.Text = "Daily Calorie Counter";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(3, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(51, 83);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 49;
            pictureBox4.TabStop = false;
            // 
            // pnlRewardPoints
            // 
            pnlRewardPoints.BackColor = Color.LemonChiffon;
            pnlRewardPoints.Controls.Add(btnViewRewards);
            pnlRewardPoints.Controls.Add(lblAvailablePoints);
            pnlRewardPoints.Controls.Add(pictureBox2);
            pnlRewardPoints.Controls.Add(label1);
            pnlRewardPoints.Location = new Point(10, 13);
            pnlRewardPoints.Name = "pnlRewardPoints";
            pnlRewardPoints.Size = new Size(390, 100);
            pnlRewardPoints.TabIndex = 0;
            // 
            // btnViewRewards
            // 
            btnViewRewards.BackColor = Color.White;
            btnViewRewards.FlatAppearance.BorderColor = Color.Gainsboro;
            btnViewRewards.FlatStyle = FlatStyle.Flat;
            btnViewRewards.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewRewards.Location = new Point(262, 27);
            btnViewRewards.Name = "btnViewRewards";
            btnViewRewards.Size = new Size(112, 31);
            btnViewRewards.TabIndex = 12;
            btnViewRewards.Text = "View Rewards";
            btnViewRewards.UseVisualStyleBackColor = false;
            // 
            // lblAvailablePoints
            // 
            lblAvailablePoints.AutoSize = true;
            lblAvailablePoints.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailablePoints.ForeColor = Color.OrangeRed;
            lblAvailablePoints.Location = new Point(78, 27);
            lblAvailablePoints.Name = "lblAvailablePoints";
            lblAvailablePoints.Size = new Size(93, 45);
            lblAvailablePoints.TabIndex = 10;
            lblAvailablePoints.Text = "0 pts";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.LemonChiffon;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(12, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(52, 74);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(70, 9);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 10;
            label1.Text = "Reward Points";
            // 
            // panel4
            // 
            panel4.AutoScroll = true;
            panel4.BackColor = Color.White;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(panel11);
            panel4.Controls.Add(panel10);
            panel4.Controls.Add(panel9);
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(panel7);
            panel4.Controls.Add(panel6);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(pictureBox1);
            panel4.Location = new Point(10, 342);
            panel4.Name = "panel4";
            panel4.Size = new Size(819, 341);
            panel4.TabIndex = 11;
            // 
            // panel11
            // 
            panel11.BackColor = Color.Transparent;
            panel11.BorderStyle = BorderStyle.FixedSingle;
            panel11.Controls.Add(button6);
            panel11.Controls.Add(label27);
            panel11.Controls.Add(pictureBox10);
            panel11.Controls.Add(label28);
            panel11.Controls.Add(label29);
            panel11.Controls.Add(label30);
            panel11.Location = new Point(522, 192);
            panel11.Name = "panel11";
            panel11.Size = new Size(250, 127);
            panel11.TabIndex = 54;
            panel11.Tag = "Rice Meals";
            // 
            // button6
            // 
            button6.BackColor = Color.White;
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderColor = Color.Silver;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.DarkSlateGray;
            button6.Location = new Point(124, 86);
            button6.Name = "button6";
            button6.Size = new Size(102, 29);
            button6.TabIndex = 50;
            button6.Text = "+ Add to Order";
            button6.UseVisualStyleBackColor = false;
            // 
            // label27
            // 
            label27.BackColor = Color.Honeydew;
            label27.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label27.ForeColor = Color.ForestGreen;
            label27.Location = new Point(124, 64);
            label27.Name = "label27";
            label27.Size = new Size(102, 19);
            label27.TabIndex = 49;
            label27.Text = "In Stock";
            label27.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox10
            // 
            pictureBox10.BackColor = Color.Transparent;
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.Location = new Point(11, 12);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(107, 103);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 14;
            pictureBox10.TabStop = false;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label28.ForeColor = Color.Black;
            label28.Location = new Point(124, 14);
            label28.Name = "label28";
            label28.Size = new Size(79, 15);
            label28.TabIndex = 16;
            label28.Text = "Nuggetssilog";
            // 
            // label29
            // 
            label29.BackColor = Color.LemonChiffon;
            label29.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label29.ForeColor = Color.Gray;
            label29.ImageAlign = ContentAlignment.TopLeft;
            label29.Location = new Point(124, 44);
            label29.Name = "label29";
            label29.Size = new Size(55, 20);
            label29.TabIndex = 18;
            label29.Text = "600 kcal";
            label29.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label30.ForeColor = Color.Brown;
            label30.ImageAlign = ContentAlignment.TopLeft;
            label30.Location = new Point(124, 29);
            label30.Name = "label30";
            label30.Size = new Size(46, 15);
            label30.TabIndex = 17;
            label30.Text = "₱60.00";
            // 
            // panel10
            // 
            panel10.BackColor = Color.Transparent;
            panel10.BorderStyle = BorderStyle.FixedSingle;
            panel10.Controls.Add(button5);
            panel10.Controls.Add(label23);
            panel10.Controls.Add(pictureBox9);
            panel10.Controls.Add(label24);
            panel10.Controls.Add(label25);
            panel10.Controls.Add(label26);
            panel10.Location = new Point(266, 192);
            panel10.Name = "panel10";
            panel10.Size = new Size(250, 127);
            panel10.TabIndex = 53;
            panel10.Tag = "Rice Meals";
            // 
            // button5
            // 
            button5.BackColor = Color.White;
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderColor = Color.Silver;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.DarkSlateGray;
            button5.Location = new Point(124, 86);
            button5.Name = "button5";
            button5.Size = new Size(102, 29);
            button5.TabIndex = 50;
            button5.Text = "+ Add to Order";
            button5.UseVisualStyleBackColor = false;
            // 
            // label23
            // 
            label23.BackColor = Color.Honeydew;
            label23.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.ForeColor = Color.ForestGreen;
            label23.Location = new Point(124, 64);
            label23.Name = "label23";
            label23.Size = new Size(102, 19);
            label23.TabIndex = 49;
            label23.Text = "In Stock";
            label23.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.Transparent;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(11, 12);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(107, 103);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 14;
            pictureBox9.TabStop = false;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.ForeColor = Color.Black;
            label24.Location = new Point(124, 14);
            label24.Name = "label24";
            label24.Size = new Size(89, 15);
            label24.TabIndex = 16;
            label24.Text = "Hungariansilog";
            // 
            // label25
            // 
            label25.BackColor = Color.LemonChiffon;
            label25.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label25.ForeColor = Color.Gray;
            label25.ImageAlign = ContentAlignment.TopLeft;
            label25.Location = new Point(124, 44);
            label25.Name = "label25";
            label25.Size = new Size(55, 20);
            label25.TabIndex = 18;
            label25.Text = "650 kcal";
            label25.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label26.ForeColor = Color.Brown;
            label26.ImageAlign = ContentAlignment.TopLeft;
            label26.Location = new Point(124, 29);
            label26.Name = "label26";
            label26.Size = new Size(46, 15);
            label26.TabIndex = 17;
            label26.Text = "₱75.00";
            // 
            // panel9
            // 
            panel9.BackColor = Color.Transparent;
            panel9.BorderStyle = BorderStyle.FixedSingle;
            panel9.Controls.Add(button4);
            panel9.Controls.Add(label19);
            panel9.Controls.Add(pictureBox8);
            panel9.Controls.Add(label20);
            panel9.Controls.Add(label21);
            panel9.Controls.Add(label22);
            panel9.Location = new Point(10, 192);
            panel9.Name = "panel9";
            panel9.Size = new Size(250, 127);
            panel9.TabIndex = 52;
            panel9.Tag = "Rice Meals";
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderColor = Color.Silver;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.DarkSlateGray;
            button4.Location = new Point(124, 86);
            button4.Name = "button4";
            button4.Size = new Size(102, 29);
            button4.TabIndex = 50;
            button4.Text = "+ Add to Order";
            button4.UseVisualStyleBackColor = false;
            // 
            // label19
            // 
            label19.BackColor = Color.Honeydew;
            label19.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.ForestGreen;
            label19.Location = new Point(124, 64);
            label19.Name = "label19";
            label19.Size = new Size(102, 19);
            label19.TabIndex = 49;
            label19.Text = "In Stock";
            label19.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.Transparent;
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(11, 12);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(107, 103);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 14;
            pictureBox8.TabStop = false;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.Black;
            label20.Location = new Point(124, 14);
            label20.Name = "label20";
            label20.Size = new Size(97, 15);
            label20.TabIndex = 16;
            label20.Text = "Steamed Siomai";
            // 
            // label21
            // 
            label21.BackColor = Color.LemonChiffon;
            label21.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.Gray;
            label21.ImageAlign = ContentAlignment.TopLeft;
            label21.Location = new Point(124, 44);
            label21.Name = "label21";
            label21.Size = new Size(87, 20);
            label21.TabIndex = 18;
            label21.Text = "55 kcal (per pc)";
            label21.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.Brown;
            label22.ImageAlign = ContentAlignment.TopLeft;
            label22.Location = new Point(124, 29);
            label22.Name = "label22";
            label22.Size = new Size(77, 15);
            label22.TabIndex = 17;
            label22.Text = "₱10.00 (1pc)";
            // 
            // panel8
            // 
            panel8.BackColor = Color.Transparent;
            panel8.BorderStyle = BorderStyle.FixedSingle;
            panel8.Controls.Add(button3);
            panel8.Controls.Add(label15);
            panel8.Controls.Add(pictureBox7);
            panel8.Controls.Add(label16);
            panel8.Controls.Add(label17);
            panel8.Controls.Add(label18);
            panel8.Location = new Point(522, 59);
            panel8.Name = "panel8";
            panel8.Size = new Size(250, 127);
            panel8.TabIndex = 51;
            panel8.Tag = "Rice Meals";
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.Silver;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.DarkSlateGray;
            button3.Location = new Point(124, 86);
            button3.Name = "button3";
            button3.Size = new Size(102, 29);
            button3.TabIndex = 50;
            button3.Text = "+ Add to Order";
            button3.UseVisualStyleBackColor = false;
            // 
            // label15
            // 
            label15.BackColor = Color.Honeydew;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.ForestGreen;
            label15.Location = new Point(124, 64);
            label15.Name = "label15";
            label15.Size = new Size(102, 19);
            label15.TabIndex = 49;
            label15.Text = "In Stock";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.Transparent;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(11, 12);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(107, 103);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 14;
            pictureBox7.TabStop = false;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(124, 14);
            label16.Name = "label16";
            label16.Size = new Size(108, 15);
            label16.TabIndex = 16;
            label16.Text = "Cheesy Baconsilog";
            // 
            // label17
            // 
            label17.BackColor = Color.LemonChiffon;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.Gray;
            label17.ImageAlign = ContentAlignment.TopLeft;
            label17.Location = new Point(124, 44);
            label17.Name = "label17";
            label17.Size = new Size(55, 20);
            label17.TabIndex = 18;
            label17.Text = "650 kcal";
            label17.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.Brown;
            label18.ImageAlign = ContentAlignment.TopLeft;
            label18.Location = new Point(124, 29);
            label18.Name = "label18";
            label18.Size = new Size(46, 15);
            label18.TabIndex = 17;
            label18.Text = "₱75.00";
            // 
            // panel7
            // 
            panel7.BackColor = Color.Transparent;
            panel7.BorderStyle = BorderStyle.FixedSingle;
            panel7.Controls.Add(label11);
            panel7.Controls.Add(pictureBox6);
            panel7.Controls.Add(button2);
            panel7.Controls.Add(label12);
            panel7.Controls.Add(label13);
            panel7.Controls.Add(label14);
            panel7.Location = new Point(266, 59);
            panel7.Name = "panel7";
            panel7.Size = new Size(250, 127);
            panel7.TabIndex = 51;
            panel7.Tag = "Rice Meals";
            // 
            // label11
            // 
            label11.BackColor = Color.Honeydew;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.ForestGreen;
            label11.Location = new Point(124, 64);
            label11.Name = "label11";
            label11.Size = new Size(102, 19);
            label11.TabIndex = 49;
            label11.Text = "In Stock";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(11, 12);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(107, 103);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 14;
            pictureBox6.TabStop = false;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.Silver;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.DarkSlateGray;
            button2.Location = new Point(124, 86);
            button2.Name = "button2";
            button2.Size = new Size(102, 29);
            button2.TabIndex = 15;
            button2.Text = "+ Add to Order";
            button2.UseVisualStyleBackColor = false;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(124, 14);
            label12.Name = "label12";
            label12.Size = new Size(81, 15);
            label12.TabIndex = 16;
            label12.Text = "Spam Musubi";
            // 
            // label13
            // 
            label13.BackColor = Color.LemonChiffon;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Gray;
            label13.ImageAlign = ContentAlignment.TopLeft;
            label13.Location = new Point(124, 44);
            label13.Name = "label13";
            label13.Size = new Size(81, 20);
            label13.TabIndex = 18;
            label13.Text = "250 kcal (1pc)";
            label13.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Brown;
            label14.ImageAlign = ContentAlignment.TopLeft;
            label14.Location = new Point(124, 29);
            label14.Name = "label14";
            label14.Size = new Size(46, 15);
            label14.TabIndex = 17;
            label14.Text = "₱35.00";
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.BorderStyle = BorderStyle.FixedSingle;
            panel6.Controls.Add(label7);
            panel6.Controls.Add(pictureBox5);
            panel6.Controls.Add(button1);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(label10);
            panel6.Location = new Point(10, 59);
            panel6.Name = "panel6";
            panel6.Size = new Size(250, 127);
            panel6.TabIndex = 50;
            panel6.Tag = "Rice Meals";
            // 
            // label7
            // 
            label7.BackColor = Color.Honeydew;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.ForestGreen;
            label7.Location = new Point(124, 64);
            label7.Name = "label7";
            label7.Size = new Size(102, 19);
            label7.TabIndex = 49;
            label7.Text = "In Stock";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(11, 12);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(107, 103);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.Silver;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.DarkSlateGray;
            button1.Location = new Point(124, 86);
            button1.Name = "button1";
            button1.Size = new Size(102, 29);
            button1.TabIndex = 15;
            button1.Text = "+ Add to Order";
            button1.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(124, 14);
            label8.Name = "label8";
            label8.Size = new Size(86, 15);
            label8.TabIndex = 16;
            label8.Text = "Pork Tonkatsu";
            // 
            // label9
            // 
            label9.BackColor = Color.LemonChiffon;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Gray;
            label9.ImageAlign = ContentAlignment.TopLeft;
            label9.Location = new Point(124, 44);
            label9.Name = "label9";
            label9.Size = new Size(55, 20);
            label9.TabIndex = 18;
            label9.Text = "620 kcal ";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Brown;
            label10.ImageAlign = ContentAlignment.TopLeft;
            label10.Location = new Point(124, 29);
            label10.Name = "label10";
            label10.Size = new Size(46, 15);
            label10.TabIndex = 17;
            label10.Text = "₱85.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(61, 14);
            label3.Name = "label3";
            label3.Size = new Size(263, 25);
            label3.TabIndex = 14;
            label3.Text = "Featured Meals (By Pick-Up)";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(22, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(39, 47);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 52;
            pictureBox1.TabStop = false;
            // 
            // pnlQuickActions
            // 
            pnlQuickActions.BackColor = Color.White;
            pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickActions.Controls.Add(btnFeedback);
            pnlQuickActions.Controls.Add(btnRewardsPoints);
            pnlQuickActions.Controls.Add(btnOrderFood);
            pnlQuickActions.Controls.Add(label31);
            pnlQuickActions.Controls.Add(pictureBox11);
            pnlQuickActions.Location = new Point(845, 75);
            pnlQuickActions.Name = "pnlQuickActions";
            pnlQuickActions.Size = new Size(315, 197);
            pnlQuickActions.TabIndex = 12;
            // 
            // btnFeedback
            // 
            btnFeedback.Cursor = Cursors.Hand;
            btnFeedback.FlatAppearance.BorderColor = Color.Gainsboro;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFeedback.ForeColor = Color.DarkSlateGray;
            btnFeedback.Image = (Image)resources.GetObject("btnFeedback.Image");
            btnFeedback.ImageAlign = ContentAlignment.MiddleRight;
            btnFeedback.Location = new Point(13, 146);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Padding = new Padding(10, 0, 0, 0);
            btnFeedback.Size = new Size(285, 42);
            btnFeedback.TabIndex = 57;
            btnFeedback.Text = " Feedback";
            btnFeedback.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnFeedback.UseVisualStyleBackColor = true;
            // 
            // btnRewardsPoints
            // 
            btnRewardsPoints.Cursor = Cursors.Hand;
            btnRewardsPoints.FlatAppearance.BorderColor = Color.Gainsboro;
            btnRewardsPoints.FlatStyle = FlatStyle.Flat;
            btnRewardsPoints.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRewardsPoints.ForeColor = Color.DarkSlateGray;
            btnRewardsPoints.Image = (Image)resources.GetObject("btnRewardsPoints.Image");
            btnRewardsPoints.ImageAlign = ContentAlignment.TopRight;
            btnRewardsPoints.Location = new Point(13, 98);
            btnRewardsPoints.Name = "btnRewardsPoints";
            btnRewardsPoints.Padding = new Padding(10, 0, 0, 0);
            btnRewardsPoints.Size = new Size(285, 42);
            btnRewardsPoints.TabIndex = 56;
            btnRewardsPoints.Text = "  Rewards and Points";
            btnRewardsPoints.TextAlign = ContentAlignment.MiddleLeft;
            btnRewardsPoints.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRewardsPoints.UseVisualStyleBackColor = true;
            // 
            // btnOrderFood
            // 
            btnOrderFood.Cursor = Cursors.Hand;
            btnOrderFood.FlatAppearance.BorderColor = Color.Gainsboro;
            btnOrderFood.FlatStyle = FlatStyle.Flat;
            btnOrderFood.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrderFood.ForeColor = Color.DarkSlateGray;
            btnOrderFood.Image = (Image)resources.GetObject("btnOrderFood.Image");
            btnOrderFood.ImageAlign = ContentAlignment.MiddleRight;
            btnOrderFood.Location = new Point(13, 54);
            btnOrderFood.Name = "btnOrderFood";
            btnOrderFood.Padding = new Padding(10, 0, 0, 0);
            btnOrderFood.Size = new Size(285, 38);
            btnOrderFood.TabIndex = 53;
            btnOrderFood.Text = " Order Food";
            btnOrderFood.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnOrderFood.UseVisualStyleBackColor = true;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label31.ForeColor = Color.DarkSlateGray;
            label31.Location = new Point(58, 13);
            label31.Name = "label31";
            label31.Size = new Size(115, 21);
            label31.TabIndex = 15;
            label31.Text = "Quick Actions";
            // 
            // pictureBox11
            // 
            pictureBox11.BackColor = Color.Transparent;
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.Location = new Point(13, 13);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(40, 28);
            pictureBox11.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox11.TabIndex = 50;
            pictureBox11.TabStop = false;
            // 
            // pnlAnnouncements
            // 
            pnlAnnouncements.BackColor = Color.White;
            pnlAnnouncements.BorderStyle = BorderStyle.FixedSingle;
            pnlAnnouncements.Controls.Add(pictureBox15);
            pnlAnnouncements.Controls.Add(panel3);
            pnlAnnouncements.Controls.Add(pnlAnnouncement);
            pnlAnnouncements.Controls.Add(pnlLowStockAlert);
            pnlAnnouncements.Controls.Add(label32);
            pnlAnnouncements.Location = new Point(845, 278);
            pnlAnnouncements.Name = "pnlAnnouncements";
            pnlAnnouncements.Size = new Size(315, 405);
            pnlAnnouncements.TabIndex = 13;
            // 
            // pictureBox15
            // 
            pictureBox15.BackColor = Color.Transparent;
            pictureBox15.Image = (Image)resources.GetObject("pictureBox15.Image");
            pictureBox15.Location = new Point(13, 14);
            pictureBox15.Name = "pictureBox15";
            pictureBox15.Size = new Size(31, 40);
            pictureBox15.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox15.TabIndex = 52;
            pictureBox15.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.MistyRose;
            panel3.Controls.Add(pictureBox13);
            panel3.Controls.Add(txtSoldOutAlerts);
            panel3.Location = new Point(13, 178);
            panel3.Name = "panel3";
            panel3.Size = new Size(285, 110);
            panel3.TabIndex = 19;
            // 
            // pictureBox13
            // 
            pictureBox13.BackColor = Color.Transparent;
            pictureBox13.Image = (Image)resources.GetObject("pictureBox13.Image");
            pictureBox13.Location = new Point(14, 10);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(26, 21);
            pictureBox13.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox13.TabIndex = 51;
            pictureBox13.TabStop = false;
            // 
            // txtSoldOutAlerts
            // 
            txtSoldOutAlerts.BackColor = Color.MistyRose;
            txtSoldOutAlerts.BorderStyle = BorderStyle.None;
            txtSoldOutAlerts.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSoldOutAlerts.ForeColor = Color.Firebrick;
            txtSoldOutAlerts.Location = new Point(45, 9);
            txtSoldOutAlerts.Multiline = true;
            txtSoldOutAlerts.Name = "txtSoldOutAlerts";
            txtSoldOutAlerts.ReadOnly = true;
            txtSoldOutAlerts.ScrollBars = ScrollBars.Vertical;
            txtSoldOutAlerts.Size = new Size(231, 91);
            txtSoldOutAlerts.TabIndex = 52;
            txtSoldOutAlerts.TabStop = false;
            txtSoldOutAlerts.Text = "Checking sold-out items...";
            // 
            // pnlAnnouncement
            // 
            pnlAnnouncement.BackColor = Color.PowderBlue;
            pnlAnnouncement.Controls.Add(pictureBox12);
            pnlAnnouncement.Controls.Add(lblCanteenAnnouncement);
            pnlAnnouncement.Location = new Point(13, 296);
            pnlAnnouncement.Name = "pnlAnnouncement";
            pnlAnnouncement.Size = new Size(285, 98);
            pnlAnnouncement.TabIndex = 18;
            // 
            // pictureBox12
            // 
            pictureBox12.BackColor = Color.Transparent;
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.Location = new Point(13, 18);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(52, 62);
            pictureBox12.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox12.TabIndex = 51;
            pictureBox12.TabStop = false;
            // 
            // lblCanteenAnnouncement
            // 
            lblCanteenAnnouncement.BackColor = Color.Transparent;
            lblCanteenAnnouncement.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCanteenAnnouncement.ForeColor = Color.DarkSlateGray;
            lblCanteenAnnouncement.Location = new Point(71, 6);
            lblCanteenAnnouncement.Name = "lblCanteenAnnouncement";
            lblCanteenAnnouncement.Size = new Size(207, 86);
            lblCanteenAnnouncement.TabIndex = 17;
            lblCanteenAnnouncement.Text = "Checking live canteen status...";
            lblCanteenAnnouncement.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLowStockAlert
            // 
            pnlLowStockAlert.BackColor = Color.LemonChiffon;
            pnlLowStockAlert.Controls.Add(pictureBox14);
            pnlLowStockAlert.Controls.Add(txtLowStockAlerts);
            pnlLowStockAlert.Location = new Point(13, 60);
            pnlLowStockAlert.Name = "pnlLowStockAlert";
            pnlLowStockAlert.Size = new Size(285, 110);
            pnlLowStockAlert.TabIndex = 16;
            // 
            // pictureBox14
            // 
            pictureBox14.BackColor = Color.Transparent;
            pictureBox14.Image = (Image)resources.GetObject("pictureBox14.Image");
            pictureBox14.Location = new Point(14, 10);
            pictureBox14.Name = "pictureBox14";
            pictureBox14.Size = new Size(26, 21);
            pictureBox14.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox14.TabIndex = 52;
            pictureBox14.TabStop = false;
            // 
            // txtLowStockAlerts
            // 
            txtLowStockAlerts.BackColor = Color.LemonChiffon;
            txtLowStockAlerts.BorderStyle = BorderStyle.None;
            txtLowStockAlerts.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLowStockAlerts.ForeColor = Color.DarkOrange;
            txtLowStockAlerts.Location = new Point(45, 9);
            txtLowStockAlerts.Multiline = true;
            txtLowStockAlerts.Name = "txtLowStockAlerts";
            txtLowStockAlerts.ReadOnly = true;
            txtLowStockAlerts.ScrollBars = ScrollBars.Vertical;
            txtLowStockAlerts.Size = new Size(231, 91);
            txtLowStockAlerts.TabIndex = 53;
            txtLowStockAlerts.TabStop = false;
            txtLowStockAlerts.Text = "Checking low stock...";
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label32.ForeColor = Color.DarkSlateGray;
            label32.Location = new Point(50, 23);
            label32.Name = "label32";
            label32.Size = new Size(200, 20);
            label32.TabIndex = 15;
            label32.Text = "Announcements and Alerts";
            // 
            // pictureBox16
            // 
            pictureBox16.Image = (Image)resources.GetObject("pictureBox16.Image");
            pictureBox16.Location = new Point(10, 205);
            pictureBox16.Name = "pictureBox16";
            pictureBox16.Size = new Size(819, 131);
            pictureBox16.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox16.TabIndex = 15;
            pictureBox16.TabStop = false;
            // 
            // HomeControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pictureBox16);
            Controls.Add(pnlAnnouncements);
            Controls.Add(pnlQuickActions);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(lblWelcomeBack);
            Controls.Add(lblCalorieDescription);
            Controls.Add(lblWelcome);
            Name = "HomeControl";
            Size = new Size(1170, 690);
            panel1.ResumeLayout(false);
            pnlDailyCalorieCounter.ResumeLayout(false);
            pnlDailyCalorieCounter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            pnlRewardPoints.ResumeLayout(false);
            pnlRewardPoints.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlQuickActions.ResumeLayout(false);
            pnlQuickActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            pnlAnnouncements.ResumeLayout(false);
            pnlAnnouncements.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox15).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            pnlAnnouncement.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            pnlLowStockAlert.ResumeLayout(false);
            pnlLowStockAlert.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox14).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox16).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCalorieDescription;
        private Label lblWelcome;
        private Label lblWelcomeBack;
        private Panel panel1;
        private Panel pnlDailyCalorieCounter;
        private Panel pnlRewardPoints;
        private Label label1;
        private Label lblAvailablePoints;
        private PictureBox pictureBox2;
        private Button btnViewRewards;
        private Label label2;
        private ProgressBar prgRewardProgress;
        private Panel panel4;
        private Label label3;
        private PictureBox pictureBox4;
        private Panel panel11;
        private Label label27;
        private PictureBox pictureBox10;
        private Label label28;
        private Label label29;
        private Label label30;
        private Panel panel10;
        private Label label23;
        private PictureBox pictureBox9;
        private Label label24;
        private Label label25;
        private Label label26;
        private Panel panel9;
        private Label label19;
        private PictureBox pictureBox8;
        private Label label20;
        private Label label21;
        private Label label22;
        private Panel panel7;
        private Label label11;
        private PictureBox pictureBox6;
        private Button button2;
        private Label label12;
        private Label label13;
        private Label label14;
        private Panel panel6;
        private Label label7;
        private PictureBox pictureBox5;
        private Button button1;
        private Label label8;
        private Label label9;
        private Label label10;
        private Panel pnlQuickActions;
        private Label label31;
        private System.Windows.Forms.Timer inventoryRefreshTimer;
        private Panel pnlAnnouncements;
        private Label label32;
        private Panel pnlAnnouncement;
        private Panel pnlLowStockAlert;
        private TextBox txtLowStockAlerts;
        private Button button5;
        private Button button4;
        private Panel panel8;
        private Button button3;
        private Label label15;
        private PictureBox pictureBox7;
        private Label label16;
        private Label label17;
        private Label label18;
        private Button button6;
        private PictureBox pictureBox11;
        private Button btnOrderFood;
        private Button btnRewardsPoints;
        private Button btnFeedback;
        private Panel panel3;
        private TextBox txtSoldOutAlerts;
        private PictureBox pictureBox12;
        private Label lblCanteenAnnouncement;
        private Label lblCaloriePercent;
        private PictureBox pictureBox13;
        private PictureBox pictureBox14;
        private Label lblCalorieConsumed;
        private PictureBox pictureBox15;
        private PictureBox pictureBox1;
        private PictureBox pictureBox16;
    }
}
