using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Hardware
{
    public partial class Items : Form
    {
        public Items()
        {
            InitializeComponent();
           // fillcmbCat();
        }

        private void Items_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'tableitemDataSet1.tableitem' table. You can move, or remove it, as needed.
            this.tableitemTableAdapter.Fill(this.tableitemDataSet1.tableitem);



        }
      /*  public void fillcmbCat()
        {
            SqlConnection con = new SqlConnection("Data Source=(local);Initial Catalog=categorytable;Integrated Security=True");
            string sql = "select*from categorytable";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader myreader;
            try
            {
                con.Open();
                myreader = cmd.ExecuteReader();
                while (myreader.Read())
                {
                    string sname = myreader.GetString(2);
                    cmbCat.Items.Add(sname);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }



        }
        */



        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            categories Items = new categories();
            Items.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            customer Items = new customer();
            Items.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Billing Items = new Billing();
            Items.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Login Items = new Login();
            Items.Show();
            this.Hide();
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            tableitemBindingSource.AddNew();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            tableitemBindingSource.EndEdit();
            tableitemTableAdapter.Update(tableitemDataSet1.tableitem);
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            tableitemBindingSource.RemoveCurrent();
        }

      

        private void label6_Click(object sender, EventArgs e)
        {
            Login Items = new Login();
            Items.Show();
            this.Hide();
        }

        private void cmbCat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


    }



}

