using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace INSERT_DATABASE
{
    public partial class Form1 : Form
    {
        string cs =ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) == true)
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "Please fill the id !!");
            }
            else if (string.IsNullOrEmpty(textBox2.Text) == true)
            {
                textBox2.Focus();
                errorProvider2.SetError(this.textBox2, "Please fill the name !!");
            }
            else if (comboBox1.SelectedItem == null)
            {
                comboBox1.Focus();
                errorProvider3.SetError(this.comboBox1, "Please select a gender !!");
            }
            else if (string.IsNullOrEmpty(textBox4.Text) == true)
            {
                textBox4.Focus();
                errorProvider4.SetError(this.textBox4, "Please fill the Address !!");
            }
            else
            {

                SqlConnection conn = new SqlConnection(cs);

                string query2 = "select * from customer where C_ID=@cid";

                SqlCommand cmd2 = new SqlCommand(query2, conn);
                cmd2.Parameters.AddWithValue("@cid", textBox1.Text);
                conn.Open();
                SqlDataReader dr = cmd2.ExecuteReader();
                if (dr.HasRows == true)
                {
                    MessageBox.Show(textBox1.Text + "id Already Exists !!");
                }
                else
                {
                    conn.Close();

                    string query = "insert into customer values(@cid,@cname,@cgender,@caddr)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cid", textBox1.Text);
                    cmd.Parameters.AddWithValue("@cname", textBox2.Text);
                    cmd.Parameters.AddWithValue("@cgender", comboBox1.SelectedItem);
                    cmd.Parameters.AddWithValue("@caddr", textBox4.Text);
                    conn.Open();
                    int row = cmd.ExecuteNonQuery();
                    if (row > 0)
                    {
                        MessageBox.Show("Customer has beeen Added !!");
                    }
                    else
                    {
                        MessageBox.Show("Customer insertion failed !!");
                    }
                    conn.Close();
                }
            }
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) == true)
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "Please fill the id !!");
            }
            else
            {
                
                errorProvider1.Clear();
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) == true)
            {
                textBox2.Focus();
                errorProvider2.SetError(this.textBox2, "Please fill the name !!");
            }
            else
            {

                errorProvider2.Clear();
            }
        }

        private void comboBox1_Leave(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem==null)
            {
                comboBox1.Focus();
                errorProvider3.SetError(this.comboBox1, "Please select a gender !!");
            }
            else
            {

                errorProvider3.Clear();
            }
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox4.Text) == true)
            {
                textBox4.Focus();
                errorProvider4.SetError(this.textBox4, "Please fill the Address !!");
            }
            else
            {

                errorProvider4.Clear();
            }
        }
    }
}
