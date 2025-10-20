namespace GestionEcoleLes4Colombes
{
    partial class AffectationEnseignants
    {
        // Variable nécessaire au concepteur.
        private System.ComponentModel.IContainer components = null;
        // Déclaration des contrôles utilisés dans le formulaire.
        private System.Windows.Forms.DataGridView dataGridViewEnseignants;   // DataGridView pour afficher les enseignants.
        private System.Windows.Forms.ComboBox comboBoxNiveau;                // ComboBox pour sélectionner le niveau.
        private System.Windows.Forms.ComboBox comboBoxMatieres;              // ComboBox pour sélectionner la matière.
        private System.Windows.Forms.ComboBox comboBoxClasses;               // ComboBox pour sélectionner la classe.
        private System.Windows.Forms.DataGridView dataGridViewAssignments;   // DataGridView pour afficher les affectations.
        private System.Windows.Forms.Button btnAffecter;                     // Bouton pour affecter une matière/classe à un enseignant.
        private System.Windows.Forms.Button btnEditAssignment;               // Bouton pour modifier une affectation.
        private System.Windows.Forms.Button btnDeleteAssignment;             // Bouton pour supprimer une affectation.
        private System.Windows.Forms.Label lblNiveau;                        // Label pour le niveau.
        private System.Windows.Forms.Label lblMatieres;                      // Label pour les matières.
        private System.Windows.Forms.Label lblClasses;                       // Label pour les classes.
        private System.Windows.Forms.Panel panelHeader;                      // Panel pour l'en-tête de la fenêtre.
        private System.Windows.Forms.Label Homehead;                         // Label qui affiche le titre dans l'en-tête.
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaireFilter;     // ComboBox لتصفية الأساتذة
        private System.Windows.Forms.Label lblAnneeScolaireFilter;             // Label لعنوان التصفية
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaireAssignment; // ComboBox لاختيار السنة عند الإضافة/التعديل
        private System.Windows.Forms.Label lblAnneeScolaireAssignment;         // Label لعنوان الاختيار
        /// <summary>
        /// Nettoie les ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();  // Libère tous les composants si nécessaire.
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur.
        /// Ne modifiez pas le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewEnseignants = new DataGridView();
            comboBoxNiveau = new ComboBox();
            comboBoxMatieres = new ComboBox();
            comboBoxClasses = new ComboBox();
            dataGridViewAssignments = new DataGridView();
            btnAffecter = new Button();
            btnEditAssignment = new Button();
            btnDeleteAssignment = new Button();
            lblNiveau = new Label();
            lblMatieres = new Label();
            lblClasses = new Label();
            panelHeader = new Panel();
            Homehead = new Label();
            lblAnneeScolaireFilter = new Label();
            comboBoxAnneeScolaireFilter = new ComboBox();
            lblAnneeScolaireAssignment = new Label();
            comboBoxAnneeScolaireAssignment = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEnseignants).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAssignments).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewEnseignants
            // 
            dataGridViewEnseignants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEnseignants.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEnseignants.Location = new Point(81, 101);
            dataGridViewEnseignants.Name = "dataGridViewEnseignants";
            dataGridViewEnseignants.RowHeadersWidth = 51;
            dataGridViewEnseignants.Size = new Size(1340, 224);
            dataGridViewEnseignants.TabIndex = 0;
            dataGridViewEnseignants.SelectionChanged += dataGridViewEnseignants_SelectionChanged;
            // 
            // comboBoxNiveau
            // 
            comboBoxNiveau.FormattingEnabled = true;
            comboBoxNiveau.Location = new Point(82, 420);
            comboBoxNiveau.Name = "comboBoxNiveau";
            comboBoxNiveau.Size = new Size(200, 28);
            comboBoxNiveau.TabIndex = 1;
            comboBoxNiveau.SelectedIndexChanged += comboBoxNiveau_SelectedIndexChanged;
            // 
            // comboBoxMatieres
            // 
            comboBoxMatieres.FormattingEnabled = true;
            comboBoxMatieres.Location = new Point(81, 515);
            comboBoxMatieres.Name = "comboBoxMatieres";
            comboBoxMatieres.Size = new Size(200, 28);
            comboBoxMatieres.TabIndex = 2;
            // 
            // comboBoxClasses
            // 
            comboBoxClasses.FormattingEnabled = true;
            comboBoxClasses.Location = new Point(82, 601);
            comboBoxClasses.Name = "comboBoxClasses";
            comboBoxClasses.Size = new Size(200, 28);
            comboBoxClasses.TabIndex = 3;
            // 
            // dataGridViewAssignments
            // 
            dataGridViewAssignments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAssignments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAssignments.Location = new Point(287, 390);
            dataGridViewAssignments.Name = "dataGridViewAssignments";
            dataGridViewAssignments.RowHeadersWidth = 51;
            dataGridViewAssignments.Size = new Size(970, 407);
            dataGridViewAssignments.TabIndex = 4;
            // 
            // btnAffecter
            // 
            btnAffecter.BackColor = Color.DodgerBlue;
            btnAffecter.ForeColor = Color.White;
            btnAffecter.Location = new Point(81, 747);
            btnAffecter.Name = "btnAffecter";
            btnAffecter.Size = new Size(200, 50);
            btnAffecter.TabIndex = 6;
            btnAffecter.Text = "Affecter";
            btnAffecter.UseVisualStyleBackColor = false;
            btnAffecter.Click += btnAffecter_Click;
            // 
            // btnEditAssignment
            // 
            btnEditAssignment.BackColor = Color.Orange;
            btnEditAssignment.ForeColor = Color.White;
            btnEditAssignment.Location = new Point(1293, 485);
            btnEditAssignment.Name = "btnEditAssignment";
            btnEditAssignment.Size = new Size(108, 50);
            btnEditAssignment.TabIndex = 8;
            btnEditAssignment.Text = "Modifier Affectation";
            btnEditAssignment.UseVisualStyleBackColor = false;
            btnEditAssignment.Click += btnEditAssignment_Click;
            // 
            // btnDeleteAssignment
            // 
            btnDeleteAssignment.BackColor = Color.Red;
            btnDeleteAssignment.ForeColor = Color.White;
            btnDeleteAssignment.Location = new Point(1293, 541);
            btnDeleteAssignment.Name = "btnDeleteAssignment";
            btnDeleteAssignment.Size = new Size(108, 50);
            btnDeleteAssignment.TabIndex = 9;
            btnDeleteAssignment.Text = "Supprimer Affectation";
            btnDeleteAssignment.UseVisualStyleBackColor = false;
            btnDeleteAssignment.Click += btnDeleteAssignment_Click;
            // 
            // lblNiveau
            // 
            lblNiveau.AutoSize = true;
            lblNiveau.Location = new Point(82, 390);
            lblNiveau.Name = "lblNiveau";
            lblNiveau.Size = new Size(55, 20);
            lblNiveau.TabIndex = 12;
            lblNiveau.Text = "Niveau";
            // 
            // lblMatieres
            // 
            lblMatieres.AutoSize = true;
            lblMatieres.Location = new Point(81, 485);
            lblMatieres.Name = "lblMatieres";
            lblMatieres.Size = new Size(66, 20);
            lblMatieres.TabIndex = 13;
            lblMatieres.Text = "Matières";
            // 
            // lblClasses
            // 
            lblClasses.AutoSize = true;
            lblClasses.Location = new Point(82, 571);
            lblClasses.Name = "lblClasses";
            lblClasses.Size = new Size(56, 20);
            lblClasses.TabIndex = 14;
            lblClasses.Text = "Classes";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1433, 80);
            panelHeader.TabIndex = 15;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(354, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Affectation Enseignants";
            // 
            // lblAnneeScolaireFilter
            // 
            lblAnneeScolaireFilter.AutoSize = true;
            lblAnneeScolaireFilter.Location = new Point(1098, 344);
            lblAnneeScolaireFilter.Name = "lblAnneeScolaireFilter";
            lblAnneeScolaireFilter.Size = new Size(119, 20);
            lblAnneeScolaireFilter.TabIndex = 15;
            lblAnneeScolaireFilter.Text = "Filtrer par Année";
            // 
            // comboBoxAnneeScolaireFilter
            // 
            comboBoxAnneeScolaireFilter.FormattingEnabled = true;
            comboBoxAnneeScolaireFilter.Location = new Point(1223, 341);
            comboBoxAnneeScolaireFilter.Name = "comboBoxAnneeScolaireFilter";
            comboBoxAnneeScolaireFilter.Size = new Size(200, 28);
            comboBoxAnneeScolaireFilter.TabIndex = 4;
            comboBoxAnneeScolaireFilter.SelectedIndexChanged += comboBoxAnneeScolaireFilter_SelectedIndexChanged;
            // 
            // lblAnneeScolaireAssignment
            // 
            lblAnneeScolaireAssignment.AutoSize = true;
            lblAnneeScolaireAssignment.Location = new Point(82, 657);
            lblAnneeScolaireAssignment.Name = "lblAnneeScolaireAssignment";
            lblAnneeScolaireAssignment.Size = new Size(129, 20);
            lblAnneeScolaireAssignment.TabIndex = 16;
            lblAnneeScolaireAssignment.Text = "Année Affectation";
            // 
            // comboBoxAnneeScolaireAssignment
            // 
            comboBoxAnneeScolaireAssignment.FormattingEnabled = true;
            comboBoxAnneeScolaireAssignment.Location = new Point(82, 680);
            comboBoxAnneeScolaireAssignment.Name = "comboBoxAnneeScolaireAssignment";
            comboBoxAnneeScolaireAssignment.Size = new Size(200, 28);
            comboBoxAnneeScolaireAssignment.TabIndex = 5;
            // 
            // AffectationEnseignants
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1433, 900);
            Controls.Add(panelHeader);
            Controls.Add(lblClasses);
            Controls.Add(lblMatieres);
            Controls.Add(lblNiveau);
            Controls.Add(btnDeleteAssignment);
            Controls.Add(btnEditAssignment);
            Controls.Add(btnAffecter);
            Controls.Add(dataGridViewAssignments);
            Controls.Add(comboBoxClasses);
            Controls.Add(comboBoxMatieres);
            Controls.Add(comboBoxNiveau);
            Controls.Add(lblAnneeScolaireFilter);
            Controls.Add(comboBoxAnneeScolaireFilter);
            Controls.Add(lblAnneeScolaireAssignment);
            Controls.Add(comboBoxAnneeScolaireAssignment);
            Controls.Add(dataGridViewEnseignants);
            Name = "AffectationEnseignants";
            Text = "Gestion Enseignants";
            Load += AffectationEnseignants_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewEnseignants).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAssignments).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

    }
}
