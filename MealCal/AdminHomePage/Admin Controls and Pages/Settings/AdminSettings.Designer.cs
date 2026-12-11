using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminSettings
{
    private void InitializeComponent()
    {
        pageTitle = new Label();
        operationPanel = new Panel();
        operationTitle = new Label();
        statusLabel = new Label();
        status = new TextBox();
        hoursLabel = new Label();
        hours = new TextBox();
        prepLabel = new Label();
        prep = new NumericUpDown();
        thresholdLabel = new Label();
        threshold = new NumericUpDown();
        rewardsPanel = new Panel();
        rewardsTitle = new Label();
        pointsLabel = new Label();
        points = new NumericUpDown();
        redemptionLabel = new Label();
        redemption = new NumericUpDown();
        caloriesLabel = new Label();
        calories = new NumericUpDown();
        rewardsNote = new Label();
        accountPanel = new Panel();
        accountTitle = new Label();
        adminNameLabel = new Label();
        adminName = new TextBox();
        adminEmailLabel = new Label();
        adminEmail = new TextBox();
        currentPasswordLabel = new Label();
        currentPassword = new TextBox();
        newPasswordLabel = new Label();
        newPassword = new TextBox();
        notificationTitle = new Label();
        soldAlert = new CheckBox();
        orderAlert = new CheckBox();
        stockAlert = new CheckBox();
        resetButton = new Button();
        saveButton = new Button();
        operationPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)prep).BeginInit();
        ((System.ComponentModel.ISupportInitialize)threshold).BeginInit();
        rewardsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)points).BeginInit();
        ((System.ComponentModel.ISupportInitialize)redemption).BeginInit();
        ((System.ComponentModel.ISupportInitialize)calories).BeginInit();
        accountPanel.SuspendLayout();
        SuspendLayout();
        // 
        // pageTitle
        // 
        pageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        pageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        pageTitle.Location = new Point(22, 12);
        pageTitle.Name = "pageTitle";
        pageTitle.Size = new Size(900, 40);
        pageTitle.TabIndex = 0;
        pageTitle.Text = "System Settings";
        pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // operationPanel
        // 
        operationPanel.BackColor = Color.White;
        operationPanel.BorderStyle = BorderStyle.FixedSingle;
        operationPanel.Controls.Add(operationTitle);
        operationPanel.Controls.Add(statusLabel);
        operationPanel.Controls.Add(status);
        operationPanel.Controls.Add(hoursLabel);
        operationPanel.Controls.Add(hours);
        operationPanel.Controls.Add(prepLabel);
        operationPanel.Controls.Add(prep);
        operationPanel.Controls.Add(thresholdLabel);
        operationPanel.Controls.Add(threshold);
        operationPanel.Location = new Point(22, 65);
        operationPanel.Name = "operationPanel";
        operationPanel.Size = new Size(560, 260);
        operationPanel.TabIndex = 1;
        // 
        // operationTitle
        // 
        operationTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        operationTitle.ForeColor = Color.FromArgb(48, 53, 60);
        operationTitle.Location = new Point(18, 12);
        operationTitle.Name = "operationTitle";
        operationTitle.Size = new Size(520, 32);
        operationTitle.TabIndex = 0;
        operationTitle.Text = "Canteen & Pick-Up Settings";
        // 
        // statusLabel
        // 
        statusLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        statusLabel.ForeColor = Color.FromArgb(110, 115, 122);
        statusLabel.Location = new Point(18, 54);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(200, 20);
        statusLabel.TabIndex = 1;
        statusLabel.Text = "Operating Status";
        // 
        // status
        // 
        status.BorderStyle = BorderStyle.FixedSingle;
        status.Location = new Point(18, 76);
        status.Name = "status";
        status.Size = new Size(220, 23);
        status.TabIndex = 2;
        status.Text = "Open";
        // 
        // hoursLabel
        // 
        hoursLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        hoursLabel.ForeColor = Color.FromArgb(110, 115, 122);
        hoursLabel.Location = new Point(265, 54);
        hoursLabel.Name = "hoursLabel";
        hoursLabel.Size = new Size(250, 20);
        hoursLabel.TabIndex = 3;
        hoursLabel.Text = "Operating Hours";
        // 
        // hours
        // 
        hours.BorderStyle = BorderStyle.FixedSingle;
        hours.Location = new Point(265, 76);
        hours.Name = "hours";
        hours.Size = new Size(270, 23);
        hours.TabIndex = 4;
        hours.Text = "7:00 AM - 5:00 PM";
        // 
        // prepLabel
        // 
        prepLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        prepLabel.ForeColor = Color.FromArgb(110, 115, 122);
        prepLabel.Location = new Point(18, 132);
        prepLabel.Name = "prepLabel";
        prepLabel.Size = new Size(240, 20);
        prepLabel.TabIndex = 5;
        prepLabel.Text = "Default Pick-Up Prep Time (minutes)";
        // 
        // prep
        // 
        prep.Location = new Point(18, 154);
        prep.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
        prep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        prep.Name = "prep";
        prep.Size = new Size(220, 23);
        prep.TabIndex = 6;
        prep.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // thresholdLabel
        // 
        thresholdLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        thresholdLabel.ForeColor = Color.FromArgb(110, 115, 122);
        thresholdLabel.Location = new Point(265, 132);
        thresholdLabel.Name = "thresholdLabel";
        thresholdLabel.Size = new Size(250, 20);
        thresholdLabel.TabIndex = 7;
        thresholdLabel.Text = "Low-Stock Alert Threshold";
        // 
        // threshold
        // 
        threshold.Location = new Point(265, 154);
        threshold.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        threshold.Name = "threshold";
        threshold.Size = new Size(220, 23);
        threshold.TabIndex = 8;
        threshold.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // rewardsPanel
        // 
        rewardsPanel.BackColor = Color.White;
        rewardsPanel.BorderStyle = BorderStyle.FixedSingle;
        rewardsPanel.Controls.Add(rewardsTitle);
        rewardsPanel.Controls.Add(pointsLabel);
        rewardsPanel.Controls.Add(points);
        rewardsPanel.Controls.Add(redemptionLabel);
        rewardsPanel.Controls.Add(redemption);
        rewardsPanel.Controls.Add(caloriesLabel);
        rewardsPanel.Controls.Add(calories);
        rewardsPanel.Controls.Add(rewardsNote);
        rewardsPanel.Location = new Point(600, 65);
        rewardsPanel.Name = "rewardsPanel";
        rewardsPanel.Size = new Size(549, 260);
        rewardsPanel.TabIndex = 2;
        // 
        // rewardsTitle
        // 
        rewardsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        rewardsTitle.ForeColor = Color.FromArgb(48, 53, 60);
        rewardsTitle.Location = new Point(18, 12);
        rewardsTitle.Name = "rewardsTitle";
        rewardsTitle.Size = new Size(530, 32);
        rewardsTitle.TabIndex = 0;
        rewardsTitle.Text = "Reward Points & Calorie Rules";
        // 
        // pointsLabel
        // 
        pointsLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        pointsLabel.ForeColor = Color.FromArgb(110, 115, 122);
        pointsLabel.Location = new Point(18, 54);
        pointsLabel.Name = "pointsLabel";
        pointsLabel.Size = new Size(150, 20);
        pointsLabel.TabIndex = 1;
        pointsLabel.Text = "Points per ₱100";
        // 
        // points
        // 
        points.Location = new Point(18, 76);
        points.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        points.Name = "points";
        points.Size = new Size(150, 23);
        points.TabIndex = 2;
        points.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // redemptionLabel
        // 
        redemptionLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        redemptionLabel.ForeColor = Color.FromArgb(110, 115, 122);
        redemptionLabel.Location = new Point(195, 54);
        redemptionLabel.Name = "redemptionLabel";
        redemptionLabel.Size = new Size(150, 20);
        redemptionLabel.TabIndex = 3;
        redemptionLabel.Text = "Redemption Cost";
        // 
        // redemption
        // 
        redemption.Location = new Point(195, 76);
        redemption.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        redemption.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        redemption.Name = "redemption";
        redemption.Size = new Size(150, 23);
        redemption.TabIndex = 4;
        redemption.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // caloriesLabel
        // 
        caloriesLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        caloriesLabel.ForeColor = Color.FromArgb(110, 115, 122);
        caloriesLabel.Location = new Point(372, 54);
        caloriesLabel.Name = "caloriesLabel";
        caloriesLabel.Size = new Size(160, 20);
        caloriesLabel.TabIndex = 5;
        caloriesLabel.Text = "Daily Calorie Target";
        // 
        // calories
        // 
        calories.Location = new Point(372, 76);
        calories.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        calories.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        calories.Name = "calories";
        calories.Size = new Size(160, 23);
        calories.TabIndex = 6;
        calories.Value = new decimal(new int[] { 2000, 0, 0, 0 });
        // 
        // rewardsNote
        // 
        rewardsNote.ForeColor = Color.FromArgb(110, 115, 122);
        rewardsNote.Location = new Point(18, 132);
        rewardsNote.Name = "rewardsNote";
        rewardsNote.Size = new Size(502, 50);
        rewardsNote.TabIndex = 7;
        rewardsNote.Text = "These values control the rewards and daily calorie targets shown to student accounts.";
        // 
        // accountPanel
        // 
        accountPanel.BackColor = Color.White;
        accountPanel.BorderStyle = BorderStyle.FixedSingle;
        accountPanel.Controls.Add(accountTitle);
        accountPanel.Controls.Add(adminNameLabel);
        accountPanel.Controls.Add(adminName);
        accountPanel.Controls.Add(adminEmailLabel);
        accountPanel.Controls.Add(adminEmail);
        accountPanel.Controls.Add(currentPasswordLabel);
        accountPanel.Controls.Add(currentPassword);
        accountPanel.Controls.Add(newPasswordLabel);
        accountPanel.Controls.Add(newPassword);
        accountPanel.Controls.Add(notificationTitle);
        accountPanel.Controls.Add(soldAlert);
        accountPanel.Controls.Add(orderAlert);
        accountPanel.Controls.Add(stockAlert);
        accountPanel.Controls.Add(resetButton);
        accountPanel.Controls.Add(saveButton);
        accountPanel.Location = new Point(22, 350);
        accountPanel.Name = "accountPanel";
        accountPanel.Size = new Size(1127, 300);
        accountPanel.TabIndex = 3;
        // 
        // accountTitle
        // 
        accountTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        accountTitle.ForeColor = Color.FromArgb(48, 53, 60);
        accountTitle.Location = new Point(18, 12);
        accountTitle.Name = "accountTitle";
        accountTitle.Size = new Size(1080, 32);
        accountTitle.TabIndex = 0;
        accountTitle.Text = "Account & System Options";
        // 
        // adminNameLabel
        // 
        adminNameLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        adminNameLabel.ForeColor = Color.FromArgb(110, 115, 122);
        adminNameLabel.Location = new Point(20, 54);
        adminNameLabel.Name = "adminNameLabel";
        adminNameLabel.Size = new Size(250, 20);
        adminNameLabel.TabIndex = 1;
        adminNameLabel.Text = "Admin Display Name";
        // 
        // adminName
        // 
        adminName.BorderStyle = BorderStyle.FixedSingle;
        adminName.Location = new Point(20, 76);
        adminName.Name = "adminName";
        adminName.Size = new Size(250, 23);
        adminName.TabIndex = 2;
        adminName.Text = "MealCal Admin";
        // 
        // adminEmailLabel
        // 
        adminEmailLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        adminEmailLabel.ForeColor = Color.FromArgb(110, 115, 122);
        adminEmailLabel.Location = new Point(290, 54);
        adminEmailLabel.Name = "adminEmailLabel";
        adminEmailLabel.Size = new Size(270, 20);
        adminEmailLabel.TabIndex = 3;
        adminEmailLabel.Text = "Admin Email";
        // 
        // adminEmail
        // 
        adminEmail.BorderStyle = BorderStyle.FixedSingle;
        adminEmail.Location = new Point(290, 76);
        adminEmail.Name = "adminEmail";
        adminEmail.Size = new Size(270, 23);
        adminEmail.TabIndex = 4;
        adminEmail.Text = "admin@gmail.com";
        // 
        // currentPasswordLabel
        // 
        currentPasswordLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        currentPasswordLabel.ForeColor = Color.FromArgb(110, 115, 122);
        currentPasswordLabel.Location = new Point(20, 122);
        currentPasswordLabel.Name = "currentPasswordLabel";
        currentPasswordLabel.Size = new Size(250, 20);
        currentPasswordLabel.TabIndex = 5;
        currentPasswordLabel.Text = "Current Password";
        // 
        // currentPassword
        // 
        currentPassword.BorderStyle = BorderStyle.FixedSingle;
        currentPassword.Location = new Point(20, 144);
        currentPassword.Name = "currentPassword";
        currentPassword.Size = new Size(250, 23);
        currentPassword.TabIndex = 6;
        currentPassword.UseSystemPasswordChar = true;
        // 
        // newPasswordLabel
        // 
        newPasswordLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        newPasswordLabel.ForeColor = Color.FromArgb(110, 115, 122);
        newPasswordLabel.Location = new Point(290, 122);
        newPasswordLabel.Name = "newPasswordLabel";
        newPasswordLabel.Size = new Size(270, 20);
        newPasswordLabel.TabIndex = 7;
        newPasswordLabel.Text = "New Password";
        // 
        // newPassword
        // 
        newPassword.BorderStyle = BorderStyle.FixedSingle;
        newPassword.Location = new Point(290, 144);
        newPassword.Name = "newPassword";
        newPassword.Size = new Size(270, 23);
        newPassword.TabIndex = 8;
        newPassword.UseSystemPasswordChar = true;
        // 
        // notificationTitle
        // 
        notificationTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        notificationTitle.ForeColor = Color.FromArgb(48, 53, 60);
        notificationTitle.Location = new Point(620, 52);
        notificationTitle.Name = "notificationTitle";
        notificationTitle.Size = new Size(440, 24);
        notificationTitle.TabIndex = 9;
        notificationTitle.Text = "Notification Preferences";
        // 
        // soldAlert
        // 
        soldAlert.AutoSize = true;
        soldAlert.Location = new Point(620, 82);
        soldAlert.Name = "soldAlert";
        soldAlert.Size = new Size(191, 19);
        soldAlert.TabIndex = 10;
        soldAlert.Text = "Notify when an item is sold out";
        // 
        // orderAlert
        // 
        orderAlert.AutoSize = true;
        orderAlert.Location = new Point(620, 116);
        orderAlert.Name = "orderAlert";
        orderAlert.Size = new Size(158, 19);
        orderAlert.TabIndex = 11;
        orderAlert.Text = "Send pick-up order alerts";
        // 
        // stockAlert
        // 
        stockAlert.AutoSize = true;
        stockAlert.Location = new Point(620, 150);
        stockAlert.Name = "stockAlert";
        stockAlert.Size = new Size(218, 19);
        stockAlert.TabIndex = 12;
        stockAlert.Text = "Notify when stock reaches threshold";
        // 
        // resetButton
        // 
        resetButton.BackColor = Color.White;
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        resetButton.ForeColor = Color.FromArgb(48, 53, 60);
        resetButton.Location = new Point(726, 238);
        resetButton.Name = "resetButton";
        resetButton.Size = new Size(150, 36);
        resetButton.TabIndex = 13;
        resetButton.Text = "Reset Defaults";
        resetButton.UseVisualStyleBackColor = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(239, 124, 39);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(910, 238);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(150, 36);
        saveButton.TabIndex = 14;
        saveButton.Text = "Save Changes";
        saveButton.UseVisualStyleBackColor = false;
        // 
        // AdminSettings
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(pageTitle);
        Controls.Add(operationPanel);
        Controls.Add(rewardsPanel);
        Controls.Add(accountPanel);
        Name = "AdminSettings";
        Size = new Size(1170, 690);
        operationPanel.ResumeLayout(false);
        operationPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)prep).EndInit();
        ((System.ComponentModel.ISupportInitialize)threshold).EndInit();
        rewardsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)points).EndInit();
        ((System.ComponentModel.ISupportInitialize)redemption).EndInit();
        ((System.ComponentModel.ISupportInitialize)calories).EndInit();
        accountPanel.ResumeLayout(false);
        accountPanel.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label pageTitle;
    private System.Windows.Forms.Panel operationPanel;
    private System.Windows.Forms.Label operationTitle;
    private System.Windows.Forms.Label statusLabel;
    private System.Windows.Forms.TextBox status;
    private System.Windows.Forms.Label hoursLabel;
    private System.Windows.Forms.TextBox hours;
    private System.Windows.Forms.Label prepLabel;
    private System.Windows.Forms.NumericUpDown prep;
    private System.Windows.Forms.Label thresholdLabel;
    private System.Windows.Forms.NumericUpDown threshold;
    private System.Windows.Forms.Panel rewardsPanel;
    private System.Windows.Forms.Label rewardsTitle;
    private System.Windows.Forms.Label pointsLabel;
    private System.Windows.Forms.NumericUpDown points;
    private System.Windows.Forms.Label redemptionLabel;
    private System.Windows.Forms.NumericUpDown redemption;
    private System.Windows.Forms.Label caloriesLabel;
    private System.Windows.Forms.NumericUpDown calories;
    private System.Windows.Forms.Label rewardsNote;
    private System.Windows.Forms.Panel accountPanel;
    private System.Windows.Forms.Label accountTitle;
    private System.Windows.Forms.Label adminNameLabel;
    private System.Windows.Forms.TextBox adminName;
    private System.Windows.Forms.Label adminEmailLabel;
    private System.Windows.Forms.TextBox adminEmail;
    private System.Windows.Forms.Label currentPasswordLabel;
    private System.Windows.Forms.TextBox currentPassword;
    private System.Windows.Forms.Label newPasswordLabel;
    private System.Windows.Forms.TextBox newPassword;
    private System.Windows.Forms.Label notificationTitle;
    private System.Windows.Forms.CheckBox soldAlert;
    private System.Windows.Forms.CheckBox orderAlert;
    private System.Windows.Forms.CheckBox stockAlert;
    private System.Windows.Forms.Button resetButton;
    private System.Windows.Forms.Button saveButton;
}
