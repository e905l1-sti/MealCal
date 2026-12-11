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

            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderColor = Color.LightCoral;
            btnLogout.ForeColor = Color.Firebrick;

            foreach (Button button in new[] { btnAdminSalesManagement, btnAdminOrderFood, btnCalorieTracker, btnAdminFeedback, btnAdminSettings, btnAdminProfile })
            {
                button.BackColor = pnlSidebar.BackColor;
                button.UseVisualStyleBackColor = false;
            }

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect the Logout button
            btnLogout.Click += btnLogout_Click;

            btnAdminSalesManagement.Click += (_, _) => ShowPage(new AdminSalesManagement());
            btnAdminFeedback.Click += (_, _) => ShowPage(new AdminFeedbackManagement());
            btnCalorieTracker.Click += (_, _) => ShowPage(new AdminUsersView());
            btnAdminOrderFood.Click += (_, _) => ShowPage(new AdminInventoryManagement());
            btnAdminSettings.Click += (_, _) => ShowPage(new AdminSettings());
            btnAdminProfile.Click += (_, _) => ShowPage(new AdminProfile());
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
            ShowPage(new AdminSalesManagement());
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
                AdminSalesManagement => btnAdminSalesManagement,
                AdminInventoryManagement => btnAdminOrderFood,
                AdminUsersView => btnCalorieTracker,
                AdminFeedbackManagement => btnAdminFeedback,
                AdminSettings => btnAdminSettings,
                AdminProfile => btnAdminProfile,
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
                button.BackColor = selected ? Color.OrangeRed : pnlSidebar.BackColor;
                button.ForeColor = selected ? Color.White : Color.DarkSlateGray;
                button.FlatAppearance.MouseOverBackColor = selected ? Color.Empty : Color.FromArgb(242, 243, 245);
                button.FlatAppearance.MouseDownBackColor = selected ? Color.Empty : Color.FromArgb(236, 237, 239);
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
