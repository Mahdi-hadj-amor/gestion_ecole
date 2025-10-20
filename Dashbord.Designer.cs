using System.Windows.Forms.DataVisualization.Charting;

namespace GestionEcoleLes4Colombes
{
    partial class Dashbord
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelStats;
        private Label lblEleves;
        private Label lblEnseignants;
        private Label lblAbsences;
        private Label lblPaiements;
        private Label lblNiveaux;
        private Label lblClasses;
        private Chart chartNotes;
        private Chart chartClassesParNiveau; // Renommé de chartElevesParNiveau à chartClassesParNiveau
        private Chart chartPayments;
        private Panel panelHeader;
        private Label Homehead;
        private Label lblHeader;
        private Label lblAnneeScolaire;
        private ComboBox comboBoxAnneeScolaire;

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
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();
            Title title1 = new Title();
            ChartArea chartArea2 = new ChartArea();
            Legend legend2 = new Legend();
            Series series2 = new Series();
            Title title2 = new Title();
            ChartArea chartArea3 = new ChartArea();
            Legend legend3 = new Legend();
            Series series3 = new Series();
            Title title3 = new Title();
            panelStats = new Panel();
            lblPaiements = new Label();
            lblAbsences = new Label();
            lblEnseignants = new Label();
            lblEleves = new Label();
            lblNiveaux = new Label();
            lblClasses = new Label();
            chartNotes = new Chart();
            chartClassesParNiveau = new Chart();
            chartPayments = new Chart();
            panelHeader = new Panel();
            Homehead = new Label();
            lblHeader = new Label();
            comboBoxAnneeScolaire = new ComboBox();
            lblAnneeScolaire = new Label();
            panel1 = new Panel();
            panelStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartNotes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartClassesParNiveau).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartPayments).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.White;
            panelStats.Controls.Add(lblPaiements);
            panelStats.Controls.Add(lblAbsences);
            panelStats.Controls.Add(lblEnseignants);
            panelStats.Controls.Add(lblEleves);
            panelStats.Controls.Add(lblNiveaux);
            panelStats.Controls.Add(lblClasses);
            panelStats.Location = new Point(255, 141);
            panelStats.Name = "panelStats";
            panelStats.Size = new Size(1154, 167);
            panelStats.TabIndex = 0;
            // 
            // lblPaiements
            // 
            lblPaiements.BackColor = Color.LightGoldenrodYellow;
            lblPaiements.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaiements.Location = new Point(929, 31);
            lblPaiements.Name = "lblPaiements";
            lblPaiements.Size = new Size(161, 123);
            lblPaiements.TabIndex = 3;
            lblPaiements.Text = "Paiements : 0";
            lblPaiements.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAbsences
            // 
            lblAbsences.BackColor = Color.LightCoral;
            lblAbsences.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAbsences.Location = new Point(428, 31);
            lblAbsences.Name = "lblAbsences";
            lblAbsences.Size = new Size(161, 123);
            lblAbsences.TabIndex = 2;
            lblAbsences.Text = "Absences : 0";
            lblAbsences.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEnseignants
            // 
            lblEnseignants.BackColor = Color.LightGreen;
            lblEnseignants.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEnseignants.Location = new Point(261, 31);
            lblEnseignants.Name = "lblEnseignants";
            lblEnseignants.Size = new Size(161, 123);
            lblEnseignants.TabIndex = 1;
            lblEnseignants.Text = "Enseignants : 0";
            lblEnseignants.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEleves
            // 
            lblEleves.BackColor = Color.LightBlue;
            lblEleves.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEleves.Location = new Point(94, 31);
            lblEleves.Name = "lblEleves";
            lblEleves.Size = new Size(161, 123);
            lblEleves.TabIndex = 0;
            lblEleves.Text = "Élèves : 0";
            lblEleves.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNiveaux
            // 
            lblNiveaux.BackColor = Color.LightPink;
            lblNiveaux.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNiveaux.Location = new Point(595, 31);
            lblNiveaux.Name = "lblNiveaux";
            lblNiveaux.Size = new Size(161, 123);
            lblNiveaux.TabIndex = 4;
            lblNiveaux.Text = "Niveaux : 0";
            lblNiveaux.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblClasses
            // 
            lblClasses.BackColor = Color.LightCyan;
            lblClasses.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblClasses.Location = new Point(762, 31);
            lblClasses.Name = "lblClasses";
            lblClasses.Size = new Size(161, 123);
            lblClasses.TabIndex = 5;
            lblClasses.Text = "Classes : 0";
            lblClasses.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chartNotes
            // 
            chartNotes.BackColor = Color.Transparent;
            chartArea1.Name = "ChartArea1";
            chartNotes.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartNotes.Legends.Add(legend1);
            chartNotes.Location = new Point(255, 314);
            chartNotes.Name = "chartNotes";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Notes";
            chartNotes.Series.Add(series1);
            chartNotes.Size = new Size(561, 300);
            chartNotes.TabIndex = 5;
            chartNotes.Text = "chartNotes";
            title1.Name = "Title1";
            title1.Text = "Élèves par Note (Supérieure ou Inférieure à 10)";
            chartNotes.Titles.Add(title1);
            // 
            // chartClassesParNiveau
            // 
            chartClassesParNiveau.BackColor = Color.Transparent;
            chartArea2.Name = "ChartArea2";
            chartClassesParNiveau.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend2";
            chartClassesParNiveau.Legends.Add(legend2);
            chartClassesParNiveau.Location = new Point(831, 314);
            chartClassesParNiveau.Name = "chartClassesParNiveau";
            series2.ChartArea = "ChartArea2";
            series2.Legend = "Legend2";
            series2.Name = "Classes";
            chartClassesParNiveau.Series.Add(series2);
            chartClassesParNiveau.Size = new Size(578, 300);
            chartClassesParNiveau.TabIndex = 6;
            chartClassesParNiveau.Text = "chartClassesParNiveau";
            title2.Name = "Title2";
            title2.Text = "Classes par Niveau";
            chartClassesParNiveau.Titles.Add(title2);
            // 
            // chartPayments
            // 
            chartPayments.BackColor = Color.Transparent;
            chartArea3.Name = "ChartArea3";
            chartPayments.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend3";
            chartPayments.Legends.Add(legend3);
            chartPayments.Location = new Point(317, 620);
            chartPayments.Name = "chartPayments";
            series3.ChartArea = "ChartArea3";
            series3.Legend = "Legend3";
            series3.Name = "Paiements";
            chartPayments.Series.Add(series3);
            chartPayments.Size = new Size(1028, 334);
            chartPayments.TabIndex = 7;
            chartPayments.Text = "chartPayments";
            title3.Name = "Title3";
            title3.Text = "Statut des Paiements (Payé vs En retard)";
            chartPayments.Titles.Add(title3);
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1438, 80);
            panelHeader.TabIndex = 8;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(183, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Statistiques";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(427, 19);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(398, 41);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "GestionEcoleLes4Colombes";
            // 
            // comboBoxAnneeScolaire
            // 
            comboBoxAnneeScolaire.FormattingEnabled = true;
            comboBoxAnneeScolaire.Location = new Point(0, 209);
            comboBoxAnneeScolaire.Name = "comboBoxAnneeScolaire";
            comboBoxAnneeScolaire.Size = new Size(164, 28);
            comboBoxAnneeScolaire.TabIndex = 3;
            comboBoxAnneeScolaire.SelectedIndexChanged += comboBoxAnneeScolaire_SelectedIndexChanged;
            // 
            // lblAnneeScolaire
            // 
            lblAnneeScolaire.AutoSize = true;
            lblAnneeScolaire.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAnneeScolaire.ForeColor = Color.SlateBlue;
            lblAnneeScolaire.Location = new Point(0, 162);
            lblAnneeScolaire.Name = "lblAnneeScolaire";
            lblAnneeScolaire.Size = new Size(164, 28);
            lblAnneeScolaire.TabIndex = 2;
            lblAnneeScolaire.Text = "Filter Par Année";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Location = new Point(170, 141);
            panel1.Name = "panel1";
            panel1.Size = new Size(10, 813);
            panel1.TabIndex = 9;
            // 
            // Dashbord
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1438, 950);
            Controls.Add(panel1);
            Controls.Add(comboBoxAnneeScolaire);
            Controls.Add(panelHeader);
            Controls.Add(lblAnneeScolaire);
            Controls.Add(chartPayments);
            Controls.Add(chartClassesParNiveau);
            Controls.Add(chartNotes);
            Controls.Add(panelStats);
            Name = "Dashbord";
            Text = "Tableau de bord";
            Load += Dashbord_Load;
            panelStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartNotes).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartClassesParNiveau).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartPayments).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel panel1;
    }
}