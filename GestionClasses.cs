using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionClasses : Form
    {
        private string utilisateurActuel; 
        private Outil outil = new Outil();

        public GestionClasses(string utilisateur)
        {
            InitializeComponent();
            utilisateurActuel = utilisateur;
        }

       
        private void GestionClasses_Load(object sender, EventArgs e)
        {
            AfficherClasses(); 
            ChargerNiveaux();
            ChargerCapacite();
        }

        private void AfficherClasses()
        {
            string requete = "SELECT Classe.IDClasse, Classe.NomClasse, Niveau.NomNiveau, Classe.CapaciteMax, " +
                             "Classe.CreerPar, Classe.DateCreation, Classe.ModifierPar, Classe.DateModification " +
                             "FROM Classe " +
                             "JOIN Niveau ON Classe.IDNiveau = Niveau.IDNiveau";
            DataTable table = outil.GetDataTable(requete);
            dataGridViewClasses.DataSource = table;
        }


        private void ChargerNiveaux()
        {
            string requete = "SELECT IDNiveau, NomNiveau FROM Niveau";
            outil.ChargementCBM(requete, comboBoxNiveau);
        }


        private void ChargerCapacite()
        {
            domainUpDownCapacite.Items.Clear();
            for (int i = 1; i <= 30; i++)
            {
                domainUpDownCapacite.Items.Add(i.ToString());
            }
            domainUpDownCapacite.SelectedIndex = 0;
        }


        private void buttonAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                string nomClasse = textBoxNomClasse.Text;
                int capacite;


                if (string.IsNullOrWhiteSpace(nomClasse))
                {
                    MessageBox.Show("Veuillez entrer un nom de classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxNiveau.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner un niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(domainUpDownCapacite.Text, out capacite))
                {
                    MessageBox.Show("Veuillez sélectionner une capacité valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                if (!int.TryParse(comboBoxNiveau.SelectedValue.ToString(), out int idNiveau))
                {
                    MessageBox.Show("La valeur sélectionnée pour le niveau n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                string dateCreation = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string requete = $"INSERT INTO Classe (NomClasse, IDNiveau, CapaciteMax, CreerPar, DateCreation) " +
                                 $"VALUES ('{nomClasse}', {idNiveau}, {capacite}, '{utilisateurActuel}', '{dateCreation}')";
                outil.RequtteMiseAjour(requete);

                AfficherClasses();
                MessageBox.Show("Ajout avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void buttonModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewClasses.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner une classe à modifier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idClasse = Convert.ToInt32(dataGridViewClasses.CurrentRow.Cells[0].Value);
                string nomClasse = textBoxNomClasse.Text;
                int capacite;


                if (string.IsNullOrWhiteSpace(nomClasse))
                {
                    MessageBox.Show("Veuillez entrer un nom de classe.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (comboBoxNiveau.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner un niveau.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(domainUpDownCapacite.Text, out capacite))
                {
                    MessageBox.Show("Veuillez sélectionner une capacité valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                if (!int.TryParse(comboBoxNiveau.SelectedValue.ToString(), out int idNiveau))
                {
                    MessageBox.Show("La valeur sélectionnée pour le niveau n'est pas valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }


                string dateModification = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string requete = $"UPDATE Classe SET NomClasse = '{nomClasse}', IDNiveau = {idNiveau}, CapaciteMax = {capacite}, " +
                                 $"ModifierPar = '{utilisateurActuel}', DateModification = '{dateModification}' " +
                                 $"WHERE IDClasse = {idClasse}";
                outil.RequtteMiseAjour(requete);

                AfficherClasses();
                MessageBox.Show("Modification réussie !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void buttonSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewClasses.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner une classe à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idClasse = Convert.ToInt32(dataGridViewClasses.CurrentRow.Cells[0].Value);

                DialogResult resultat = MessageBox.Show("Voulez-vous vraiment supprimer cette classe ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultat == DialogResult.Yes)
                {
                    string requete = $"DELETE FROM Classe WHERE IDClasse = {idClasse}";
                    outil.RequtteMiseAjour(requete);

                    AfficherClasses();
                    MessageBox.Show("Suppression faite !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataGridViewClasses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewClasses.CurrentRow != null)
            {
                textBoxNomClasse.Text = dataGridViewClasses.CurrentRow.Cells[1].Value?.ToString();
                comboBoxNiveau.Text = dataGridViewClasses.CurrentRow.Cells[2].Value?.ToString();
                domainUpDownCapacite.Text = dataGridViewClasses.CurrentRow.Cells[3].Value?.ToString();
            }
        }
    }
}