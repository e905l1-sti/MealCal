using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class StaffSettings
{
    private void InitializeComponent()
    {
        pageTitle = new Label();
        profilePanel = new Panel();
        profileTitle = new Label();
        fullNameLabel = new Label();
        fullName = new TextBox();
        emailLabel = new Label();
        email = new TextBox();
        roleLabel = new Label();
        assignedRole = new Label();
        preferencesPanel = new Panel();
        preferencesTitle = new Label();
        thresholdLabel = new Label();
        threshold = new NumericUpDown();
        lowAlert = new CheckBox();
        soldAlert = new CheckBox();
        feedbackAlert = new CheckBox();
        securityPanel = new Panel();
        securityTitle = new Label();
        currentPasswordLabel = new Label();
        currentPassword = new TextBox();
        newPasswordLabel = new Label();
        newPassword = new TextBox();
        confirmPasswordLabel = new Label();
        confirmPassword = new TextBox();
        passwordNote = new Label();
        operationsPanel = new Panel();
        operationsTitle = new Label();
        prepLabel = new Label();
        prepMinutes = new NumericUpDown();
        orderAlert = new CheckBox();
        resetButton = new Button();
        saveButton = new Button();
        profilePanel.SuspendLayout();
        preferencesPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)threshold).BeginInit();
        securityPanel.SuspendLayout();
        operationsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)prepMinutes).BeginInit();
        SuspendLayout();
        // 
        // pageTitle
        // 
        pageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        pageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        pageTitle.Location = new Point(22, 12);
        pageTitle.Name = "pageTitle";
        pageTitle.Size = new Size(143, 40);
        pageTitle.TabIndex = 0;
        pageTitle.Text = "Settings";
        pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // profilePanel
        // 
        profilePanel.BackColor = Color.White;
        profilePanel.BorderStyle = BorderStyle.FixedSingle;
        profilePanel.Controls.Add(profileTitle);
        profilePanel.Controls.Add(fullNameLabel);
        profilePanel.Controls.Add(fullName);
        profilePanel.Controls.Add(emailLabel);
        profilePanel.Controls.Add(email);
        profilePanel.Controls.Add(roleLabel);
        profilePanel.Controls.Add(assignedRole);
        profilePanel.Location = new Point(22, 65);
        profilePanel.Name = "profilePanel";
        profilePanel.Size = new Size(560, 260);
        profilePanel.TabIndex = 1;
        // 
        // profileTitle
        // 
        profileTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        profileTitle.ForeColor = Color.FromArgb(48, 53, 60);
        profileTitle.Location = new Point(18, 12);
        profileTitle.Name = "profileTitle";
        profileTitle.Size = new Size(520, 30);
        profileTitle.TabIndex = 0;
        profileTitle.Text = "Staff Profile & Account Details";
        // 
        // fullNameLabel
        // 
        fullNameLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        fullNameLabel.ForeColor = Color.FromArgb(110, 115, 122);
        fullNameLabel.Location = new Point(22, 56);
        fullNameLabel.Name = "fullNameLabel";
        fullNameLabel.Size = new Size(240, 20);
        fullNameLabel.TabIndex = 1;
        fullNameLabel.Text = "STAFF NAME";
        // 
        // fullName
        // 
        fullName.BorderStyle = BorderStyle.FixedSingle;
        fullName.Location = new Point(22, 78);
        fullName.Name = "fullName";
        fullName.Size = new Size(480, 23);
        fullName.TabIndex = 2;
        fullName.Text = "Canteen Staff";
        // 
        // emailLabel
        // 
        emailLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(110, 115, 122);
        emailLabel.Location = new Point(22, 122);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(240, 20);
        emailLabel.TabIndex = 3;
        emailLabel.Text = "EMAIL / CONTACT INFO";
        // 
        // email
        // 
        email.BorderStyle = BorderStyle.FixedSingle;
        email.Location = new Point(22, 144);
        email.Name = "email";
        email.Size = new Size(480, 23);
        email.TabIndex = 4;
        email.Text = "staff@gmail.com";
        // 
        // roleLabel
        // 
        roleLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        roleLabel.ForeColor = Color.FromArgb(110, 115, 122);
        roleLabel.Location = new Point(22, 190);
        roleLabel.Name = "roleLabel";
        roleLabel.Size = new Size(240, 20);
        roleLabel.TabIndex = 5;
        roleLabel.Text = "ASSIGNED ROLE";
        // 
        // assignedRole
        // 
        assignedRole.Font = new Font("Segoe UI", 10F);
        assignedRole.ForeColor = Color.FromArgb(48, 53, 60);
        assignedRole.Location = new Point(22, 212);
        assignedRole.Name = "assignedRole";
        assignedRole.Size = new Size(480, 26);
        assignedRole.TabIndex = 6;
        assignedRole.Text = "Canteen Staff";
        // 
        // preferencesPanel
        // 
        preferencesPanel.BackColor = Color.White;
        preferencesPanel.BorderStyle = BorderStyle.FixedSingle;
        preferencesPanel.Controls.Add(preferencesTitle);
        preferencesPanel.Controls.Add(thresholdLabel);
        preferencesPanel.Controls.Add(threshold);
        preferencesPanel.Controls.Add(lowAlert);
        preferencesPanel.Controls.Add(soldAlert);
        preferencesPanel.Controls.Add(feedbackAlert);
        preferencesPanel.Location = new Point(600, 65);
        preferencesPanel.Name = "preferencesPanel";
        preferencesPanel.Size = new Size(549, 260);
        preferencesPanel.TabIndex = 2;
        // 
        // preferencesTitle
        // 
        preferencesTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        preferencesTitle.ForeColor = Color.FromArgb(48, 53, 60);
        preferencesTitle.Location = new Point(18, 12);
        preferencesTitle.Name = "preferencesTitle";
        preferencesTitle.Size = new Size(530, 30);
        preferencesTitle.TabIndex = 0;
        preferencesTitle.Text = "Inventory & Alert Preferences";
        // 
        // thresholdLabel
        // 
        thresholdLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        thresholdLabel.ForeColor = Color.FromArgb(110, 115, 122);
        thresholdLabel.Location = new Point(22, 52);
        thresholdLabel.Name = "thresholdLabel";
        thresholdLabel.Size = new Size(240, 20);
        thresholdLabel.TabIndex = 1;
        thresholdLabel.Text = "LOW STOCK ALERT THRESHOLD";
        // 
        // threshold
        // 
        threshold.Location = new Point(22, 74);
        threshold.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        threshold.Name = "threshold";
        threshold.Size = new Size(180, 23);
        threshold.TabIndex = 2;
        threshold.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // lowAlert
        // 
        lowAlert.AutoSize = true;
        lowAlert.Location = new Point(22, 112);
        lowAlert.Name = "lowAlert";
        lowAlert.Size = new Size(145, 19);
        lowAlert.TabIndex = 3;
        lowAlert.Text = "Enable low stock alerts";
        // 
        // soldAlert
        // 
        soldAlert.AutoSize = true;
        soldAlert.Location = new Point(22, 143);
        soldAlert.Name = "soldAlert";
        soldAlert.Size = new Size(261, 19);
        soldAlert.TabIndex = 4;
        soldAlert.Text = "Automatically mark items sold out at 0 stock";
        // 
        // feedbackAlert
        // 
        feedbackAlert.AutoSize = true;
        feedbackAlert.Location = new Point(22, 174);
        feedbackAlert.Name = "feedbackAlert";
        feedbackAlert.Size = new Size(195, 19);
        feedbackAlert.TabIndex = 5;
        feedbackAlert.Text = "Notify on new student feedback";
        // 
        // securityPanel
        // 
        securityPanel.BackColor = Color.White;
        securityPanel.BorderStyle = BorderStyle.FixedSingle;
        securityPanel.Controls.Add(securityTitle);
        securityPanel.Controls.Add(currentPasswordLabel);
        securityPanel.Controls.Add(currentPassword);
        securityPanel.Controls.Add(newPasswordLabel);
        securityPanel.Controls.Add(newPassword);
        securityPanel.Controls.Add(confirmPasswordLabel);
        securityPanel.Controls.Add(confirmPassword);
        securityPanel.Controls.Add(passwordNote);
        securityPanel.Location = new Point(22, 350);
        securityPanel.Name = "securityPanel";
        securityPanel.Size = new Size(560, 260);
        securityPanel.TabIndex = 3;
        // 
        // securityTitle
        // 
        securityTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        securityTitle.ForeColor = Color.FromArgb(48, 53, 60);
        securityTitle.Location = new Point(18, 12);
        securityTitle.Name = "securityTitle";
        securityTitle.Size = new Size(520, 30);
        securityTitle.TabIndex = 0;
        securityTitle.Text = "Change Password";
        // 
        // currentPasswordLabel
        // 
        currentPasswordLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        currentPasswordLabel.ForeColor = Color.FromArgb(110, 115, 122);
        currentPasswordLabel.Location = new Point(22, 56);
        currentPasswordLabel.Name = "currentPasswordLabel";
        currentPasswordLabel.Size = new Size(220, 20);
        currentPasswordLabel.TabIndex = 1;
        currentPasswordLabel.Text = "CURRENT PASSWORD";
        // 
        // currentPassword
        // 
        currentPassword.BorderStyle = BorderStyle.FixedSingle;
        currentPassword.Location = new Point(22, 78);
        currentPassword.Name = "currentPassword";
        currentPassword.Size = new Size(480, 23);
        currentPassword.TabIndex = 2;
        currentPassword.UseSystemPasswordChar = true;
        // 
        // newPasswordLabel
        // 
        newPasswordLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        newPasswordLabel.ForeColor = Color.FromArgb(110, 115, 122);
        newPasswordLabel.Location = new Point(22, 122);
        newPasswordLabel.Name = "newPasswordLabel";
        newPasswordLabel.Size = new Size(220, 20);
        newPasswordLabel.TabIndex = 3;
        newPasswordLabel.Text = "NEW PASSWORD";
        // 
        // newPassword
        // 
        newPassword.BorderStyle = BorderStyle.FixedSingle;
        newPassword.Location = new Point(22, 144);
        newPassword.Name = "newPassword";
        newPassword.Size = new Size(235, 23);
        newPassword.TabIndex = 4;
        newPassword.UseSystemPasswordChar = true;
        // 
        // confirmPasswordLabel
        // 
        confirmPasswordLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        confirmPasswordLabel.ForeColor = Color.FromArgb(110, 115, 122);
        confirmPasswordLabel.Location = new Point(270, 122);
        confirmPasswordLabel.Name = "confirmPasswordLabel";
        confirmPasswordLabel.Size = new Size(220, 20);
        confirmPasswordLabel.TabIndex = 5;
        confirmPasswordLabel.Text = "CONFIRM PASSWORD";
        // 
        // confirmPassword
        // 
        confirmPassword.BorderStyle = BorderStyle.FixedSingle;
        confirmPassword.Location = new Point(270, 144);
        confirmPassword.Name = "confirmPassword";
        confirmPassword.Size = new Size(232, 23);
        confirmPassword.TabIndex = 6;
        confirmPassword.UseSystemPasswordChar = true;
        // 
        // passwordNote
        // 
        passwordNote.ForeColor = Color.FromArgb(110, 115, 122);
        passwordNote.Location = new Point(22, 188);
        passwordNote.Name = "passwordNote";
        passwordNote.Size = new Size(490, 40);
        passwordNote.TabIndex = 7;
        passwordNote.Text = "Leave password fields blank to keep your current password.";
        // 
        // operationsPanel
        // 
        operationsPanel.BackColor = Color.White;
        operationsPanel.BorderStyle = BorderStyle.FixedSingle;
        operationsPanel.Controls.Add(operationsTitle);
        operationsPanel.Controls.Add(prepLabel);
        operationsPanel.Controls.Add(prepMinutes);
        operationsPanel.Controls.Add(orderAlert);
        operationsPanel.Location = new Point(600, 350);
        operationsPanel.Name = "operationsPanel";
        operationsPanel.Size = new Size(549, 260);
        operationsPanel.TabIndex = 4;
        // 
        // operationsTitle
        // 
        operationsTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        operationsTitle.ForeColor = Color.FromArgb(48, 53, 60);
        operationsTitle.Location = new Point(18, 12);
        operationsTitle.Name = "operationsTitle";
        operationsTitle.Size = new Size(530, 30);
        operationsTitle.TabIndex = 0;
        operationsTitle.Text = "Pick-Up & Operating Preferences";
        // 
        // prepLabel
        // 
        prepLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        prepLabel.ForeColor = Color.FromArgb(110, 115, 122);
        prepLabel.Location = new Point(22, 56);
        prepLabel.Name = "prepLabel";
        prepLabel.Size = new Size(320, 20);
        prepLabel.TabIndex = 1;
        prepLabel.Text = "PREPARATION TIME (MINUTES)";
        // 
        // prepMinutes
        // 
        prepMinutes.Location = new Point(22, 78);
        prepMinutes.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
        prepMinutes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        prepMinutes.Name = "prepMinutes";
        prepMinutes.Size = new Size(190, 23);
        prepMinutes.TabIndex = 2;
        prepMinutes.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // orderAlert
        // 
        orderAlert.AutoSize = true;
        orderAlert.Location = new Point(22, 124);
        orderAlert.Name = "orderAlert";
        orderAlert.Size = new Size(181, 19);
        orderAlert.TabIndex = 3;
        orderAlert.Text = "Notify on new pick-up orders";
        // 
        // resetButton
        // 
        resetButton.BackColor = Color.White;
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        resetButton.ForeColor = Color.FromArgb(48, 53, 60);
        resetButton.Location = new Point(800, 630);
        resetButton.Name = "resetButton";
        resetButton.Size = new Size(150, 36);
        resetButton.TabIndex = 5;
        resetButton.Text = "Reset to Default";
        resetButton.UseVisualStyleBackColor = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(239, 124, 39);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(975, 630);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(170, 36);
        saveButton.TabIndex = 6;
        saveButton.Text = "Save Changes";
        saveButton.UseVisualStyleBackColor = false;
        // 
        // StaffSettingsView
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(pageTitle);
        Controls.Add(profilePanel);
        Controls.Add(preferencesPanel);
        Controls.Add(securityPanel);
        Controls.Add(operationsPanel);
        Controls.Add(resetButton);
        Controls.Add(saveButton);
        Name = "StaffSettingsView";
        Size = new Size(1170, 690);
        Load += StaffSettingsView_Load;
        profilePanel.ResumeLayout(false);
        profilePanel.PerformLayout();
        preferencesPanel.ResumeLayout(false);
        preferencesPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)threshold).EndInit();
        securityPanel.ResumeLayout(false);
        securityPanel.PerformLayout();
        operationsPanel.ResumeLayout(false);
        operationsPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)prepMinutes).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label pageTitle;
    private System.Windows.Forms.Panel profilePanel;
    private System.Windows.Forms.Label profileTitle;
    private System.Windows.Forms.Label fullNameLabel;
    private System.Windows.Forms.TextBox fullName;
    private System.Windows.Forms.Label emailLabel;
    private System.Windows.Forms.TextBox email;
    private System.Windows.Forms.Label roleLabel;
    private System.Windows.Forms.Label assignedRole;
    private System.Windows.Forms.Panel preferencesPanel;
    private System.Windows.Forms.Label preferencesTitle;
    private System.Windows.Forms.Label thresholdLabel;
    private System.Windows.Forms.NumericUpDown threshold;
    private System.Windows.Forms.CheckBox lowAlert;
    private System.Windows.Forms.CheckBox soldAlert;
    private System.Windows.Forms.CheckBox feedbackAlert;
    private System.Windows.Forms.Panel securityPanel;
    private System.Windows.Forms.Label securityTitle;
    private System.Windows.Forms.Label currentPasswordLabel;
    private System.Windows.Forms.TextBox currentPassword;
    private System.Windows.Forms.Label newPasswordLabel;
    private System.Windows.Forms.TextBox newPassword;
    private System.Windows.Forms.Label confirmPasswordLabel;
    private System.Windows.Forms.TextBox confirmPassword;
    private System.Windows.Forms.Label passwordNote;
    private System.Windows.Forms.Panel operationsPanel;
    private System.Windows.Forms.Label operationsTitle;
    private System.Windows.Forms.Label prepLabel;
    private System.Windows.Forms.NumericUpDown prepMinutes;
    private System.Windows.Forms.CheckBox orderAlert;
    private System.Windows.Forms.Button resetButton;
    private System.Windows.Forms.Button saveButton;
}
