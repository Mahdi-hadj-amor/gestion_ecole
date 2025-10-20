using System.Data;
using GestionEcolePrimaire;
namespace GestionEcoleLes4Colombes
{
    public partial class AffectationEleves : Form
    {
        private Outil outil = new Outil();

        public AffectationEleves()
        {
            InitializeComponent();
        }

        private void AffectationEleves_Load(object sender, EventArgs e)
        {

            LoadAnneesScolaires();
            LoadNiveaux();

            comboBoxAnneeScolaire.SelectedIndex = -1;
            comboBoxNiveaux.SelectedIndex = -1;
            comboBoxClasses.SelectedIndex = -1;
            listBoxEleves.DataSource = null;
            listBoxClassEleves.DataSource = null;
        }

        private void LoadAnneesScolaires()
        {

            string query = "SELECT IDAnneeScolaire, NomAnneeScolaire FROM AnneeScolaire ORDER BY NomAnneeScolaire DESC";
            outil.ChargementCBM(query, comboBoxAnneeScolaire);

        }

        private void LoadNiveaux()
        {
            string query = "SELECT IDNiveau, NomNiveau FROM Niveau";
            outil.ChargementCBM(query, comboBoxNiveaux);

        }

        private void LoadClasses(int niveauId)
        {
            string query = $"SELECT IDClasse, NomClasse FROM Classe WHERE IDNiveau = {niveauId}";
            outil.ChargementCBM(query, comboBoxClasses);
            comboBoxClasses.SelectedIndex = -1;
        }

        private void LoadEleves(int idAnneeScolaire, int niveauId)
        {

            string query = $"SELECT e.IDEleve, e.Nom " +
                           $"FROM Eleve e " +
                           $"JOIN Inscription i ON e.IDEleve = i.IDEleve " +
                           $"WHERE i.IDAnneeScolaire = {idAnneeScolaire} " +
                           $"AND e.IDEleve NOT IN (SELECT ae.IDEleve FROM AffectationEleve ae " +
                           $"JOIN Classe c ON ae.IDClasse = c.IDClasse " +
                           $"WHERE c.IDNiveau = {niveauId} AND ae.IDAnneeScolaire = {idAnneeScolaire})";

            outil.ChargementListBox(query, listBoxEleves);
        }

        private void LoadClassEleves(int classId, int idAnneeScolaire)
        {

            string query = $"SELECT e.IDEleve, e.Nom " +
                           $"FROM AffectationEleve ae " +
                           $"JOIN Eleve e ON ae.IDEleve = e.IDEleve " +
                           $"WHERE ae.IDClasse = {classId} AND ae.IDAnneeScolaire = {idAnneeScolaire}";

            outil.ChargementListBox(query, listBoxClassEleves);
        }

        private void comboBoxAnneeScolaire_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.DataSource == null)
            {

                comboBoxNiveaux.SelectedIndex = -1;
                comboBoxClasses.SelectedIndex = -1;
                listBoxEleves.DataSource = null;
                listBoxClassEleves.DataSource = null;
                return;
            }


