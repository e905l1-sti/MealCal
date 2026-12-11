using System;
using System.Windows.Forms;
using System.Drawing;

namespace MealCal.Forms.StaffHomePage
{
    public partial class StaffHomePage : Form
    {
        // Initializes the staff dashboard, connects navigation and opens Inventory.
        public StaffHomePage()
        {
            InitializeComponent();

            // Connect Logout button
            btnLogout.Click += btnLogout_Click;

            btnMyOrders.Click += (_, _) => ShowPage(new StaffInventory());
            btnCalorieTracker.Click += (_, _) => ShowPage(new StaffPickupOrders());
            btnFeedback.Click += (_, _) => ShowPage(new StaffFeedback());
            btnSettings.Click += (_, _) => ShowPage(new StaffSettings());
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 2 ? "Staff" : "Role";
            StyleNavigation(btnMyOrders);
            ShowPage(new StaffInventory());
        }

        // Refreshes the username and role from the current session.
        public void RefreshUserIdentity()
        {
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 2 ? "Staff" : "Role";
        }

        // Applies active and inactive sidebar button colors and styles.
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

        // Replaces the current dashboard page and updates its active navigation button.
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
        private void pnlSidebar_Paint(object? sender, PaintEventArgs e)
        {
        }
    }
}
