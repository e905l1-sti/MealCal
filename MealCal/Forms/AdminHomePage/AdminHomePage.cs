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

            // Open dashboard in full screen
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Connect the Logout button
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
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        // Rewards click event (for future use)
        private void btnRewards_Click(object sender, EventArgs e)
        {
        }
    }
}