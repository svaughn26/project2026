using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Project2026
{
    public partial class GeneralMedicalHistoryForm : Form
    {
        private int patientID;
        private int historyID = 0;
        private string currentMode = "View";
        private bool loadingRecords = false;

        private readonly string connectionString =
    System.Configuration.ConfigurationManager
        .ConnectionStrings["PatientMedicalRecords"]
        .ConnectionString;

        private Label lblPatientInfo;
        private ComboBox cmbRecords;

        private DataTable historyTable;

        private Dictionary<string, TextBox> fields =
            new Dictionary<string, TextBox>();

        private CheckBox chkMensesYes;
        private CheckBox chkMensesNo;

        private Button btnAdd;
        private Button btnModify;
        private Button btnSave;
        private Button btnUndo;
        private Button btnDelete;

        private readonly string[] fieldNames =
        {
            "MaritalStatus",
            "Education",
            "BehavioralHistory",
            "Tobacco",
            "TobaccoQuantity",
            "TobaccoDuraton",
            "Alcohol",
            "AlcoholQuantity",
            "AlcoholDuration",
            "Drug",
            "DrugType",
            "DrugDuration",
            "Dietary",
            "BloodType",
            "Rh",
            "NumberOfChildren",
            "LMPStatus",
            "MensesFreq",
            "MedicalHistoryNotes",
            "HxObtainedBy"
        };

        public GeneralMedicalHistoryForm(int selectedPatientID)
        {
            InitializeComponent();
            


            patientID = selectedPatientID;

            BuildForm();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            LoadPatientInformation();
            LoadHistoryRecords();
            SetMode("View");
        }

        // CREATE THE FORM

        private void BuildForm()
        {
            Text = "General Medical History";
            Size = new Size(1100, 750);
            MinimumSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.LightBlue;

            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 5;

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 75));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            Controls.Add(layout);

            // PATIENT HEADER

            Panel header = new Panel();

            header.Dock = DockStyle.Fill;
            header.BackColor = Color.DodgerBlue;

            lblPatientInfo = new Label();

            lblPatientInfo.Text = "Patient Name | Age";
            lblPatientInfo.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            lblPatientInfo.ForeColor = Color.White;
            lblPatientInfo.Dock = DockStyle.Fill;

            lblPatientInfo.TextAlign =
                ContentAlignment.MiddleLeft;

            header.Controls.Add(lblPatientInfo);
            layout.Controls.Add(header, 0, 0);

            // HISTORY RECORD DROPDOWN

            FlowLayoutPanel selectionPanel =
                new FlowLayoutPanel();

            selectionPanel.Dock = DockStyle.Fill;
            selectionPanel.Padding = new Padding(10);

            Label lblRecords = new Label();

            lblRecords.Text = "Select History Record:";
            lblRecords.AutoSize = true;
            lblRecords.Margin = new Padding(5, 10, 10, 0);

            cmbRecords = new ComboBox();

            cmbRecords.Width = 300;
            cmbRecords.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRecords.SelectedIndexChanged +=
                CmbRecords_SelectedIndexChanged;

            selectionPanel.Controls.Add(lblRecords);
            selectionPanel.Controls.Add(cmbRecords);

            layout.Controls.Add(selectionPanel, 0, 1);

            // ALL MEDICAL HISTORY FIELDS

            FlowLayoutPanel fieldPanel =
                new FlowLayoutPanel();

            fieldPanel.Dock = DockStyle.Fill;
            fieldPanel.AutoScroll = true;
            fieldPanel.WrapContents = true;
            fieldPanel.Padding = new Padding(10);

            foreach (string field in fieldNames)
            {
                AddField(fieldPanel, field);
            }

            chkMensesYes = new CheckBox();
            chkMensesYes.Text = "Menses Monthly: Yes";
            chkMensesYes.Width = 220;

            chkMensesNo = new CheckBox();
            chkMensesNo.Text = "Menses Monthly: No";
            chkMensesNo.Width = 220;

            chkMensesYes.CheckedChanged += (s, e) =>
            {
                if (chkMensesYes.Checked)
                    chkMensesNo.Checked = false;
            };

            chkMensesNo.CheckedChanged += (s, e) =>
            {
                if (chkMensesNo.Checked)
                    chkMensesYes.Checked = false;
            };

            fieldPanel.Controls.Add(chkMensesYes);
            fieldPanel.Controls.Add(chkMensesNo);

            layout.Controls.Add(fieldPanel, 0, 2);

            // RECORD BUTTONS

            FlowLayoutPanel buttonPanel =
                new FlowLayoutPanel();

            buttonPanel.Dock = DockStyle.Fill;
            buttonPanel.AutoScroll = true;

            btnAdd = CreateButton(buttonPanel, "Add");
            btnModify = CreateButton(buttonPanel, "Modify");
            btnSave = CreateButton(buttonPanel, "Save");
            btnUndo = CreateButton(buttonPanel, "Undo");
            btnDelete = CreateButton(buttonPanel, "Delete");

            btnAdd.Click += BtnAdd_Click;
            btnModify.Click += BtnModify_Click;
            btnSave.Click += BtnSave_Click;
            btnUndo.Click += BtnUndo_Click;
            btnDelete.Click += BtnDelete_Click;

            layout.Controls.Add(buttonPanel, 0, 3);

            // NAVIGATION BUTTONS

            FlowLayoutPanel navigation =
                new FlowLayoutPanel();

            navigation.Dock = DockStyle.Fill;
            navigation.AutoScroll = true;

            Button btnDemographics =
                CreateButton(navigation, "Patient Demographics");

            Button btnProblems =
                CreateButton(navigation, "Problems List");

            Button btnMedicalHistory =
                CreateButton(navigation, "Medical History");

            Button btnSelectPatient =
                CreateButton(navigation, "Select Patient");

            btnDemographics.Click += (s, e) =>
            {
                if (CanNavigate())
                    Close();
            };

            btnSelectPatient.Click += (s, e) =>
            {
                if (!CanNavigate())
                    return;

                DialogResult = DialogResult.OK;
                Close();
            };

            btnProblems.Click += (s, e) =>
            {
                if (!CanNavigate())
                    return;

                using (ProblemsListForm form =
                    new ProblemsListForm(patientID))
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

            btnMedicalHistory.Click += (s, e) =>
            {
                if (!CanNavigate())
                    return;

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

        private bool CanNavigate()
        {
            if (currentMode != "View")
            {
                MessageBox.Show(
                    "Please save or undo your changes first.");

                return false;
            }

            return true;
        }

        // CREATE TEXTBOXES

        private void AddField(
            FlowLayoutPanel parent, string fieldName)
        {
            Panel container = new Panel();

            container.Size = new Size(450, 70);

            Label label = new Label();

            label.Text = fieldName;
            label.Location = new Point(5, 5);
            label.Size = new Size(420, 20);

            TextBox box = new TextBox();

            box.Name = "txt" + fieldName;
            box.Location = new Point(5, 28);
            box.Size = new Size(400, 25);

            box.ReadOnly = true;
            box.BackColor = Color.LightGray;

            if (fieldName == "MedicalHistoryNotes" ||
                fieldName == "BehavioralHistory" ||
                fieldName == "Dietary")
            {
                box.Multiline = true;
                box.Size = new Size(400, 55);
                container.Height = 100;
            }

            container.Controls.Add(label);
            container.Controls.Add(box);

            parent.Controls.Add(container);

            fields.Add(fieldName, box);
        }

        private Button CreateButton(
            FlowLayoutPanel parent, string text)
        {
            Button button = new Button();

            button.Text = text;
            button.Size = new Size(155, 38);
            button.BackColor = Color.White;
            button.ForeColor = Color.Black;

            parent.Controls.Add(button);

            return button;
        }

        // LOAD PATIENT NAME AND AGE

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
                                    {
                                        age--;
                                    }

                                    ageText = age.ToString();
                                }

                                lblPatientInfo.Text =
                                    name + " | AGE: " + ageText;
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

        // LOAD HISTORY RECORDS

        private void LoadHistoryRecords(int selectID = 0)
        {
            loadingRecords = true;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        SELECT *
                        FROM generalmedicalhistory
                        WHERE PatientID = @patientID
                        AND deleted = 0
                        ORDER BY GeneralMedicalHistoryID DESC";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        historyTable = new DataTable();

                        using (MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command))
                        {
                            adapter.Fill(historyTable);
                        }
                    }
                }

                DataTable choices = new DataTable();

                choices.Columns.Add("ID", typeof(int));
                choices.Columns.Add("Display", typeof(string));

                foreach (DataRow row in historyTable.Rows)
                {
                    int id = Convert.ToInt32(
                        row["GeneralMedicalHistoryID"]);

                    choices.Rows.Add(id, "History #" + id);
                }

                cmbRecords.DataSource = null;
                cmbRecords.DisplayMember = "Display";
                cmbRecords.ValueMember = "ID";
                cmbRecords.DataSource = choices;

                int selectedIndex = -1;

                for (int i = 0; i < choices.Rows.Count; i++)
                {
                    if (Convert.ToInt32(
                        choices.Rows[i]["ID"]) == selectID)
                    {
                        selectedIndex = i;
                        break;
                    }
                }

                if (selectedIndex == -1 && choices.Rows.Count > 0)
                    selectedIndex = 0;

                cmbRecords.SelectedIndex = selectedIndex;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
            finally
            {
                loadingRecords = false;
            }

            DisplaySelectedHistory();
            SetMode("View");
        }

        // DISPLAY SELECTED HISTORY

        private void CmbRecords_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (loadingRecords || currentMode != "View")
                return;

            DisplaySelectedHistory();
            SetMode("View");
        }

        private void DisplaySelectedHistory()
        {
            ClearFields();

            if (cmbRecords.SelectedValue == null ||
                cmbRecords.SelectedValue is DataRowView ||
                historyTable == null)
            {
                historyID = 0;
                return;
            }

            historyID = Convert.ToInt32(
                cmbRecords.SelectedValue);

            foreach (DataRow row in historyTable.Rows)
            {
                if (Convert.ToInt32(
                    row["GeneralMedicalHistoryID"]) != historyID)
                    continue;

                foreach (string field in fieldNames)
                {
                    fields[field].Text =
                        row[field] == DBNull.Value
                            ? ""
                            : row[field].ToString();
                }

                chkMensesYes.Checked =
                    row["MensesMonthlyYes"] != DBNull.Value &&
                    Convert.ToBoolean(row["MensesMonthlyYes"]);

                chkMensesNo.Checked =
                    row["MensesMonthlyNo"] != DBNull.Value &&
                    Convert.ToBoolean(row["MensesMonthlyNo"]);

                break;
            }
        }

        private void ClearFields()
        {
            foreach (TextBox box in fields.Values)
                box.Clear();

            chkMensesYes.Checked = false;
            chkMensesNo.Checked = false;
        }

        // VIEW AND EDIT MODES

        private void SetMode(string mode)
        {
            currentMode = mode;

            bool editing =
                mode == "Add" || mode == "Modify";

            foreach (TextBox box in fields.Values)
            {
                box.ReadOnly = !editing;
                box.BackColor =
                    editing ? Color.White : Color.LightGray;
            }

            chkMensesYes.Enabled = editing;
            chkMensesNo.Enabled = editing;

            cmbRecords.Enabled = !editing;

            btnAdd.Enabled = !editing;
            btnModify.Enabled = !editing && historyID > 0;
            btnSave.Enabled = editing;
            btnUndo.Enabled = editing;
            btnDelete.Enabled = !editing && historyID > 0;
        }

        // ADD

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetMode("Add");
        }

        // MODIFY

        private void BtnModify_Click(object sender, EventArgs e)
        {
            if (historyID <= 0)
            {
                MessageBox.Show(
                    "Select a history record first.");
                return;
            }

            SetMode("Modify");
        }

        // SAVE

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (currentMode != "Add" &&
                currentMode != "Modify")
                return;

            if (patientID <= 0)
            {
                MessageBox.Show("No patient selected.");
                return;
            }

            int children;

            string childrenText =
                fields["NumberOfChildren"].Text.Trim();

            object childrenValue = DBNull.Value;

            if (childrenText != "")
            {
                if (!int.TryParse(childrenText, out children) ||
                    children < 0)
                {
                    MessageBox.Show(
                        "Enter a valid number of children.");
                    return;
                }

                childrenValue = children;
            }

            try
            {
                bool adding = currentMode == "Add";
                int savedID = historyID;

                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    List<string> columns =
                        new List<string>();

                    List<string> values =
                        new List<string>();

                    foreach (string field in fieldNames)
                    {
                        columns.Add("`" + field + "`");
                        values.Add("@" + field);
                    }

                    string query;

                    if (adding)
                    {
                        query =
                            "INSERT INTO generalmedicalhistory " +
                            "(PatientID, " +
                            string.Join(", ", columns) +
                            ", MensesMonthlyYes, MensesMonthlyNo, deleted) " +
                            "VALUES (@patientID, " +
                            string.Join(", ", values) +
                            ", @mensesYes, @mensesNo, 0)";
                    }
                    else
                    {
                        List<string> updates =
                            new List<string>();

                        foreach (string field in fieldNames)
                        {
                            updates.Add(
                                "`" + field + "` = @" + field);
                        }

                        updates.Add(
                            "MensesMonthlyYes = @mensesYes");

                        updates.Add(
                            "MensesMonthlyNo = @mensesNo");

                        query =
                            "UPDATE generalmedicalhistory SET " +
                            string.Join(", ", updates) +
                            " WHERE GeneralMedicalHistoryID = @historyID" +
                            " AND PatientID = @patientID" +
                            " AND deleted = 0";
                    }

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        if (!adding)
                        {
                            command.Parameters.AddWithValue(
                                "@historyID", historyID);
                        }

                        foreach (string field in fieldNames)
                        {
                            object value =
                                fields[field].Text.Trim();

                            if (field == "NumberOfChildren")
                                value = childrenValue;

                            command.Parameters.AddWithValue(
                                "@" + field, value);
                        }

                        command.Parameters.AddWithValue(
                            "@mensesYes",
                            chkMensesYes.Checked ? 1 : 0);

                        command.Parameters.AddWithValue(
                            "@mensesNo",
                            chkMensesNo.Checked ? 1 : 0);

                        int rows = command.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show(
                                "No rows changed. The record may be unchanged or unavailable.");

                            return;
                        }

                        if (adding)
                        {
                            savedID = Convert.ToInt32(
                                command.LastInsertedId);
                        }
                    }
                }

                LoadHistoryRecords(savedID);

                MessageBox.Show(
                    "General medical history saved successfully!");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }

        // UNDO

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            if (currentMode == "View")
                return;

            SetMode("View");
            LoadHistoryRecords(historyID);

            MessageBox.Show("Changes canceled.");
        }

        // SOFT DELETE

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentMode != "View" || historyID <= 0)
                return;

            DialogResult answer = MessageBox.Show(
                "Delete this general medical history record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                        UPDATE generalmedicalhistory
                        SET deleted = 1
                        WHERE GeneralMedicalHistoryID = @historyID
                        AND PatientID = @patientID
                        AND deleted = 0";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@historyID", historyID);

                        command.Parameters.AddWithValue(
                            "@patientID", patientID);

                        int rows = command.ExecuteNonQuery();

                        if (rows == 0)
                        {
                            MessageBox.Show(
                                "Record not found or already deleted.");
                            return;
                        }
                    }
                }

                LoadHistoryRecords();

                MessageBox.Show(
                    "History marked as deleted.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message);
            }
        }
    }
}