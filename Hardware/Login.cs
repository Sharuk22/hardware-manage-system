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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

      



        private void Login_Load(object sender, EventArgs e)
        {
            txtpw.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtpw.Text == "" && txtun.Text == "")
            { MessageBox.Show("Missing Information"); }
            else if (txtun.Text == "Admin" && txtpw.Text == "1234")
            {
                Items Login = new Items();
                Login.Show();
                this.Hide();

            }


            else
            {
                MessageBox.Show("Please Enter The Correct Username And Password");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            {
                if (checkBox1.Checked)
                {
                    txtpw.UseSystemPasswordChar = false;
                }
                else
                {
                    txtpw.UseSystemPasswordChar = true;
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            txtun.Text = "";
            txtpw.Text = "";
        }
    }
}
