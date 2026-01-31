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
    public partial class Diagnosis : Form
    {
        public Diagnosis()
        {
            InitializeComponent();
            DisplayDiagnosis();
        }

        readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\acer\OneDrive - American International University-Bangladesh\Documents\Hospital MS.mdf"";Integrated Security=True;Connect Timeout=30";

        private void DisplayDiagnosis()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "select * from Diagnosis";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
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

        void DisplayPatientId()
        {
            string query = "select * from Patient";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        SqlDataReader reader = command.ExecuteReader();
                        DataTable dataTable = new DataTable();
                        dataTable.Columns.Add("PId", typeof(int));
                        dataTable.Load(reader);
                        comboBox1.ValueMember = "PId";
                        comboBox1.DataSource = dataTable;
                    }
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
                MessageBox.Show("Please enter Diagnosis ID."); 
                textBox1.Focus(); 
                return false; 
            }
            if (!int.TryParse(textBox1.Text, out _)) 
            { 
                MessageBox.Show("Diagnosis ID must be numeric."); 
                textBox1.Focus(); 
                return false; 
            }

            if (comboBox1.SelectedIndex == -1) 
            { 
                MessageBox.Show("Please select a Patient ID."); 
                comboBox1.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text)) 
            { 
                MessageBox.Show("Patient Name is missing."); 
                return false; 
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text)) 
            { 
                MessageBox.Show("Please enter Symptoms."); 
                textBox3.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text)) 
            { 
                MessageBox.Show("Please enter Diagnostic Test."); 
                textBox4.Focus(); 
                return false; 
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text)) 
            { 
                MessageBox.Show("Please enter Medicines."); 
                textBox5.Focus(); 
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
                        string query = "insert into Diagnosis (DId, PatientId, PatientName, Symptoms, DiagnosticTest, Medicines) Values(@DId, @PId, @PName, @Sym, @Test, @Med)";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@DId", textBox1.Text.Trim());
                            command.Parameters.AddWithValue("@PId", comboBox1.Text.Trim());
                            command.Parameters.AddWithValue("@PName", textBox2.Text.Trim());
                            command.Parameters.AddWithValue("@Sym", textBox3.Text.Trim());
                            command.Parameters.AddWithValue("@Test", textBox4.Text.Trim());
                            command.Parameters.AddWithValue("@Med", textBox5.Text.Trim());

                            command.ExecuteNonQuery();
                        }
                    }

                    lblSummaryPatientName.Text = textBox2.Text;
                    lblSummaryTest.Text = textBox4.Text;
                    lblSummarySymptoms.Text = textBox3.Text;
                    lblSummaryMedicines.Text = textBox5.Text;

                    MessageBox.Show("Record Entered Successfully");
                    DisplayDiagnosis();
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
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "update Diagnosis Set PatientId =@PatientId, PatientName= @PatientName, Symptoms=@S, DiagnosticTest=@D, Medicines=@M where LTRIM(RTRIM(DId)) = @DId";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@PatientId", comboBox1.Text.Trim());
                            command.Parameters.AddWithValue("@PatientName", textBox2.Text.Trim());
                            command.Parameters.AddWithValue("@S", textBox3.Text.Trim());
                            command.Parameters.AddWithValue("@D", textBox4.Text.Trim());
                            command.Parameters.AddWithValue("@M", textBox5.Text.Trim());
                            command.Parameters.AddWithValue("@DId", textBox1.Text.Trim());

                            command.ExecuteNonQuery();
                        }
                    }

                    lblSummaryPatientName.Text = textBox2.Text;
                    lblSummaryTest.Text = textBox4.Text;
                    lblSummarySymptoms.Text = textBox3.Text;
                    lblSummaryMedicines.Text = textBox5.Text;

                    MessageBox.Show("Record Updated Successfully");
                    DisplayDiagnosis();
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
                    MessageBox.Show("Please select a Diagnosis record from the list to delete.");
                }
                else
                {
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this Diagnosis record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string query = "delete from Diagnosis where LTRIM(RTRIM(DId)) = @DId";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@DId", textBox1.Text.Trim());
                                command.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Diagnosis Record Deleted Successfully");
                        DisplayDiagnosis();
                        ResetBtn_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void HomBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            lblSummaryPatientName.Text = "";
            lblSummaryTest.Text = "";
            lblSummarySymptoms.Text = "";
            lblSummaryMedicines.Text = "";
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                    textBox1.Text = row.Cells[0].Value.ToString();
                    comboBox1.Text = row.Cells[1].Value.ToString();
                    textBox2.Text = row.Cells[2].Value.ToString();
                    textBox3.Text = row.Cells[3].Value.ToString();
                    textBox4.Text = row.Cells[4].Value.ToString();
                    textBox5.Text = row.Cells[5].Value.ToString();

                    lblSummaryPatientName.Text = row.Cells[2].Value.ToString();
                    lblSummaryTest.Text = row.Cells[4].Value.ToString();
                    lblSummarySymptoms.Text = row.Cells[3].Value.ToString();
                    lblSummaryMedicines.Text = row.Cells[5].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Diagnosis_Load(object sender, EventArgs e)
        {
            DisplayPatientId();
        }

        string patientName;

        void DisplayPatientName()
        {
            try
            {
                if (comboBox1.SelectedValue != null)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "select * from Patient where LTRIM(RTRIM(PId)) = @PId";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@PId", comboBox1.SelectedValue.ToString().Trim());
                            DataTable dataTable = new DataTable();
                            SqlDataAdapter adapter = new SqlDataAdapter(command);
                            adapter.Fill(dataTable);

                            foreach (DataRow row in dataTable.Rows)
                            {
                                patientName = row["PName"].ToString();
                                textBox2.Text = patientName;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayPatientName();
        }

        private void CrossBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
