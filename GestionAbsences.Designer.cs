namespace GestionEcoleLes4Colombes
{
    partial class GestionAbsences
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaire;
        private System.Windows.Forms.ComboBox comboBoxNiveaux;
        private System.Windows.Forms.ComboBox comboBoxClasses;
        private System.Windows.Forms.ComboBox comboBoxEleves;
        private System.Windows.Forms.DateTimePicker dateTimePickerAbsence;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAddAbsence;
        private System.Windows.Forms.Button btnUpdateAbsence;
        private System.Windows.Forms.Button btnDeleteAbsence;
        private System.Windows.Forms.DataGridView dataGridViewAbsences;
        private System.Windows.Forms.Label lblAnneeScolaire;
        private System.Windows.Forms.Label lblNiveaux;
        private System.Windows.Forms.Label lblClasses;
        private System.Windows.Forms.Label lblEleves;
        private System.Windows.Forms.Label lblDateAbsence;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label Homehead;
        private System.Windows.Forms.Label label3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            comboBoxAnneeScolaire = new ComboBox();
            comboBoxNiveaux = new ComboBox();
            comboBoxClasses = new ComboBox();
            comboBoxEleves = new ComboBox();
            dateTimePickerAbsence = new DateTimePicker();
            txtReason = new TextBox();
            btnAddAbsence = new Button();
            btnUpdateAbsence = new Button();
            btnDeleteAbsence = new Button();
            dataGridViewAbsences = new DataGridView();
            lblAnneeScolaire = new Label();
            lblNiveaux = new Label();
            lblClasses = new Label();
            lblEleves = new Label();
            lblDateAbsence = new Label();
            lblReason = new Label();
            panelHeader = new Panel();
            Homehead = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAbsences).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // comboBoxAnneeScolaire
            // 
            comboBoxAnneeScolaire.FormattingEnabled = true;
            comboBoxAnneeScolaire.Location = new Point(132, 408);
            comboBoxAnneeScolaire.Name = "comboBoxAnneeScolaire";
            comboBoxAnneeScolaire.Size = new Size(200, 28);
            comboBoxAnneeScolaire.TabIndex = 0;
            comboBoxAnneeScolaire.SelectedIndexChanged += comboBoxAnneeScolaire_SelectedIndexChanged;
            // 
            // comboBoxNiveaux
            // 
            comboBoxNiveaux.FormattingEnabled = true;
            comboBoxNiveaux.Location = new Point(132, 458);
            comboBoxNiveaux.Name = "comboBoxNiveaux";
            comboBoxNiveaux.Size = new Size(200, 28);
            comboBoxNiveaux.TabIndex = 1;
            comboBoxNiveaux.SelectedIndexChanged += comboBoxNiveaux_SelectedIndexChanged;
            // 
            // comboBoxClasses
            // 
            comboBoxClasses.FormattingEnabled = true;
            comboBoxClasses.Location = new Point(132, 508);
            comboBoxClasses.Name = "comboBoxClasses";
            comboBoxClasses.Size = new Size(200, 28);
            comboBoxClasses.TabIndex = 2;
            comboBoxClasses.SelectedIndexChanged += comboBoxClasses_SelectedIndexChanged;
            // 
            // comboBoxEleves
            // 
            comboBoxEleves.FormattingEnabled = true;
            comboBoxEleves.Location = new Point(132, 558);
            comboBoxEleves.Name = "comboBoxEleves";
            comboBoxEleves.Size = new Size(200, 28);
            comboBoxEleves.TabIndex = 3;
            // 
            // dateTimePickerAbsence
            // 
            dateTimePickerAbsence.Location = new Point(132, 603);
            dateTimePickerAbsence.Name = "dateTimePickerAbsence";
            dateTimePickerAbsence.Size = new Size(200, 27);
            dateTimePickerAbsence.TabIndex = 4;
            // 
            // txtReason
            // 
            txtReason.Location = new Point(132, 655);
            txtReason.Multiline = true;
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(200, 68);
            txtReason.TabIndex = 5;
            // 
            // btnAddAbsence
            // 
            btnAddAbsence.BackColor = Color.LightGreen;
            btnAddAbsence.Location = new Point(538, 503);
            btnAddAbsence.Name = "btnAddAbsence";
            btnAddAbsence.Size = new Size(118, 44);
            btnAddAbsence.TabIndex = 6;
            btnAddAbsence.Text = "Ajouter";
            btnAddAbsence.UseVisualStyleBackColor = false;
            btnAddAbsence.Click += btnAddAbsence_Click;
            // 
            // btnUpdateAbsence
            // 
            btnUpdateAbsence.BackColor = Color.Khaki;
            btnUpdateAbsence.Location = new Point(538, 553);
            btnUpdateAbsence.Name = "btnUpdateAbsence";
            btnUpdateAbsence.Size = new Size(118, 44);
            btnUpdateAbsence.TabIndex = 7;
            btnUpdateAbsence.Text = "Modifier";
            btnUpdateAbsence.UseVisualStyleBackColor = false;
            btnUpdateAbsence.Click += btnUpdateAbsence_Click;
            // 
            // btnDeleteAbsence
            // 
            btnDeleteAbsence.BackColor = Color.Salmon;
            btnDeleteAbsence.Location = new Point(538, 603);
            btnDeleteAbsence.Name = "btnDeleteAbsence";
            btnDeleteAbsence.Size = new Size(118, 41);
            btnDeleteAbsence.TabIndex = 8;
            btnDeleteAbsence.Text = "Supprimer";
            btnDeleteAbsence.UseVisualStyleBackColor = false;
            btnDeleteAbsence.Click += btnDeleteAbsence_Click;
            // 
            // dataGridViewAbsences
            // 
            dataGridViewAbsences.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAbsences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAbsences.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewAbsences.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAbsences.Location = new Point(12, 100);
            dataGridViewAbsences.MultiSelect = false;
            dataGridViewAbsences.Name = "dataGridViewAbsences";
            dataGridViewAbsences.RowHeadersWidth = 51;
            dataGridViewAbsences.RowTemplate.Height = 24;
            dataGridViewAbsences.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAbsences.Size = new Size(1449, 292);
            dataGridViewAbsences.TabIndex = 9;
            dataGridViewAbsences.CellDoubleClick += dataGridViewAbsences_CellDoubleClick;
            // 
            // lblAnneeScolaire
            // 
            lblAnneeScolaire.AutoSize = true;
            lblAnneeScolaire.Location = new Point(17, 411);
            lblAnneeScolaire.Name = "lblAnneeScolaire";
            lblAnneeScolaire.Size = new Size(108, 20);
            lblAnneeScolaire.TabIndex = 10;
            lblAnneeScolaire.Text = "Année Scolaire";
            // 
            // lblNiveaux
            // 
            lblNiveaux.AutoSize = true;
            lblNiveaux.Location = new Point(17, 458);
            lblNiveaux.Name = "lblNiveaux";
            lblNiveaux.Size = new Size(62, 20);
            lblNiveaux.TabIndex = 11;
            lblNiveaux.Text = "Niveaux";
            // 
            // lblClasses
            // 
            lblClasses.AutoSize = true;
            lblClasses.Location = new Point(17, 508);
            lblClasses.Name = "lblClasses";
            lblClasses.Size = new Size(56, 20);
            lblClasses.TabIndex = 12;
            lblClasses.Text = "Classes";
            // 
            // lblEleves
            // 
            lblEleves.AutoSize = true;
            lblEleves.Location = new Point(17, 558);
            lblEleves.Name = "lblEleves";
            lblEleves.Size = new Size(50, 20);
            lblEleves.TabIndex = 13;
            lblEleves.Text = "Élèves";
            // 
            // lblDateAbsence
            // 
            lblDateAbsence.AutoSize = true;
            lblDateAbsence.Location = new Point(17, 603);
            lblDateAbsence.Name = "lblDateAbsence";
            lblDateAbsence.Size = new Size(101, 20);
            lblDateAbsence.TabIndex = 14;
            lblDateAbsence.Text = "Date Absence";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Location = new Point(17, 658);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(53, 20);
            lblReason.TabIndex = 15;
            lblReason.Text = "Raison";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1461, 80);
            panelHeader.TabIndex = 16;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(319, 41);
            Homehead.TabIndex = 0;
            Homehead.Text = "Gestion des Absences";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Red;
            label3.Location = new Point(694, 566);
            label3.Name = "label3";
            label3.Size = new Size(308, 20);
            label3.TabIndex = 28;
            label3.Text = "* Double-cliquez sur une ligne pour modifier.";
            // 
            // GestionAbsences
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1461, 794);
            Controls.Add(label3);
            Controls.Add(panelHeader);
            Controls.Add(lblReason);
            Controls.Add(lblDateAbsence);
            Controls.Add(lblEleves);
            Controls.Add(lblClasses);
            Controls.Add(lblNiveaux);
            Controls.Add(lblAnneeScolaire);
            Controls.Add(dataGridViewAbsences);
            Controls.Add(btnDeleteAbsence);
            Controls.Add(btnUpdateAbsence);
            Controls.Add(btnAddAbsence);
            Controls.Add(txtReason);
            Controls.Add(dateTimePickerAbsence);
            Controls.Add(comboBoxEleves);
            Controls.Add(comboBoxClasses);
            Controls.Add(comboBoxNiveaux);
            Controls.Add(comboBoxAnneeScolaire);
            Name = "GestionAbsences";
            Text = "Gestion des Absences";
            Load += GestionAbsences_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewAbsences).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}