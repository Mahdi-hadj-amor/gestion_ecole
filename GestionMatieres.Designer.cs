namespace GestionEcoleLes4Colombes
{
    partial class GestionMatieres
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewMatieres;
        private System.Windows.Forms.Button btnAddMatiere;
        private System.Windows.Forms.Button btnEditMatiere;
        private System.Windows.Forms.Button btnDeleteMatiere;
        private System.Windows.Forms.Label lblMatiereName;
        private System.Windows.Forms.TextBox txtMatiereName;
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
            dataGridViewMatieres = new DataGridView();
            btnAddMatiere = new Button();
            btnEditMatiere = new Button();
            btnDeleteMatiere = new Button();
            lblMatiereName = new Label();
            txtMatiereName = new TextBox();
            panelHeader = new Panel();
            Homehead = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatieres).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewMatieres
            // 
            dataGridViewMatieres.AllowUserToAddRows = false;
            dataGridViewMatieres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewMatieres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatieres.Location = new Point(0, 108);
            dataGridViewMatieres.Name = "dataGridViewMatieres";
            dataGridViewMatieres.RowHeadersWidth = 51;
            dataGridViewMatieres.Size = new Size(1426, 371);
            dataGridViewMatieres.TabIndex = 0;
            dataGridViewMatieres.SelectionChanged += dataGridViewMatieres_SelectionChanged;
            // 
            // btnAddMatiere
            // 
            btnAddMatiere.BackColor = Color.DodgerBlue;
            btnAddMatiere.ForeColor = Color.White;
            btnAddMatiere.Location = new Point(628, 519);
            btnAddMatiere.Name = "btnAddMatiere";
            btnAddMatiere.Size = new Size(150, 50);
            btnAddMatiere.TabIndex = 1;
            btnAddMatiere.Text = "Add Matiere";
            btnAddMatiere.UseVisualStyleBackColor = false;
            btnAddMatiere.Click += btnAddMatiere_Click;
            // 
            // btnEditMatiere
            // 
            btnEditMatiere.BackColor = Color.Orange;
            btnEditMatiere.ForeColor = Color.White;
            btnEditMatiere.Location = new Point(627, 584);
            btnEditMatiere.Name = "btnEditMatiere";
            btnEditMatiere.Size = new Size(150, 50);
            btnEditMatiere.TabIndex = 2;
            btnEditMatiere.Text = "Edit Matiere";
            btnEditMatiere.UseVisualStyleBackColor = false;
            btnEditMatiere.Click += btnEditMatiere_Click;
            // 
            // btnDeleteMatiere
            // 
            btnDeleteMatiere.BackColor = Color.Red;
            btnDeleteMatiere.ForeColor = Color.White;
            btnDeleteMatiere.Location = new Point(627, 652);
            btnDeleteMatiere.Name = "btnDeleteMatiere";
            btnDeleteMatiere.Size = new Size(150, 50);
            btnDeleteMatiere.TabIndex = 3;
            btnDeleteMatiere.Text = "Delete Matiere";
            btnDeleteMatiere.UseVisualStyleBackColor = false;
            btnDeleteMatiere.Click += btnDeleteMatiere_Click;
            // 
            // lblMatiereName
            // 
            lblMatiereName.AutoSize = true;
            lblMatiereName.Location = new Point(178, 598);
            lblMatiereName.Name = "lblMatiereName";
            lblMatiereName.Size = new Size(104, 20);
            lblMatiereName.TabIndex = 4;
            lblMatiereName.Text = "Matiere Name";
            // 
            // txtMatiereName
            // 
            txtMatiereName.Location = new Point(283, 595);
            txtMatiereName.Name = "txtMatiereName";
            txtMatiereName.Size = new Size(200, 27);
            txtMatiereName.TabIndex = 5;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1426, 80);
            panelHeader.TabIndex = 11;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(256, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Gestion Matieres";
            // 
            // GestionMatieres
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1426, 775);
            Controls.Add(panelHeader);
            Controls.Add(txtMatiereName);
            Controls.Add(lblMatiereName);
            Controls.Add(btnDeleteMatiere);
            Controls.Add(btnEditMatiere);
            Controls.Add(btnAddMatiere);
            Controls.Add(dataGridViewMatieres);
            Name = "GestionMatieres";
            Text = "Gestion Matieres";
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatieres).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}