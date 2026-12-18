using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project2026
{
    public partial class PatientMedicationsForm : Form
    {
        // MySQL connection
        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;

        private DataGridView dgvMedications;
        private TextBox txtPatientID;
        private TextBox txtMedication;
        private TextBox txtMedicationAmt;
        private TextBox txtMedicationUnit;
        private TextBox txtInstructions;
        private TextBox txtStartDate;
        private TextBox txtEndDate;
        private TextBox txtPrescriptionHCP;

        private Button btnAdd;
        private Button btnModify;
        private Button btnSave;
        private Button btnDelete;
        private Button btnRefresh;

        private int selectedMedicationID = 0;
        private bool isEditing = false;

        public PatientMedicationsForm()
        {
            InitializeComponent();
            BuildForm();
            LoadMedications();
        }

        private void BuildForm()
        {
            this.Text = "Patient Medications";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 40, 45);

            Label title = new Label();
            title.Text = "PATIENT MEDICATIONS";
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(30, 20);
            title.AutoSize = true;
            this.Controls.Add(title);

            string[] labels =
            {
                "Patient ID",
                "Medication",
                "Medication Amount",
                "Medication Unit",
                "Instructions",
                "Start Date",
                "End Date",
                "Prescribing Doctor"
            };

            TextBox[] boxes = new TextBox[8];

            for (int i = 0; i < labels.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = labels[i];
                lbl.ForeColor = Color.White;
                lbl.Font = new Font("Segoe UI", 10);
                lbl.Location = new Point(40, 85 + i * 45);
                lbl.Size = new Size(180, 30);

                TextBox txt = new TextBox();
                txt.Location = new Point(230, 85 + i * 45);
                txt.Size = new Size(300, 30);
                txt.Font = new Font("Segoe UI", 10);

                this.Controls.Add(lbl);
                this.Controls.Add(txt);

                boxes[i] = txt;
            }

            txtPatientID = boxes[0];
            txtMedication = boxes[1];
            txtMedicationAmt = boxes[2];
            txtMedicationUnit = boxes[3];
            txtInstructions = boxes[4];
            txtStartDate = boxes[5];
            txtEndDate = boxes[6];
            txtPrescriptionHCP = boxes[7];

            btnAdd = CreateButton("ADD", 40);
            btnModify = CreateButton("MODIFY", 160);
            btnSave = CreateButton("SAVE", 280);
            btnDelete = CreateButton("DELETE", 400);
            btnRefresh = CreateButton("REFRESH", 520);

            btnAdd.Click += BtnAdd_Click;
            btnModify.Click += BtnModify_Click;
            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;

            dgvMedications = new DataGridView();
            dgvMedications.Location = new Point(40, 550);
            dgvMedications.Size = new Size(1000, 140);
            dgvMedications.BackgroundColor = Color.White;
            dgvMedications.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedications.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvMedications.MultiSelect = false;
            dgvMedications.ReadOnly = true;
            dgvMedications.AllowUserToAddRows = false;

            dgvMedications.CellClick += DgvMedications_CellClick;

            this.Controls.Add(dgvMedications);
        }

        private Button CreateButton(string text, int x)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, 480);
            btn.Size = new Size(110, 40);
            btn.BackColor = Color.FromArgb(65, 75, 85);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;

            this.Controls.Add(btn);
            return btn;
        }

        private void LoadMedications()
        {
            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT * FROM patientmedications WHERE deleted = 0";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvMedications.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            selectedMedicationID = 0;
            isEditing = false;
        }

        private void BtnModify_Click(object sender, EventArgs e)
        {
            if (selectedMedicationID == 0)
            {
                MessageBox.Show("Select a medication first.");
                return;
            }

            isEditing = true;
            MessageBox.Show("You can now modify this medication.");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPatientID.Text, out int patientID)
                || patientID <= 0)
            {
                MessageBox.Show("Enter a valid Patient ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMedication.Text))
            {
                MessageBox.Show("Enter a medication name.");
                return;
            }

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query;

                    if (isEditing && selectedMedicationID > 0)
                    {
                        query = @"UPDATE patientmedications SET
                            PatientID=@PatientID,
                            Medication=@Medication,
                            MedicationAmt=@Amount,
                            MedicationUnit=@Unit,
                            Instructions=@Instructions,
                            MedicationStartDate=@StartDate,
                            MedicationEndDate=@EndDate,
                            PrescriptionHCP=@Doctor
                            WHERE MedicationID=@MedicationID
                            AND deleted=0";
                    }
                    else
                    {
                        query = @"INSERT INTO patientmedications
                            (PatientID, Medication, MedicationAmt,
                            MedicationUnit, Instructions,
                            MedicationStartDate, MedicationEndDate,
                            PrescriptionHCP)
                            VALUES
                            (@PatientID, @Medication, @Amount,
                            @Unit, @Instructions, @StartDate,
                            @EndDate, @Doctor)";
                    }

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PatientID", patientID);
                        cmd.Parameters.AddWithValue(
                            "@Medication", txtMedication.Text);
                        cmd.Parameters.AddWithValue(
                            "@Amount", txtMedicationAmt.Text);
                        cmd.Parameters.AddWithValue(
                            "@Unit", txtMedicationUnit.Text);
                        cmd.Parameters.AddWithValue(
                            "@Instructions", txtInstructions.Text);
                        cmd.Parameters.AddWithValue(
                            "@StartDate", txtStartDate.Text);
                        cmd.Parameters.AddWithValue(
                            "@EndDate", txtEndDate.Text);
                        cmd.Parameters.AddWithValue(
                            "@Doctor", txtPrescriptionHCP.Text);

                        if (isEditing && selectedMedicationID > 0)
                        {
                            cmd.Parameters.AddWithValue(
                                "@MedicationID", selectedMedicationID);
                        }

                        int affected = cmd.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            MessageBox.Show("No medication was updated.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Medication saved successfully!");
                ClearFields();
                LoadMedications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedMedicationID == 0)
            {
                MessageBox.Show("Select a medication first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this medication?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        @"UPDATE patientmedications
                          SET deleted=1
                          WHERE MedicationID=@ID";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ID", selectedMedicationID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Medication deleted.");
                ClearFields();
                LoadMedications();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMedications();
        }

        private void DgvMedications_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvMedications.Rows[e.RowIndex];

            selectedMedicationID =
                Convert.ToInt32(row.Cells["MedicationID"].Value);

            txtPatientID.Text =
                Convert.ToString(row.Cells["PatientID"].Value);
            txtMedication.Text =
                Convert.ToString(row.Cells["Medication"].Value);
            txtMedicationAmt.Text =
                Convert.ToString(row.Cells["MedicationAmt"].Value);
            txtMedicationUnit.Text =
                Convert.ToString(row.Cells["MedicationUnit"].Value);
            txtInstructions.Text =
                Convert.ToString(row.Cells["Instructions"].Value);
            txtStartDate.Text =
                Convert.ToString(row.Cells["MedicationStartDate"].Value);
            txtEndDate.Text =
                Convert.ToString(row.Cells["MedicationEndDate"].Value);
            txtPrescriptionHCP.Text =
                Convert.ToString(row.Cells["PrescriptionHCP"].Value);

            isEditing = false;
        }

        private void ClearFields()
        {
            txtPatientID.Clear();
            txtMedication.Clear();
            txtMedicationAmt.Clear();
            txtMedicationUnit.Clear();
            txtInstructions.Clear();
            txtStartDate.Clear();
            txtEndDate.Clear();
            txtPrescriptionHCP.Clear();

            selectedMedicationID = 0;
            isEditing = false;
        }

        private void PatientMedicationsForm_Load(
            object sender, EventArgs e)
        {
        }
    }
}