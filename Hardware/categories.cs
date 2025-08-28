using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Hardware
{
    public partial class categories : Form
    {
        public categories()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Items categories = new Items();
            categories.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            customer categories= new  customer();
            categories.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Billing categories = new Billing();
            categories.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login categories = new Login();
            categories.Show();
            this.Hide();

        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

      /*  private void categories_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'categoryDataSet.category' table. You can move, or remove it, as needed.
            this.categoryTableAdapter.Fill(this.categoryDataSet.category);

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            categoryBindingSource.AddNew();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            categoryBindingSource.EndEdit();
            categoryTableAdapter.Update(categoryDataSet.category);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            categoryBindingSource.RemoveCurrent();
        }*/

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void categories_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'categorytableDataSet.categorytable' table. You can move, or remove it, as needed.
            this.categorytableTableAdapter.Fill(this.categorytableDataSet.categorytable);

        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            categorytableBindingSource.AddNew();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            categorytableBindingSource.EndEdit();
            categorytableTableAdapter.Update(categorytableDataSet.categorytable);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            categorytableBindingSource.RemoveCurrent();
        }
    }
}
