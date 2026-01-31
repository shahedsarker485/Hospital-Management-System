using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_MS
{
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
            DisplayDoctor();
        }

        readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\acer\OneDrive - American International University-Bangladesh\Documents\Hospital MS.mdf"";Integrated Security=True;Connect Timeout=30";

        private void DisplayDoctor()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "select * from doctor";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    var dataSet = new DataSet();
                    adapter.Fill(dataSet);
                    dataGridView1.DataSource = dataSet.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HomBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private bool IsValidForm()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) 
            { 
                MessageBox.Show("Please enter Doctor ID."); 
                textBox1.Focus(); 
                return false; 
            }
            if (!int.TryParse(textBox1.Text, out _)) 
            { 
                MessageBox.Show("Doctor ID must be numeric."); 
                textBox1.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text)) 
            { 
                MessageBox.Show("Please enter Doctor Name."); 
                textBox2.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(comboBox1.Text)) 
            { 
                MessageBox.Show("Please select Gender."); 
                comboBox1.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text)) 
            { 
                MessageBox.Show("Please enter Department."); 
                textBox3.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text)) 
            { 
                MessageBox.Show("Please enter Experience."); 
                textBox4.Focus(); 
                return false; 
            }
            if (!int.TryParse(textBox4.Text, out _)) 
            { 
                MessageBox.Show("Experience must be a numeric value."); 
                textBox4.Focus(); 
                return false; 
            }
            return true;
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidForm())
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "insert into Doctor (DocId, DocName, DocGen, Department, Experience) Values(@DocId, @DocName, @DocGen, @Department, @Experience)";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@DocId", textBox1.Text.Trim());
                            command.Parameters.AddWithValue("@DocName", textBox2.Text.Trim());
                            command.Parameters.AddWithValue("@DocGen", comboBox1.Text.Trim());
                            command.Parameters.AddWithValue("@Department", textBox3.Text.Trim());
                            command.Parameters.AddWithValue("@Experience", textBox4.Text.Trim());
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Record Entered Successfully");
                    DisplayDoctor();
                    ResetFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Doctor_Load(object sender, EventArgs e)
        {
            DisplayDoctor();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Focus();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please enter or select a Doctor ID to delete.");
                    textBox1.Focus();
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this Doctor?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        int result = 0;
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string query = "delete from Doctor where LTRIM(RTRIM(DocId)) = @DocId";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@DocId", textBox1.Text.Trim());
                                result = command.ExecuteNonQuery();
                            }
                        }

                        if (result > 0)
                        {
                            MessageBox.Show("Record Deleted Successfully");
                            DisplayDoctor();
                            ResetFields();
                        }
                        else
                        {
                            MessageBox.Show("Record Not Found. Please ensure the Doctor ID is correct.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidForm())
                {
                    int result = 0;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "update Doctor set DocName=@DocName, DocGen=@DocGen, Department=@Department, Experience=@Experience where LTRIM(RTRIM(DocId))=@DocId";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@DocName", textBox2.Text.Trim());
                            command.Parameters.AddWithValue("@DocGen", comboBox1.Text.Trim());
                            command.Parameters.AddWithValue("@Department", textBox3.Text.Trim());
                            command.Parameters.AddWithValue("@Experience", textBox4.Text.Trim());
                            command.Parameters.AddWithValue("@DocId", textBox1.Text.Trim());
                            result = command.ExecuteNonQuery();
                        }
                    }

                    if (result > 0)
                    {
                        MessageBox.Show("Record Updated Successfully");
                        DisplayDoctor();
                        ResetFields();
                    }
                    else
                    {
                        MessageBox.Show("Record Not Found or No changes were made.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    textBox1.Text = row.Cells[0].Value?.ToString().Trim();
                    textBox2.Text = row.Cells[1].Value?.ToString().Trim();
                    comboBox1.Text = row.Cells[2].Value?.ToString().Trim();
                    textBox3.Text = row.Cells[3].Value?.ToString().Trim();
                    textBox4.Text = row.Cells[4].Value?.ToString().Trim();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
