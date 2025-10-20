using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionUtilisateurs : Form
    {
        private string utilisateurActuel; // Stocke le nom de l'utilisateur connecté
        private Outil outil = new Outil();

        public GestionUtilisateurs(string user)
        {
            InitializeComponent();
            utilisateurActuel = user; // Garde le nom de l'utilisateur connecté
            chargerUtilisateurs(); // Charge la liste des utilisateurs
            comboBoxSpecialite.Enabled = false; // Désactive le choix de spécialité au début
            comboBoxRole.SelectedIndexChanged += comboBoxRole_SelectedIndexChanged; // Active/désactive la spécialité selon le rôle
        }

        private void comboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Active la liste de spécialité seulement si le rôle est "Enseignant"
            comboBoxSpecialite.Enabled = comboBoxRole.SelectedItem?.ToString() == "Enseignant";
        }

        // cette methode avec (string filtreNom = "") elle joue double role elle charger the Utilisateur (non filter) et avec charger filter elle est appeller avec parametre ou sans parametres
        private void chargerUtilisateurs(string filtreNom = "")
        {
            // Crée la requête pour obtenir tous les utilisateurs
            string requete = "SELECT Utilisateur.IDUtilisateur, Utilisateur.Nom, Utilisateur.Prenom, Utilisateur.Email, Utilisateur.MotDePasse, Utilisateur.Role, Utilisateur.CreerPar, Utilisateur.DateCreation, Utilisateur.ModifierPar, Utilisateur.DateModification, Enseignant.Specialite FROM Utilisateur LEFT JOIN Enseignant ON Utilisateur.IDUtilisateur = Enseignant.IDUtilisateur";
            if (!string.IsNullOrEmpty(filtreNom))
            {
                // Ajoute un filtre si un nom est saisi
                requete += $" WHERE Utilisateur.Nom LIKE '%{filtreNom}%' OR Utilisateur.Prenom LIKE '%{filtreNom}%'";
            }
            // Récupère les données et les affiche dans le tableau
            DataTable table = outil.GetDataTable(requete);
            dataGridViewUtilisateurs.DataSource = table;
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            // Recharge la liste avec le filtre quand on tape un nom
            chargerUtilisateurs(txtSearchName.Text);
        }

        private void dataGridViewUtilisateurs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Vérifie qu'une ligne est cliquée
            {
                // Prend la ligne cliquée
                DataGridViewRow ligne = dataGridViewUtilisateurs.Rows[e.RowIndex];
                // Met les valeurs dans les champs
                txtNom.Text = ligne.Cells["Nom"].Value?.ToString() ?? string.Empty;// remarque pour (string.Empty) est gerer les valeurs nulles
                txtPrenom.Text = ligne.Cells["Prenom"].Value?.ToString() ?? string.Empty;
                txtEmail.Text = ligne.Cells["Email"].Value?.ToString() ?? string.Empty;
                txtMotDePasse.Text = ligne.Cells["MotDePasse"].Value?.ToString() ?? string.Empty;
                comboBoxRole.SelectedItem = ligne.Cells["Role"].Value?.ToString() ?? string.Empty;
                comboBoxSpecialite.SelectedItem = ligne.Cells["Specialite"].Value?.ToString() ?? string.Empty;
            }
        }

        private void viderChamps()
        {
            // Vide tous les champs pour repartir de zéro
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtMotDePasse.Clear();
            comboBoxSpecialite.SelectedIndex = -1;
            comboBoxRole.SelectedIndex = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Vérifie si un rôle est choisi
            if (comboBoxRole.SelectedItem != null)
            {
                // Vérifie que tous les champs nécessaires sont remplis
                if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtMotDePasse.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs (Nom, Prénom, Email, Mot de passe)!",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Vérifie si l'email existe déjà
                string requeteVerif = $"SELECT COUNT(*) FROM Utilisateur WHERE Email = '{txtEmail.Text}'";
                string countStr = outil.Selection(requeteVerif); // Compte les utilisateurs avec cet email
                int count = int.Parse(countStr ?? "0"); // Transforme le résultat en nombre
                if (count == 0) // Si aucun utilisateur n'a cet email
                {
                    // Ajoute l'utilisateur dans la table Utilisateur
                    string requeteInsert = $"INSERT INTO Utilisateur (Nom, Prenom, Email, MotDePasse, Role, CreerPar, DateCreation) VALUES ('{txtNom.Text}', '{txtPrenom.Text}', '{txtEmail.Text}', '{txtMotDePasse.Text}', '{comboBoxRole.SelectedItem}', '{utilisateurActuel}', '{DateTime.Now:yyyy-MM-dd HH:mm:ss}'); SELECT SCOPE_IDENTITY();";
                    outil.RequtteMiseAjour(requeteInsert); // Envoie la requête à la base

                    // Trouve l'ID du nouvel utilisateur
                    string requeteSelectId = $"SELECT TOP 1 IDUtilisateur FROM Utilisateur WHERE Email = '{txtEmail.Text}' ORDER BY DateCreation DESC";
                    string userIdStr = outil.Selection(requeteSelectId); // Récupère l'ID
                    int userId = int.Parse(userIdStr ?? "0"); // Transforme en nombre

                    // Si c'est un enseignant, ajoute sa spécialité
                    if (comboBoxRole.SelectedItem.ToString() == "Enseignant")
                    {
                        string requeteEnseignant = $"INSERT INTO Enseignant (IDUtilisateur, Specialite) VALUES ({userId}, '{comboBoxSpecialite.SelectedItem?.ToString() ?? string.Empty}')";
                        outil.RequtteMiseAjour(requeteEnseignant); // Envoie la requête
                    }

                    chargerUtilisateurs(); // Recharge la liste
                    MessageBox.Show("Utilisateur ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    viderChamps(); // Vide les champs
                }
                else
                {
                    MessageBox.Show("L'utilisateur existe déjà!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un rôle!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Vérifie si une ligne est sélectionnée et un rôle choisi
            if (dataGridViewUtilisateurs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à modifier!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxRole.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un rôle!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vérifie que tous les champs nécessaires sont remplis
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs (Nom, Prénom, Email, Mot de passe)!",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow ligne = dataGridViewUtilisateurs.SelectedRows[0];
            int userId = Convert.ToInt32(ligne.Cells["IDUtilisateur"].Value);

            string requeteVerif = $"SELECT COUNT(*) FROM Utilisateur WHERE Email = '{txtEmail.Text}' AND IDUtilisateur != {userId}";
            string countStr = outil.Selection(requeteVerif);
            int count = int.Parse(countStr ?? "0");
            if (count > 0)
            {
                MessageBox.Show("Cet email est déjà utilisé par un autre utilisateur!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Met à jour les informations de l'utilisateur
            string requeteUpdate = $"UPDATE Utilisateur SET Nom = '{txtNom.Text}', Prenom = '{txtPrenom.Text}', Email = '{txtEmail.Text}', MotDePasse = '{txtMotDePasse.Text}', Role = '{comboBoxRole.SelectedItem}', ModifierPar = '{utilisateurActuel}', DateModification = '{DateTime.Now:yyyy-MM-dd HH:mm:ss}' WHERE IDUtilisateur = {userId}";
            outil.RequtteMiseAjour(requeteUpdate); // Envoie la mise à jour

            // Si c'est un enseignant, met à jour ou ajoute sa spécialité
            if (comboBoxRole.SelectedItem.ToString() == "Enseignant")
            {
                string requeteEnseignant = $"IF EXISTS (SELECT 1 FROM Enseignant WHERE IDUtilisateur = {userId}) UPDATE Enseignant SET Specialite = '{comboBoxSpecialite.SelectedItem?.ToString() ?? string.Empty}' WHERE IDUtilisateur = {userId} ELSE INSERT INTO Enseignant (IDUtilisateur, Specialite) VALUES ({userId}, '{comboBoxSpecialite.SelectedItem?.ToString() ?? string.Empty}')";
                outil.RequtteMiseAjour(requeteEnseignant);
            }

            MessageBox.Show("Utilisateur modifié avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            chargerUtilisateurs(); // Recharge la liste
            viderChamps(); // Vide les champs
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Vérifie si un utilisateur est sélectionné
            if (dataGridViewUtilisateurs.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à supprimer!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment supprimer cet utilisateur ?",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (resultat == DialogResult.Yes)
            {
                DataGridViewRow ligne = dataGridViewUtilisateurs.SelectedRows[0];
                int userId = Convert.ToInt32(ligne.Cells["IDUtilisateur"].Value); // Récupère l'ID de l'utilisateur

                // Supprime l'enregistrement dans la table Enseignant
                string requeteEnseignant = $"DELETE FROM Enseignant WHERE IDUtilisateur = {userId}";
                outil.RequtteMiseAjour(requeteEnseignant); // Envoie la suppression

                // Supprime l'utilisateur dans la table Utilisateur
                string requeteSupprimer = $"DELETE FROM Utilisateur WHERE IDUtilisateur = {userId}";
                outil.RequtteMiseAjour(requeteSupprimer); // Envoie la suppression

                MessageBox.Show("Utilisateur supprimé avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                chargerUtilisateurs(); // Recharge la liste
                viderChamps(); // Vide les champs
            }
        }
    }
}