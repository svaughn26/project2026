using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Globalization;

namespace Project2026
{
    public partial class ProblemsListForm : Form
    {
        private int patientID;
        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;
        private int problemID = 0;
        private string currentMode = "View";
        private bool loadingProblems = false;

        private DataGridView dgvProblems;
        private Label lblPatientInfo;

        private TextBox txtProblemID;
        private TextBox txtProblemDescription;
        private TextBox txtProblemCode;
        private TextBox txtProblemSeverity;
        private TextBox txtClinicalStatus;
        private TextBox txtVerificationStatus;
        private TextBox txtOnsetNote;
        private TextBox txtOnsetDate;
        private TextBox txtResolutionDate;
        private TextBox txtRecordedByProvider;
        private TextBox txtRecordedDateTime;

        private Button btnAdd;
        private Button btnModify;
        private Button btnSave;
        private Button btnUndo;
        private Button btnDelete;

        private void BuildForm()
        {
            // Main form settings
            Text = "Patient Problems List";
            Size = new Size(1100, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.LightBlue;

            // Main layout
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 5;

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            Controls.Add(layout);

            // Blue patient information header
            Panel header = new Panel();
            header.Dock = DockStyle.Fill;
            header.BackColor = Color.DodgerBlue;

            lblPatientInfo = new Label();
            lblPatientInfo.Text = "Patient Name | Age";
            lblPatientInfo.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);
            lblPatientInfo.ForeColor = Color.White;
            lblPatientInfo.Dock = DockStyle.Fill;
            lblPatientInfo.TextAlign = ContentAlignment.MiddleLeft;

            header.Controls.Add(lblPatientInfo);
            layout.Controls.Add(header, 0, 0);

            // Problems list
            dgvProblems = new DataGridView();
            dgvProblems.Dock = DockStyle.Fill;
            dgvProblems.ReadOnly = true;
            dgvProblems.AllowUserToAddRows = false;
            dgvProblems.MultiSelect = false;

            dgvProblems.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProblems.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            layout.Controls.Add(dgvProblems, 0, 1);

            // Information fields
            FlowLayoutPanel fieldPanel = new FlowLayoutPanel();
            fieldPanel.Dock = DockStyle.Fill;
            fieldPanel.AutoScroll = true;
            fieldPanel.WrapContents = true;
            fieldPanel.Padding = new Padding(10);

            txtProblemID = AddField(fieldPanel, "Problem ID");
            txtProblemDescription = AddField(fieldPanel, "Problem Description");
            txtProblemCode = AddField(fieldPanel, "Problem Code");
            txtProblemSeverity = AddField(fieldPanel, "Problem Severity");
            txtClinicalStatus = AddField(fieldPanel, "Clinical Status");
            txtVerificationStatus = AddField(fieldPanel, "Verification Status");
            txtOnsetNote = AddField(fieldPanel, "Onset Note");
            txtOnsetDate = AddField(fieldPanel, "Onset Date (yyyy-MM-dd)");
            txtResolutionDate = AddField(fieldPanel, "Resolution Date (yyyy-MM-dd)");
            txtRecordedByProvider = AddField(fieldPanel, "Recorded By Provider");
            txtRecordedDateTime = AddField(fieldPanel, "Recorded Date");


            txtOnsetNote.Multiline = true;
            txtProblemID.ReadOnly = true;
            txtRecordedDateTime.ReadOnly = true;

            layout.Controls.Add(fieldPanel, 0, 2);

            // Record buttons
            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.AutoScroll = true;

            btnAdd = CreateButton(buttonPanel, "Add");
            btnModify = CreateButton(buttonPanel, "Modify");
            btnSave = CreateButton(buttonPanel, "Save");
            btnUndo = CreateButton(buttonPanel, "Undo");
            btnDelete = CreateButton(buttonPanel, "Delete");

            layout.Controls.Add(buttonPanel, 0, 3);

            // Navigation buttons
            FlowLayoutPanel navigation = new FlowLayoutPanel();
            navigation.Dock = DockStyle.Fill;
            navigation.AutoScroll = true;

            Button btnDemographics =
                CreateButton(navigation, "Patient Demographics");

            Button btnMedicalHistory =
                CreateButton(navigation, "Medical History");

            Button btnSelectPatient =
                CreateButton(navigation, "Select Patient");

            btnDemographics.Click += (s, e) => Close();

            btnSelectPatient.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnMedicalHistory.Click += (s, e) =>
            {
                using (MedicalHistoryForm form =
                    new MedicalHistoryForm(patientID))
                {
                    Hide();

                    DialogResult result = form.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }

                    Show();
                }
            };

