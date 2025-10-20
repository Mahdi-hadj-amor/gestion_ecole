namespace GestionEcoleLes4Colombes
{
    partial class GestionUtilisateurs
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewUtilisateurs;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private Control.TextBoxAlphabetique txtNom;
        private Control.TextBoxAlphabetique txtPrenom;
        private Control.TextBoxEmail txtEmail;
        private Control.TextBoxAlphanumerique txtMotDePasse;
        private System.Windows.Forms.ComboBox comboBoxSpecialite; // Changed from TextBoxAlphabetique to ComboBox
        private System.Windows.Forms.ComboBox comboBoxRole;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.Label lblSpecialite;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label Homehead;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label lblSearchName;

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
            dataGridViewUtilisateurs = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            txtNom = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtPrenom = new GestionEcoleLes4Colombes.Control.TextBoxAlphabetique();
            txtEmail = new GestionEcoleLes4Colombes.Control.TextBoxEmail();
            txtMotDePasse = new GestionEcoleLes4Colombes.Control.TextBoxAlphanumerique();
            comboBoxSpecialite = new ComboBox();
            comboBoxRole = new ComboBox();
            lblNom = new Label();
            lblPrenom = new Label();
            lblEmail = new Label();
            lblMotDePasse = new Label();
            lblSpecialite = new Label();
            lblRole = new Label();
            panelForm = new Panel();
            label2 = new Label();
            panelHeader = new Panel();
            Homehead = new Label();
            txtSearchName = new TextBox();
            lblSearchName = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUtilisateurs).BeginInit();
            panelForm.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewUtilisateurs
            // 
            dataGridViewUtilisateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUtilisateurs.Location = new Point(48, 99);
            dataGridViewUtilisateurs.Margin = new Padding(3, 4, 3, 4);
            dataGridViewUtilisateurs.Name = "dataGridViewUtilisateurs";
            dataGridViewUtilisateurs.RowHeadersWidth = 51;
            dataGridViewUtilisateurs.RowTemplate.Height = 24;
            dataGridViewUtilisateurs.Size = new Size(1407, 328);
            dataGridViewUtilisateurs.TabIndex = 0;
            dataGridViewUtilisateurs.CellDoubleClick += dataGridViewUtilisateurs_CellDoubleClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdd.Location = new Point(685, 505);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 50);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Ajouter";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Khaki;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEdit.Location = new Point(685, 571);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 50);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Modifier";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Salmon;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDelete.Location = new Point(685, 641);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 50);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Supprimer";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(150, 12);
            txtNom.Margin = new Padding(3, 4, 3, 4);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(200, 27);
            txtNom.TabIndex = 4;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(150, 48);
            txtPrenom.Margin = new Padding(3, 4, 3, 4);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(200, 27);
            txtPrenom.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 82);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.TabIndex = 6;
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.Location = new Point(150, 118);
            txtMotDePasse.Margin = new Padding(3, 4, 3, 4);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.Size = new Size(200, 27);
            txtMotDePasse.TabIndex = 7;
            // 
            // comboBoxSpecialite
            // 
            comboBoxSpecialite.FormattingEnabled = true;
            comboBoxSpecialite.Items.AddRange(new object[] { "Mathématiques", "Français", "Sciences", "Histoire", "Informatique", "Anglais", "Arabic", "Islamic" });
            comboBoxSpecialite.Location = new Point(150, 198);
            comboBoxSpecialite.Margin = new Padding(3, 4, 3, 4);
            comboBoxSpecialite.Name = "comboBoxSpecialite";
            comboBoxSpecialite.Size = new Size(200, 28);
            comboBoxSpecialite.TabIndex = 8;
            // 
            // comboBoxRole
            // 
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Items.AddRange(new object[] { "Admin", "Enseignant", "GestionPaiement", "GestionAbsent", "Secritaire" });
            comboBoxRole.Location = new Point(150, 157);
            comboBoxRole.Margin = new Padding(3, 4, 3, 4);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(200, 28);
            comboBoxRole.TabIndex = 9;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblNom.Location = new Point(10, 12);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(49, 23);
            lblNom.TabIndex = 10;
            lblNom.Text = "Nom";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblPrenom.Location = new Point(10, 48);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(72, 23);
            lblPrenom.TabIndex = 11;
            lblPrenom.Text = "Prénom";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblEmail.Location = new Point(10, 82);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 12;
            lblEmail.Text = "Email";
            // 
            // lblMotDePasse
            // 
            lblMotDePasse.AutoSize = true;
            lblMotDePasse.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblMotDePasse.Location = new Point(10, 118);
            lblMotDePasse.Name = "lblMotDePasse";
            lblMotDePasse.Size = new Size(115, 23);
            lblMotDePasse.TabIndex = 13;
            lblMotDePasse.Text = "Mot de Passe";
            // 
            // lblSpecialite
            // 
            lblSpecialite.AutoSize = true;
            lblSpecialite.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblSpecialite.Location = new Point(10, 198);
            lblSpecialite.Name = "lblSpecialite";
            lblSpecialite.Size = new Size(88, 23);
            lblSpecialite.TabIndex = 14;
            lblSpecialite.Text = "Spécialité";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblRole.Location = new Point(10, 157);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(45, 23);
            lblRole.TabIndex = 15;
            lblRole.Text = "Rôle";
            // 
            // panelForm
            // 
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(lblNom);
            panelForm.Controls.Add(lblRole);
            panelForm.Controls.Add(txtNom);
            panelForm.Controls.Add(txtPrenom);
            panelForm.Controls.Add(lblMotDePasse);
            panelForm.Controls.Add(lblSpecialite);
            panelForm.Controls.Add(txtEmail);
            panelForm.Controls.Add(lblEmail);
            panelForm.Controls.Add(txtMotDePasse);
            panelForm.Controls.Add(lblPrenom);
            panelForm.Controls.Add(comboBoxRole);
            panelForm.Controls.Add(comboBoxSpecialite);
            panelForm.Location = new Point(48, 454);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(360, 238);
            panelForm.TabIndex = 16;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Red;
            label2.Location = new Point(129, 201);
            label2.Name = "label2";
            label2.Size = new Size(15, 20);
            label2.TabIndex = 28;
            label2.Text = "*";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1455, 80);
            panelHeader.TabIndex = 17;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(281, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Gestion Utilisateur";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(1251, 431);
            txtSearchName.Margin = new Padding(3, 4, 3, 4);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(200, 27);
            txtSearchName.TabIndex = 18;
            txtSearchName.TextChanged += txtSearchName_TextChanged;
            // 
            // lblSearchName
            // 
            lblSearchName.AutoSize = true;
            lblSearchName.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblSearchName.Location = new Point(1103, 431);
            lblSearchName.Name = "lblSearchName";
            lblSearchName.Size = new Size(142, 23);
            lblSearchName.TabIndex = 19;
            lblSearchName.Text = "Rechercher Nom";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(48, 725);
            label1.Name = "label1";
            label1.Size = new Size(421, 20);
            label1.TabIndex = 27;
            label1.Text = "* Le champ Spécialité ne sera accessible que pour l'Enseignant";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Red;
            label3.Location = new Point(48, 761);
            label3.Name = "label3";
            label3.Size = new Size(308, 20);
            label3.TabIndex = 28;
            label3.Text = "* Double-cliquez sur une ligne pour modifier.";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Red;
            label4.Location = new Point(664, 587);
            label4.Name = "label4";
            label4.Size = new Size(15, 20);
            label4.TabIndex = 29;
            label4.Text = "*";
            // 
            // GestionUtilisateurs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1455, 815);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(lblSearchName);
            Controls.Add(txtSearchName);
            Controls.Add(panelHeader);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(panelForm);
            Controls.Add(dataGridViewUtilisateurs);
            Margin = new Padding(3, 4, 3, 4);
            Name = "GestionUtilisateurs";
            Text = "Gestion des Utilisateurs";
            ((System.ComponentModel.ISupportInitialize)dataGridViewUtilisateurs).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}