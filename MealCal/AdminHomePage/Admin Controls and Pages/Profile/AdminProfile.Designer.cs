using System.Drawing;
using System.Windows.Forms;

namespace MealCal;

public sealed partial class AdminProfile
{
    private void InitializeComponent()
    {
        designProfileOverview = new Panel();
        designProfileCardTitle = new Label();
        designProfileAvatar = new Label();
        profileDisplayName = new Label();
        designProfileRole = new Label();
        profileSummary = new Label();
        designAccountInfo = new Panel();
        designAccountInfoTitle = new Label();
        profileDisplayNameLabel = new Label();
        name = new TextBox();
        designProfileEmailLabel = new Label();
        email = new TextBox();
        designProfileInfoNote = new Label();
        designSecurityInfo = new Panel();
        designSecurityTitle = new Label();
        designPasswordLabel0 = new Label();
        currentPassword = new TextBox();
        designPasswordLabel1 = new Label();
        newPassword = new TextBox();
        designPasswordLabel2 = new Label();
        confirmPassword = new TextBox();
        designProfileActions = new Panel();
        cancelButton = new Button();
        saveButton = new Button();
        designPageTitle = new Label();
        designProfileOverview.SuspendLayout();
        designAccountInfo.SuspendLayout();
        designSecurityInfo.SuspendLayout();
        designProfileActions.SuspendLayout();
        SuspendLayout();
        // 
        // designProfileOverview
        // 
        designProfileOverview.BackColor = Color.White;
        designProfileOverview.BorderStyle = BorderStyle.FixedSingle;
        designProfileOverview.Controls.Add(designProfileCardTitle);
        designProfileOverview.Controls.Add(designProfileAvatar);
        designProfileOverview.Controls.Add(profileDisplayName);
        designProfileOverview.Controls.Add(designProfileRole);
        designProfileOverview.Controls.Add(profileSummary);
        designProfileOverview.Location = new Point(22, 65);
        designProfileOverview.Name = "designProfileOverview";
        designProfileOverview.Size = new Size(320, 590);
        designProfileOverview.TabIndex = 0;
        // 
        // designProfileCardTitle
        // 
        designProfileCardTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designProfileCardTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designProfileCardTitle.Location = new Point(18, 14);
        designProfileCardTitle.Name = "designProfileCardTitle";
        designProfileCardTitle.Size = new Size(280, 32);
        designProfileCardTitle.TabIndex = 0;
        designProfileCardTitle.Text = "Profile Overview";
        designProfileCardTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designProfileAvatar
        // 
        designProfileAvatar.Font = new Font("Segoe UI", 54F, FontStyle.Bold);
        designProfileAvatar.ForeColor = Color.FromArgb(239, 124, 39);
        designProfileAvatar.Location = new Point(76, 64);
        designProfileAvatar.Name = "designProfileAvatar";
        designProfileAvatar.Size = new Size(90, 90);
        designProfileAvatar.TabIndex = 1;
        designProfileAvatar.Text = "●";
        designProfileAvatar.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // profileDisplayName
        // 
        profileDisplayName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        profileDisplayName.ForeColor = Color.FromArgb(48, 53, 60);
        profileDisplayName.Location = new Point(-1, 178);
        profileDisplayName.Name = "profileDisplayName";
        profileDisplayName.Size = new Size(258, 32);
        profileDisplayName.TabIndex = 2;
        profileDisplayName.Text = "MealCal Admin";
        profileDisplayName.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // designProfileRole
        // 
        designProfileRole.Font = new Font("Segoe UI", 9F);
        designProfileRole.ForeColor = Color.FromArgb(110, 115, 122);
        designProfileRole.Location = new Point(-1, 210);
        designProfileRole.Name = "designProfileRole";
        designProfileRole.Size = new Size(247, 26);
        designProfileRole.TabIndex = 3;
        designProfileRole.Text = "Administrator Account";
        designProfileRole.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // profileSummary
        // 
        profileSummary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        profileSummary.ForeColor = Color.FromArgb(48, 53, 60);
        profileSummary.Location = new Point(22, 265);
        profileSummary.Name = "profileSummary";
        profileSummary.Size = new Size(275, 275);
        profileSummary.TabIndex = 4;
        profileSummary.Text = "ADMIN ID: 000005  |  ROLE: Administrator  |  ACCOUNT STATUS: Active";
        profileSummary.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designAccountInfo
        // 
        designAccountInfo.BackColor = Color.White;
        designAccountInfo.BorderStyle = BorderStyle.FixedSingle;
        designAccountInfo.Controls.Add(designAccountInfoTitle);
        designAccountInfo.Controls.Add(profileDisplayNameLabel);
        designAccountInfo.Controls.Add(name);
        designAccountInfo.Controls.Add(designProfileEmailLabel);
        designAccountInfo.Controls.Add(email);
        designAccountInfo.Controls.Add(designProfileInfoNote);
        designAccountInfo.Location = new Point(365, 65);
        designAccountInfo.Name = "designAccountInfo";
        designAccountInfo.Size = new Size(779, 260);
        designAccountInfo.TabIndex = 1;
        // 
        // designAccountInfoTitle
        // 
        designAccountInfoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designAccountInfoTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designAccountInfoTitle.Location = new Point(18, 12);
        designAccountInfoTitle.Name = "designAccountInfoTitle";
        designAccountInfoTitle.Size = new Size(760, 32);
        designAccountInfoTitle.TabIndex = 0;
        designAccountInfoTitle.Text = "Account Information";
        designAccountInfoTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // profileDisplayNameLabel
        // 
        profileDisplayNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        profileDisplayNameLabel.ForeColor = Color.FromArgb(110, 115, 122);
        profileDisplayNameLabel.Location = new Point(22, 64);
        profileDisplayNameLabel.Name = "profileDisplayNameLabel";
        profileDisplayNameLabel.Size = new Size(330, 22);
        profileDisplayNameLabel.TabIndex = 1;
        profileDisplayNameLabel.Text = "Full Name";
        profileDisplayNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // name
        // 
        name.BackColor = Color.White;
        name.BorderStyle = BorderStyle.FixedSingle;
        name.Font = new Font("Segoe UI", 9F);
        name.ForeColor = Color.FromArgb(48, 53, 60);
        name.Location = new Point(22, 88);
        name.Name = "name";
        name.PlaceholderText = "MealCal Admin";
        name.Size = new Size(350, 23);
        name.TabIndex = 2;
        name.Text = "MealCal Admin";
        // 
        // designProfileEmailLabel
        // 
        designProfileEmailLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designProfileEmailLabel.ForeColor = Color.FromArgb(110, 115, 122);
        designProfileEmailLabel.Location = new Point(400, 64);
        designProfileEmailLabel.Name = "designProfileEmailLabel";
        designProfileEmailLabel.Size = new Size(330, 22);
        designProfileEmailLabel.TabIndex = 3;
        designProfileEmailLabel.Text = "Email Address";
        designProfileEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // email
        // 
        email.BackColor = Color.White;
        email.BorderStyle = BorderStyle.FixedSingle;
        email.Font = new Font("Segoe UI", 9F);
        email.ForeColor = Color.FromArgb(48, 53, 60);
        email.Location = new Point(400, 88);
        email.Name = "email";
        email.PlaceholderText = "admin@gmail.com";
        email.Size = new Size(350, 23);
        email.TabIndex = 4;
        email.Text = "admin@gmail.com";
        // 
        // designProfileInfoNote
        // 
        designProfileInfoNote.Font = new Font("Segoe UI", 9F);
        designProfileInfoNote.ForeColor = Color.FromArgb(110, 115, 122);
        designProfileInfoNote.Location = new Point(22, 145);
        designProfileInfoNote.Name = "designProfileInfoNote";
        designProfileInfoNote.Size = new Size(700, 26);
        designProfileInfoNote.TabIndex = 5;
        designProfileInfoNote.Text = "Profile details are tied to the signed-in admin account.";
        designProfileInfoNote.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designSecurityInfo
        // 
        designSecurityInfo.BackColor = Color.White;
        designSecurityInfo.BorderStyle = BorderStyle.FixedSingle;
        designSecurityInfo.Controls.Add(designSecurityTitle);
        designSecurityInfo.Controls.Add(designPasswordLabel0);
        designSecurityInfo.Controls.Add(currentPassword);
        designSecurityInfo.Controls.Add(designPasswordLabel1);
        designSecurityInfo.Controls.Add(newPassword);
        designSecurityInfo.Controls.Add(designPasswordLabel2);
        designSecurityInfo.Controls.Add(confirmPassword);
        designSecurityInfo.Location = new Point(365, 344);
        designSecurityInfo.Name = "designSecurityInfo";
        designSecurityInfo.Size = new Size(779, 200);
        designSecurityInfo.TabIndex = 2;
        // 
        // designSecurityTitle
        // 
        designSecurityTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        designSecurityTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designSecurityTitle.Location = new Point(18, 12);
        designSecurityTitle.Name = "designSecurityTitle";
        designSecurityTitle.Size = new Size(760, 32);
        designSecurityTitle.TabIndex = 0;
        designSecurityTitle.Text = "Security / Password Update";
        designSecurityTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // designPasswordLabel0
        // 
        designPasswordLabel0.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designPasswordLabel0.ForeColor = Color.FromArgb(110, 115, 122);
        designPasswordLabel0.Location = new Point(22, 64);
        designPasswordLabel0.Name = "designPasswordLabel0";
        designPasswordLabel0.Size = new Size(220, 20);
        designPasswordLabel0.TabIndex = 1;
        designPasswordLabel0.Text = "Current Password";
        designPasswordLabel0.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // currentPassword
        // 
        currentPassword.BackColor = Color.White;
        currentPassword.BorderStyle = BorderStyle.FixedSingle;
        currentPassword.Font = new Font("Segoe UI", 9F);
        currentPassword.ForeColor = Color.FromArgb(48, 53, 60);
        currentPassword.Location = new Point(22, 88);
        currentPassword.Name = "currentPassword";
        currentPassword.PlaceholderText = "Enter password";
        currentPassword.Size = new Size(220, 23);
        currentPassword.TabIndex = 2;
        currentPassword.Text = "Enter password";
        currentPassword.UseSystemPasswordChar = true;
        // 
        // designPasswordLabel1
        // 
        designPasswordLabel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designPasswordLabel1.ForeColor = Color.FromArgb(110, 115, 122);
        designPasswordLabel1.Location = new Point(267, 64);
        designPasswordLabel1.Name = "designPasswordLabel1";
        designPasswordLabel1.Size = new Size(220, 20);
        designPasswordLabel1.TabIndex = 3;
        designPasswordLabel1.Text = "New Password";
        designPasswordLabel1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // newPassword
        // 
        newPassword.BackColor = Color.White;
        newPassword.BorderStyle = BorderStyle.FixedSingle;
        newPassword.Font = new Font("Segoe UI", 9F);
        newPassword.ForeColor = Color.FromArgb(48, 53, 60);
        newPassword.Location = new Point(267, 88);
        newPassword.Name = "newPassword";
        newPassword.PlaceholderText = "Enter password";
        newPassword.Size = new Size(220, 23);
        newPassword.TabIndex = 4;
        newPassword.Text = "Enter password";
        newPassword.UseSystemPasswordChar = true;
        // 
        // designPasswordLabel2
        // 
        designPasswordLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        designPasswordLabel2.ForeColor = Color.FromArgb(110, 115, 122);
        designPasswordLabel2.Location = new Point(512, 64);
        designPasswordLabel2.Name = "designPasswordLabel2";
        designPasswordLabel2.Size = new Size(220, 20);
        designPasswordLabel2.TabIndex = 5;
        designPasswordLabel2.Text = "Confirm Password";
        designPasswordLabel2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // confirmPassword
        // 
        confirmPassword.BackColor = Color.White;
        confirmPassword.BorderStyle = BorderStyle.FixedSingle;
        confirmPassword.Font = new Font("Segoe UI", 9F);
        confirmPassword.ForeColor = Color.FromArgb(48, 53, 60);
        confirmPassword.Location = new Point(512, 88);
        confirmPassword.Name = "confirmPassword";
        confirmPassword.PlaceholderText = "Enter password";
        confirmPassword.Size = new Size(220, 23);
        confirmPassword.TabIndex = 6;
        confirmPassword.Text = "Enter password";
        confirmPassword.UseSystemPasswordChar = true;
        // 
        // designProfileActions
        // 
        designProfileActions.BackColor = Color.FromArgb(245, 246, 248);
        designProfileActions.Controls.Add(cancelButton);
        designProfileActions.Controls.Add(saveButton);
        designProfileActions.Location = new Point(365, 566);
        designProfileActions.Name = "designProfileActions";
        designProfileActions.Size = new Size(779, 74);
        designProfileActions.TabIndex = 3;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.White;
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(48, 53, 60);
        cancelButton.Location = new Point(462, 18);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(130, 36);
        cancelButton.TabIndex = 0;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(239, 124, 39);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(601, 18);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(150, 36);
        saveButton.TabIndex = 1;
        saveButton.Text = "Save Changes";
        saveButton.UseVisualStyleBackColor = false;
        // 
        // designPageTitle
        // 
        designPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        designPageTitle.ForeColor = Color.FromArgb(48, 53, 60);
        designPageTitle.Location = new Point(22, 12);
        designPageTitle.Name = "designPageTitle";
        designPageTitle.Size = new Size(320, 40);
        designPageTitle.TabIndex = 4;
        designPageTitle.Text = "Admin Profile";
        designPageTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // AdminProfile
        // 
        BackColor = Color.FromArgb(245, 246, 248);
        Controls.Add(designProfileOverview);
        Controls.Add(designAccountInfo);
        Controls.Add(designSecurityInfo);
        Controls.Add(designProfileActions);
        Controls.Add(designPageTitle);
        Name = "AdminProfile";
        Size = new Size(1170, 690);
        designProfileOverview.ResumeLayout(false);
        designAccountInfo.ResumeLayout(false);
        designAccountInfo.PerformLayout();
        designSecurityInfo.ResumeLayout(false);
        designSecurityInfo.PerformLayout();
        designProfileActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel designProfileOverview;
    private System.Windows.Forms.Label designProfileCardTitle;
    private System.Windows.Forms.Label designProfileAvatar;
    private System.Windows.Forms.Label profileDisplayName;
    private System.Windows.Forms.Label designProfileRole;
    private System.Windows.Forms.Label profileSummary;
    private System.Windows.Forms.Panel designAccountInfo;
    private System.Windows.Forms.Label designAccountInfoTitle;
    private System.Windows.Forms.Label profileDisplayNameLabel;
    private System.Windows.Forms.TextBox name;
    private System.Windows.Forms.Label designProfileEmailLabel;
    private System.Windows.Forms.TextBox email;
    private System.Windows.Forms.Label designProfileInfoNote;
    private System.Windows.Forms.Panel designSecurityInfo;
    private System.Windows.Forms.Label designSecurityTitle;
    private System.Windows.Forms.Label designPasswordLabel0;
    private System.Windows.Forms.TextBox currentPassword;
    private System.Windows.Forms.Label designPasswordLabel1;
    private System.Windows.Forms.TextBox newPassword;
    private System.Windows.Forms.Label designPasswordLabel2;
    private System.Windows.Forms.TextBox confirmPassword;
    private System.Windows.Forms.Panel designProfileActions;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Label designPageTitle;
}
