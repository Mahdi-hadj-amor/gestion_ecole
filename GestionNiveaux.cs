using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionNiveaux : Form
    {
        private string currentUser;
        private Outil outil = new Outil();

        public GestionNiveaux(string user)
        {
            InitializeComponent();
            currentUser = user;
            LoadNiveaux();
            LoadAllMatieres();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string nomNiveau = txtNomNiveau.Text;
                string horaireCours = txtHoraireCours.Text;

                // Validation des entrées
                if (string.IsNullOrWhiteSpace(nomNiveau))
                {
                    MessageBox.Show("Veuillez entrer un nom de niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(horaireCours) || horaireCours == "00:00 -- 00:00")
                {
                    MessageBox.Show("Veuillez entrer un horaire de cours valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insère le nouveau niveau avec CreerPar et DateCreation
                string dateCreation = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // Format compatible SQL
                string requete = $"INSERT INTO Niveau (NomNiveau, HoraireCours, CreerPar, DateCreation) " +
                                 $"VALUES ('{nomNiveau}', '{horaireCours}', '{currentUser}', '{dateCreation}')";
                outil.RequtteMiseAjour(requete);

                MessageBox.Show("Niveau added successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadNiveaux();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding niveau: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewNiveaux.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a niveau to edit.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int niveauId = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["IDNiveau"].Value);
                string nomNiveau = txtNomNiveau.Text;
                string horaireCours = txtHoraireCours.Text;

                // Validation des entrées
                if (string.IsNullOrWhiteSpace(nomNiveau))
                {
                    MessageBox.Show("Veuillez entrer un nom de niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(horaireCours) || horaireCours == "00:00 -- 00:00")
                {
                    MessageBox.Show("Veuillez entrer un horaire de cours valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Met à jour le niveau avec ModifierPar et DateModification
                string dateModification = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // Format compatible SQL
                string requete = $"UPDATE Niveau SET NomNiveau = '{nomNiveau}', HoraireCours = '{horaireCours}', " +
                                 $"ModifierPar = '{currentUser}', DateModification = '{dateModification}' " +
                                 $"WHERE IDNiveau = {niveauId}";
                outil.RequtteMiseAjour(requete);

                MessageBox.Show("Niveau updated successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadNiveaux();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating niveau: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewNiveaux.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a niveau to delete.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int niveauId = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["IDNiveau"].Value);

                // Demande confirmation avant suppression
                DialogResult resultat = MessageBox.Show("Voulez-vous vraiment supprimer ce niveau ? Cela supprimera également les classes et matières associées.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultat == DialogResult.Yes)
                {
                    // Supprime les enregistrements liés dans ClasseEnseignant
                    string requeteClasseEnseignant = $"DELETE FROM ClasseEnseignant WHERE IDClasse IN (SELECT IDClasse FROM Classe WHERE IDNiveau = {niveauId})";
                    outil.RequtteMiseAjour(requeteClasseEnseignant);

                    // Supprime les enregistrements liés dans Classe
                    string requeteClasse = $"DELETE FROM Classe WHERE IDNiveau = {niveauId}";
                    outil.RequtteMiseAjour(requeteClasse);

                    // Supprime les enregistrements liés dans NiveauMatiere
                    string requeteNiveauMatiere = $"DELETE FROM NiveauMatiere WHERE IDNiveau = {niveauId}";
                    outil.RequtteMiseAjour(requeteNiveauMatiere);

                    // Supprime le niveau
                    string requete = $"DELETE FROM Niveau WHERE IDNiveau = {niveauId}";
                    outil.RequtteMiseAjour(requete);

                    MessageBox.Show("Niveau deleted successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNiveaux();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting niveau: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddMatiere_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewNiveaux.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a niveau to add a matiere.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxMatieres.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner une matière.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int niveauId = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["IDNiveau"].Value);

                // Convertir SelectedValue (string) en int
                if (!int.TryParse(comboBoxMatieres.SelectedValue.ToString(), out int matiereId))
                {
                    MessageBox.Show("La valeur sélectionnée pour la matière n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Insère la relation entre le niveau et la matière
                string requete = $"INSERT INTO NiveauMatiere (IDNiveau, IDMatiere) VALUES ({niveauId}, {matiereId})";
                outil.RequtteMiseAjour(requete);

                MessageBox.Show("Matiere added to niveau successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMatieres(niveauId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding matiere to niveau: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteMatiere_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewMatieres.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a matiere to delete.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (dataGridViewNiveaux.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int matiereId = Convert.ToInt32(dataGridViewMatieres.SelectedRows[0].Cells["IDMatiere"].Value);
                int niveauId = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["IDNiveau"].Value);

                // Supprime la relation entre le niveau et la matière
                string requete = $"DELETE FROM NiveauMatiere WHERE IDMatiere = {matiereId} AND IDNiveau = {niveauId}";
                outil.RequtteMiseAjour(requete);

                MessageBox.Show("Matiere deleted from niveau successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMatieres(niveauId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting matiere from niveau: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNiveaux()
        {
            string requete = "SELECT IDNiveau, NomNiveau, HoraireCours, CreerPar, DateCreation, ModifierPar, DateModification FROM Niveau";
            DataTable table = outil.GetDataTable(requete);
            dataGridViewNiveaux.DataSource = table;
        }

        private void LoadAllMatieres()
        {
            string requete = "SELECT IDMatiere, NomMatiere FROM Matiere";
            outil.ChargementCBM(requete, comboBoxMatieres);
        }

        private void LoadMatieres(int niveauId)
        {
            string requete = $"SELECT m.IDMatiere, m.NomMatiere FROM NiveauMatiere nm JOIN Matiere m ON nm.IDMatiere = m.IDMatiere WHERE nm.IDNiveau = {niveauId}";
            DataTable table = outil.GetDataTable(requete);
            dataGridViewMatieres.DataSource = table;
        }

        private void ClearForm()
        {
            txtNomNiveau.Clear();
            txtHoraireCours.Text = "00:00 -- 00:00";
        }

        private void dataGridViewNiveaux_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewNiveaux.Rows.Count)
            {
                DataGridViewRow row = dataGridViewNiveaux.Rows[e.RowIndex];
                if (row.Cells["IDNiveau"].Value == null || Convert.IsDBNull(row.Cells["IDNiveau"].Value))
                {
                    MessageBox.Show("La ligne sélectionnée ne contient pas d'IDNiveau valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    int niveauId = Convert.ToInt32(row.Cells["IDNiveau"].Value);
                    LoadMatieres(niveauId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors du chargement des matières : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridViewNiveaux_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewNiveaux.Rows[e.RowIndex];
                txtNomNiveau.Text = row.Cells["NomNiveau"].Value?.ToString();
                txtHoraireCours.Text = row.Cells["HoraireCours"].Value?.ToString();
                int niveauId = Convert.ToInt32(row.Cells["IDNiveau"].Value);
                LoadMatieres(niveauId);
            }
        }
    }
}