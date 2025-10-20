namespace GestionEcoleLes4Colombes
{
    partial class GestionClasses
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewClasses;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label Homehead;
        private System.Windows.Forms.Label labelNiveau;
        private System.Windows.Forms.ComboBox comboBoxNiveau;
        private System.Windows.Forms.Label labelNomClasse;
        private System.Windows.Forms.TextBox textBoxNomClasse;
        private System.Windows.Forms.Label labelCapacite;
        private System.Windows.Forms.DomainUpDown domainUpDownCapacite;
        private System.Windows.Forms.Button buttonAjouter;
        private System.Windows.Forms.Button buttonModifier;
        private System.Windows.Forms.Button buttonSupprimer;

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
            dataGridViewClasses = new DataGridView();
            panelHeader = new Panel();
            Homehead = new Label();
            labelNiveau = new Label();
            comboBoxNiveau = new ComboBox();
            labelNomClasse = new Label();
            textBoxNomClasse = new TextBox();
            labelCapacite = new Label();
            domainUpDownCapacite = new DomainUpDown();
            buttonAjouter = new Button();
            buttonModifier = new Button();
            buttonSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewClasses).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewClasses
            // 
            dataGridViewClasses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewClasses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewClasses.Location = new Point(0, 101);
            dataGridViewClasses.Name = "dataGridViewClasses";
            dataGridViewClasses.RowHeadersWidth = 51;
            dataGridViewClasses.Size = new Size(1416, 322);
            dataGridViewClasses.TabIndex = 0;
            dataGridViewClasses.CellContentClick += dataGridViewClasses_CellContentClick;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1428, 80);
            panelHeader.TabIndex = 10;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(219, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Gestion Classe";
            // 
            // labelNiveau
            // 
            labelNiveau.AutoSize = true;
            labelNiveau.Font = new Font("Microsoft Tai Le", 10.8F);
            labelNiveau.Location = new Point(49, 582);
            labelNiveau.Name = "labelNiveau";
            labelNiveau.Size = new Size(64, 23);
            labelNiveau.TabIndex = 3;
            labelNiveau.Text = "Niveau";
            // 
            // comboBoxNiveau
            // 
            comboBoxNiveau.FormattingEnabled = true;
            comboBoxNiveau.Location = new Point(236, 576);
            comboBoxNiveau.Name = "comboBoxNiveau";
            comboBoxNiveau.Size = new Size(147, 28);
            comboBoxNiveau.TabIndex = 2;
            // 
            // labelNomClasse
            // 
            labelNomClasse.AutoSize = true;
            labelNomClasse.Font = new Font("Microsoft Tai Le", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNomClasse.Location = new Point(49, 517);
            labelNomClasse.Name = "labelNomClasse";
            labelNomClasse.Size = new Size(126, 23);
            labelNomClasse.TabIndex = 5;
            labelNomClasse.Text = "Nom de classe";
            // 
            // textBoxNomClasse
            // 
            textBoxNomClasse.Location = new Point(236, 517);
            textBoxNomClasse.Multiline = true;
            textBoxNomClasse.Name = "textBoxNomClasse";
            textBoxNomClasse.Size = new Size(234, 32);
            textBoxNomClasse.TabIndex = 4;
            // 
            // labelCapacite
            // 
            labelCapacite.AutoSize = true;
            labelCapacite.Font = new Font("Microsoft Tai Le", 10.8F);
            labelCapacite.Location = new Point(49, 644);
            labelCapacite.Name = "labelCapacite";
            labelCapacite.Size = new Size(77, 23);
            labelCapacite.TabIndex = 8;
            labelCapacite.Text = "Capacité";
            // 
            // domainUpDownCapacite
            // 
            domainUpDownCapacite.Location = new Point(236, 649);
            domainUpDownCapacite.Name = "domainUpDownCapacite";
            domainUpDownCapacite.Size = new Size(120, 27);
            domainUpDownCapacite.TabIndex = 7;
            // 
            // buttonAjouter
            // 
            buttonAjouter.BackColor = Color.LightGreen;
            buttonAjouter.Font = new Font("Microsoft Tai Le", 10.8F);
            buttonAjouter.Location = new Point(760, 517);
            buttonAjouter.Name = "buttonAjouter";
            buttonAjouter.Size = new Size(154, 43);
            buttonAjouter.TabIndex = 6;
            buttonAjouter.Text = "Ajouter";
            buttonAjouter.UseVisualStyleBackColor = false;
            buttonAjouter.Click += buttonAjouter_Click;
            // 
            // buttonModifier
            // 
            buttonModifier.BackColor = Color.Khaki;
            buttonModifier.Font = new Font("Microsoft Tai Le", 10.8F);
            buttonModifier.Location = new Point(760, 584);
            buttonModifier.Name = "buttonModifier";
            buttonModifier.Size = new Size(154, 43);
            buttonModifier.TabIndex = 9;
            buttonModifier.Text = "Modifier";
            buttonModifier.UseVisualStyleBackColor = false;
            buttonModifier.Click += buttonModifier_Click;
            // 
            // buttonSupprimer
            // 
            buttonSupprimer.BackColor = Color.Salmon;
            buttonSupprimer.Font = new Font("Microsoft Tai Le", 10.8F);
            buttonSupprimer.Location = new Point(760, 646);
            buttonSupprimer.Name = "buttonSupprimer";
            buttonSupprimer.Size = new Size(154, 43);
            buttonSupprimer.TabIndex = 10;
            buttonSupprimer.Text = "Supprimer";
            buttonSupprimer.UseVisualStyleBackColor = false;
            buttonSupprimer.Click += buttonSupprimer_Click;
            // 
            // GestionClasses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1428, 760);
            Controls.Add(buttonSupprimer);
            Controls.Add(buttonModifier);
            Controls.Add(labelCapacite);
            Controls.Add(domainUpDownCapacite);
            Controls.Add(buttonAjouter);
            Controls.Add(labelNomClasse);
            Controls.Add(textBoxNomClasse);
            Controls.Add(labelNiveau);
            Controls.Add(comboBoxNiveau);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewClasses);
            Name = "GestionClasses";
            Text = "Gestion Classes";
            Load += GestionClasses_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewClasses).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}