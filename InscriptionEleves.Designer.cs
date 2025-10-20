namespace GestionEcoleLes4Colombes
{
    partial class InscriptionEleves
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewElevesParents;
        private System.Windows.Forms.ComboBox comboBoxNiveau;
        private System.Windows.Forms.ComboBox comboBoxAnneeScolaire;
        private System.Windows.Forms.ComboBox comboBoxRelation;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Label lblNomEleve;
        private System.Windows.Forms.Label lblPrenomEleve;
        private System.Windows.Forms.Label lblDateNaissance;
        private System.Windows.Forms.Label lblNiveau;
        private System.Windows.Forms.Label lblAnneeScolaire;
        private System.Windows.Forms.Label lblNomParent;
        private System.Windows.Forms.Label lblPrenomParent;
        private System.Windows.Forms.Label lblEmailParent;
        private System.Windows.Forms.Label lblTelephoneParent;
        private System.Windows.Forms.Label lblProfessionParent;
        private System.Windows.Forms.Label lblRelation;
        private System.Windows.Forms.Label lblNumeroInscription; // Added
        private System.Windows.Forms.Label lblFilter; // Added
        private Control.TextBoxAlphabetique txtNomEleve;
        private Control.TextBoxAlphabetique txtPrenomEleve;
        private System.Windows.Forms.DateTimePicker dtpDateNaissance;
        private Control.TextBoxAlphabetique txtNomParent;
        private Control.TextBoxAlphabetique txtPrenomParent;
        private Control.TextBoxEmail txtEmailParent;
        private Control.TextBoxPhone txtTelephoneParent;
        private Control.TextBoxAlphabetique txtProfessionParent;
        private System.Windows.Forms.TextBox txtNumeroInscription; // Added
        private System.Windows.Forms.TextBox txtFilter; // Added
        private System.Windows.Forms.Button btnFilter; // Added
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label Homehead;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblHelp;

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
            dataGridViewElevesParents = new DataGridView();
            comboBoxNiveau = new ComboBox();
            comboBoxAnneeScolaire = new ComboBox();
            comboBoxRelation = new ComboBox();
            btnAjouter = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            lblNomEleve = new Label();
            lblPrenomEleve = new Label();
            lblDateNaissance = new Label();
            lblNiveau = new Label();
            lblAnneeScolaire = new Label();
            lblNomParent = new Label();
            lblPrenomParent = new Label();
            lblEmailParent = new Label();
            lblTelephoneParent = new Label();
            lblProfessionParent = new Label();
            lblRelation = new Label();
            lblNumeroInscription = new Label();
            lblFilter = new Label();
            txtNomEleve = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtPrenomEleve = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            dtpDateNaissance = new DateTimePicker();
            txtNomParent = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtPrenomParent = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtEmailParent = new GestionEcoleLes4Colombes.Control.TextBoxEmail();
            txtTelephoneParent = new GestionEcoleLes4Colombes.Control.TextBoxPhone();
            txtProfessionParent = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtNumeroInscription = new TextBox();
            txtFilter = new TextBox();
            btnFilter = new Button();
            panelHeader = new Panel();
            Homehead = new Label();
            lblMessage = new Label();
            lblHelp = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewElevesParents).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewElevesParents
            // 
            dataGridViewElevesParents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewElevesParents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewElevesParents.Location = new Point(0, 77);
            dataGridViewElevesParents.Name = "dataGridViewElevesParents";
            dataGridViewElevesParents.RowHeadersWidth = 51;
            dataGridViewElevesParents.Size = new Size(1473, 291);
            dataGridViewElevesParents.TabIndex = 0;
            dataGridViewElevesParents.DoubleClick += dataGridViewElevesParents_DoubleClick;
            // 
            // comboBoxNiveau
            // 
            comboBoxNiveau.FormattingEnabled = true;
            comboBoxNiveau.Location = new Point(155, 572);
            comboBoxNiveau.Name = "comboBoxNiveau";
            comboBoxNiveau.Size = new Size(200, 28);
            comboBoxNiveau.TabIndex = 2;
            // 
            // comboBoxAnneeScolaire
            // 
            comboBoxAnneeScolaire.FormattingEnabled = true;
            comboBoxAnneeScolaire.Location = new Point(155, 612);
            comboBoxAnneeScolaire.Name = "comboBoxAnneeScolaire";
            comboBoxAnneeScolaire.Size = new Size(200, 28);
            comboBoxAnneeScolaire.TabIndex = 3;
            // 
            // comboBoxRelation
            // 
            comboBoxRelation.FormattingEnabled = true;
            comboBoxRelation.Items.AddRange(new object[] { "Père", "Mère" });
            comboBoxRelation.Location = new Point(603, 657);
            comboBoxRelation.Name = "comboBoxRelation";
            comboBoxRelation.Size = new Size(200, 28);
            comboBoxRelation.TabIndex = 26;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.DodgerBlue;
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(951, 487);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(100, 43);
            btnAjouter.TabIndex = 4;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.Red;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(951, 613);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(100, 43);
            btnSupprimer.TabIndex = 5;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.Orange;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(951, 552);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(100, 43);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // lblNomEleve
            // 
            lblNomEleve.AutoSize = true;
            lblNomEleve.Location = new Point(5, 455);
            lblNomEleve.Name = "lblNomEleve";
            lblNomEleve.Size = new Size(81, 20);
            lblNomEleve.TabIndex = 9;
            lblNomEleve.Text = "Nom Élève";
            // 
            // lblPrenomEleve
            // 
            lblPrenomEleve.AutoSize = true;
            lblPrenomEleve.Location = new Point(5, 495);
            lblPrenomEleve.Name = "lblPrenomEleve";
            lblPrenomEleve.Size = new Size(99, 20);
            lblPrenomEleve.TabIndex = 10;
            lblPrenomEleve.Text = "Prénom Élève";
            // 
            // lblDateNaissance
            // 
            lblDateNaissance.AutoSize = true;
            lblDateNaissance.Location = new Point(5, 535);
            lblDateNaissance.Name = "lblDateNaissance";
            lblDateNaissance.Size = new Size(132, 20);
            lblDateNaissance.TabIndex = 11;
            lblDateNaissance.Text = "Date de Naissance";
            // 
            // lblNiveau
            // 
            lblNiveau.AutoSize = true;
            lblNiveau.Location = new Point(5, 575);
            lblNiveau.Name = "lblNiveau";
            lblNiveau.Size = new Size(55, 20);
            lblNiveau.TabIndex = 12;
            lblNiveau.Text = "Niveau";
            // 
            // lblAnneeScolaire
            // 
            lblAnneeScolaire.AutoSize = true;
            lblAnneeScolaire.Location = new Point(5, 615);
            lblAnneeScolaire.Name = "lblAnneeScolaire";
            lblAnneeScolaire.Size = new Size(108, 20);
            lblAnneeScolaire.TabIndex = 13;
            lblAnneeScolaire.Text = "Année Scolaire";
            // 
            // lblNomParent
            // 
            lblNomParent.AutoSize = true;
            lblNomParent.Location = new Point(453, 457);
            lblNomParent.Name = "lblNomParent";
            lblNomParent.Size = new Size(87, 20);
            lblNomParent.TabIndex = 14;
            lblNomParent.Text = "Nom Parent";
            // 
            // lblPrenomParent
            // 
            lblPrenomParent.AutoSize = true;
            lblPrenomParent.Location = new Point(453, 497);
            lblPrenomParent.Name = "lblPrenomParent";
            lblPrenomParent.Size = new Size(105, 20);
            lblPrenomParent.TabIndex = 15;
            lblPrenomParent.Text = "Prénom Parent";
            // 
            // lblEmailParent
            // 
            lblEmailParent.AutoSize = true;
            lblEmailParent.Location = new Point(453, 537);
            lblEmailParent.Name = "lblEmailParent";
            lblEmailParent.Size = new Size(46, 20);
            lblEmailParent.TabIndex = 16;
            lblEmailParent.Text = "Email";
            // 
            // lblTelephoneParent
            // 
            lblTelephoneParent.AutoSize = true;
            lblTelephoneParent.Location = new Point(453, 577);
            lblTelephoneParent.Name = "lblTelephoneParent";
            lblTelephoneParent.Size = new Size(78, 20);
            lblTelephoneParent.TabIndex = 17;
            lblTelephoneParent.Text = "Téléphone";
            // 
            // lblProfessionParent
            // 
            lblProfessionParent.AutoSize = true;
            lblProfessionParent.Location = new Point(453, 617);
            lblProfessionParent.Name = "lblProfessionParent";
            lblProfessionParent.Size = new Size(77, 20);
            lblProfessionParent.TabIndex = 18;
            lblProfessionParent.Text = "Profession";
            // 
            // lblRelation
            // 
            lblRelation.AutoSize = true;
            lblRelation.Location = new Point(453, 657);
            lblRelation.Name = "lblRelation";
            lblRelation.Size = new Size(64, 20);
            lblRelation.TabIndex = 27;
            lblRelation.Text = "Relation";
            // 
            // lblNumeroInscription
            // 
            lblNumeroInscription.AutoSize = true;
            lblNumeroInscription.Location = new Point(5, 655);
            lblNumeroInscription.Name = "lblNumeroInscription";
            lblNumeroInscription.Size = new Size(136, 20);
            lblNumeroInscription.TabIndex = 28;
            lblNumeroInscription.Text = "Numéro Inscription";
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(1019, 377);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(151, 20);
            lblFilter.TabIndex = 29;
            lblFilter.Text = "Filtrer par Nom/Code";
            // 
            // txtNomEleve
            // 
            txtNomEleve.Location = new Point(155, 455);
            txtNomEleve.Name = "txtNomEleve";
            txtNomEleve.Size = new Size(200, 27);
            txtNomEleve.TabIndex = 19;
            // 
            // txtPrenomEleve
            // 
            txtPrenomEleve.Location = new Point(155, 495);
            txtPrenomEleve.Name = "txtPrenomEleve";
            txtPrenomEleve.Size = new Size(200, 27);
            txtPrenomEleve.TabIndex = 20;
            // 
            // dtpDateNaissance
            // 
            dtpDateNaissance.Location = new Point(155, 535);
            dtpDateNaissance.Name = "dtpDateNaissance";
            dtpDateNaissance.Size = new Size(200, 27);
            dtpDateNaissance.TabIndex = 21;
            // 
            // txtNomParent
            // 
            txtNomParent.Location = new Point(603, 457);
            txtNomParent.Name = "txtNomParent";
            txtNomParent.Size = new Size(200, 27);
            txtNomParent.TabIndex = 22;
            // 
            // txtPrenomParent
            // 
            txtPrenomParent.Location = new Point(603, 497);
            txtPrenomParent.Name = "txtPrenomParent";
            txtPrenomParent.Size = new Size(200, 27);
            txtPrenomParent.TabIndex = 23;
            // 
            // txtEmailParent
            // 
            txtEmailParent.Location = new Point(603, 537);
            txtEmailParent.Name = "txtEmailParent";
            txtEmailParent.Size = new Size(200, 27);
            txtEmailParent.TabIndex = 24;
            // 
            // txtTelephoneParent
            // 
            txtTelephoneParent.Location = new Point(603, 574);
            txtTelephoneParent.Name = "txtTelephoneParent";
            txtTelephoneParent.Size = new Size(200, 27);
            txtTelephoneParent.TabIndex = 25;
            // 
            // txtProfessionParent
            // 
            txtProfessionParent.Location = new Point(603, 617);
            txtProfessionParent.Name = "txtProfessionParent";
            txtProfessionParent.Size = new Size(200, 27);
            txtProfessionParent.TabIndex = 26;
            // 
            // txtNumeroInscription
            // 
            txtNumeroInscription.Location = new Point(155, 652);
            txtNumeroInscription.Name = "txtNumeroInscription";
            txtNumeroInscription.ReadOnly = true;
            txtNumeroInscription.Size = new Size(200, 27);
            txtNumeroInscription.TabIndex = 27;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(1169, 374);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(200, 27);
            txtFilter.TabIndex = 28;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.Green;
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(1375, 374);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 27);
            btnFilter.TabIndex = 29;
            btnFilter.Text = "Filtrer";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1485, 71);
            panelHeader.TabIndex = 30;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(264, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Inscription Élèves";
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(244, 648);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 20);
            lblMessage.TabIndex = 31;
            // 
            // lblHelp
            // 
            lblHelp.AutoSize = true;
            lblHelp.ForeColor = Color.Red;
            lblHelp.Location = new Point(5, 696);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(308, 20);
            lblHelp.TabIndex = 32;
            lblHelp.Text = "* Double-cliquez sur une ligne pour modifier.";
            // 
            // InscriptionEleves
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1485, 764);
            Controls.Add(lblHelp);
            Controls.Add(lblMessage);
            Controls.Add(panelHeader);
            Controls.Add(btnFilter);
            Controls.Add(txtFilter);
            Controls.Add(txtNumeroInscription);
            Controls.Add(lblFilter);
            Controls.Add(lblNumeroInscription);
            Controls.Add(txtProfessionParent);
            Controls.Add(txtTelephoneParent);
            Controls.Add(txtEmailParent);
            Controls.Add(txtPrenomParent);
            Controls.Add(txtNomParent);
            Controls.Add(dtpDateNaissance);
            Controls.Add(txtPrenomEleve);
            Controls.Add(txtNomEleve);
            Controls.Add(lblRelation);
            Controls.Add(lblProfessionParent);
            Controls.Add(lblTelephoneParent);
            Controls.Add(lblEmailParent);
            Controls.Add(lblPrenomParent);
            Controls.Add(lblNomParent);
            Controls.Add(lblAnneeScolaire);
            Controls.Add(lblNiveau);
            Controls.Add(lblDateNaissance);
            Controls.Add(lblPrenomEleve);
            Controls.Add(lblNomEleve);
            Controls.Add(btnModifier);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(comboBoxRelation);
            Controls.Add(comboBoxAnneeScolaire);
            Controls.Add(comboBoxNiveau);
            Controls.Add(dataGridViewElevesParents);
            Name = "InscriptionEleves";
            Text = "Gestion Élèves et Parents";
            ((System.ComponentModel.ISupportInitialize)dataGridViewElevesParents).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}