namespace Project2026
{
    partial class MedicalHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlPatientInfo = new System.Windows.Forms.Panel();
            this.lblPatientInfo = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTreat = new System.Windows.Forms.Label();
            this.lblMedicine = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtHistoryID = new System.Windows.Forms.TextBox();
            this.txtCondition = new System.Windows.Forms.TextBox();
            this.txtDiagnosisDate = new System.Windows.Forms.TextBox();
            this.txtTreatment = new System.Windows.Forms.TextBox();
            this.txtMedications = new System.Windows.Forms.TextBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnModify = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnDemographics = new System.Windows.Forms.Button();
            this.btnSelectPatient = new System.Windows.Forms.Button();
            this.lblHistoryRecords = new System.Windows.Forms.Label();
            this.cmbHistoryRecords = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // pnlPatientInfo
            // 
            this.pnlPatientInfo.AutoSize = true;
            this.pnlPatientInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPatientInfo.ForeColor = System.Drawing.SystemColors.Window;
            this.pnlPatientInfo.Location = new System.Drawing.Point(0, 0);
            this.pnlPatientInfo.MaximumSize = new System.Drawing.Size(0, 75);
            this.pnlPatientInfo.Name = "pnlPatientInfo";
            this.pnlPatientInfo.Size = new System.Drawing.Size(982, 0);
            this.pnlPatientInfo.TabIndex = 0;
            // 
            // lblPatientInfo
            // 
            this.lblPatientInfo.AutoSize = true;
            this.lblPatientInfo.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInfo.ForeColor = System.Drawing.SystemColors.Window;
            this.lblPatientInfo.Location = new System.Drawing.Point(2, 9);
            this.lblPatientInfo.Name = "lblPatientInfo";
            this.lblPatientInfo.Size = new System.Drawing.Size(273, 38);
            this.lblPatientInfo.TabIndex = 1;
            this.lblPatientInfo.Text = "Patient Name | Age";
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Location = new System.Drawing.Point(6, 257);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(116, 16);
            this.lblHistory.TabIndex = 2;
            this.lblHistory.Text = "Medical History ID";
            this.lblHistory.Click += new System.EventHandler(this.lblHistory_Click);
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(6, 300);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(114, 16);
            this.lblCondition.TabIndex = 3;
            this.lblCondition.Text = "Medical Condition";
            this.lblCondition.Click += new System.EventHandler(this.lblCondition_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(527, 234);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(100, 16);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Diagnosis Date";
            this.lblDate.Click += new System.EventHandler(this.lblDate_Click);
            // 
            // lblTreat
            // 
            this.lblTreat.AutoSize = true;
            this.lblTreat.Location = new System.Drawing.Point(559, 291);
            this.lblTreat.Name = "lblTreat";
            this.lblTreat.Size = new System.Drawing.Size(68, 16);
            this.lblTreat.TabIndex = 5;
            this.lblTreat.Text = "Treatment";
            this.lblTreat.Click += new System.EventHandler(this.lblTreat_Click);
            // 
            // lblMedicine
            // 
            this.lblMedicine.AutoSize = true;
            this.lblMedicine.Location = new System.Drawing.Point(6, 332);
            this.lblMedicine.Name = "lblMedicine";
            this.lblMedicine.Size = new System.Drawing.Size(80, 16);
            this.lblMedicine.TabIndex = 6;
            this.lblMedicine.Text = "Medications";
            this.lblMedicine.Click += new System.EventHandler(this.lblMedicine_Click);
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(471, 377);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(43, 16);
            this.lblNotes.TabIndex = 7;
            this.lblNotes.Text = "Notes";
            this.lblNotes.Click += new System.EventHandler(this.lblNotes_Click);
            // 
            // txtHistoryID
            // 
            this.txtHistoryID.BackColor = System.Drawing.Color.LightGray;
            this.txtHistoryID.Location = new System.Drawing.Point(134, 257);
            this.txtHistoryID.Name = "txtHistoryID";
            this.txtHistoryID.ReadOnly = true;
            this.txtHistoryID.Size = new System.Drawing.Size(100, 22);
            this.txtHistoryID.TabIndex = 8;
            this.txtHistoryID.TextChanged += new System.EventHandler(this.txtHistoryID_TextChanged);
            // 
            // txtCondition
            // 
            this.txtCondition.Location = new System.Drawing.Point(134, 297);
            this.txtCondition.Name = "txtCondition";
            this.txtCondition.Size = new System.Drawing.Size(250, 22);
            this.txtCondition.TabIndex = 9;
            this.txtCondition.TextChanged += new System.EventHandler(this.txtCondition_TextChanged);
            // 
            // txtDiagnosisDate
            // 
            this.txtDiagnosisDate.Location = new System.Drawing.Point(662, 228);
            this.txtDiagnosisDate.Name = "txtDiagnosisDate";
            this.txtDiagnosisDate.Size = new System.Drawing.Size(250, 22);
            this.txtDiagnosisDate.TabIndex = 10;
            this.txtDiagnosisDate.TextChanged += new System.EventHandler(this.txtDiagnosisDate_TextChanged);
            // 
            // txtTreatment
            // 
            this.txtTreatment.Location = new System.Drawing.Point(662, 288);
            this.txtTreatment.Multiline = true;
            this.txtTreatment.Name = "txtTreatment";
            this.txtTreatment.Size = new System.Drawing.Size(250, 60);
            this.txtTreatment.TabIndex = 11;
            this.txtTreatment.TextChanged += new System.EventHandler(this.txtTreatment_TextChanged);
            // 
            // txtMedications
            // 
            this.txtMedications.Location = new System.Drawing.Point(134, 332);
            this.txtMedications.Name = "txtMedications";
            this.txtMedications.Size = new System.Drawing.Size(250, 22);
            this.txtMedications.TabIndex = 12;
            this.txtMedications.TextChanged += new System.EventHandler(this.txtMedications_TextChanged);
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(562, 377);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(350, 80);
            this.txtNotes.TabIndex = 13;
            this.txtNotes.TextChanged += new System.EventHandler(this.txtNotes_TextChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(48, 524);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 40);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnModify
            // 
            this.btnModify.Location = new System.Drawing.Point(240, 524);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(100, 40);
            this.btnModify.TabIndex = 15;
            this.btnModify.Text = "Modify";
            this.btnModify.UseVisualStyleBackColor = true;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(443, 524);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(639, 524);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(100, 40);
            this.btnUndo.TabIndex = 17;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(812, 524);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnDemographics
            // 
            this.btnDemographics.Location = new System.Drawing.Point(744, 113);
            this.btnDemographics.Name = "btnDemographics";
            this.btnDemographics.Size = new System.Drawing.Size(168, 23);
            this.btnDemographics.TabIndex = 19;
            this.btnDemographics.Text = "Patient Demographics";
            this.btnDemographics.UseVisualStyleBackColor = true;
            this.btnDemographics.Click += new System.EventHandler(this.btnDemographics_Click);
            // 
            // btnSelectPatient
            // 
            this.btnSelectPatient.Location = new System.Drawing.Point(684, 70);
            this.btnSelectPatient.Name = "btnSelectPatient";
            this.btnSelectPatient.Size = new System.Drawing.Size(228, 23);
            this.btnSelectPatient.TabIndex = 20;
            this.btnSelectPatient.Text = "Select Patient";
            this.btnSelectPatient.UseVisualStyleBackColor = true;
            this.btnSelectPatient.Click += new System.EventHandler(this.btnSelectPatient_Click);
            // 
            // lblHistoryRecords
            // 
            this.lblHistoryRecords.AutoSize = true;
            this.lblHistoryRecords.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryRecords.Location = new System.Drawing.Point(7, 109);
            this.lblHistoryRecords.Name = "lblHistoryRecords";
            this.lblHistoryRecords.Size = new System.Drawing.Size(268, 25);
            this.lblHistoryRecords.TabIndex = 21;
            this.lblHistoryRecords.Text = "Select Medical History Record";
            this.lblHistoryRecords.Click += new System.EventHandler(this.lblHistoryRecords_Click);
            // 
            // cmbHistoryRecords
            // 
            this.cmbHistoryRecords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHistoryRecords.FormattingEnabled = true;
            this.cmbHistoryRecords.Location = new System.Drawing.Point(9, 152);
            this.cmbHistoryRecords.Name = "cmbHistoryRecords";
            this.cmbHistoryRecords.Size = new System.Drawing.Size(300, 24);
            this.cmbHistoryRecords.TabIndex = 22;
            this.cmbHistoryRecords.SelectedIndexChanged += new System.EventHandler(this.cmbHistoryRecords_SelectedIndexChanged);
            // 
            // MedicalHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(982, 603);
            this.Controls.Add(this.cmbHistoryRecords);
            this.Controls.Add(this.lblHistoryRecords);
            this.Controls.Add(this.btnSelectPatient);
            this.Controls.Add(this.btnDemographics);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.txtMedications);
            this.Controls.Add(this.txtTreatment);
            this.Controls.Add(this.txtDiagnosisDate);
            this.Controls.Add(this.txtCondition);
            this.Controls.Add(this.txtHistoryID);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.lblMedicine);
            this.Controls.Add(this.lblTreat);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.lblPatientInfo);
            this.Controls.Add(this.pnlPatientInfo);
            this.Name = "MedicalHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medical History Form";
            this.Load += new System.EventHandler(this.MedicalHistoryForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlPatientInfo;
        private System.Windows.Forms.Label lblPatientInfo;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTreat;
        private System.Windows.Forms.Label lblMedicine;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtHistoryID;
        private System.Windows.Forms.TextBox txtCondition;
        private System.Windows.Forms.TextBox txtDiagnosisDate;
        private System.Windows.Forms.TextBox txtTreatment;
        private System.Windows.Forms.TextBox txtMedications;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnDemographics;
        private System.Windows.Forms.Button btnSelectPatient;
        private System.Windows.Forms.Label lblHistoryRecords;
        private System.Windows.Forms.ComboBox cmbHistoryRecords;
    }
}