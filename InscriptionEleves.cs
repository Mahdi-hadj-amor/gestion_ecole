using System;
using System.Data;
using System.Windows.Forms;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class InscriptionEleves : Form
    {
        private Outil outil = new Outil();
        private string currentUser;

        public InscriptionEleves(string user)
        {
            InitializeComponent();
            currentUser = user;
            LoadNiveaux();
            LoadAnneesScolaires();
            LoadElevesParents();
        }

        private void LoadNiveaux()
        {
            string query = "SELECT IDNiveau, NomNiveau FROM Niveau";
            outil.ChargementCBM(query, comboBoxNiveau);
            comboBoxNiveau.SelectedIndex = -1;
        }

        private void LoadAnneesScolaires()
        {
            string query = "SELECT IDAnneeScolaire, NomAnneeScolaire FROM AnneeScolaire ORDER BY NomAnneeScolaire DESC";
            outil.ChargementCBM(query, comboBoxAnneeScolaire);
            comboBoxAnneeScolaire.SelectedIndex = -1;
        }

        private void LoadElevesParents()
        {
            string query = @"
                SELECT 
                    e.IDEleve, e.Nom AS NomEleve, e.Prenom AS PrenomEleve, e.DateNaissance, e.NumeroInscription,
                    i.IDNiveau, a.NomAnneeScolaire, ep.Relation, p.IDParent, p.Nom AS NomParent, p.Prenom AS PrenomParent, p.Email, p.Telephone, p.Profession,
                    e.CreerPar, e.DateCreation, e.ModifierPar, e.DateModification
                FROM Eleve e 
                LEFT JOIN Inscription i ON e.IDEleve = i.IDEleve 
                LEFT JOIN AnneeScolaire a ON i.IDAnneeScolaire = a.IDAnneeScolaire
                LEFT JOIN EleveParent ep ON e.IDEleve = ep.IDEleve 
                LEFT JOIN Parent p ON ep.IDParent = p.IDParent";


            string filterText = txtFilter.Text.Trim();
            if (!string.IsNullOrEmpty(filterText))
            {
                query += $" WHERE e.Nom LIKE '%{filterText}%' OR e.Prenom LIKE '%{filterText}%' OR e.NumeroInscription LIKE '%{filterText}%'";
            }

            DataTable dt = outil.GetDataTable(query);
            dataGridViewElevesParents.DataSource = dt;
        }

        private string GenerateNumeroInscription()
        {
            string query = "SELECT MAX(CAST(RIGHT(NumeroInscription, 6) AS INT)) FROM Eleve WHERE NumeroInscription LIKE 'INS-[0-9][0-9][0-9][0-9][0-9][0-9]'";
            DataTable result = outil.GetDataTable(query);
            int nextNumber = 1;
            if (result.Rows.Count > 0 && result.Rows[0][0] != DBNull.Value)
            {
                nextNumber = Convert.ToInt32(result.Rows[0][0]) + 1;
            }
            return $"INS-{nextNumber:000000}";
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                string nomEleve = txtNomEleve.Text.Trim();
                string prenomEleve = txtPrenomEleve.Text.Trim();
                DateTime dateNaissance = dtpDateNaissance.Value;
                string dateNaissanceFormatted = dateNaissance.ToString("yyyy-MM-dd");
                string niveauId = comboBoxNiveau.SelectedValue?.ToString();
                string idAnneeScolaire = comboBoxAnneeScolaire.SelectedValue?.ToString();

                string nomParent = txtNomParent.Text.Trim();
                string prenomParent = txtPrenomParent.Text.Trim();
                string emailParent = txtEmailParent.Text.Trim();
                string telephoneParent = txtTelephoneParent.Text.Trim();
                string professionParent = txtProfessionParent.Text.Trim();
                string relation = comboBoxRelation.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(nomEleve) || string.IsNullOrEmpty(prenomEleve) || niveauId == null || idAnneeScolaire == null)
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires (Nom, Prénom, Niveau, Année Scolaire).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(telephoneParent) && telephoneParent.Length != 8)
                {
                    MessageBox.Show("Le numéro de téléphone doit contenir exactement 8 chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string numeroInscription = GenerateNumeroInscription();


                string checkEleveQuery = $"SELECT COUNT(*) FROM Eleve WHERE Nom = '{nomEleve}' AND Prenom = '{prenomEleve}' AND DateNaissance = '{dateNaissanceFormatted}'";
                DataTable checkEleveResult = outil.GetDataTable(checkEleveQuery);
                if (Convert.ToInt32(checkEleveResult.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Un élève avec les mêmes informations existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string insertEleveQuery = $"INSERT INTO Eleve (Nom, Prenom, DateNaissance, NumeroInscription, CreerPar, DateCreation) OUTPUT INSERTED.IDEleve VALUES ('{nomEleve}', '{prenomEleve}', '{dateNaissanceFormatted}', '{numeroInscription}', '{currentUser}', '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}')";
                DataTable eleveResult = outil.GetDataTable(insertEleveQuery);
                if (eleveResult.Rows.Count == 0)
                {
                    MessageBox.Show("Erreur lors de l'ajout de l'élève.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int eleveId = Convert.ToInt32(eleveResult.Rows[0]["IDEleve"]);


                string checkInscriptionQuery = $"SELECT COUNT(*) FROM Inscription WHERE IDEleve = {eleveId} AND IDAnneeScolaire = {idAnneeScolaire}";
                DataTable checkInscriptionResult = outil.GetDataTable(checkInscriptionQuery);
                int inscriptionExists = Convert.ToInt32(checkInscriptionResult.Rows[0][0]);

                if (inscriptionExists > 0)
                {

                    string updateInscriptionQuery = $"UPDATE Inscription SET IDNiveau = {niveauId} WHERE IDEleve = {eleveId} AND IDAnneeScolaire = {idAnneeScolaire}";
                    outil.RequtteMiseAjour(updateInscriptionQuery);
                }
                else
                {

                    string insertInscriptionQuery = $"INSERT INTO Inscription (IDEleve, IDNiveau, IDAnneeScolaire) VALUES ({eleveId}, {niveauId}, {idAnneeScolaire})";
                    outil.RequtteMiseAjour(insertInscriptionQuery);
                }


                int? parentId = null;
                if (!string.IsNullOrEmpty(nomParent) && !string.IsNullOrEmpty(prenomParent))
                {

                    string checkParentQuery = $"SELECT IDParent FROM Parent WHERE Nom = '{nomParent}' AND Prenom = '{prenomParent}'";
                    DataTable checkParentResult = outil.GetDataTable(checkParentQuery);
                    if (checkParentResult.Rows.Count > 0)
                    {
                        parentId = Convert.ToInt32(checkParentResult.Rows[0]["IDParent"]);
                    }
                    else
                    {

                        string insertParentQuery = $"INSERT INTO Parent (Nom, Prenom, Email, Telephone, Profession) OUTPUT INSERTED.IDParent VALUES ('{nomParent}', '{prenomParent}', '{emailParent}', '{telephoneParent}', '{professionParent}')";
                        DataTable parentResult = outil.GetDataTable(insertParentQuery);
                        parentId = Convert.ToInt32(parentResult.Rows[0]["IDParent"]);
                    }


                    string insertEleveParentQuery = $"INSERT INTO EleveParent (IDEleve, IDParent, Relation) VALUES ({eleveId}, {parentId}, '{relation}')";
                    outil.RequtteMiseAjour(insertEleveParentQuery);
                }


                txtNumeroInscription.Text = numeroInscription;

                MessageBox.Show("Élève et parent enregistrés avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadElevesParents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewElevesParents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner un élève à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int eleveId = Convert.ToInt32(dataGridViewElevesParents.SelectedRows[0].Cells["IDEleve"].Value);
                int? parentId = dataGridViewElevesParents.SelectedRows[0].Cells["IDParent"].Value as int?;

                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet élève et ce parent ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;


                if (parentId.HasValue)
                {
                    string deleteEleveParentQuery = $"DELETE FROM EleveParent WHERE IDEleve = {eleveId} AND IDParent = {parentId}";
                    outil.RequtteMiseAjour(deleteEleveParentQuery);


                    string deleteParentQuery = $"DELETE FROM Parent WHERE IDParent = {parentId}";
                    outil.RequtteMiseAjour(deleteParentQuery);
                }


                string deleteInscriptionQuery = $"DELETE FROM Inscription WHERE IDEleve = {eleveId}";
                outil.RequtteMiseAjour(deleteInscriptionQuery);


                string deleteEleveQuery = $"DELETE FROM Eleve WHERE IDEleve = {eleveId}";
                outil.RequtteMiseAjour(deleteEleveQuery);

                MessageBox.Show("Élève et parent supprimés avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadElevesParents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la suppression : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewElevesParents.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner un élève à modifier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int eleveId = Convert.ToInt32(dataGridViewElevesParents.SelectedRows[0].Cells["IDEleve"].Value);
                int? parentId = dataGridViewElevesParents.SelectedRows[0].Cells["IDParent"].Value as int?;

                string nomEleve = txtNomEleve.Text.Trim();
                string prenomEleve = txtPrenomEleve.Text.Trim();
                DateTime dateNaissance = dtpDateNaissance.Value;
                string dateNaissanceFormatted = dateNaissance.ToString("yyyy-MM-dd");
                string niveauId = comboBoxNiveau.SelectedValue?.ToString();
                string idAnneeScolaire = comboBoxAnneeScolaire.SelectedValue?.ToString();
                string numeroInscription = txtNumeroInscription.Text.Trim();

                string nomParent = txtNomParent.Text.Trim();
                string prenomParent = txtPrenomParent.Text.Trim();
                string emailParent = txtEmailParent.Text.Trim();
                string telephoneParent = txtTelephoneParent.Text.Trim();
                string professionParent = txtProfessionParent.Text.Trim();
                string relation = comboBoxRelation.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(nomEleve) || string.IsNullOrEmpty(prenomEleve) || niveauId == null || idAnneeScolaire == null)
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires (Nom, Prénom, Niveau, Année Scolaire).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.IsNullOrEmpty(telephoneParent) && telephoneParent.Length != 8)
                {
                    MessageBox.Show("Le numéro de téléphone doit contenir exactement 8 chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string updateEleveQuery = $"UPDATE Eleve SET Nom = '{nomEleve}', Prenom = '{prenomEleve}', DateNaissance = '{dateNaissanceFormatted}', NumeroInscription = '{numeroInscription}', ModifierPar = '{currentUser}', DateModification = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' WHERE IDEleve = {eleveId}";
                outil.RequtteMiseAjour(updateEleveQuery);


                string checkInscriptionQuery = $"SELECT COUNT(*) FROM Inscription WHERE IDEleve = {eleveId} AND IDAnneeScolaire = {idAnneeScolaire}";
                DataTable checkInscriptionResult = outil.GetDataTable(checkInscriptionQuery);
                int inscriptionExists = Convert.ToInt32(checkInscriptionResult.Rows[0][0]);

                if (inscriptionExists > 0)
                {

                    string updateInscriptionQuery = $"UPDATE Inscription SET IDNiveau = {niveauId} WHERE IDEleve = {eleveId} AND IDAnneeScolaire = {idAnneeScolaire}";
                    outil.RequtteMiseAjour(updateInscriptionQuery);
                }
                else
                {

                    string insertInscriptionQuery = $"INSERT INTO Inscription (IDEleve, IDNiveau, IDAnneeScolaire) VALUES ({eleveId}, {niveauId}, {idAnneeScolaire})";
                    outil.RequtteMiseAjour(insertInscriptionQuery);
                }


                if (parentId.HasValue)
                {

                    string updateParentQuery = $"UPDATE Parent SET Nom = '{nomParent}', Prenom = '{prenomParent}', Email = '{emailParent}', Telephone = '{telephoneParent}', Profession = '{professionParent}' WHERE IDParent = {parentId}";
                    outil.RequtteMiseAjour(updateParentQuery);


                    string updateEleveParentQuery = $"UPDATE EleveParent SET Relation = '{relation}' WHERE IDEleve = {eleveId} AND IDParent = {parentId}";
                    outil.RequtteMiseAjour(updateEleveParentQuery);
                }
                else if (!string.IsNullOrEmpty(nomParent) && !string.IsNullOrEmpty(prenomParent))
                {

                    string checkParentQuery = $"SELECT IDParent FROM Parent WHERE Nom = '{nomParent}' AND Prenom = '{prenomParent}'";
                    DataTable checkParentResult = outil.GetDataTable(checkParentQuery);
                    if (checkParentResult.Rows.Count > 0)
                    {
                        parentId = Convert.ToInt32(checkParentResult.Rows[0]["IDParent"]);
                    }
                    else
                    {

                        string insertParentQuery = $"INSERT INTO Parent (Nom, Prenom, Email, Telephone, Profession) OUTPUT INSERTED.IDParent VALUES ('{nomParent}', '{prenomParent}', '{emailParent}', '{telephoneParent}', '{professionParent}')";
                        DataTable parentResult = outil.GetDataTable(insertParentQuery);
                        parentId = Convert.ToInt32(parentResult.Rows[0]["IDParent"]);
                    }


                    string insertEleveParentQuery = $"INSERT INTO EleveParent (IDEleve, IDParent, Relation) VALUES ({eleveId}, {parentId}, '{relation}')";
                    outil.RequtteMiseAjour(insertEleveParentQuery);
                }

                MessageBox.Show("Élève et parent mis à jour avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadElevesParents();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadElevesParents();
        }

        private void dataGridViewElevesParents_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridViewElevesParents.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridViewElevesParents.SelectedRows[0];
                txtNomEleve.Text = row.Cells["NomEleve"].Value?.ToString() ?? string.Empty;
                txtPrenomEleve.Text = row.Cells["PrenomEleve"].Value?.ToString() ?? string.Empty;
                dtpDateNaissance.Value = row.Cells["DateNaissance"].Value != null ? Convert.ToDateTime(row.Cells["DateNaissance"].Value) : DateTime.Now;
                comboBoxNiveau.SelectedValue = row.Cells["IDNiveau"].Value ?? -1;
                comboBoxAnneeScolaire.SelectedItem = row.Cells["NomAnneeScolaire"].Value?.ToString() ?? string.Empty;
                txtNumeroInscription.Text = row.Cells["NumeroInscription"].Value?.ToString() ?? string.Empty;

                txtNomParent.Text = row.Cells["NomParent"].Value?.ToString() ?? string.Empty;
                txtPrenomParent.Text = row.Cells["PrenomParent"].Value?.ToString() ?? string.Empty;
                txtEmailParent.Text = row.Cells["Email"].Value?.ToString() ?? string.Empty;
                txtTelephoneParent.Text = row.Cells["Telephone"].Value?.ToString() ?? string.Empty;
                txtProfessionParent.Text = row.Cells["Profession"].Value?.ToString() ?? string.Empty;
                comboBoxRelation.SelectedItem = row.Cells["Relation"].Value?.ToString() ?? string.Empty;
            }
        }

        private void ClearForm()
        {
            txtNomEleve.Clear();
            txtPrenomEleve.Clear();
            dtpDateNaissance.Value = DateTime.Now;
            comboBoxNiveau.SelectedIndex = -1;
            comboBoxAnneeScolaire.SelectedIndex = -1;
            txtNumeroInscription.Clear();

            txtNomParent.Clear();
            txtPrenomParent.Clear();
            txtEmailParent.Clear();
            txtTelephoneParent.Clear();
            txtProfessionParent.Clear();
            comboBoxRelation.SelectedIndex = -1;
        }
    }
}