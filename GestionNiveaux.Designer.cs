namespace GestionEcoleLes4Colombes
{
    partial class GestionNiveaux
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewNiveaux;
        private System.Windows.Forms.DataGridView dataGridViewMatieres;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAddMatiere;
        private System.Windows.Forms.Button btnDeleteMatiere;
        private System.Windows.Forms.TextBox txtNomNiveau;
        private Control.HoraireCoursTextBox txtHoraireCours;
        private System.Windows.Forms.ComboBox comboBoxMatieres;
        private System.Windows.Forms.Label lblNomNiveau;
        private System.Windows.Forms.Label lblHoraireCours;
        private System.Windows.Forms.Label lblNomMatiere;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Panel panelMatieres;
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
            dataGridViewNiveaux = new DataGridView();
            dataGridViewMatieres = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnAddMatiere = new Button();
            btnDeleteMatiere = new Button();
            txtNomNiveau = new TextBox();
            comboBoxMatieres = new ComboBox();
            lblNomNiveau = new Label();
            lblHoraireCours = new Label();
            lblNomMatiere = new Label();
            panelForm = new Panel();
            txtHoraireCours = new GestionEcoleLes4Colombes.Control.HoraireCoursTextBox();
            panelButtons = new Panel();
            panelMatieres = new Panel();
            panelHeader = new Panel();
            Homehead = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNiveaux).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatieres).BeginInit();
            panelForm.SuspendLayout();
            panelButtons.SuspendLayout();
            panelMatieres.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewNiveaux
            // 
            dataGridViewNiveaux.AllowUserToAddRows = false;
            dataGridViewNiveaux.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNiveaux.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNiveaux.Location = new Point(0, 98);
            dataGridViewNiveaux.Margin = new Padding(3, 4, 3, 4);
            dataGridViewNiveaux.Name = "dataGridViewNiveaux";
            dataGridViewNiveaux.RowHeadersWidth = 51;
            dataGridViewNiveaux.RowTemplate.Height = 24;
            dataGridViewNiveaux.Size = new Size(1442, 296);
            dataGridViewNiveaux.TabIndex = 0;
            dataGridViewNiveaux.CellClick += dataGridViewNiveaux_CellClick;
            dataGridViewNiveaux.CellDoubleClick += dataGridViewNiveaux_CellDoubleClick;
            // 
            // dataGridViewMatieres
            // 
            dataGridViewMatieres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatieres.Location = new Point(633, 491);
            dataGridViewMatieres.Margin = new Padding(3, 4, 3, 4);
            dataGridViewMatieres.Name = "dataGridViewMatieres";
            dataGridViewMatieres.RowHeadersWidth = 51;
            dataGridViewMatieres.RowTemplate.Height = 24;
            dataGridViewMatieres.Size = new Size(346, 184);
            dataGridViewMatieres.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAdd.Location = new Point(3, 4);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 50);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Ajouter";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Khaki;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnEdit.Location = new Point(109, 4);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 50);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Modifier";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Salmon;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDelete.Location = new Point(215, 4);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 50);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Supprimer";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAddMatiere
            // 
            btnAddMatiere.BackColor = Color.LightGreen;
            btnAddMatiere.FlatStyle = FlatStyle.Flat;
            btnAddMatiere.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnAddMatiere.Location = new Point(3, 4);
            btnAddMatiere.Margin = new Padding(3, 4, 3, 4);
            btnAddMatiere.Name = "btnAddMatiere";
            btnAddMatiere.Size = new Size(100, 50);
            btnAddMatiere.TabIndex = 5;
            btnAddMatiere.Text = "Ajouter";
            btnAddMatiere.UseVisualStyleBackColor = false;
            btnAddMatiere.Click += btnAddMatiere_Click;
            // 
            // btnDeleteMatiere
            // 
            btnDeleteMatiere.BackColor = Color.Salmon;
            btnDeleteMatiere.FlatStyle = FlatStyle.Flat;
            btnDeleteMatiere.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDeleteMatiere.Location = new Point(109, 4);
            btnDeleteMatiere.Margin = new Padding(3, 4, 3, 4);
            btnDeleteMatiere.Name = "btnDeleteMatiere";
            btnDeleteMatiere.Size = new Size(100, 50);
            btnDeleteMatiere.TabIndex = 6;
            btnDeleteMatiere.Text = "Supprimer";
            btnDeleteMatiere.UseVisualStyleBackColor = false;
            btnDeleteMatiere.Click += btnDeleteMatiere_Click;
            // 
            // txtNomNiveau
            // 
            txtNomNiveau.Location = new Point(160, 15);
            txtNomNiveau.Margin = new Padding(3, 4, 3, 4);
            txtNomNiveau.Name = "txtNomNiveau";
            txtNomNiveau.Size = new Size(200, 27);
            txtNomNiveau.TabIndex = 7;
            // 
            // comboBoxMatieres
            // 
            comboBoxMatieres.FormattingEnabled = true;
            comboBoxMatieres.Location = new Point(1165, 514);
            comboBoxMatieres.Margin = new Padding(3, 4, 3, 4);
            comboBoxMatieres.Name = "comboBoxMatieres";
            comboBoxMatieres.Size = new Size(200, 28);
            comboBoxMatieres.TabIndex = 9;
            // 
            // lblNomNiveau
            // 
            lblNomNiveau.AutoSize = true;
            lblNomNiveau.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblNomNiveau.Location = new Point(19, 19);
            lblNomNiveau.Name = "lblNomNiveau";
            lblNomNiveau.Size = new Size(135, 23);
            lblNomNiveau.TabIndex = 10;
            lblNomNiveau.Text = "Nom du Niveau";
            // 
            // lblHoraireCours
            // 
            lblHoraireCours.AutoSize = true;
            lblHoraireCours.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblHoraireCours.Location = new Point(20, 51);
            lblHoraireCours.Name = "lblHoraireCours";
            lblHoraireCours.Size = new Size(145, 23);
            lblHoraireCours.TabIndex = 11;
            lblHoraireCours.Text = "Horaire de Cours";
            // 
            // lblNomMatiere
            // 
            lblNomMatiere.AutoSize = true;
            lblNomMatiere.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblNomMatiere.Location = new Point(999, 518);
            lblNomMatiere.Name = "lblNomMatiere";
            lblNomMatiere.Size = new Size(160, 23);
            lblNomMatiere.TabIndex = 12;
            lblNomMatiere.Text = "Nom de la Matière";
            // 
            // panelForm
            // 
            panelForm.Controls.Add(txtHoraireCours);
            panelForm.Controls.Add(lblNomNiveau);
            panelForm.Controls.Add(lblHoraireCours);
            panelForm.Controls.Add(txtNomNiveau);
            panelForm.Location = new Point(50, 502);
            panelForm.Margin = new Padding(3, 4, 3, 4);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(379, 87);
            panelForm.TabIndex = 13;
            // 
            // txtHoraireCours
            // 
            txtHoraireCours.ForeColor = Color.Black;
            txtHoraireCours.Location = new Point(181, 50);
            txtHoraireCours.Name = "txtHoraireCours";
            txtHoraireCours.Size = new Size(179, 27);
            txtHoraireCours.TabIndex = 17;
            txtHoraireCours.Text = "00:00 -- 00:00";
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnAdd);
            panelButtons.Controls.Add(btnEdit);
            panelButtons.Controls.Add(btnDelete);
            panelButtons.Location = new Point(80, 613);
            panelButtons.Margin = new Padding(3, 4, 3, 4);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(320, 62);
            panelButtons.TabIndex = 14;
            // 
            // panelMatieres
            // 
            panelMatieres.Controls.Add(btnAddMatiere);
            panelMatieres.Controls.Add(btnDeleteMatiere);
            panelMatieres.Location = new Point(1146, 567);
            panelMatieres.Margin = new Padding(3, 4, 3, 4);
            panelMatieres.Name = "panelMatieres";
            panelMatieres.Size = new Size(219, 62);
            panelMatieres.TabIndex = 15;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1442, 80);
            panelHeader.TabIndex = 16;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(249, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Gestion Niveaux";
            // 
            // GestionNiveaux
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1442, 762);
            Controls.Add(panelHeader);
            Controls.Add(comboBoxMatieres);
            Controls.Add(lblNomMatiere);
            Controls.Add(panelMatieres);
            Controls.Add(panelButtons);
            Controls.Add(panelForm);
            Controls.Add(dataGridViewMatieres);
            Controls.Add(dataGridViewNiveaux);
            Margin = new Padding(3, 4, 3, 4);
            Name = "GestionNiveaux";
            Text = "Gestion des Niveaux";
            ((System.ComponentModel.ISupportInitialize)dataGridViewNiveaux).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatieres).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelMatieres.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Control.HoraireCoursTextBox horaireCoursTextBox;
    }
}