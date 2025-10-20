using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionMatieres : Form
    {
        private string currentUser;
        private Outil outil = new Outil();

        public GestionMatieres(string user)
        {
            InitializeComponent();
            currentUser = user;
            LoadMatieres();
        }

        private void LoadMatieres()
        {
            string requete = "SELECT IDMatiere, NomMatiere, CreerPar, DateCreation, ModifierPar, DateModification FROM Matiere";
            DataTable table = outil.GetDataTable(requete);
            dataGridViewMatieres.DataSource = table;
        }

        private void btnAddMatiere_Click(object sender, EventArgs e)
        {
            try
            {
                string matiereName = txtMatiereName.Text;


                if (string.IsNullOrWhiteSpace(matiereName))
                {
                    MessageBox.Show("Veuillez entrer un nom de matière.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string dateCreation = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string requete = $"INSERT INTO Matiere (NomMatiere, CreerPar, DateCreation) " +
                                 $"VALUES ('{matiereName}', '{currentUser}', '{dateCreation}')";
                outil.RequtteMiseAjour(requete);

                LoadMatieres();
                MessageBox.Show("Matiere added successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatiereName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding matiere: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditMatiere_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewMatieres.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a matiere to edit.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = dataGridViewMatieres.SelectedRows[0];
                if (row.Cells["IDMatiere"].Value == null || Convert.IsDBNull(row.Cells["IDMatiere"].Value))
                {
                    MessageBox.Show("La ligne sélectionnée ne contient pas d'IDMatiere valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int matiereId = Convert.ToInt32(row.Cells["IDMatiere"].Value);
                string matiereName = txtMatiereName.Text;


                if (string.IsNullOrWhiteSpace(matiereName))
                {
                    MessageBox.Show("Veuillez entrer un nom de matière.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string dateModification = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string requete = $"UPDATE Matiere SET NomMatiere = '{matiereName}', " +
                                 $"ModifierPar = '{currentUser}', DateModification = '{dateModification}' " +
                                 $"WHERE IDMatiere = {matiereId}";
                outil.RequtteMiseAjour(requete);

                LoadMatieres();
                MessageBox.Show("Matiere updated successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMatiereName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating matiere: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                DataGridViewRow row = dataGridViewMatieres.SelectedRows[0];
                if (row.Cells["IDMatiere"].Value == null || Convert.IsDBNull(row.Cells["IDMatiere"].Value))
                {
                    MessageBox.Show("La ligne sélectionnée ne contient pas d'IDMatiere valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int matiereId = Convert.ToInt32(row.Cells["IDMatiere"].Value);


                DialogResult resultat = MessageBox.Show("Voulez-vous vraiment supprimer cette matière ? Cela peut affecter les niveaux associés.", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultat == DialogResult.Yes)
                {
                    string requeteNiveauMatiere = $"DELETE FROM NiveauMatiere WHERE IDMatiere = {matiereId}";
                    outil.RequtteMiseAjour(requeteNiveauMatiere);

                    string requete = $"DELETE FROM Matiere WHERE IDMatiere = {matiereId}";
                    outil.RequtteMiseAjour(requete);

                    LoadMatieres();
                    MessageBox.Show("Matiere deleted successfully!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtMatiereName.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting matiere: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewMatieres_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewMatieres.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridViewMatieres.SelectedRows[0];
                txtMatiereName.Text = row.Cells["NomMatiere"].Value?.ToString() ?? string.Empty;
            }
        }
    }
}