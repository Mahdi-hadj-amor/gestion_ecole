namespace GestionEcoleLes4Colombes
{
    partial class AffectationEleves
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaire;
        private System.Windows.Forms.ComboBox comboBoxNiveaux;
        private System.Windows.Forms.ComboBox comboBoxClasses;
        private System.Windows.Forms.ListBox listBoxEleves;
        private System.Windows.Forms.ListBox listBoxClassEleves;
        private System.Windows.Forms.Button btnAddEleve;
        private System.Windows.Forms.Button btnRemoveEleve;
        private System.Windows.Forms.Label lblAnneeScolaire;
        private System.Windows.Forms.Label lblNiveaux;
        private System.Windows.Forms.Label lblClasses;
        private System.Windows.Forms.Label lblEleves;
        private System.Windows.Forms.Label lblClassEleves;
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
            comboBoxNiveaux = new ComboBox();
            comboBoxClasses = new ComboBox();
            listBoxEleves = new ListBox();
            listBoxClassEleves = new ListBox();
            btnAddEleve = new Button();
            btnRemoveEleve = new Button();
            lblAnneeScolaire = new Label();
            lblNiveaux = new Label();
            lblClasses = new Label();
            lblEleves = new Label();
            lblClassEleves = new Label();
            panelHeader = new Panel();
            Homehead = new Label();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // comboBoxAnneeScolaire
            // 
            comboBoxAnneeScolaire.FormattingEnabled = true;
            comboBoxAnneeScolaire.Location = new Point(703, 137);
            comboBoxAnneeScolaire.Name = "comboBoxAnneeScolaire";
            comboBoxAnneeScolaire.Size = new Size(200, 28);
            comboBoxAnneeScolaire.TabIndex = 0;
            comboBoxAnneeScolaire.SelectedIndexChanged += comboBoxAnneeScolaire_SelectedIndexChanged;
            // 
            // comboBoxNiveaux
            // 
            comboBoxNiveaux.FormattingEnabled = true;
            comboBoxNiveaux.Location = new Point(703, 187);
            comboBoxNiveaux.Name = "comboBoxNiveaux";
            comboBoxNiveaux.Size = new Size(200, 28);
            comboBoxNiveaux.TabIndex = 1;
            comboBoxNiveaux.SelectedIndexChanged += comboBoxNiveaux_SelectedIndexChanged;
            // 
            // comboBoxClasses
            // 
            comboBoxClasses.FormattingEnabled = true;
            comboBoxClasses.Location = new Point(703, 237);
            comboBoxClasses.Name = "comboBoxClasses";
            comboBoxClasses.Size = new Size(200, 28);
            comboBoxClasses.TabIndex = 2;
            comboBoxClasses.SelectedIndexChanged += comboBoxClasses_SelectedIndexChanged;
            // 
            // listBoxEleves
            // 
            listBoxEleves.FormattingEnabled = true;
            listBoxEleves.Location = new Point(513, 349);
            listBoxEleves.Name = "listBoxEleves";
            listBoxEleves.Size = new Size(200, 404);
            listBoxEleves.TabIndex = 3;
            // 
            // listBoxClassEleves
            // 
            listBoxClassEleves.FormattingEnabled = true;
            listBoxClassEleves.Location = new Point(908, 349);
            listBoxClassEleves.Name = "listBoxClassEleves";
            listBoxClassEleves.Size = new Size(195, 404);
            listBoxClassEleves.TabIndex = 4;
            // 
            // btnAddEleve
            // 
            btnAddEleve.Location = new Point(761, 466);
            btnAddEleve.Name = "btnAddEleve";
            btnAddEleve.Size = new Size(60, 30);
            btnAddEleve.TabIndex = 5;
            btnAddEleve.Text = ">>";
            btnAddEleve.UseVisualStyleBackColor = true;
            btnAddEleve.Click += btnAddEleve_Click;
            // 
            // btnRemoveEleve
            // 
            btnRemoveEleve.Location = new Point(761, 516);
            btnRemoveEleve.Name = "btnRemoveEleve";
            btnRemoveEleve.Size = new Size(60, 30);
            btnRemoveEleve.TabIndex = 6;
            btnRemoveEleve.Text = "<<";
            btnRemoveEleve.UseVisualStyleBackColor = true;
            btnRemoveEleve.Click += btnRemoveEleve_Click;
            // 
            // lblAnneeScolaire
            // 
            lblAnneeScolaire.AutoSize = true;
            lblAnneeScolaire.Location = new Point(576, 140);
            lblAnneeScolaire.Name = "lblAnneeScolaire";
            lblAnneeScolaire.Size = new Size(108, 20);
            lblAnneeScolaire.TabIndex = 7;
            lblAnneeScolaire.Text = "Année Scolaire";
            // 
            // lblNiveaux
            // 
            lblNiveaux.AutoSize = true;
            lblNiveaux.Location = new Point(603, 187);
            lblNiveaux.Name = "lblNiveaux";
            lblNiveaux.Size = new Size(62, 20);
            lblNiveaux.TabIndex = 8;
            lblNiveaux.Text = "Niveaux";
            // 
            // lblClasses
            // 
            lblClasses.AutoSize = true;
            lblClasses.Location = new Point(603, 237);
            lblClasses.Name = "lblClasses";
            lblClasses.Size = new Size(56, 20);
            lblClasses.TabIndex = 9;
            lblClasses.Text = "Classes";
            // 
            // lblEleves
            // 
            lblEleves.AutoSize = true;
            lblEleves.Location = new Point(513, 310);
            lblEleves.Name = "lblEleves";
            lblEleves.Size = new Size(50, 20);
            lblEleves.TabIndex = 10;
            lblEleves.Text = "Élèves";
            // 
            // lblClassEleves
            // 
            lblClassEleves.AutoSize = true;
            lblClassEleves.Location = new Point(908, 308);
            lblClassEleves.Name = "lblClassEleves";
            lblClassEleves.Size = new Size(113, 20);
            lblClassEleves.TabIndex = 11;
            lblClassEleves.Text = "Élèves en classe";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1454, 80);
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
            Homehead.Text = "Affectation Élèves";
            // 
            // AffectationEleves
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1454, 844);
            Controls.Add(panelHeader);
            Controls.Add(lblClassEleves);
            Controls.Add(lblEleves);
            Controls.Add(lblClasses);
            Controls.Add(lblNiveaux);
            Controls.Add(lblAnneeScolaire);
            Controls.Add(btnRemoveEleve);
            Controls.Add(btnAddEleve);
            Controls.Add(listBoxClassEleves);
            Controls.Add(listBoxEleves);
            Controls.Add(comboBoxClasses);
            Controls.Add(comboBoxNiveaux);
            Controls.Add(comboBoxAnneeScolaire);
            Name = "AffectationEleves";
            Text = "Affectation Élèves";
            Load += AffectationEleves_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}