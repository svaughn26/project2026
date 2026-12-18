using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project2026
{
    public partial class PatientProcedureForm : Form
    {
        private readonly string connectionString =
            ConfigurationManager
            .ConnectionStrings["PatientMedicalRecords"]
            .ConnectionString;

        private DataGridView dgvProcedures;

        private TextBox txtPatientID;
        private TextBox txtEncounterID;
        private TextBox txtDoctorID;
        private TextBox txtProcedureID;
        private TextBox txtProcedureName;
        private TextBox txtDescription;
        private TextBox txtNotes;

        private DateTimePicker dtpPerformedDate;
        private ComboBox cmbStatus;

        private long selectedProcedureID = 0;
        private bool isEditing = false;

        public PatientProcedureForm()
        {
            InitializeComponent();
            
            BuildForm();
            LoadProcedures();
        }

        private void BuildForm()
        {
            Text = "Patient Procedures";
            Size = new Size(1100, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(35, 40, 45);
            AutoScroll = true;

            Label title = new Label
            {
                Text = "PATIENT PROCEDURES",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 20),
                AutoSize = true
            };

            Controls.Add(title);

            txtPatientID = AddTextBox("Patient ID", 80);
            txtEncounterID = AddTextBox("Encounter ID", 125);
            txtDoctorID = AddTextBox("Doctor ID", 170);
            txtProcedureID = AddTextBox("Procedure Code", 215);
            txtProcedureName = AddTextBox("Procedure Name", 260);
            txtDescription = AddTextBox("Description", 305);
            txtNotes = AddTextBox("Notes", 350);

            AddLabel("Performed Date", 395);

            dtpPerformedDate = new DateTimePicker
            {
                Location = new Point(230, 395),
                Size = new Size(300, 30),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm",
                ShowUpDown = true
            };

            Controls.Add(dtpPerformedDate);

            AddLabel("Status", 440);

            cmbStatus = new ComboBox
            {
                Location = new Point(230, 440),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Scheduled",
                "Completed",
                "Cancelled"
            });

            cmbStatus.SelectedIndex = 1;
            Controls.Add(cmbStatus);

            AddButton("ADD", 40, BtnAdd_Click);
            AddButton("MODIFY", 160, BtnModify_Click);
            AddButton("SAVE", 280, BtnSave_Click);
            AddButton("DELETE", 400, BtnDelete_Click);
            AddButton("REFRESH", 520, BtnRefresh_Click);

            dgvProcedures = new DataGridView
            {
                Location = new Point(40, 560),
                Size = new Size(1000, 170),
                BackgroundColor = Color.White,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            dgvProcedures.CellClick += DgvProcedures_CellClick;

            Controls.Add(dgvProcedures);
        }

        private void AddLabel(string text, int y)
        {
            Label label = new Label
            {
                Text = text,
                Location = new Point(40, y),
                Size = new Size(180, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };

            Controls.Add(label);
        }

        private TextBox AddTextBox(string label, int y)
        {
            AddLabel(label, y);

            TextBox box = new TextBox
            {
                Location = new Point(230, y),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };

            Controls.Add(box);
            return box;
        }

        private void AddButton(
            string text,
            int x,
            EventHandler clickHandler)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, 495),
                Size = new Size(110, 40),
                BackColor = Color.FromArgb(65, 75, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            button.Click += clickHandler;
            Controls.Add(button);
        }

        private void LoadProcedures()
        {
            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT * FROM patientprocedure " +
                        "ORDER BY PatientProcedureId DESC";

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvProcedures.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading procedures: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnModify_Click(object sender, EventArgs e)
        {
            if (selectedProcedureID == 0)
            {
                MessageBox.Show("Select a procedure first.");
                return;
            }

            isEditing = true;
            MessageBox.Show("You can now modify this procedure.");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPatientID.Text, out int patientID)
                || patientID <= 0)
            {
                MessageBox.Show("Enter a valid Patient ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDoctorID.Text) ||
                string.IsNullOrWhiteSpace(txtProcedureID.Text))
            {
                MessageBox.Show(
                    "Doctor ID and Procedure Code are required.");
                return;
            }

            int encounterID;

            object encounterValue = DBNull.Value;

            if (!string.IsNullOrWhiteSpace(txtEncounterID.Text))
            {
                if (!int.TryParse(txtEncounterID.Text, out encounterID)
                    || encounterID <= 0)
                {
                    MessageBox.Show("Enter a valid Encounter ID.");
                    return;
                }

                encounterValue = encounterID;
            }

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query;

                    if (isEditing && selectedProcedureID > 0)
                    {
                        query = @"
                            UPDATE patientprocedure SET
                                EncounterId=@EncounterID,
                                PatientId=@PatientID,
                                DoctorId=@DoctorID,
                                ProcedureId=@ProcedureID,
                                ProcedureName=@ProcedureName,
                                ProcedureDescription=@Description,
                                PerformedDate=@PerformedDate,
                                Notes=@Notes,
                                Status=@Status
                            WHERE PatientProcedureId=@ID";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO patientprocedure
                            (
                                EncounterId,
                                PatientId,
                                DoctorId,
                                ProcedureId,
                                ProcedureName,
                                ProcedureDescription,
                                PerformedDate,
                                Notes,
                                Status
                            )
                            VALUES
                            (
                                @EncounterID,
                                @PatientID,
                                @DoctorID,
                                @ProcedureID,
                                @ProcedureName,
                                @Description,
                                @PerformedDate,
                                @Notes,
                                @Status
                            )";
                    }

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@EncounterID", encounterValue);

                        cmd.Parameters.AddWithValue(
                            "@PatientID", patientID);

                        cmd.Parameters.AddWithValue(
                            "@DoctorID", txtDoctorID.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@ProcedureID", txtProcedureID.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@ProcedureName", txtProcedureName.Text);

                        cmd.Parameters.AddWithValue(
                            "@Description", txtDescription.Text);

                        cmd.Parameters.AddWithValue(
                            "@PerformedDate", dtpPerformedDate.Value);

                        cmd.Parameters.AddWithValue(
                            "@Notes", txtNotes.Text);

                        cmd.Parameters.AddWithValue(
                            "@Status", cmbStatus.Text);

                        if (isEditing && selectedProcedureID > 0)
                        {
                            cmd.Parameters.AddWithValue(
                                "@ID", selectedProcedureID);
                        }

                        int affected = cmd.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            MessageBox.Show(
                                "No procedure was updated.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Procedure saved successfully!");
                ClearFields();
                LoadProcedures();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving procedure: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProcedureID == 0)
            {
                MessageBox.Show("Select a procedure first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this procedure?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn =
                    new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        @"DELETE FROM patientprocedure
                          WHERE PatientProcedureId=@ID";

                    using (MySqlCommand cmd =
                        new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ID", selectedProcedureID);

                        int affected = cmd.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            MessageBox.Show(
                                "Procedure was not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Procedure deleted.");
                ClearFields();
                LoadProcedures();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting procedure: " + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcedures();
        }

        private void DgvProcedures_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvProcedures.Rows[e.RowIndex];

            selectedProcedureID = Convert.ToInt64(
                row.Cells["PatientProcedureId"].Value);

            txtPatientID.Text = Convert.ToString(
                row.Cells["PatientId"].Value);

            txtEncounterID.Text = Convert.ToString(
                row.Cells["EncounterId"].Value);

            txtDoctorID.Text = Convert.ToString(
                row.Cells["DoctorId"].Value);

            txtProcedureID.Text = Convert.ToString(
                row.Cells["ProcedureId"].Value);

            txtProcedureName.Text = Convert.ToString(
                row.Cells["ProcedureName"].Value);

            txtDescription.Text = Convert.ToString(
                row.Cells["ProcedureDescription"].Value);

            txtNotes.Text = Convert.ToString(
                row.Cells["Notes"].Value);

            if (row.Cells["PerformedDate"].Value != DBNull.Value)
            {
                dtpPerformedDate.Value = Convert.ToDateTime(
                    row.Cells["PerformedDate"].Value);
            }

            string status = Convert.ToString(
                row.Cells["Status"].Value);

            if (cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
            else
                cmbStatus.SelectedIndex = 1;

            isEditing = false;
        }

        private void ClearFields()
        {
            txtPatientID.Clear();
            txtEncounterID.Clear();
            txtDoctorID.Clear();
            txtProcedureID.Clear();
            txtProcedureName.Clear();
            txtDescription.Clear();
            txtNotes.Clear();

            dtpPerformedDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = 1;

            selectedProcedureID = 0;
            isEditing = false;
        }
        private void PatientProcedureForm_Load(object sender, EventArgs e)
        {
            // Form load event
        }
    }
}