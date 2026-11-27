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
        public OrderingForm()
        {
            InitializeComponent();

            LoadPage(new UserFoodControl());
        }

        private void LoadPage(UserControl page)
        {
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(page);
        }

        private void btnOrderFood_Click_1(object sender, EventArgs e)
        {
            LoadPage(new UserFoodControl());
        }
    }
}

