using System;
using System.Windows.Forms;

namespace MealCal.Forms.StaffHomePage
{
    public partial class StaffHomePage : Form
    {
        // Constructor
        public StaffHomePage()
        {
            InitializeComponent();

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect Logout button
            btnLogout.Click += btnLogout_Click;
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