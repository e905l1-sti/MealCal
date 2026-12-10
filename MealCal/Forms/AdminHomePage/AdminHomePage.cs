using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MealCal.Forms.AdminHomePage
{
    public partial class AdminHomePage : Form
    {
        public AdminHomePage()
        {
            InitializeComponent();

            pnlSidebar.Width = 275;
            pnlSidebar.BackColor = Color.FromArgb(250, 250, 252);
            menuStripOrder.Visible = false;
            pictureBox3.Location = new Point(18, 18);
            pictureBox3.Size = new Size(239, 132);
            lblAccount.Location = new Point(20, 420);
            lblAccount.Width = 230;
            foreach (Control control in pnlSidebar.Controls)
            {
                if (control is Button button)
                {
                    button.Left = 16;
                    button.Width = 243;
                    button.Anchor = button == btnLogout ? AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom : AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                }
            }
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = Color.LightCoral;
            btnLogout.ForeColor = Color.Firebrick;

            foreach (Button button in new[] { btnAdminSalesManagement, btnAdminOrderFood, btnCalorieTracker, btnAdminFeedback, btnAdminSettings, btnAdminProfile })
            {
                button.BackColor = pnlSidebar.BackColor;
                button.UseVisualStyleBackColor = false;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 243, 245);
                button.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 237, 239);
            }

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect the Logout button
            btnLogout.Click += btnLogout_Click;

            btnAdminSalesManagement.Click += (_, _) => ShowPage(new AdminSalesView());
            btnAdminFeedback.Click += (_, _) => ShowPage(new FeedbackManagementView());
            btnCalorieTracker.Click += (_, _) => ShowPage(new AdminUsersView());
            btnAdminOrderFood.Click += (_, _) => ShowPage(new InventoryManagementView());
            btnAdminSettings.Click += (_, _) => ShowPage(new AdminSystemSettingsView());
            btnAdminProfile.Click += (_, _) => ShowPage(new AdminProfileView());
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 3 ? "Admin" : "Role";
            Text = "AdminHomePage";
            pnlProfile.Dock = DockStyle.Fill;
            pnlContent.Dock = DockStyle.None;
            pnlContent.Location = new Point(0, 57);
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.Size = new Size(pnlProfile.ClientSize.Width, Math.Max(0, pnlProfile.ClientSize.Height - 57));
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlFoodContent.Visible = false;
            ShowPage(new AdminSalesView());
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.SuspendLayout();
            foreach (Control old in pnlContent.Controls) old.Dispose();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            pnlContent.ResumeLayout();
            Button? active = page switch
            {
                AdminSalesView => btnAdminSalesManagement,
                InventoryManagementView => btnAdminOrderFood,
                AdminUsersView => btnCalorieTracker,
                FeedbackManagementView => btnAdminFeedback,
                AdminSystemSettingsView => btnAdminSettings,
                AdminProfileView => btnAdminProfile,
                _ => null
            };
            if (active is not null) StyleNavigation(active);
        }

        private void StyleNavigation(Button active)
        {
            Button[] buttons = { btnAdminSalesManagement, btnAdminOrderFood, btnCalorieTracker, btnAdminFeedback, btnAdminSettings, btnAdminProfile };
            foreach (Button button in buttons)
            {
                bool selected = button == active;
                button.BackColor = selected ? Color.FromArgb(255, 239, 226) : pnlSidebar.BackColor;
                button.ForeColor = selected ? Color.OrangeRed : Color.DarkSlateGray;
                button.Font = new Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        public void RefreshUserIdentity()
        {
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 3 ? "Admin" : "Role";
        }

        // Logout button
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "MealCal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Sidebar paint event
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        // Rewards click event (for future use)
        private void btnRewards_Click(object sender, EventArgs e)
        {
        }
    }
}
