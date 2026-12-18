using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project2026
{
    public partial class PatientDemographicsForm : Form
    {
        private int patientID;
        private string currentMode = "View";
        string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;


        public PatientDemographicsForm(int selectedPatientID)
        {
            InitializeComponent();
            CreateProceduresButton();
            CreateMedicationsButton();

            Button btnSelectPatient = new Button();

            btnSelectPatient.Name = "btnSelectPatient";
            btnSelectPatient.Text = "Select Patient";
            btnSelectPatient.Size = new Size(150, 40);
            btnSelectPatient.Location = new Point(600, 500);

            btnSelectPatient.Click += btnSelectPatient_Click;

            this.Controls.Add(btnSelectPatient);

            Button btnGeneralMedicalHistory = new Button();

            btnGeneralMedicalHistory.Name = "btnGeneralMedicalHistory";
            btnGeneralMedicalHistory.Text = "General Medical History";
            btnGeneralMedicalHistory.Size = new Size(180, 40);
            btnGeneralMedicalHistory.Location = new Point(600, 600);
            btnGeneralMedicalHistory.BackColor = Color.White;
            btnGeneralMedicalHistory.ForeColor = Color.Black;

            btnGeneralMedicalHistory.Click +=
                btnGeneralMedicalHistory_Click;

            this.Controls.Add(btnGeneralMedicalHistory);
            Button btnProblems = new Button();

            btnProblems.Name = "btnProblems";
            btnProblems.Text = "Problems List";
            btnProblems.Size = new Size(150, 40);
            btnProblems.Location = new Point(600, 550);
            btnProblems.BackColor = Color.White;
            btnProblems.ForeColor = Color.Black;

            btnProblems.Click += btnProblems_Click;

            this.Controls.Add(btnProblems);
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnUndo.Click += btnUndo_Click;
            
            patientID = selectedPatientID;


            Load += PatientDemographicsForm_Load;
        }
        private void PatientDemographicsForm_Load(object sender, EventArgs e)
        {
            if (patientID > 0)
            {
                LoadPatientInformation();
            }

            SetMode("View");
        }
        

        private void LoadPatientInformation()
        {
            string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT PatientID,
                       PtFirstName,
                       PtLastName,
                       DOB,
                       PtHomePhone,
                       EmailAddress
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
                                txtPatientID.Text =
                                    reader["PatientID"].ToString();

                                txtFirstName.Text =
                                    reader["PtFirstName"].ToString();

                                txtLastName.Text =
                                    reader["PtLastName"].ToString();

                                txtPhone.Text =
                                    reader["PtHomePhone"].ToString();

                                txtEmail.Text =
                                    reader["EmailAddress"].ToString();

                                string firstName = txtFirstName.Text;
                                string lastName = txtLastName.Text;

                                if (reader["DOB"] != DBNull.Value)
                                {
                                    DateTime dob =
                                        Convert.ToDateTime(reader["DOB"]);

                                    txtDOB.Text =
                                        dob.ToString("MM/dd/yyyy");

                                    int age = DateTime.Today.Year - dob.Year;

                                    if (dob.Date > DateTime.Today.AddYears(-age))
                                    {
                                        age--;
                                    }

                                    lblPatientInfo.Text =
                                        firstName + " " + lastName +
                                        " | AGE: " + age;
                                }
                                else
                                {
                                    txtDOB.Clear();

                                    lblPatientInfo.Text =
                                        firstName + " " + lastName +
                                        " | AGE: Unknown";
                                }
                            }
                            else
                            {
                                MessageBox.Show("Patient not found.");
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void SetMode(string mode)
        {
            currentMode = mode;

            bool editing = mode == "Add" || mode == "Modify";

            txtFirstName.ReadOnly = !editing;
            txtLastName.ReadOnly = !editing;
            txtDOB.ReadOnly = !editing;
            txtPhone.ReadOnly = !editing;
            txtEmail.ReadOnly = !editing;

            // Patient ID should never be edited manually.
            txtPatientID.ReadOnly = true;

            Color boxColor = editing ? Color.White : Color.LightGray;

            txtFirstName.BackColor = boxColor;
            txtLastName.BackColor = boxColor;
            txtDOB.BackColor = boxColor;
            txtPhone.BackColor = boxColor;
            txtEmail.BackColor = boxColor;

            txtPatientID.BackColor = Color.LightGray;

            btnAdd.Enabled = !editing;
            btnModify.Enabled = !editing && patientID > 0;
            btnSave.Enabled = editing;
            btnUndo.Enabled = editing;
            btnDelete.Enabled = !editing && patientID > 0;
        }
        private void CreateMedicationsButton()
        {
            Button btnMedications = new Button();

            btnMedications.Name = "btnMedications";
            btnMedications.Text = "PATIENT MEDICATIONS";

            btnMedications.Size = new Size(190, 45);
            btnMedications.Location = new Point(20, 500);

            btnMedications.BackColor = Color.FromArgb(65, 75, 85);
            btnMedications.ForeColor = Color.White;
            btnMedications.FlatStyle = FlatStyle.Flat;

            btnMedications.Click += (sender, e) =>
            {
                using (PatientMedicationsForm form =
                    new PatientMedicationsForm())
                {
                    form.ShowDialog(this);
                }
            };

            this.Controls.Add(btnMedications);
            btnMedications.BringToFront();
        }
        private void CreateProceduresButton()
        {
            Button btnProcedures = new Button();

            btnProcedures.Name = "btnProcedures";
            btnProcedures.Text = "PATIENT PROCEDURES";

            btnProcedures.Size = new Size(190, 45);
            btnProcedures.Location = new Point(220, 500);

            btnProcedures.BackColor = Color.FromArgb(65, 75, 85);
            btnProcedures.ForeColor = Color.White;
            btnProcedures.FlatStyle = FlatStyle.Flat;

            btnProcedures.Click += (sender, e) =>
            {
                using (PatientProcedureForm form =
                    new PatientProcedureForm())
                {
                    form.ShowDialog(this);
                }
            };

            this.Controls.Add(btnProcedures);
            btnProcedures.BringToFront();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtPatientID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtDOB.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            lblPatientInfo.Text = "NEW PATIENT";

            SetMode("Add");
        }


        private void btnModify_Click(object sender, EventArgs e)
        {
            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            SetMode("Modify");

            MessageBox.Show("You can now edit this patient's information.");
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (currentMode == "Add")
            {
                txtPatientID.Clear();
                txtFirstName.Clear();
                txtLastName.Clear();
                txtDOB.Clear();
                txtPhone.Clear();
                txtEmail.Clear();

                lblPatientInfo.Text = "No Patient Selected";
            }

            if (patientID > 0)
            {
                LoadPatientInformation();
            }

            SetMode("View");

            MessageBox.Show("Changes canceled.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentMode != "View")
            {
                MessageBox.Show("Save or undo your changes first.");
                return;
            }

            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this patient?",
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
                UPDATE PatientDemographics
                SET deleted = 1
                WHERE PatientID = @patientID
                AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Patient marked as deleted successfully!");

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Patient not found or already deleted.");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Make sure the user selected ADD or MODIFY
            if (currentMode != "Add" && currentMode != "Modify")
            {
                MessageBox.Show("Please click ADD or MODIFY first.");
                return;
            }

            // Check first name
            if (!IsValidName(txtFirstName.Text))
            {
                MessageBox.Show(
                    "Please enter a valid first name. Numbers and special characters are not allowed.");

                txtFirstName.Focus();
                return;
            }

            if (!IsValidName(txtLastName.Text))
            {
                MessageBox.Show(
                    "Please enter a valid last name. Numbers and special characters are not allowed.");

                txtLastName.Focus();
                return;
            }

            // Check last name
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter the patient's last name.");
                txtLastName.Focus();
                return;
            }

            // Check date of birth
            if (!DateTime.TryParse(txtDOB.Text.Trim(), out DateTime dob))
            {
                MessageBox.Show("Please enter a valid date of birth.");
                txtDOB.Focus();
                return;
            }

            // Make sure DOB is not in the future
            if (dob.Date > DateTime.Today)
            {
                MessageBox.Show("Date of birth cannot be in the future.");
                txtDOB.Focus();
                return;
            }

            // Make sure an existing patient is selected for MODIFY
            if (currentMode == "Modify" && patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            try
            {
                // Connect to MySQL
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query;

                    // ADD NEW PATIENT
                    if (currentMode == "Add")
                    {
                        query = @"
                    INSERT INTO PatientDemographics
                    (
                        PtFirstName,
                        PtLastName,
                        DOB,
                        PtHomePhone,
                        EmailAddress,
                        DateEntered,
                        deleted
                    )
                    VALUES
                    (
                        @firstName,
                        @lastName,
                        @dob,
                        @phone,
                        @email,
                        NOW(),
                        0
                    )";
                    }
                    // MODIFY EXISTING PATIENT
                    else
                    {
                        query = @"
                    UPDATE PatientDemographics
                    SET
                        PtFirstName = @firstName,
                        PtLastName = @lastName,
                        DOB = @dob,
                        PtHomePhone = @phone,
                        EmailAddress = @email
                    WHERE PatientID = @patientID
                    AND deleted = 0";
                    }

                    // Create MySQL command
                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        // Add patient information
                        command.Parameters.AddWithValue(
                            "@firstName", txtFirstName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@lastName", txtLastName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@dob", dob.Date);

                        command.Parameters.AddWithValue(
                            "@phone", txtPhone.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@email", txtEmail.Text.Trim());

                        // Add Patient ID when modifying
                        if (currentMode == "Modify")
                        {
                            command.Parameters.AddWithValue(
                                "@patientID", patientID);
                        }

                        // Save information to MySQL
                        int rowsAffected = command.ExecuteNonQuery();

                        // Check if anything was saved
                        if (rowsAffected == 0)
                        {
                            MessageBox.Show(
                                "No rows were affected. The patient may be missing, " +
                                "deleted, or the information may be unchanged.");
                            return;
                        }

                        // Remember the new Patient ID
                        if (currentMode == "Add")
                        {
                            patientID = Convert.ToInt32(
                                command.LastInsertedId);
                        }
                    }
                }

                // Show success message
                MessageBox.Show("Patient saved successfully!");

                // Reload patient information
                LoadPatientInformation();

                // Return to View Mode
                SetMode("View");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "MySQL Error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnMedicalHistory_Click(object sender, EventArgs e)
        {
            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            using (MedicalHistoryForm form =
                new MedicalHistoryForm(patientID))
            {
                this.Hide();

                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    this.Close();
                    return;
                }

                this.Show();
            }
        }

        private void txtDOB_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPatientID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblFirstName_Click(object sender, EventArgs e)
        {

        }

        private void lblPatientID_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void lblDOB_Click(object sender, EventArgs e)
        {

        }

        private void lblPatientInfo_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {

        }
        //validation
        private bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            return Regex.IsMatch(
                name.Trim(),
                @"^[\p{L}]+(?:[ '\-][\p{L}]+)*$");
        }
        private void btnProblems_Click(object sender, EventArgs e)
        {
            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            using (ProblemsListForm form =
                new ProblemsListForm(patientID))
            {
                this.Hide();

                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    this.Close();
                    return;
                }

                this.Show();
            }
        }
        private void btnSelectPatient_Click(object sender, EventArgs e)
        {
            if (currentMode != "View")
            {
                MessageBox.Show("Please save or undo your changes first.");
                return;
            }

            this.Close();
        }
        private void btnGeneralMedicalHistory_Click(object sender, EventArgs e)
        {
            if (patientID <= 0)
            {
                MessageBox.Show("Please select a patient first.");
                return;
            }

            using (GeneralMedicalHistoryForm form =
                new GeneralMedicalHistoryForm(patientID))
            {
                this.Hide();

                DialogResult result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    this.Close();
                    return;
                }

                this.Show();
            }
        }
    }
}
