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
    public partial class Billing : Form
    {
        public Billing()
        {
            InitializeComponent();
            fillcmbCat();
        }


        private void label1_Click(object sender, EventArgs e)
        {
            Items billing = new Items();
            billing.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            categories billing = new categories();
            billing.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            customer billing = new customer();
            billing.Show();
            this.Hide();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login billing = new Login();
            billing.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'poiDataSet.poi' table. You can move, or remove it, as needed.
            this.poiTableAdapter.Fill(this.poiDataSet.poi);
            // TODO: This line of code loads data into the 'gonaDataSet.gona' table. You can move, or remove it, as needed.
          //  this.poiTableAdapter.Fill(this.poiDataSet.poi);
            // TODO: This line of code loads data into the 'abDataSet1.zx' table. You can move, or remove it, as needed.
          //  this.poiTableAdapter.Fill(this.poiDataSet.poi);
           

        }

        public void fillcmbCat()
        {
            SqlConnection con = new SqlConnection("Data Source=(local);Initial Catalog=tableitem;Integrated Security=True");
            string sql = "select*from tableitem";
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

        private void cmbCat_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=(local);Initial Catalog=tableitem;Integrated Security=True");
            string sql = "select*from tableitem";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader myreader;
            try
            {
                con.Open();
                myreader = cmd.ExecuteReader();
                while (myreader.Read())
                {
                   
                    string item = myreader.GetString(1);
                    string price = myreader.GetDecimal(3).ToString();
                    
                    string manufacthure = myreader.GetString(5);
                   
                    txtItem.Text = item;
                    txtPrice.Text = price;
                    txtManu.Text = manufacthure;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        } 

        private void btnedit_Click(object sender, EventArgs e)
        {
            poiBindingSource.AddNew();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            double a = double.Parse(textBox1.Text);
            double b = double.Parse(txtPrice.Text);
            textBox2.Text = (a * b).ToString();


            poiBindingSource.EndEdit();
          poiTableAdapter.Update(poiDataSet.poi);

          

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            poiBindingSource.RemoveCurrent();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtItem.Text = "";
            cmbCat.Text = "";
            txtManu.Text = "";
            txtPrice.Text = "";
            textBox1.Text = "";



        }
    

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void btngene_Click(object sender, EventArgs e)
        {
            /* int n;
             int q = Convert.ToInt32(textBox1.Text);
             int total = Convert.ToInt32(txtPrice.Text) * q;
             DataGridViewRow newRow = new DataGridViewRow();
             newRow.CreateCells(dataGridView1);
             newRow.Cells[0].Value = n + 1;
             newRow.Cells[1].Value = textBox1.Text;
             newRow.Cells[2].Value = txtPrice.Text;
             newRow.Cells[3].Value = "Rs" + total;
             dataGridView1.Rows.Add(newRow);
             n++;
             total = total + total;
            textBox2.Text = "Rs" + total;*/






            txtresult.Clear();

            txtresult.Text += "*********************************************\n";
            txtresult.Text += "                             Tooll Terk                                            \n";
            txtresult.Text += "*********************************************\n";
            txtresult.Text += "*********************************************\n";
            txtresult.Text += "    Date:  " + DateTime.Now + "\n\n";

            // foreach (DataGridViewRow row in dataGridView1.Rows)

            txtresult.Text += "    Item Name:  " + txtItem.Text + "\n\n";

            txtresult.Text += "    Price:  " + txtPrice.Text + "\n\n";

            txtresult.Text += "    Quantity:  " + textBox1.Text + "\n\n";
            txtresult.Text += "    Total Price:  Rs." + textBox2.Text + ".00 \n\n";


            txtresult.Text += "*********************************************\n";
            txtresult.Text += "                         Thank You...                                            \n";
            txtresult.Text += "                            Come Again...                                            \n";
            txtresult.Text += "********************************************\n";
        }
        




           
            /*   for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                txtresult.Text = txtresult.Text + "-";
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    txtresult.Text = txtresult.Text + dataGridView1.Rows[i].Cells[j].Value.ToString() + "";
                }

            }
            
        }*/

           private void btnprint_Click_1(object sender, EventArgs e)
           {

               printPreviewDialog1.Document = printDocument1;
               printPreviewDialog1.ShowDialog();

           }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
           
        }

        private void txtresult_TextChanged(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(txtresult.Text, new Font("Microsoft Sans Serif ", 18, FontStyle.Bold), Brushes.Black, new Point(10, 10));
        }

        private void txtresult_TextChanged_1(object sender, EventArgs e)
        {

        }

       

       

       


    }
}



 