using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    
    public partial class AffectationEnseignants : Form
    {

        private string utilisateurActuel;
        private Outil outil = new Outil();

        public AffectationEnseignants(string user)
        {
            InitializeComponent();
            utilisateurActuel = user;
        }

        private void AffectationEnseignants_Load(object sender, EventArgs e)
        {
            chargerEnseignants();
            chargerNiveaux();
            chargerAnneesScolaires();
        }


        private void chargerAnneesScolaires()
        {
            string requete = "SELECT IDAnneeScolaire, NomAnneeScolaire FROM AnneeScolaire";

            // remplier cette combox annee pour filtrer les enseignants
            DataTable table1 = outil.GetDataTable(requete);
            comboBoxAnneeScolaireFilter.DataSource = table1;
            comboBoxAnneeScolaireFilter.DisplayMember = "NomAnneeScolaire";
            comboBoxAnneeScolaireFilter.ValueMember = "IDAnneeScolaire";
            comboBoxAnneeScolaireFilter.SelectedIndex = -1;

            // remplier cette  combox pour ajouter un annee pour affecter un ensignant 
            DataTable table2 = outil.GetDataTable(requete);
            comboBoxAnneeScolaireAssignment.DataSource = table2;
            comboBoxAnneeScolaireAssignment.DisplayMember = "NomAnneeScolaire";
            comboBoxAnneeScolaireAssignment.ValueMember = "IDAnneeScolaire";
            comboBoxAnneeScolaireAssignment.SelectedIndex = -1;
        }

        // Méthode pour charger les enseignants dans le DataGridView.
        // Paramètre anneeScolaireId : ID de l'année scolaire pour filtrer (facultatif).
        private void chargerEnseignants(int? anneeScolaireId = null)
        {
            // Requête SQL pour récupérer les enseignants.
            string requete = @"
                    SELECT DISTINCT u.IDUtilisateur, u.Nom, u.Prenom, e.Specialite
                    FROM Enseignant e 
                    JOIN Utilisateur u ON e.IDUtilisateur = u.IDUtilisateur
                    LEFT JOIN AffectationEnseignants a ON u.IDUtilisateur = a.IDUtilisateur
                    WHERE 1=1";
            // where 1=1 est une astuce pour ajouter facilement des conditions supplémentaires.

            if (anneeScolaireId.HasValue) // Vérifie si un filtre d'année est fourni.
            {
                requete += " AND a.IDAnneeScolaire = " + anneeScolaireId.Value; // Ajoute le filtre.
            }

            DataTable table = outil.GetDataTable(requete);
            dataGridViewEnseignants.DataSource = table;
        }

        // Méthode pour charger les niveaux dans le ComboBox.
        private void chargerNiveaux()
        {
            string requete = "SELECT IDNiveau, NomNiveau FROM Niveau";

            DataTable table = outil.GetDataTable(requete);
            comboBoxNiveau.DataSource = table;
            comboBoxNiveau.DisplayMember = "NomNiveau";
            comboBoxNiveau.ValueMember = "IDNiveau";
            comboBoxNiveau.SelectedIndex = -1; // Pas de sélection par défaut.
        }

        // Méthode pour charger les classes pour un niveau spécifique.
        // Paramètre niveauId : ID du niveau sélectionné.
        private void chargerClasses(int niveauId)
        {
            string requete = "SELECT IDClasse, NomClasse FROM Classe WHERE IDNiveau = " + niveauId; // Requête pour les classes.

            DataTable table = outil.GetDataTable(requete);
            comboBoxClasses.DataSource = table;
            comboBoxClasses.DisplayMember = "NomClasse"; 
            comboBoxClasses.ValueMember = "IDClasse"; 
        }

        // Méthode pour charger les matières pour un niveau spécifique.
        // Paramètre niveauId : ID du niveau sélectionné.
        private void chargerMatieres(int niveauId)
        {
            // Requête SQL pour récupérer les matières via NiveauMatiere.
            string requete = @"
                SELECT m.IDMatiere, m.NomMatiere
                FROM Matiere m
                INNER JOIN NiveauMatiere nm ON m.IDMatiere = nm.IDMatiere
                WHERE nm.IDNiveau = " + niveauId;

            DataTable table = outil.GetDataTable(requete);
            comboBoxMatieres.DataSource = table;
            comboBoxMatieres.DisplayMember = "NomMatiere";
            comboBoxMatieres.ValueMember = "IDMatiere";
        }

        // Méthode pour charger les affectations d’un enseignant.
        // Paramètre enseignantId : ID de l’enseignant sélectionné.
        private void chargerAffectations(int enseignantId)
        {
            // Requête SQL pour récupérer les affectations.
            string requete = @"
                    SELECT  a.IDUtilisateur, a.IDMatiere, a.IDClasse, a.IDAnneeScolaire, n.NomNiveau AS Niveau, c.NomClasse AS Classe, m.NomMatiere AS Matiere, ans.NomAnneeScolaire AS AnneeScolaire, a.AffecterPar, a.ModifiePar, a.DateAffectation, a.DateModification
                    FROM AffectationEnseignants a
                    JOIN Classe c ON a.IDClasse = c.IDClasse
                    JOIN Niveau n ON c.IDNiveau = n.IDNiveau
                    JOIN Matiere m ON a.IDMatiere = m.IDMatiere
                    JOIN AnneeScolaire ans ON a.IDAnneeScolaire = ans.IDAnneeScolaire
                    WHERE a.IDUtilisateur = " + enseignantId;

            // Filtre par année scolaire si sélectionnée.
            if (comboBoxAnneeScolaireFilter.SelectedValue != null &&
                int.TryParse(comboBoxAnneeScolaireFilter.SelectedValue.ToString(), out int anneeScolaireId))
            {
                requete += " AND a.IDAnneeScolaire = " + anneeScolaireId; // Ajoute le filtre.
            }

            DataTable table = outil.GetDataTable(requete);
            dataGridViewAssignments.DataSource = table;
            // ces colonnes sont cachées pour ne pas encombrer l'affichage car elles ne sont pas nécessaires pour l'utilisateur.
            dataGridViewAssignments.Columns["IDUtilisateur"].Visible = false;
            dataGridViewAssignments.Columns["IDMatiere"].Visible = false;
            dataGridViewAssignments.Columns["IDClasse"].Visible = false;
            dataGridViewAssignments.Columns["IDAnneeScolaire"].Visible = false;
        }

        // Événement lors du changement dans le ComboBox des années de filtrage.
        private void comboBoxAnneeScolaireFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Vérifie si une année est sélectionnée.
            if (comboBoxAnneeScolaireFilter.SelectedValue != null &&
                int.TryParse(comboBoxAnneeScolaireFilter.SelectedValue.ToString(), out int anneeScolaireId))
            {
                chargerEnseignants(anneeScolaireId); // Charge les enseignants filtrés.
                // clear les affectations.
                dataGridViewAssignments.DataSource = null; // Réinitialise le DataGridView des affectations.
                dataGridViewAssignments.Rows.Clear(); // Vide les lignes.

            }
            else
            {
                chargerEnseignants(); // Charge tous les enseignants.
            }
        }

        // Événement lors du changement dans le ComboBox des niveaux.
        private void comboBoxNiveau_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Vérifie si un niveau est sélectionné.
            if (comboBoxNiveau.SelectedValue != null && int.TryParse(comboBoxNiveau.SelectedValue.ToString(), out int niveauId))
            {
                chargerClasses(niveauId); // Charge les classes.
                chargerMatieres(niveauId); // Charge les matières.
            }
        }

        // Événement lors du changement de sélection dans le DataGridView des enseignants.
        private void dataGridViewEnseignants_SelectionChanged(object sender, EventArgs e)
        {
            // Vérifie si une ligne est sélectionnée.
            if (dataGridViewEnseignants.SelectedRows.Count > 0)
            {
                DataGridViewRow ligne = dataGridViewEnseignants.SelectedRows[0]; // Récupère la ligne.
                // Vérifie que la ligne et l'ID ne sont pas nulles.
                if (ligne != null && ligne.Cells["IDUtilisateur"].Value != DBNull.Value) // remarque pour DBNull.Value est utiliser pour vérifier si la valeur est null.
                {
                    int idEnseignant = Convert.ToInt32(ligne.Cells["IDUtilisateur"].Value); // Récupère l’ID.
                    chargerAffectations(idEnseignant); // Charge les affectations.
                }
            }
        }

        // Événement lors du clic sur le bouton d’affectation.
        private void btnAffecter_Click(object sender, EventArgs e)
        {
            // Vérifie que tous les champs sont sélectionnés.
            if (dataGridViewEnseignants.SelectedRows.Count > 0 &&
                comboBoxMatieres.SelectedItem != null &&
                comboBoxClasses.SelectedItem != null &&
                comboBoxAnneeScolaireAssignment.SelectedItem != null)
            {
                DataGridViewRow ligne = dataGridViewEnseignants.SelectedRows[0]; // Récupère la ligne.
                if (ligne != null)
                {
                    int idEnseignant = Convert.ToInt32(ligne.Cells["IDUtilisateur"].Value); // Récupère l’ID.
                    int idMatiere = Convert.ToInt32(comboBoxMatieres.SelectedValue); // Récupère l’ID de la matière.
                    int idClasse = Convert.ToInt32(comboBoxClasses.SelectedValue); // Récupère l’ID de la classe.
                    int idAnneeScolaire = Convert.ToInt32(comboBoxAnneeScolaireAssignment.SelectedValue); // Récupère l’ID de l’année.

                    // Requête pour vérifier si l’affectation existe.
                    string requeteVerif = @"
                        SELECT COUNT(*) 
                        FROM AffectationEnseignants 
                        WHERE IDUtilisateur = " + idEnseignant + " AND IDMatiere = " + idMatiere +
                        " AND IDClasse = " + idClasse + " AND IDAnneeScolaire = " + idAnneeScolaire;

                    if (!outil.RequttedeRecherche(requeteVerif)) // Si l’affectation n’existe pas.
                    {
                        // Requête pour insérer une nouvelle affectation.
                        string requeteInsert = @"
                            INSERT INTO AffectationEnseignants 
                            (IDUtilisateur, IDMatiere, IDClasse, IDAnneeScolaire, AffecterPar, DateAffectation) 
                            VALUES (" + idEnseignant + ", " + idMatiere + ", " + idClasse + ", " + idAnneeScolaire +
                            ", '" + utilisateurActuel + "', GETDATE())";

                        outil.RequtteMiseAjour(requeteInsert); // Exécute l’insertion.

                        chargerAffectations(idEnseignant); // Recharge les affectations.
                        MessageBox.Show("Affectation réussie!", "Succès");
                    }
                    else
                    {
                        MessageBox.Show("Cette affectation existe déjà.", "Erreur");
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un enseignant, une matière, une classe et une année.", "Erreur");
            }
        }

        // Événement lors du clic sur le bouton de modification.
        private void btnEditAssignment_Click(object sender, EventArgs e)
        {
            // Vérifie que tous les champs sont sélectionnés.
            if (dataGridViewAssignments.SelectedRows.Count > 0 &&
                dataGridViewEnseignants.SelectedRows.Count > 0 &&
                comboBoxMatieres.SelectedItem != null &&
                comboBoxClasses.SelectedItem != null &&
                comboBoxAnneeScolaireAssignment.SelectedItem != null)
            {
                DataGridViewRow ligneEnseignant = dataGridViewEnseignants.SelectedRows[0]; // Récupère la ligne de l’enseignant.
                DataGridViewRow ligneAffectation = dataGridViewAssignments.SelectedRows[0]; // Récupère la ligne de l’affectation.

                int idEnseignant = Convert.ToInt32(ligneAffectation.Cells["IDUtilisateur"].Value); // Récupère l’ID.
                int idMatiereActuelle = Convert.ToInt32(ligneAffectation.Cells["IDMatiere"].Value); // Récupère l’ID de la matière.
                int idClasseActuelle = Convert.ToInt32(ligneAffectation.Cells["IDClasse"].Value); // Récupère l’ID de la classe.
                int idAnneeScolaireActuelle = Convert.ToInt32(ligneAffectation.Cells["IDAnneeScolaire"].Value); // Récupère l’ID de l’année.

                // Requête pour mettre à jour l’affectation.
                string requeteUpdate = @"
                    UPDATE AffectationEnseignants 
                    SET ModifiePar = '" + utilisateurActuel + @"', 
                        DateModification = GETDATE(),
                        IDMatiere = " + Convert.ToInt32(comboBoxMatieres.SelectedValue) + @",
                        IDClasse = " + Convert.ToInt32(comboBoxClasses.SelectedValue) + @",        
                        IDAnneeScolaire = " + Convert.ToInt32(comboBoxAnneeScolaireAssignment.SelectedValue) + @"
                    WHERE IDUtilisateur = " + idEnseignant +
                    " AND IDMatiere = " + idMatiereActuelle +
                    " AND IDClasse = " + idClasseActuelle +
                    " AND IDAnneeScolaire = " + idAnneeScolaireActuelle;

                outil.RequtteMiseAjour(requeteUpdate); // Exécute la mise à jour.

                chargerAffectations(idEnseignant); // Recharge les affectations.
                MessageBox.Show("Affectation modifiée!", "Succès"); // Message de succès.
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une affectation, un enseignant, une matière, une classe et une année.", "Erreur"); // Message d’erreur.
            }
        }

        // Événement lors du clic sur le bouton de suppression.
        private void btnDeleteAssignment_Click(object sender, EventArgs e)
        {
            // Vérifie qu’une affectation et un enseignant sont sélectionnés.
            if (dataGridViewAssignments.SelectedRows.Count > 0 &&
                dataGridViewEnseignants.SelectedRows.Count > 0)
            {
                // Demande confirmation.
                DialogResult resultat = MessageBox.Show(
                    "Voulez-vous supprimer cette affectation ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (resultat == DialogResult.Yes) // Si oui.
                {
                    DataGridViewRow ligneAffectation = dataGridViewAssignments.SelectedRows[0]; // Récupère la ligne.
                    DataGridViewRow ligneEnseignant = dataGridViewEnseignants.SelectedRows[0]; // Récupère la ligne de l’enseignant.

                    int idEnseignant = Convert.ToInt32(ligneAffectation.Cells["IDUtilisateur"].Value); // Récupère l’ID.
                    int idMatiere = Convert.ToInt32(ligneAffectation.Cells["IDMatiere"].Value); // Récupère l’ID de la matière.
                    int idClasse = Convert.ToInt32(ligneAffectation.Cells["IDClasse"].Value); // Récupère l’ID de la classe.
                    int idAnneeScolaire = Convert.ToInt32(ligneAffectation.Cells["IDAnneeScolaire"].Value); // Récupère l’ID de l’année.

                    // Requête pour supprimer.
                    string requeteSupprimer = @"
                        DELETE FROM AffectationEnseignants 
                        WHERE IDUtilisateur = " + idEnseignant +
                        " AND IDMatiere = " + idMatiere +
                        " AND IDClasse = " + idClasse +
                        " AND IDAnneeScolaire = " + idAnneeScolaire;

                    outil.RequtteMiseAjour(requeteSupprimer); // Exécute la suppression.

                    chargerAffectations(idEnseignant); // Recharge les affectations.
                    MessageBox.Show("Affectation supprimée!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une affectation.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}