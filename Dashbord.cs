using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class Dashbord : Form
    {
        private Outil outil = new Outil();

        public Dashbord()
        {
            InitializeComponent();
        }

        private void Dashbord_Load(object sender, EventArgs e)
        {
            chargerAnneesScolaires();
            chargerStatsBasiques();
            chargerDonneesGraphiques();
        }

        private void chargerAnneesScolaires()
        {
            string requete = "SELECT IDAnneeScolaire, NomAnneeScolaire FROM AnneeScolaire";

            try
            {
                DataTable table = outil.GetDataTable(requete);

                comboBoxAnneeScolaire.DataSource = table;
                comboBoxAnneeScolaire.DisplayMember = "NomAnneeScolaire";
                comboBoxAnneeScolaire.ValueMember = "IDAnneeScolaire";
                comboBoxAnneeScolaire.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des années scolaires : " + ex.Message, "Erreur");
            }
        }

        private void comboBoxAnneeScolaire_SelectedIndexChanged(object sender, EventArgs e)
        {
            chargerStatsBasiques();
            chargerDonneesGraphiques();
        }

        private void chargerStatsBasiques()
        {
            try
            {
                int? idAnneeScolaire = null;
                if (comboBoxAnneeScolaire.SelectedValue != null &&
                    int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int id))
                {
                    idAnneeScolaire = id;
                }

                string requeteEleves = "SELECT COUNT(*) FROM Eleve e";
                if (idAnneeScolaire.HasValue)
                {
                    requeteEleves += " JOIN AffectationEleve ae ON e.IDEleve = ae.IDEleve WHERE ae.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatEleves = outil.Selection(requeteEleves) ?? "0";
                lblEleves.Text = "Élèves : " + resultatEleves;

                string requeteEnseignants = "SELECT COUNT(DISTINCT e.IDUtilisateur) FROM Enseignant e";
                if (idAnneeScolaire.HasValue)
                {
                    requeteEnseignants += " JOIN AffectationEnseignants ae ON e.IDUtilisateur = ae.IDUtilisateur WHERE ae.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatEnseignants = outil.Selection(requeteEnseignants) ?? "0";
                lblEnseignants.Text = "Enseignants : " + resultatEnseignants;

                string requeteAbsences = "SELECT COUNT(*) FROM Absence a";
                if (idAnneeScolaire.HasValue)
                {
                    requeteAbsences += " JOIN AffectationEleve ae ON a.IDEleve = ae.IDEleve WHERE ae.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatAbsences = outil.Selection(requeteAbsences) ?? "0";
                lblAbsences.Text = "Absences : " + resultatAbsences;

                string requeteNiveaux = "SELECT COUNT(*) FROM Niveau";
                string resultatNiveaux = outil.Selection(requeteNiveaux) ?? "0";
                lblNiveaux.Text = "Niveaux : " + resultatNiveaux;

                string requeteClasses = "SELECT COUNT(*) FROM Classe c";
                if (idAnneeScolaire.HasValue)
                {
                    requeteClasses += " JOIN AffectationEleve ae ON c.IDClasse = ae.IDClasse WHERE ae.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatClasses = outil.Selection(requeteClasses) ?? "0";
                lblClasses.Text = "Classes : " + resultatClasses;

                string requetePaiements = "SELECT SUM(Montant) FROM Paiement WHERE Statut = 'Payé'";
                if (idAnneeScolaire.HasValue)
                {
                    requetePaiements += " AND IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatPaiements = outil.Selection(requetePaiements) ?? "0";
                decimal total = string.IsNullOrEmpty(resultatPaiements) ? 0 : Convert.ToDecimal(resultatPaiements);
                lblPaiements.Text = $"Paiements : {total:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des statistiques : " + ex.Message, "Erreur");
            }
        }

        private void chargerDonneesGraphiques()
        {
            try
            {
                int? idAnneeScolaire = null;
                if (comboBoxAnneeScolaire.SelectedValue != null &&
                    int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int id))
                {
                    idAnneeScolaire = id;
                }

                // Graphique 1 : Élèves avec notes supérieures ou inférieures à 10
                chartNotes.Series["Notes"].Points.Clear();

                // Compte les élèves avec note <= 10
                string requeteNotesInf10 = "SELECT COUNT(DISTINCT n.IDEleve) AS Nombre FROM Note n WHERE n.ValeurNote <= 10";
                if (idAnneeScolaire.HasValue)
                {
                    requeteNotesInf10 += " AND n.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatInf10 = outil.Selection(requeteNotesInf10) ?? "0";
                int nombreInf10 = Convert.ToInt32(resultatInf10);

                // Compte les élèves avec note > 10
                string requeteNotesSup10 = "SELECT COUNT(DISTINCT n.IDEleve) AS Nombre FROM Note n WHERE n.ValeurNote > 10";
                if (idAnneeScolaire.HasValue)
                {
                    requeteNotesSup10 += " AND n.IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatSup10 = outil.Selection(requeteNotesSup10) ?? "0";
                int nombreSup10 = Convert.ToInt32(resultatSup10);

                chartNotes.Series["Notes"].ChartType = SeriesChartType.Line;
                chartNotes.ChartAreas[0].AxisX.Title = "Notes";
                chartNotes.ChartAreas[0].AxisY.Title = "Nombre d'élèves";

                chartNotes.Series["Notes"].Points.AddXY("Inférieure ou égale à 10", nombreInf10);
                chartNotes.Series["Notes"].Points.AddXY("Supérieure à 10", nombreSup10);

                // Graphique 2 : Classes par niveau
                chartClassesParNiveau.Series.Clear();
                chartClassesParNiveau.Series.Add("Classes");
                chartClassesParNiveau.Series["Classes"].ChartType = SeriesChartType.Pie;

                string requeteClasses = @"
                    SELECT Niveau.NomNiveau, COUNT(Classe.IDClasse) AS Nombre
                    FROM Niveau
                    LEFT JOIN Classe ON Niveau.IDNiveau = Classe.IDNiveau
                    GROUP BY Niveau.NomNiveau";

                DataTable tableClasses = outil.GetDataTable(requeteClasses);

                foreach (DataRow ligne in tableClasses.Rows)
                {
                    chartClassesParNiveau.Series["Classes"].Points.AddXY(
                        ligne["NomNiveau"].ToString(),
                        Convert.ToInt32(ligne["Nombre"])
                    );
                }

                // Graphique 3 : Statut des paiements (Payé vs En retard)
                chartPayments.Series.Clear();
                chartPayments.Series.Add("Paiements");
                chartPayments.Series["Paiements"].ChartType = SeriesChartType.Pie;

                // Compte les paiements avec statut "Payé"
                string requetePaye = "SELECT COUNT(*) AS Nombre FROM Paiement WHERE Statut = 'Payé'";
                if (idAnneeScolaire.HasValue)
                {
                    requetePaye += " AND IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatPaye = outil.Selection(requetePaye) ?? "0";
                int nombrePaye = Convert.ToInt32(resultatPaye);

                // Compte les paiements avec statut "En retard"
                string requeteEnRetard = "SELECT COUNT(*) AS Nombre FROM Paiement WHERE Statut = 'En retard'";
                if (idAnneeScolaire.HasValue)
                {
                    requeteEnRetard += " AND IDAnneeScolaire = " + idAnneeScolaire.Value;
                }
                string resultatEnRetard = outil.Selection(requeteEnRetard) ?? "0";
                int nombreEnRetard = Convert.ToInt32(resultatEnRetard);

                chartPayments.Series["Paiements"].Points.AddXY("Payé", nombrePaye);
                chartPayments.Series["Paiements"].Points.AddXY("En retard", nombreEnRetard);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des graphiques : " + ex.Message, "Erreur");
            }
        }
    }
}