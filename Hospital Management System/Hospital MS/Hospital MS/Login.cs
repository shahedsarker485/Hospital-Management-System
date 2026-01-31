using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Hospital_MS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        readonly string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\acer\OneDrive - American International University-Bangladesh\Documents\Hospital MS.mdf"";Integrated Security=True;Connect Timeout=30";

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            if (AdminLbl.Text == "" || PasswordLbl.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    using (SqlConnection Con = new SqlConnection(ConnectionString))
                    {
                        Con.Open();
                        string query = "SELECT COUNT(*) FROM AdminTbl WHERE AdminName=@AN AND AdminPass=@AP";
                        using(SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@AN", AdminLbl.Text);
                            cmd.Parameters.AddWithValue("@AP", PasswordLbl.Text);
                            int count = (int)cmd.ExecuteScalar();
                            
                            if (count == 1)
                            {
                                Home obj = new Home();
                                obj.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Wrong Username or Password");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Signup obj = new Signup();
            obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
