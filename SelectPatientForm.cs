using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2026
{
    public partial class SelectPatientForm : Form
    {
        public SelectPatientForm()
        {
            InitializeComponent();
            

            Load += SelectPatientForm_Load;
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnSelectPatient.Click += btnSelectPatient_Click;
        }
        private int selectedPatientID = 0;
        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;
        private void LoadPatients()
        {
            using (MySqlConnection connection =
     new MySqlConnection(connectionString))
            {
                connection.Open();

                // Your existing SQL code stays here.
            }

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query =
                        "SELECT PatientID, " +
                        "PtFirstName AS FirstName, " +
                        "PtLastName AS LastName, " +
                        "PtHomePhone AS PhoneNumber " +
                        "FROM PatientDemographics " +
                        "WHERE deleted = 0 " +
                        "AND (@id = 0 OR PatientID = @id) " +
                        "AND (@lastName = '' OR PtLastName LIKE @lastName) " +
                        "ORDER BY PtLastName";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        int patientID = 0;
                        int.TryParse(txtSearchPatientID.Text.Trim(),
                            out patientID);

                        command.Parameters.AddWithValue(
                            "@id", patientID);

                        command.Parameters.AddWithValue(
                            "@lastName",
                            txtSearchLastName.Text.Trim() + "%");

                        DataTable table = new DataTable();

                        using (MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        dgvPatients.DataSource = table;

                        if (dgvPatients.Columns["PatientID"] != null)
                        {
                            dgvPatients.Columns["PatientID"].Visible = false;
                        }

                        dgvPatients.ClearSelection();
                        selectedPatientID = 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void SelectPatientForm_Load(object sender, EventArgs e)
        {
            LoadPatients();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchPatientID.Clear();
            txtSearchLastName.Clear();

            LoadPatients();

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string idText = txtSearchPatientID.Text.Trim();

            if (idText != "" &&
                (!int.TryParse(idText, out int id) || id <= 0))
            {
                MessageBox.Show("Enter a valid Patient ID.");
                return;
            }

            LoadPatients();

        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearchPatientID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblLastName_Click(object sender, EventArgs e)
        {

        }

        private void lblPatientID_Click(object sender, EventArgs e)
        {

        }

        private void btnSelectPatient_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            selectedPatientID = Convert.ToInt32(
                dgvPatients.SelectedRows[0].Cells["PatientID"].Value);

            string firstName = Convert.ToString(
                dgvPatients.SelectedRows[0].Cells["FirstName"].Value) ?? "";

            string lastName = Convert.ToString(
                dgvPatients.SelectedRows[0].Cells["LastName"].Value) ?? "";

            MessageBox.Show(
                "Patient Selected: " + firstName + " " + lastName +
                "\nPatient ID: " + selectedPatientID);
        }

        private void btnDemographics_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            int patientID = Convert.ToInt32(
                dgvPatients.SelectedRows[0]
                .Cells["PatientID"].Value);

            using (PatientDemographicsForm form =
                new PatientDemographicsForm(patientID))
            {
                this.Hide();

                form.ShowDialog();

                this.Show();
            }

            LoadPatients();
        }
    }
}
