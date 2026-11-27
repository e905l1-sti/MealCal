using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MealCal
{
    public partial class OrderingForm : Form
    {
        // when a new ordering form is created
        public OrderingForm()
        {
            InitializeComponent();

            // loads the food ordering page
            LoadPage(new UserFoodControl());
        }

        // when switching between pages inside the ordering form
        private void LoadPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
        }

        // loads the food ordering page when the order food button is clicked
        private void btnOrderFood_Click_1(object sender, EventArgs e)
        {
            LoadPage(new UserFoodControl());
        }
    }
}