            layout.Controls.Add(navigation, 0, 4);
        }

        public ProblemsListForm(int selectedPatientID)
        {
            InitializeComponent();

            patientID = selectedPatientID;

            BuildForm();
            dgvProblems.SelectionChanged += DgvProblems_SelectionChanged;

            btnAdd.Click += BtnAdd_Click;
            btnModify.Click += BtnModify_Click;
            btnSave.Click += BtnSave_Click;
            btnUndo.Click += BtnUndo_Click;
            btnDelete.Click += BtnDelete_Click;

            Load += ProblemsListForm_Load;
        }

        private TextBox AddField(
            FlowLayoutPanel parent, string title)
{
    Panel container = new Panel();
    container.Size = new Size(450, 65);

    Label label = new Label();
    label.Text = title;
    label.Location = new Point(5, 5);
    label.Size = new Size(420, 20);

    TextBox box = new TextBox();
    box.Location = new Point(5, 28);
    box.Size = new Size(400, 25);
    box.ReadOnly = true;
    box.BackColor = Color.LightGray;

    container.Controls.Add(label);
    container.Controls.Add(box);

    parent.Controls.Add(container);

    return box;
}
        private Button CreateButton(
            FlowLayoutPanel parent, string text)
        {
            Button button = new Button();

            button.Text = text;
            button.Size = new Size(150, 38);
            button.BackColor = Color.White;
            button.ForeColor = Color.Black;

            parent.Controls.Add(button);

            return button;
        }



        private void ProblemsListForm_Load(object sender, EventArgs e)
        {
            LoadPatientInformation();
            LoadProblems();
            SetMode("View");
        }

        private void ProblemsListForm_Enter(object sender, EventArgs e)
        {

        }
        private void LoadProblems(int selectID = 0)
        {
            loadingProblems = true;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT *
                FROM PatientProblems
                WHERE PatientID = @patientID
                AND deleted = 0
                ORDER BY ProblemID DESC";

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

                        dgvProblems.DataSource = table;

                        dgvProblems.ClearSelection();

                        if (dgvProblems.Columns["PatientID"] != null)
                            dgvProblems.Columns["PatientID"].Visible = false;

                        if (dgvProblems.Columns["deleted"] != null)
                            dgvProblems.Columns["deleted"].Visible = false;

                        DataGridViewRow selectedRow = null;

                        foreach (DataGridViewRow row in dgvProblems.Rows)
                        {
                            if (selectID > 0 &&
                                Convert.ToInt32(
                                    row.Cells["ProblemID"].Value) == selectID)
                            {
                                selectedRow = row;
                                break;
                            }
                        }

                        if (selectedRow == null &&
                            dgvProblems.Rows.Count > 0)
                        {
                            selectedRow = dgvProblems.Rows[0];
                        }

                        if (selectedRow != null)
                            selectedRow.Selected = true;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                loadingProblems = false;
            }