            LoadNiveaux();
            comboBoxNiveaux.SelectedIndex = -1;
            comboBoxClasses.SelectedIndex = -1;
            listBoxEleves.DataSource = null;
            listBoxClassEleves.DataSource = null;
        }

        private void comboBoxNiveaux_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBoxNiveaux.SelectedIndex == -1 || comboBoxNiveaux.DataSource == null || comboBoxNiveaux.SelectedValue == null)
            {

                comboBoxClasses.SelectedIndex = -1;
                listBoxEleves.DataSource = null;
                listBoxClassEleves.DataSource = null;
                return;
            }


            if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.DataSource == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner une année scolaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!int.TryParse(comboBoxNiveaux.SelectedValue.ToString(), out int niveauId))
            {
                MessageBox.Show("Le niveau sélectionné n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxNiveaux.SelectedIndex = -1;
                return;
            }

            LoadClasses(niveauId);

            listBoxEleves.DataSource = null;


            if (int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int idAnneeScolaire))
            {
                LoadEleves(idAnneeScolaire, niveauId);
            }

            listBoxClassEleves.DataSource = null;
        }

        private void comboBoxClasses_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (comboBoxClasses.SelectedIndex == -1 || comboBoxClasses.DataSource == null || comboBoxClasses.SelectedValue == null)
            {
                listBoxClassEleves.DataSource = null;
                return;
            }


            if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.DataSource == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner une année scolaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxClasses.SelectedIndex = -1;
                return;
            }


            if (comboBoxNiveaux.SelectedIndex == -1 || comboBoxNiveaux.DataSource == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxClasses.SelectedIndex = -1;
                return;
            }


            if (!int.TryParse(comboBoxClasses.SelectedValue.ToString(), out int classId))
            {
                MessageBox.Show("La classe sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxClasses.SelectedIndex = -1;
                return;
            }
            if (!int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int idAnneeScolaire))
            {
                MessageBox.Show("L'année scolaire sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
               comboBoxClasses.SelectedIndex = -1;
                return;
            }

            LoadClassEleves(classId, idAnneeScolaire);
        }

        private void btnAddEleve_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner une année scolaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxClasses.SelectedIndex == -1 || comboBoxClasses.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner une classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (listBoxEleves.SelectedIndex == -1 || listBoxEleves.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner un élève.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int idAnneeScolaire))
                {
                    MessageBox.Show("L'année scolaire sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(comboBoxClasses.SelectedValue.ToString(), out int classId))
                {
                    MessageBox.Show("La classe sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(listBoxEleves.SelectedValue.ToString(), out int eleveId))
                {
                    MessageBox.Show("L'élève sélectionné n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkExistenceQuery = $"SELECT COUNT(*) FROM AffectationEleve WHERE IDEleve = {eleveId} AND IDAnneeScolaire = {idAnneeScolaire}";
                DataTable existenceResult = outil.GetDataTable(checkExistenceQuery);
                if (existenceResult.Rows.Count == 0)
                {
                    MessageBox.Show("Erreur lors de la vérification de l'affectation existante.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int exists = Convert.ToInt32(existenceResult.Rows[0][0]);

                if (exists > 0)
                {
                    MessageBox.Show("L'élève est déjà affecté à une classe pour cette année scolaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string checkCapacityQuery = $"SELECT COUNT(*) FROM AffectationEleve WHERE IDClasse = {classId} AND IDAnneeScolaire = {idAnneeScolaire}";
                DataTable capacityResult = outil.GetDataTable(checkCapacityQuery);
                if (capacityResult.Rows.Count == 0)
                {
                    MessageBox.Show("Erreur lors de la vérification de la capacité de la classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int currentCount = Convert.ToInt32(capacityResult.Rows[0][0]);


                string getCapacityQuery = $"SELECT CapaciteMax FROM Classe WHERE IDClasse = {classId}";
                DataTable capacityTable = outil.GetDataTable(getCapacityQuery);
                if (capacityTable.Rows.Count == 0)
                {
                    MessageBox.Show("Erreur lors de la récupération de la capacité maximale de la classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int capacity = Convert.ToInt32(capacityTable.Rows[0]["CapaciteMax"]);

                if (currentCount >= capacity)
                {
                    MessageBox.Show("La classe a atteint sa capacité maximale.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string insertQuery = $"INSERT INTO AffectationEleve (IDEleve, IDClasse, IDAnneeScolaire) " +
                                     $"VALUES ({eleveId}, {classId}, {idAnneeScolaire})";
                outil.RequtteMiseAjour(insertQuery);

                MessageBox.Show("Élève ajouté à la classe avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);


                LoadClassEleves(classId, idAnneeScolaire);
                if (comboBoxNiveaux.SelectedIndex != -1 && comboBoxNiveaux.DataSource != null)
                {
                    if (int.TryParse(comboBoxNiveaux.SelectedValue.ToString(), out int niveauId))
                    {
                        listBoxEleves.DataSource = null;
                        LoadEleves(idAnneeScolaire, niveauId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveEleve_Click(object sender, EventArgs e)
        {
            try
            {

                if (comboBoxAnneeScolaire.SelectedIndex == -1 || comboBoxAnneeScolaire.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner une année scolaire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxClasses.SelectedIndex == -1 || comboBoxClasses.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner une classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (listBoxClassEleves.SelectedIndex == -1 || listBoxClassEleves.DataSource == null)
                {
                    MessageBox.Show("Veuillez sélectionner un élève à retirer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int idAnneeScolaire))
                {
                    MessageBox.Show("L'année scolaire sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(comboBoxClasses.SelectedValue.ToString(), out int classId))
                {
                    MessageBox.Show("La classe sélectionnée n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(listBoxClassEleves.SelectedValue.ToString(), out int eleveId))
                {
                    MessageBox.Show("L'élève sélectionné n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                DialogResult result = MessageBox.Show("Voulez-vous vraiment retirer cet élève de la classe ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                string deleteQuery = $"DELETE FROM AffectationEleve WHERE IDEleve = {eleveId} AND IDClasse = {classId} AND IDAnneeScolaire = {idAnneeScolaire}";
                outil.RequtteMiseAjour(deleteQuery);

                MessageBox.Show("Élève retiré de la classe avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);


                LoadClassEleves(classId, idAnneeScolaire);
                if (comboBoxNiveaux.SelectedIndex != -1 && comboBoxNiveaux.DataSource != null)
                {
                    if (int.TryParse(comboBoxNiveaux.SelectedValue.ToString(), out int niveauId))
                    {
                        listBoxEleves.DataSource = null;
                        LoadEleves(idAnneeScolaire, niveauId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du retrait de l'élève : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}