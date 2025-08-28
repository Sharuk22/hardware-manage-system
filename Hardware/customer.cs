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
    public partial class customer : Form
    {
        public customer()
        {
            InitializeComponent();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {
            categories customer = new categories();
            customer.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Items customer = new Items();
            customer.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Billing customer = new Billing();
            customer.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Login customer = new Login();
            customer.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void customer_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cusDataSet.cus' table. You can move, or remove it, as needed.
            this.cusTableAdapter.Fill(this.cusDataSet.cus);
          

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cusBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cusBindingSource.EndEdit();
            cusTableAdapter.Update(cusDataSet.cus);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cusBindingSource.RemoveCurrent();
        }

       /* private void customer_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'newcustomerDataSet.newcustomer' table. You can move, or remove it, as needed.
            this.newcustomerTableAdapter.Fill(this.newcustomerDataSet.newcustomer);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            newcustomerBindingSource.AddNew();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            newcustomerBindingSource.EndEdit();
            newcustomerTableAdapter.Update(newcustomerDataSet.newcustomer);
        }

        private void button3_Click(object sender, EventArgs e)
        {
           newcustomerBindingSource.RemoveCurrent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }*/
    }
}
