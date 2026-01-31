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
    public partial class Patient : Form
    {
        public Patient()
        {
            InitializeComponent();
            DisplayPatient();
        }

        readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\acer\OneDrive - American International University-Bangladesh\Documents\Hospital MS.mdf"";Integrated Security=True;Connect Timeout=30";

        private void DisplayPatient()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "select * from Patient";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                    var dataSet = new DataSet();
                    adapter.Fill(dataSet);
                    dataGridView2.DataSource = dataSet.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool IsValidForm()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) 
            {
                MessageBox.Show("Please enter Patient ID."); 
                textBox1.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text)) 
            { 
                MessageBox.Show("Please enter Patient Name."); 
                textBox2.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text)) 
            { 
                MessageBox.Show("Please enter Patient Address."); 
                textBox3.Focus(); 
                return false; 
            }
            
            if (string.IsNullOrWhiteSpace(textBox4.Text)) 
            { 
                MessageBox.Show("Please enter Patient Age."); 
                textBox4.Focus(); 
                return false; 
            }
            
            if (!int.TryParse(textBox4.Text, out int age) || age <= 0 || age > 150) 
            { 
                MessageBox.Show("Please enter a valid Age (1-150)."); 
                textBox4.Focus(); 
                return false; 
            }

            if (string.IsNullOrWhiteSpace(textBox5.Text)) 
            { 
                MessageBox.Show("Please enter Patient Phone."); 
                textBox5.Focus(); 
                return false; 
            }
            
            if (!textBox5.Text.All(char.IsDigit)) 
            { 
                MessageBox.Show("Phone Number must contain only digits."); 
                textBox5.Focus(); 
                return false; 
            }
            
            if (string.IsNullOrWhiteSpace(comboBox1.Text)) 
            { 
                MessageBox.Show("Please select Gender."); 
                comboBox1.Focus(); 
                return false; 
            }
            
            if (string.IsNullOrWhiteSpace(comboBox2.Text)) 
            { 
                MessageBox.Show("Please select Blood Group."); 
                comboBox2.Focus(); 
                return false; 
            }
            
            if (string.IsNullOrWhiteSpace(textBox6.Text)) 
            { 
                MessageBox.Show("Please enter Major Disease."); 
                textBox6.Focus(); 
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
                        string query = "insert into Patient Values(@PId, @PName, @PAddress, @PAge, @PPhone, @PGen, @BloodGroup, @MajorDisease)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@PId", textBox1.Text.Trim());
                        command.Parameters.AddWithValue("@PName", textBox2.Text.Trim());
                        command.Parameters.AddWithValue("@PAddress", textBox3.Text.Trim());
                        command.Parameters.AddWithValue("@PAge", textBox4.Text.Trim());
                        command.Parameters.AddWithValue("@PPhone", textBox5.Text.Trim());
                        command.Parameters.AddWithValue("@PGen", comboBox1.Text.Trim());
                        command.Parameters.AddWithValue("@BloodGroup", comboBox2.Text.Trim());
                        command.Parameters.AddWithValue("@MajorDisease", textBox6.Text.Trim());
                        
                        command.ExecuteNonQuery();
                        MessageBox.Show("Record Entered Successfully");
                    }
                    DisplayPatient();
                    ResetBtn_Click(sender, e);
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

        private void Patient_Load(object sender, EventArgs e)
        {
            DisplayPatient();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValidForm())
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "update Patient Set PName =@PName, PAddress= @PAddress, PAge=@PAge, PPhone=@PPhone, PGen=@PGen, BloodGroup=@BloodGroup, MajorDisease=@MajorDisease where LTRIM(RTRIM(PId)) = @PId";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@PName", textBox2.Text.Trim());
                        command.Parameters.AddWithValue("@PAddress", textBox3.Text.Trim());
                        command.Parameters.AddWithValue("@PAge", textBox4.Text.Trim());
                        command.Parameters.AddWithValue("@PPhone", textBox5.Text.Trim());
                        command.Parameters.AddWithValue("@PGen", comboBox1.Text.Trim());
                        command.Parameters.AddWithValue("@BloodGroup", comboBox2.Text.Trim());
                        command.Parameters.AddWithValue("@MajorDisease", textBox6.Text.Trim());
                        command.Parameters.AddWithValue("@PId", textBox1.Text.Trim());

                        command.ExecuteNonQuery();
                        MessageBox.Show("Record Updated Successfully");
                    }
                    DisplayPatient();
                    ResetBtn_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please select a Patient from the list to delete.");
                }
                else
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this Patient record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            
                            string deleteDiagnosisQuery = "delete from Diagnosis where PatientId = @PId";
                            using (SqlCommand deleteDiagnosisCmd = new SqlCommand(deleteDiagnosisQuery, connection))
                            {
                                deleteDiagnosisCmd.Parameters.AddWithValue("@PId", textBox1.Text.Trim());
                                deleteDiagnosisCmd.ExecuteNonQuery();
                            }

                            string deletePatientQuery = "delete from Patient where LTRIM(RTRIM(PId)) = @PId";
                            using (SqlCommand deletePatientCmd = new SqlCommand(deletePatientQuery, connection))
                            {
                                deletePatientCmd.Parameters.AddWithValue("@PId", textBox1.Text.Trim());
                                deletePatientCmd.ExecuteNonQuery();
                            }
                            
                            MessageBox.Show("Patient Record Deleted Successfully");
                        }
                        DisplayPatient();
                        ResetBtn_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            textBox1.Focus();
        }

        private void HomBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                    textBox1.Text = row.Cells[0].Value.ToString();
                    textBox2.Text = row.Cells[1].Value.ToString();
                    textBox3.Text = row.Cells[2].Value.ToString();
                    textBox4.Text = row.Cells[3].Value.ToString();
                    textBox5.Text = row.Cells[4].Value.ToString();
                    comboBox1.Text = row.Cells[5].Value.ToString();
                    comboBox2.Text = row.Cells[6].Value.ToString();
                    textBox6.Text = row.Cells[7].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
