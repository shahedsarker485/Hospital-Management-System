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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        readonly string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\acer\OneDrive - American International University-Bangladesh\Documents\Hospital MS.mdf"";Integrated Security=True;Connect Timeout=30";

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            if (AdminUserTbl.Text == "" || AdminPassTbl.Text == "")
            {
                MessageBox.Show("Please Enter Username and Password");
            }
            else
            {
                try
                {
                    using (SqlConnection Con = new SqlConnection(ConnectionString))
                    {
                        Con.Open();
                        // Ideally, we should check if table exists first or handle the error, but for simplicity we assume DB exists.
                        // We can try to create the table if it doesn't exist.
                        string checkTable = "IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AdminTbl' and xtype='U') CREATE TABLE AdminTbl (Id int IDENTITY(1,1) PRIMARY KEY, AdminName varchar(50), AdminPass varchar(50))";
                        using(SqlCommand cmdTable = new SqlCommand(checkTable, Con))
                        {
                            cmdTable.ExecuteNonQuery();
                        }

                        string query = "INSERT INTO AdminTbl(AdminName, AdminPass) VALUES(@AN, @AP)";
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@AN", AdminUserTbl.Text);
                            cmd.Parameters.AddWithValue("@AP", AdminPassTbl.Text);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Admin Registered Successfully");
                        AdminUserTbl.Text = "";
                        AdminPassTbl.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }
    }
}
