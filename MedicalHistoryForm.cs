using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project2026
{
    public partial class MedicalHistoryForm : Form
    {
        private int patientID;
        private int historyID = 0;

        private string currentMode = "View";
        private bool loadingHistoryRecords = false;

        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;
        public MedicalHistoryForm(int selectedPatientID)
        {
            InitializeComponent();

            patientID = selectedPatientID;

            Load += MedicalHistoryForm_Load;
        }

        private void MedicalHistoryForm_Load(object sender, EventArgs e)
        {
            LoadPatientInformation();
            LoadHistoryDropdown();
            LoadMedicalHistory();
            SetMode("View");
        }
        private void SetMode(string mode)
        {
            currentMode = mode;

            bool editing = mode == "Add" || mode == "Modify";

            cmbHistoryRecords.Enabled = !editing;

            txtCondition.ReadOnly = !editing;
            txtDiagnosisDate.ReadOnly = !editing;
            txtTreatment.ReadOnly = !editing;
            txtMedications.ReadOnly = !editing;
            txtNotes.ReadOnly = !editing;

            txtHistoryID.ReadOnly = true;

            Color boxColor = editing ? Color.White : Color.LightGray;

            txtCondition.BackColor = boxColor;
            txtDiagnosisDate.BackColor = boxColor;
            txtTreatment.BackColor = boxColor;
            txtMedications.BackColor = boxColor;
            txtNotes.BackColor = boxColor;

            txtHistoryID.BackColor = Color.LightGray;

            btnAdd.Enabled = !editing;
            btnModify.Enabled = !editing && historyID > 0;
            btnSave.Enabled = editing;
            btnUndo.Enabled = editing;
            btnDelete.Enabled = !editing && historyID > 0;
        }
        private void LoadPatientInformation()
        {
            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT PtFirstName, PtLastName, DOB
                FROM PatientDemographics
                WHERE PatientID = @patientID
                AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string firstName =
                                    reader["PtFirstName"].ToString();

                                string lastName =
                                    reader["PtLastName"].ToString();

                                string ageText = "Unknown";

                                if (reader["DOB"] != DBNull.Value)
                                {
                                    DateTime dob =
                                        Convert.ToDateTime(reader["DOB"]);

                                    int age =
                                        DateTime.Today.Year - dob.Year;

                                    if (dob.Date >
                                        DateTime.Today.AddYears(-age))
                                    {
                                        age--;
                                    }

                                    ageText = age.ToString();
                                }

                                lblPatientInfo.Text =
                                    firstName + " " + lastName +
                                    " | AGE: " + ageText;
                            }
                            else
                            {
                                lblPatientInfo.Text =
                                    "Patient Not Found";
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }
        private void LoadMedicalHistory()
        {
            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT HistoryID,
                       MedicalCondition,
                       DiagnosisDate,
                       Treatment,
                       Medications,
                       Notes
                FROM MedicalHistory
                WHERE PatientID = @patientID
                AND HistoryID = @historyID
                AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        if (cmbHistoryRecords.SelectedValue == null ||
    cmbHistoryRecords.SelectedValue is DataRowView)
                        {
                            historyID = 0;

                            txtHistoryID.Clear();
                            txtCondition.Clear();
                            txtDiagnosisDate.Clear();
                            txtTreatment.Clear();
                            txtMedications.Clear();
                            txtNotes.Clear();

                            return;
                        }

                        historyID = Convert.ToInt32(
                            cmbHistoryRecords.SelectedValue);

                        command.Parameters.AddWithValue(
                            "@historyID", historyID);
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                historyID =
                                    Convert.ToInt32(reader["HistoryID"]);

                                txtHistoryID.Text =
                                    reader["HistoryID"].ToString();

                                txtCondition.Text =
                                    reader["MedicalCondition"].ToString();

                                txtTreatment.Text =
                                    reader["Treatment"].ToString();

                                txtMedications.Text =
                                    reader["Medications"].ToString();

                                txtNotes.Text =
                                    reader["Notes"].ToString();

                                if (reader["DiagnosisDate"] != DBNull.Value)
                                {
                                    DateTime diagnosisDate =
                                        Convert.ToDateTime(
                                            reader["DiagnosisDate"]);

                                    txtDiagnosisDate.Text =
                                        diagnosisDate.ToString("MM/dd/yyyy");
                                }
                                else
                                {
                                    txtDiagnosisDate.Clear();
                                }
                            }
                            else
                            {
                                historyID = 0;

                                txtHistoryID.Clear();
                                txtCondition.Clear();
                                txtDiagnosisDate.Clear();
                                txtTreatment.Clear();
                                txtMedications.Clear();
                                txtNotes.Clear();
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }

        private void LoadHistoryDropdown()
        {
            loadingHistoryRecords = true;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT
                    HistoryID,
                    CONCAT('History #', HistoryID, ' - ',
                           COALESCE(MedicalCondition, 'Unknown'))
                           AS HistoryDisplay
                FROM MedicalHistory
                WHERE PatientID = @patientID
                AND deleted = 0
                ORDER BY HistoryID DESC";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        DataTable table = new DataTable();

                        using (MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        cmbHistoryRecords.DataSource = null;

                        cmbHistoryRecords.DisplayMember = "HistoryDisplay";
                        cmbHistoryRecords.ValueMember = "HistoryID";
                        cmbHistoryRecords.DataSource = table;

                        cmbHistoryRecords.SelectedIndex =
                            table.Rows.Count > 0 ? 0 : -1;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                loadingHistoryRecords = false;
            }
        }

        private void lblCondition_Click(object sender, EventArgs e)
        {

        }

        private void btnSelectPatient_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDemographics_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDiagnosisDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTreatment_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentMode != "View")
            {
                MessageBox.Show("Save or undo your changes first.");
                return;
            }

            if (historyID <= 0)
            {
                MessageBox.Show("No medical history record selected.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this medical history record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                UPDATE MedicalHistory
                SET deleted = 1
                WHERE HistoryID = @historyID
                AND PatientID = @patientID
                AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@historyID", historyID);

                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Medical history record deleted successfully!");

                            LoadHistoryDropdown();
                            LoadMedicalHistory();
                            SetMode("View");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Record not found or already deleted.");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (currentMode != "Add" && currentMode != "Modify")
            {
                return;
            }

            LoadMedicalHistory();

            SetMode("View");

            MessageBox.Show("Changes canceled.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentMode != "Add" && currentMode != "Modify")
            {
                MessageBox.Show("Please click Add or Modify first.");
                return;
            }

            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            if (currentMode == "Modify" && historyID <= 0)
            {
                MessageBox.Show("No medical history record selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCondition.Text))
            {
                MessageBox.Show("Please enter a medical condition.");
                txtCondition.Focus();
                return;
            }

            DateTime diagnosisDate;

            if (!DateTime.TryParse(
                txtDiagnosisDate.Text.Trim(), out diagnosisDate))
            {
                MessageBox.Show("Please enter a valid diagnosis date.");
                txtDiagnosisDate.Focus();
                return;
            }

            if (diagnosisDate.Date > DateTime.Today)
            {
                MessageBox.Show("Diagnosis date cannot be in the future.");
                txtDiagnosisDate.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query;

                    if (currentMode == "Add")
                    {
                        query = @"
                    INSERT INTO MedicalHistory
                    (
                        PatientID,
                        MedicalCondition,
                        DiagnosisDate,
                        Treatment,
                        Medications,
                        Notes,
                        DateEntered,
                        deleted
                    )
                    VALUES
                    (
                        @patientID,
                        @condition,
                        @diagnosisDate,
                        @treatment,
                        @medications,
                        @notes,
                        NOW(),
                        0
                    )";
                    }
                    else
                    {
                        query = @"
                    UPDATE MedicalHistory
                    SET
                        MedicalCondition = @condition,
                        DiagnosisDate = @diagnosisDate,
                        Treatment = @treatment,
                        Medications = @medications,
                        Notes = @notes
                    WHERE HistoryID = @historyID
                    AND PatientID = @patientID
                    AND deleted = 0";
                    }

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        command.Parameters.AddWithValue(
                            "@historyID", historyID);

                        command.Parameters.AddWithValue(
                            "@condition", txtCondition.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@diagnosisDate", diagnosisDate.Date);

                        command.Parameters.AddWithValue(
                            "@treatment", txtTreatment.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@medications", txtMedications.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@notes", txtNotes.Text.Trim());

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            if (currentMode == "Add")
                            {
                                historyID = Convert.ToInt32(
                                    command.LastInsertedId);
                            }

                            MessageBox.Show(
                                "Medical history saved successfully!");

                            LoadHistoryDropdown();
                            LoadMedicalHistory();
                            SetMode("View");
                        }
                        else if (currentMode == "Modify")
                        {
                            // An unchanged UPDATE may affect zero rows.
                            // Reload the record to check its current state.
                            LoadMedicalHistory();
                            SetMode("View");

                            MessageBox.Show(
                                "No changes were saved. " +
                                "The record may be unchanged or unavailable.");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Medical history was not saved.");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (historyID <= 0)
            {
                MessageBox.Show("No medical history record selected.");
                return;
            }

            SetMode("Modify");

            MessageBox.Show(
                "You can now edit this medical history record.");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtHistoryID.Clear();
            txtCondition.Clear();
            txtDiagnosisDate.Clear();
            txtTreatment.Clear();
            txtMedications.Clear();
            txtNotes.Clear();

            SetMode("Add");
        }

        private void txtMedications_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtHistoryID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblHistory_Click(object sender, EventArgs e)
        {

        }

        private void lblMedicine_Click(object sender, EventArgs e)
        {

        }

        private void lblNotes_Click(object sender, EventArgs e)
        {

        }

        private void lblTreat_Click(object sender, EventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void cmbHistoryRecords_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            if (loadingHistoryRecords)
            {
                return;
            }

            if (currentMode != "View")
            {
                return;
            }

            LoadMedicalHistory();

            SetMode("View");
        }

        private void lblHistoryRecords_Click(object sender, EventArgs e)
        {

        }
    }
}