            DisplaySelectedProblem();
            SetMode("View");
        }
        private void DgvProblems_SelectionChanged(
    object sender, EventArgs e)
        {
            if (loadingProblems || currentMode != "View")
                return;

            DisplaySelectedProblem();
            SetMode("View");
        }
        private void DisplaySelectedProblem()
        {
            if (dgvProblems.SelectedRows.Count == 0)
            {
                problemID = 0;
                ClearFields();
                return;
            }

            DataGridViewRow row = dgvProblems.SelectedRows[0];

            problemID = Convert.ToInt32(
                row.Cells["ProblemID"].Value);

            txtProblemID.Text = problemID.ToString();

            txtProblemDescription.Text =
                CellText(row, "ProblemDescription");

            txtProblemCode.Text =
                CellText(row, "ProblemCode");

            txtProblemSeverity.Text =
                CellText(row, "ProblemSeverity");

            txtClinicalStatus.Text =
                CellText(row, "ClinicalStatus");

            txtVerificationStatus.Text =
                CellText(row, "VerificationStatus");

            txtOnsetNote.Text =
                CellText(row, "OnsetNote");

            txtOnsetDate.Text =
                CellDate(row, "OnsetDate");

            txtResolutionDate.Text =
                CellDate(row, "ResolutionDate");

            txtRecordedByProvider.Text =
                CellText(row, "RecordedByProviderID");

            txtRecordedDateTime.Text =
                CellDateTime(row, "RecordedDateTime");
        }

        private string CellText(DataGridViewRow row, string column)
        {
            object value = row.Cells[column].Value;

            return value == null || value == DBNull.Value
                ? "" : value.ToString();
        }

        private string CellDate(DataGridViewRow row, string column)
        {
            object value = row.Cells[column].Value;

            return value == null || value == DBNull.Value
                ? "" : Convert.ToDateTime(value).ToString("yyyy-MM-dd");
        }

        private string CellDateTime(DataGridViewRow row, string column)
        {
            object value = row.Cells[column].Value;

            return value == null || value == DBNull.Value
                ? "" : Convert.ToDateTime(value)
                    .ToString("yyyy-MM-dd HH:mm:ss");
        }
        private void SetMode(string mode)
        {
            currentMode = mode;

            bool editing = mode == "Add" || mode == "Modify";

            TextBox[] boxes =
            {
        txtProblemDescription,
        txtProblemCode,
        txtProblemSeverity,
        txtClinicalStatus,
        txtVerificationStatus,
        txtOnsetNote,
        txtOnsetDate,
        txtResolutionDate,
        txtRecordedByProvider
    };

            foreach (TextBox box in boxes)
            {
                box.ReadOnly = !editing;
                box.BackColor = editing
                    ? Color.White : Color.LightGray;
            }

            txtProblemID.ReadOnly = true;
            txtRecordedDateTime.ReadOnly = true;

            txtProblemID.BackColor = Color.LightGray;
            txtRecordedDateTime.BackColor = Color.LightGray;

            dgvProblems.Enabled = !editing;

            btnAdd.Enabled = !editing;
            btnModify.Enabled = !editing && problemID > 0;
            btnSave.Enabled = editing;
            btnUndo.Enabled = editing;
            btnDelete.Enabled = !editing && problemID > 0;
        }
        private void ClearFields()
        {
            txtProblemID.Clear();
            txtProblemDescription.Clear();
            txtProblemCode.Clear();
            txtProblemSeverity.Clear();
            txtClinicalStatus.Clear();
            txtVerificationStatus.Clear();
            txtOnsetNote.Clear();
            txtOnsetDate.Clear();
            txtResolutionDate.Clear();
            txtRecordedByProvider.Clear();
            txtRecordedDateTime.Clear();
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetMode("Add");
        }

        private void BtnModify_Click(object sender, EventArgs e)
        {
            if (problemID <= 0)
            {
                MessageBox.Show("Select a problem first.");
                return;
            }

            SetMode("Modify");
        }
        private void BtnUndo_Click(object sender, EventArgs e)
        {
            if (currentMode == "View")
                return;

            LoadProblems(problemID);

            MessageBox.Show("Changes canceled.");
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (currentMode != "Add" && currentMode != "Modify")
                return;

            if (string.IsNullOrWhiteSpace(txtProblemDescription.Text) ||
                string.IsNullOrWhiteSpace(txtClinicalStatus.Text) ||
                string.IsNullOrWhiteSpace(txtVerificationStatus.Text) ||
                string.IsNullOrWhiteSpace(txtRecordedByProvider.Text))
            {
                MessageBox.Show("Complete all required fields.");
                return;
            }

            DateTime onsetDate;
            DateTime resolutionDate;

            DateTime? onset = null;
            DateTime? resolution = null;

            if (!string.IsNullOrWhiteSpace(txtOnsetDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtOnsetDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out onsetDate))
                {
                    MessageBox.Show("Enter Onset Date as yyyy-MM-dd.");
                    return;
                }

                onset = onsetDate;
            }

            if (!string.IsNullOrWhiteSpace(txtResolutionDate.Text))
            {
                if (!DateTime.TryParseExact(
                    txtResolutionDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out resolutionDate))
                {
                    MessageBox.Show("Enter Resolution Date as yyyy-MM-dd.");
                    return;
                }

                resolution = resolutionDate;
            }

            if (onset.HasValue && resolution.HasValue &&
                resolution.Value < onset.Value)
            {
                MessageBox.Show(
                    "Resolution date cannot be before onset date.");
                return;
            }

            try
            {
                int savedID = problemID;
                bool adding = currentMode == "Add";

                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = adding
                        ? @"INSERT INTO PatientProblems
                    (PatientID, ProblemDescription, ProblemCode,
                     ProblemSeverity, ClinicalStatus, VerificationStatus,
                     OnsetNote, OnsetDate, ResolutionDate,
                     RecordedByProviderID, RecordedDateTime, deleted)
                    VALUES
                    (@patientID, @description, @code,
                     @severity, @clinical, @verification,
                     @note, @onset, @resolution,
                     @provider, NOW(), 0)"
                        : @"UPDATE PatientProblems SET
                    ProblemDescription = @description,
                    ProblemCode = @code,
                    ProblemSeverity = @severity,
                    ClinicalStatus = @clinical,
                    VerificationStatus = @verification,
                    OnsetNote = @note,
                    OnsetDate = @onset,
                    ResolutionDate = @resolution,
                    RecordedByProviderID = @provider
                    WHERE ProblemID = @problemID
                    AND PatientID = @patientID
                    AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@patientID", patientID);
                        command.Parameters.AddWithValue("@problemID", problemID);
                        command.Parameters.AddWithValue(
                            "@description", txtProblemDescription.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@code", txtProblemCode.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@severity", txtProblemSeverity.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@clinical", txtClinicalStatus.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@verification", txtVerificationStatus.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@note", txtOnsetNote.Text.Trim());
                        command.Parameters.AddWithValue(
                            "@onset", onset.HasValue
                                ? (object)onset.Value : DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@resolution", resolution.HasValue
                                ? (object)resolution.Value : DBNull.Value);
                        command.Parameters.AddWithValue(
                            "@provider", txtRecordedByProvider.Text.Trim());

                        int rows = command.ExecuteNonQuery();

                        if (rows == 0 && adding)
                        {
                            MessageBox.Show("Problem was not saved.");
                            return;
                        }

                        if (adding)
                        {
                            savedID = Convert.ToInt32(command.LastInsertedId);
                        }
                        else if (rows == 0)
                        {
                            MessageBox.Show(
                                "No rows changed. The record may be unchanged or unavailable.");
                        }
                    }
                }

                LoadProblems(savedID);
                MessageBox.Show("Save completed.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentMode != "View" || problemID <= 0)
                return;

            if (MessageBox.Show(
                "Delete this problem record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                UPDATE PatientProblems
                SET deleted = 1
                WHERE ProblemID = @problemID
                AND PatientID = @patientID
                AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@problemID", problemID);
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        if (command.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show("Record not found or already deleted.");
                            return;
                        }
                    }
                }

                LoadProblems();
                MessageBox.Show("Problem marked as deleted.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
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
                                string name =
                                    reader["PtFirstName"] + " " +
                                    reader["PtLastName"];

                                string ageText = "Unknown";

                                if (reader["DOB"] != DBNull.Value)
                                {
                                    DateTime dob =
                                        Convert.ToDateTime(reader["DOB"]);

                                    int age =
                                        DateTime.Today.Year - dob.Year;

                                    if (dob.Date >
                                        DateTime.Today.AddYears(-age))
                                        age--;

                                    ageText = age.ToString();
                                }

                                lblPatientInfo.Text =
                                    name + " | AGE: " + ageText;
                            }
                            else
                            {
                                lblPatientInfo.Text = "Patient Not Found";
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
    }
}
