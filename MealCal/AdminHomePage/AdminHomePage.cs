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
        // Initializes the administrator dashboard, connects navigation and opens Sales Management.
        public AdminHomePage()
        {
            InitializeComponent();

            foreach (Button button in new[] { btnAdminSalesManagement, btnAdminOrderFood, btnCalorieTracker, btnAdminFeedback, btnAdminSettings, btnAdminProfile })
            {
                button.BackColor = pnlSidebar.BackColor;
                button.UseVisualStyleBackColor = false;
            }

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

        // Replaces the current dashboard page and updates its active navigation button.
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

        // Applies active and inactive sidebar button colors and styles.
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

        // Refreshes the username and role from the current session.
        public void RefreshUserIdentity()
        {
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 3 ? "Admin" : "Role";
        }

        // Confirms logout, ends the session and returns to the login screen.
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

        // Reserved sidebar paint event; no custom drawing is performed.
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        // Reserved legacy Rewards click event; no additional action.
        private void btnRewards_Click(object sender, EventArgs e)
        {
        }

    }
}
