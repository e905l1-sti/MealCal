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

            Text = "MealCal - Canteen Staff";
            menuStripOrder.Visible = false;
            pnlSidebar.Width = 275;
            pnlSidebar.BackColor = Color.FromArgb(250, 250, 252);
            pictureBox3.Location = new Point(18, 18);
            pictureBox3.Size = new Size(239, 132);
            lblAccount.Visible = false;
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
            var staffSection = new Label { Text = "CANTEEN STAFF", Location = new Point(30, 169), Size = new Size(215, 22), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.Gray };
            pnlSidebar.Controls.Add(staffSection);

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect Logout button
            btnLogout.Click += btnLogout_Click;

            btnMyOrders.Click += (_, _) => ShowPage(new InventoryManagementView(NavigateTo));
            btnCalorieTracker.Click += (_, _) => ShowPage(new PickupOrdersView(NavigateTo));
            btnFeedback.Click += (_, _) => ShowPage(new FeedbackManagementView(NavigateTo));
            btnSettings.Click += (_, _) => ShowPage(new StaffSettingsView(NavigateTo));
            btnMyOrders.Text = "  Inventory";
            btnCalorieTracker.Text = "  Pick-Up Orders";
            lblUserName.Text = UserSession.FullName;
            lblUserRole.Text = UserSession.RoleId == 2 ? "Staff" : "Role";
            StyleNavigation(btnMyOrders);
            pnlProfile.Dock = DockStyle.Fill;
            pnlContent.Dock = DockStyle.None;
            pnlContent.Location = new System.Drawing.Point(0, 57);
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.Size = new System.Drawing.Size(pnlProfile.ClientSize.Width, Math.Max(0, pnlProfile.ClientSize.Height - 57));
            lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ShowPage(new InventoryManagementView(NavigateTo));
        }

        private void NavigateTo(string page)
        {
            switch (page)
            {
                case "Orders": ShowPage(new PickupOrdersView(NavigateTo)); break;
                case "Feedback": ShowPage(new FeedbackManagementView(NavigateTo)); break;
                case "Settings": ShowPage(new StaffSettingsView(NavigateTo)); break;
                default: ShowPage(new InventoryManagementView(NavigateTo)); break;
            }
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
                button.BackColor = button == activeButton ? Color.FromArgb(255, 239, 232) : Color.White;
                button.ForeColor = button == activeButton ? Color.OrangeRed : Color.DarkSlateGray;
                button.Font = new System.Drawing.Font("Segoe UI", 9.5F, button == activeButton ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void ShowPage(UserControl page)
        {
            pnlContent.SuspendLayout();
            foreach (Control old in pnlContent.Controls) old.Dispose();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
            pnlContent.ResumeLayout();
            if (page is InventoryManagementView) StyleNavigation(btnMyOrders);
            else if (page is PickupOrdersView) StyleNavigation(btnCalorieTracker);
            else if (page is FeedbackManagementView) StyleNavigation(btnFeedback);
            else if (page is StaffSettingsView) StyleNavigation(btnSettings);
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
