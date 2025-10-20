using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionAbsences : Form
    {

        private string utilisateurActuel;
        private Outil outil = new Outil();


        public GestionAbsences(string utilisateur)
        {
            InitializeComponent();
            utilisateurActuel = utilisateur;
        }

        private void GestionAbsences_Load(object sender, EventArgs e)
        {

            chargerAnneesScolaires();
            chargerNiveaux();

            comboBoxAnneeScolaire.SelectedIndex = -1;
            comboBoxNiveaux.SelectedIndex = -1;
            comboBoxClasses.SelectedIndex = -1;
            comboBoxEleves.SelectedIndex = -1;
            dateTimePickerAbsence.Value = DateTime.Today;
            txtReason.Text = "";
        }

        private void chargerAnneesScolaires()
        {
            try
            {

                string requete = "SELECT IDAnneeScolaire, NomAnneeScolaire FROM AnneeScolaire";
                DataTable table = outil.GetDataTable(requete);


                comboBoxAnneeScolaire.DataSource = table;
                comboBoxAnneeScolaire.DisplayMember = "NomAnneeScolaire";
                comboBoxAnneeScolaire.ValueMember = "IDAnneeScolaire";
            }
            catch
            {

                MessageBox.Show("Erreur lors du chargement des années scolaires.", "Erreur");
            }
        }


        private void chargerNiveaux()
        {
            try
            {
 
                string requete = "SELECT IDNiveau, NomNiveau FROM Niveau";
                DataTable table = outil.GetDataTable(requete);

                comboBoxNiveaux.DataSource = table;
                comboBoxNiveaux.DisplayMember = "NomNiveau";
                comboBoxNiveaux.ValueMember = "IDNiveau";
            }
            catch
            {
                MessageBox.Show("Erreur lors du chargement des niveaux.", "Erreur");
            }
        }


        private void chargerClasses(int idNiveau)
        {
            try
            {

                string requete = "SELECT IDClasse, NomClasse FROM Classe WHERE IDNiveau = " + idNiveau;

                DataTable table = outil.GetDataTable(requete);


                comboBoxClasses.DataSource = table;
                comboBoxClasses.DisplayMember = "NomClasse";
                comboBoxClasses.ValueMember = "IDClasse";
            }
            catch
            {

                MessageBox.Show("Erreur lors du chargement des classes.", "Erreur");
            }
        }


        private void chargerEleves(int idClasse, int idAnneeScolaire)
        {
            try
            {

                string requete = "SELECT e.IDEleve, e.Nom " +
                                 "FROM Eleve e " +
                                 "JOIN AffectationEleve ae ON e.IDEleve = ae.IDEleve " +
                                 "WHERE ae.IDClasse = " + idClasse + " AND ae.IDAnneeScolaire = " + idAnneeScolaire;

                DataTable table = outil.GetDataTable(requete);


                comboBoxEleves.DataSource = table;
                comboBoxEleves.DisplayMember = "Nom";
                comboBoxEleves.ValueMember = "IDEleve";
            }
            catch
            {

                MessageBox.Show("Erreur lors du chargement des élèves.", "Erreur");
            }
        }


        private void chargerAbsences(int idClasse, int idAnneeScolaire)
        {
            try
            {

                string requete = "SELECT a.IDAbsence, e.Nom, a.DateAbsence, a.Reason, a.CreerPar, a.DateCreation, a.ModifierPar, a.DateModification " +
                                 "FROM Absence a " +
                                 "JOIN Eleve e ON a.IDEleve = e.IDEleve " +
                                 "JOIN AffectationEleve ae ON e.IDEleve = ae.IDEleve " +
                                 "WHERE ae.IDClasse = " + idClasse + " AND a.IDAnneeScolaire = " + idAnneeScolaire;

                DataTable table = outil.GetDataTable(requete);


                dataGridViewAbsences.DataSource = table;
                dataGridViewAbsences.Columns["IDAbsence"].HeaderText = "ID Absence";
                dataGridViewAbsences.Columns["Nom"].HeaderText = "Nom Élève";
                dataGridViewAbsences.Columns["DateAbsence"].HeaderText = "Date Absence";
                dataGridViewAbsences.Columns["Reason"].HeaderText = "Raison";
                dataGridViewAbsences.Columns["CreerPar"].HeaderText = "Créé Par";
                dataGridViewAbsences.Columns["DateCreation"].HeaderText = "Date Création";
                dataGridViewAbsences.Columns["ModifierPar"].HeaderText = "Modifié Par";
                dataGridViewAbsences.Columns["DateModification"].HeaderText = "Date Modification";
            }
            catch
            {

                MessageBox.Show("Erreur lors du chargement des absences.", "Erreur");
            }
        }


        private void comboBoxAnneeScolaire_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBoxAnneeScolaire.SelectedIndex != -1 && comboBoxAnneeScolaire.SelectedValue != null)
            {

                int idAnneeScolaire = Convert.ToInt32(((DataRowView)comboBoxAnneeScolaire.SelectedItem)["IDAnneeScolaire"]);

                if (comboBoxNiveaux.SelectedIndex != -1 && comboBoxNiveaux.SelectedValue != null)
                {
                    int idNiveau = Convert.ToInt32(((DataRowView)comboBoxNiveaux.SelectedItem)["IDNiveau"]);
                    chargerClasses(idNiveau);
                }
            }
            else
            {
                comboBoxClasses.DataSource = null;
                comboBoxEleves.DataSource = null;
                dataGridViewAbsences.DataSource = null;
            }
        }


        private void comboBoxNiveaux_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBoxNiveaux.SelectedIndex != -1 && comboBoxNiveaux.SelectedValue != null)
            {

                int idNiveau = Convert.ToInt32(((DataRowView)comboBoxNiveaux.SelectedItem)["IDNiveau"]);
                chargerClasses(idNiveau);
            }
            else
            {

                comboBoxClasses.DataSource = null;
                comboBoxEleves.DataSource = null;
                dataGridViewAbsences.DataSource = null;
            }
        }


        private void comboBoxClasses_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBoxClasses.SelectedIndex != -1 && comboBoxClasses.SelectedValue != null &&
                comboBoxAnneeScolaire.SelectedIndex != -1 && comboBoxAnneeScolaire.SelectedValue != null)
            {

                int idClasse = Convert.ToInt32(((DataRowView)comboBoxClasses.SelectedItem)["IDClasse"]);

                int idAnneeScolaire = Convert.ToInt32(((DataRowView)comboBoxAnneeScolaire.SelectedItem)["IDAnneeScolaire"]);
                chargerEleves(idClasse, idAnneeScolaire);
                chargerAbsences(idClasse, idAnneeScolaire);
            }
            else
            {

                comboBoxEleves.DataSource = null;
                dataGridViewAbsences.DataSource = null;
            }
        }


        private bool absenceExiste(int idEleve, DateTime dateAbsence, int idAnneeScolaire)
        {
            try
            {
                string requete = "SELECT COUNT(*) FROM Absence WHERE IDEleve = " + idEleve + " AND DateAbsence = '" + dateAbsence.ToString("yyyy-MM-dd") + "' AND IDAnneeScolaire = " + idAnneeScolaire;


                return outil.RequttedeRecherche(requete);
            }
            catch
            {
                MessageBox.Show("Erreur lors de la vérification des absences.", "Erreur");
                return false;
            }
        }

        private bool verifierChamps()
        {
            if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner une année scolaire.", "Erreur");
                return false;
            }
            if (comboBoxNiveaux.SelectedIndex == -1 || comboBoxNiveaux.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un niveau.", "Erreur");
                return false;
            }
            if (comboBoxClasses.SelectedIndex == -1 || comboBoxClasses.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner une classe.", "Erreur");
                return false;
            }
            if (comboBoxEleves.SelectedIndex == -1 || comboBoxEleves.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un élève.", "Erreur");
                return false;
            }

            if (dateTimePickerAbsence.Value > DateTime.Today)
            {
                MessageBox.Show("La date d'absence ne peut pas être dans le futur.", "Erreur");
                return false;
            }

            if (txtReason.Text == "")
            {
                MessageBox.Show("Veuillez entrer une raison pour l'absence.", "Erreur");
                return false;
            }
            return true;
        }


        private void viderChamps()
        {

            dateTimePickerAbsence.Value = DateTime.Today;

            txtReason.Text = "";

            dataGridViewAbsences.ClearSelection();
        }


        private void btnAddAbsence_Click(object sender, EventArgs e)
        {

            if (!verifierChamps()) return;


            int idEleve = Convert.ToInt32(((DataRowView)comboBoxEleves.SelectedItem)["IDEleve"]);
            int idAnneeScolaire = Convert.ToInt32(((DataRowView)comboBoxAnneeScolaire.SelectedItem)["IDAnneeScolaire"]);
            DateTime dateAbsence = dateTimePickerAbsence.Value;
            string raison = txtReason.Text;


            if (absenceExiste(idEleve, dateAbsence, idAnneeScolaire))
            {
                MessageBox.Show("Une absence existe déjà pour cet élève à cette date dans cette année scolaire.", "Erreur");
                return;
            }

            try
            {

                string requete = "INSERT INTO Absence (IDEleve, IDAnneeScolaire, DateAbsence, Reason, CreerPar, DateCreation) " +
                                 "VALUES (" + idEleve + ", " + idAnneeScolaire + ", '" + dateAbsence.ToString("yyyy-MM-dd") + "', '" + raison + "', '" + utilisateurActuel + "', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "')";

                outil.RequtteMiseAjour(requete);


                MessageBox.Show("Absence ajoutée avec succès!", "Succès");


                int idClasse = Convert.ToInt32(((DataRowView)comboBoxClasses.SelectedItem)["IDClasse"]);
                chargerAbsences(idClasse, idAnneeScolaire);

                viderChamps();
            }
            catch
            {

                MessageBox.Show("Erreur lors de l'ajout de l'absence.", "Erreur");
            }
        }


        private void btnUpdateAbsence_Click(object sender, EventArgs e)
        {

            if (dataGridViewAbsences.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une absence à modifier.", "Erreur");
                return;
            }

            if (!verifierChamps()) return;


            DataGridViewRow ligne = dataGridViewAbsences.SelectedRows[0];
            if (ligne.Cells["IDAbsence"].Value == null)
            {
                MessageBox.Show("La ligne sélectionnée est invalide.", "Erreur");
                return;
            }


            int idAbsence = Convert.ToInt32(ligne.Cells["IDAbsence"].Value);
            int idEleve = Convert.ToInt32(((DataRowView)comboBoxEleves.SelectedItem)["IDEleve"]);
            int idAnneeScolaire = Convert.ToInt32(((DataRowView)comboBoxAnneeScolaire.SelectedItem)["IDAnneeScolaire"]);
            DateTime dateAbsence = dateTimePickerAbsence.Value;
            string raison = txtReason.Text;


            try
            {
                string requete = "SELECT COUNT(*) FROM Absence WHERE IDEleve = " + idEleve + " AND DateAbsence = '" + dateAbsence.ToString("yyyy-MM-dd") + "' AND IDAnneeScolaire = " + idAnneeScolaire + " AND IDAbsence != " + idAbsence;

                if (outil.RequttedeRecherche(requete)) 
                {
                    MessageBox.Show("Une absence existe déjà pour cet élève à cette date dans cette année scolaire.", "Erreur");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Erreur lors de la vérification des absences.", "Erreur");
                return;
            }

            try
            {
                string requeteUpdate = "UPDATE Absence SET " +
                                       "IDEleve = " + idEleve + ", " +
                                       "IDAnneeScolaire = " + idAnneeScolaire + ", " +
                                       "DateAbsence = '" + dateAbsence.ToString("yyyy-MM-dd") + "', " +
                                       "Reason = '" + raison + "', " +
                                       "ModifierPar = '" + utilisateurActuel + "', " +
                                       "DateModification = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' " +
                                       "WHERE IDAbsence = " + idAbsence;

                outil.RequtteMiseAjour(requeteUpdate);

                MessageBox.Show("Absence mise à jour avec succès!", "Succès");

                int idClasse = Convert.ToInt32(((DataRowView)comboBoxClasses.SelectedItem)["IDClasse"]);
                chargerAbsences(idClasse, idAnneeScolaire);
                viderChamps();
            }
            catch
            {
                MessageBox.Show("Erreur lors de la mise à jour de l'absence.", "Erreur");
            }
        }

        private void btnDeleteAbsence_Click(object sender, EventArgs e)
        {
            if (dataGridViewAbsences.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner une absence à supprimer.", "Erreur");
                return;
            }


            DataGridViewRow ligne = dataGridViewAbsences.SelectedRows[0];

            if (ligne.Cells["IDAbsence"].Value == null)
            {
                MessageBox.Show("La ligne sélectionnée est invalide.", "Erreur");
                return;
            }


            int idAbsence = Convert.ToInt32(ligne.Cells["IDAbsence"].Value);


            var resultat = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette absence ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultat == DialogResult.No) return;

            try
            {
                string requete = "DELETE FROM Absence WHERE IDAbsence = " + idAbsence;

                outil.RequtteMiseAjour(requete);

                MessageBox.Show("Absence supprimée avec succès!", "Succès");

                int idClasse = Convert.ToInt32(((DataRowView)comboBoxClasses.SelectedItem)["IDClasse"]);
                int idAnneeScolaire = Convert.ToInt32(((DataRowView)comboBoxAnneeScolaire.SelectedItem)["IDAnneeScolaire"]);
                chargerAbsences(idClasse, idAnneeScolaire);
                viderChamps();
            }
            catch
            {
                MessageBox.Show("Erreur lors de la suppression de l'absence.", "Erreur");
            }
        }


        private void dataGridViewAbsences_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow ligne = dataGridViewAbsences.Rows[e.RowIndex];
                if (ligne.Cells["IDAbsence"].Value != null)
                {
                    dateTimePickerAbsence.Value = Convert.ToDateTime(ligne.Cells["DateAbsence"].Value);
                    txtReason.Text = ligne.Cells["Reason"].Value.ToString();
                }
            }
        }
    }
}