using System;
using System.Windows.Forms;
using System.Drawing;

namespace MealCal.Forms.StaffHomePage
{
    public partial class StaffHomePage : Form
    {
        // Constructor
        public StaffHomePage()
        {
            InitializeComponent();

            Text = "StaffHomePage";

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect Logout button
            btnLogout.Click += btnLogout_Click;

            btnMyOrders.Click += (_, _) => ShowPage(new StaffInventory());
            btnCalorieTracker.Click += (_, _) => ShowPage(new StaffPickupOrders());
            btnFeedback.Click += (_, _) => ShowPage(new StaffFeedback());
            btnSettings.Click += (_, _) => ShowPage(new StaffSettings());
            btnMyOrders.Text = "  Inventory";
            btnCalorieTracker.Text = "  Pick-Up Orders";
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 2 ? "Staff" : "Role";
            StyleNavigation(btnMyOrders);
            ShowPage(new StaffInventory());
        }

        public void RefreshUserIdentity()
        {
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 2 ? "Staff" : "Role";
        }

        private void StyleNavigation(Button activeButton)
        {
            Button[] navigation = { btnMyOrders, btnCalorieTracker, btnFeedback, btnSettings };
            foreach (Button button in navigation)
            {
                button.UseVisualStyleBackColor = false;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                bool selected = button == activeButton;
                button.BackColor = selected ? Color.OrangeRed : pnlSidebar.BackColor;
                button.ForeColor = selected ? Color.White : Color.DarkSlateGray;
                button.FlatAppearance.MouseOverBackColor = selected ? Color.Empty : Color.FromArgb(242, 244, 247);
                button.FlatAppearance.MouseDownBackColor = selected ? Color.Empty : Color.FromArgb(235, 238, 243);
                button.Font = new System.Drawing.Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.SuspendLayout();
            foreach (Control old in pnlContent.Controls) old.Dispose();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            pnlContent.ResumeLayout();
            if (page is StaffInventory) StyleNavigation(btnMyOrders);
            else if (page is StaffPickupOrders) StyleNavigation(btnCalorieTracker);
            else if (page is StaffFeedback) StyleNavigation(btnFeedback);
            else if (page is StaffSettings) StyleNavigation(btnSettings);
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
        private void pnlSidebar_Paint(object? sender, PaintEventArgs e)
        {
        }
    }
}
