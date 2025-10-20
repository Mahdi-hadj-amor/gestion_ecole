namespace GestionEcoleLes4Colombes
{
    partial class GestionNotes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaire; // ComboBox pour sélectionner l'année scolaire
        private System.Windows.Forms.ComboBox comboBoxNiveau;
        private System.Windows.Forms.ComboBox comboBoxClasses;
        private System.Windows.Forms.ComboBox comboBoxMatieres;
        private System.Windows.Forms.ComboBox comboBoxTrimestre;
        private System.Windows.Forms.DataGridView dataGridViewNotes;
        private System.Windows.Forms.Button btnSaveNotes;
        private System.Windows.Forms.Label lblAnneeScolaire; // Label pour le ComboBox d'année scolaire
        private System.Windows.Forms.Label lblNiveau;
        private System.Windows.Forms.Label lblClasses;
        private System.Windows.Forms.Label lblMatieres;
        private System.Windows.Forms.Label lblTrimestre;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label Homehead;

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
            comboBoxNiveau = new ComboBox();
            comboBoxClasses = new ComboBox();
            comboBoxMatieres = new ComboBox();
            comboBoxTrimestre = new ComboBox();
            dataGridViewNotes = new DataGridView();
            btnSaveNotes = new Button();
            lblAnneeScolaire = new Label();
            lblNiveau = new Label();
            lblClasses = new Label();
            lblMatieres = new Label();
            lblTrimestre = new Label();
            panelHeader = new Panel();
            Homehead = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNotes).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // comboBoxAnneeScolaire
            // 
            comboBoxAnneeScolaire.FormattingEnabled = true;
            comboBoxAnneeScolaire.Location = new Point(119, 454);
            comboBoxAnneeScolaire.Name = "comboBoxAnneeScolaire";
            comboBoxAnneeScolaire.Size = new Size(200, 28);
            comboBoxAnneeScolaire.TabIndex = 0;
            comboBoxAnneeScolaire.SelectedIndexChanged += comboBoxAnneeScolaire_SelectedIndexChanged;
            // 
            // comboBoxNiveau
            // 
            comboBoxNiveau.FormattingEnabled = true;
            comboBoxNiveau.Location = new Point(119, 504);
            comboBoxNiveau.Name = "comboBoxNiveau";
            comboBoxNiveau.Size = new Size(200, 28);
            comboBoxNiveau.TabIndex = 1;
            comboBoxNiveau.SelectedIndexChanged += comboBoxNiveau_SelectedIndexChanged;
            // 
            // comboBoxClasses
            // 
            comboBoxClasses.FormattingEnabled = true;
            comboBoxClasses.Location = new Point(119, 554);
            comboBoxClasses.Name = "comboBoxClasses";
            comboBoxClasses.Size = new Size(200, 28);
            comboBoxClasses.TabIndex = 2;
            comboBoxClasses.SelectedIndexChanged += comboBoxClasses_SelectedIndexChanged;
            // 
            // comboBoxMatieres
            // 
            comboBoxMatieres.FormattingEnabled = true;
            comboBoxMatieres.Location = new Point(119, 604);
            comboBoxMatieres.Name = "comboBoxMatieres";
            comboBoxMatieres.Size = new Size(200, 28);
            comboBoxMatieres.TabIndex = 3;
            comboBoxMatieres.SelectedIndexChanged += comboBoxMatieres_SelectedIndexChanged;
            // 
            // comboBoxTrimestre
            // 
            comboBoxTrimestre.FormattingEnabled = true;
            comboBoxTrimestre.Items.AddRange(new object[] { "1", "2", "3" });
            comboBoxTrimestre.Location = new Point(119, 654);
            comboBoxTrimestre.Name = "comboBoxTrimestre";
            comboBoxTrimestre.Size = new Size(200, 28);
            comboBoxTrimestre.TabIndex = 4;
            comboBoxTrimestre.SelectedIndexChanged += comboBoxTrimestre_SelectedIndexChanged;
            // 
            // dataGridViewNotes
            // 
            dataGridViewNotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNotes.Location = new Point(0, 99);
            dataGridViewNotes.Name = "dataGridViewNotes";
            dataGridViewNotes.RowHeadersWidth = 51;
            dataGridViewNotes.RowTemplate.Height = 24;
            dataGridViewNotes.Size = new Size(1443, 294);
            dataGridViewNotes.TabIndex = 5;
            dataGridViewNotes.CellEndEdit += dataGridViewNotes_CellEndEdit;
            dataGridViewNotes.DataError += dataGridViewNotes_DataError;
            // 
            // btnSaveNotes
            // 
            btnSaveNotes.BackColor = Color.LightGreen;
            btnSaveNotes.Location = new Point(685, 539);
            btnSaveNotes.Name = "btnSaveNotes";
            btnSaveNotes.Size = new Size(150, 50);
            btnSaveNotes.TabIndex = 6;
            btnSaveNotes.Text = "Enregistrer Notes";
            btnSaveNotes.UseVisualStyleBackColor = false;
            btnSaveNotes.Click += btnSaveNotes_Click;
            // 
            // lblAnneeScolaire
            // 
            lblAnneeScolaire.AutoSize = true;
            lblAnneeScolaire.Location = new Point(5, 457);
            lblAnneeScolaire.Name = "lblAnneeScolaire";
            lblAnneeScolaire.Size = new Size(108, 20);
            lblAnneeScolaire.TabIndex = 7;
            lblAnneeScolaire.Text = "Année Scolaire";
            // 
            // lblNiveau
            // 
            lblNiveau.AutoSize = true;
            lblNiveau.Location = new Point(19, 504);
            lblNiveau.Name = "lblNiveau";
            lblNiveau.Size = new Size(55, 20);
            lblNiveau.TabIndex = 8;
            lblNiveau.Text = "Niveau";
            // 
            // lblClasses
            // 
            lblClasses.AutoSize = true;
            lblClasses.Location = new Point(19, 554);
            lblClasses.Name = "lblClasses";
            lblClasses.Size = new Size(56, 20);
            lblClasses.TabIndex = 9;
            lblClasses.Text = "Classes";
            // 
            // lblMatieres
            // 
            lblMatieres.AutoSize = true;
            lblMatieres.Location = new Point(19, 604);
            lblMatieres.Name = "lblMatieres";
            lblMatieres.Size = new Size(66, 20);
            lblMatieres.TabIndex = 10;
            lblMatieres.Text = "Matières";
            // 
            // lblTrimestre
            // 
            lblTrimestre.AutoSize = true;
            lblTrimestre.Location = new Point(19, 654);
            lblTrimestre.Name = "lblTrimestre";
            lblTrimestre.Size = new Size(70, 20);
            lblTrimestre.TabIndex = 11;
            lblTrimestre.Text = "Trimestre";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1443, 80);
            panelHeader.TabIndex = 12;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(272, 41);
            Homehead.TabIndex = 0;
            Homehead.Text = "Gestion des Notes";
            // 
            // GestionNotes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 763);
            Controls.Add(panelHeader);
            Controls.Add(lblTrimestre);
            Controls.Add(lblMatieres);
            Controls.Add(lblClasses);
            Controls.Add(lblNiveau);
            Controls.Add(lblAnneeScolaire);
            Controls.Add(btnSaveNotes);
            Controls.Add(dataGridViewNotes);
            Controls.Add(comboBoxTrimestre);
            Controls.Add(comboBoxMatieres);
            Controls.Add(comboBoxClasses);
            Controls.Add(comboBoxNiveau);
            Controls.Add(comboBoxAnneeScolaire);
            Name = "GestionNotes";
            Text = "Gestion des Notes";
            Load += GestionNotes_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewNotes).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}