using System;
using System.Data;
using System.Windows.Forms;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionNotes : Form
    {
        private string utilisateurActuel; // Nom de l'utilisateur actuel.
        private int idUtilisateur; // ID de l'utilisateur actuel.

        private Outil outil = new Outil();


        public GestionNotes(string utilisateur, int idUtilisateur)
        {
            InitializeComponent();
            utilisateurActuel = utilisateur;
            this.idUtilisateur = idUtilisateur;
        }


        private void GestionNotes_Load(object sender, EventArgs e)
        {
            // Chargement des de AnneesScolaires et les niveaux.
            chargerAnneesScolaires();
            chargerNiveaux();
            // Initialisation les combobox pour devient ne pas selectionner par defaut
            comboBoxAnneeScolaire.SelectedIndex = -1;
            comboBoxNiveau.SelectedIndex = -1;
            comboBoxClasses.SelectedIndex = -1;
            comboBoxMatieres.SelectedIndex = -1;
            comboBoxTrimestre.SelectedIndex = -1;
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
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des années scolaires : {ex.Message}", "Erreur");
            }
        }


        private void chargerNiveaux()
        {
            try
            {
                string requete = $@"
                    SELECT DISTINCT n.IDNiveau, n.NomNiveau 
                    FROM Niveau n
                    JOIN Classe c ON n.IDNiveau = c.IDNiveau
                    JOIN AffectationEnseignants ae ON c.IDClasse = ae.IDClasse
                    WHERE ae.IDUtilisateur = {idUtilisateur}";

                // Filtre par année scolaire si une année est sélectionnée.
                if (comboBoxAnneeScolaire.SelectedValue != null &&
                    int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int anneeScolaireId))
                {
                    requete += $" AND ae.IDAnneeScolaire = {anneeScolaireId}";
                }

                DataTable table = outil.GetDataTable(requete);

                comboBoxNiveau.DataSource = table;
                comboBoxNiveau.DisplayMember = "NomNiveau";
                comboBoxNiveau.ValueMember = "IDNiveau";
                comboBoxNiveau.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des niveaux : {ex.Message}", "Erreur");
            }
        }


        private void chargerClasses(int idNiveau)
        {
            try 
            {
                string requete = $@"
                    SELECT DISTINCT c.IDClasse, c.NomClasse 
                    FROM Classe c
                    JOIN AffectationEnseignants ae ON c.IDClasse = ae.IDClasse
                    WHERE ae.IDUtilisateur = {idUtilisateur} AND c.IDNiveau = {idNiveau}";

                if (comboBoxAnneeScolaire.SelectedValue != null &&
                    int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int anneeScolaireId))
                {
                    requete += $" AND ae.IDAnneeScolaire = {anneeScolaireId}";
                }

                DataTable table = outil.GetDataTable(requete);

                comboBoxClasses.DataSource = table;
                comboBoxClasses.DisplayMember = "NomClasse";
                comboBoxClasses.ValueMember = "IDClasse";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des classes : {ex.Message}", "Erreur");
            }
        }

        private void chargerMatieres(int idNiveau)
        {
            try 
            {
                string requete = $@"
                    SELECT DISTINCT m.IDMatiere, m.NomMatiere 
                    FROM Matiere m
                    JOIN AffectationEnseignants ae ON m.IDMatiere = ae.IDMatiere
                    JOIN Classe c ON ae.IDClasse = c.IDClasse
                    WHERE ae.IDUtilisateur = {idUtilisateur} AND c.IDNiveau = {idNiveau}";

                // Filtre par année scolaire si une année est sélectionnée.
                if (comboBoxAnneeScolaire.SelectedValue != null &&
                    int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int anneeScolaireId))
                {
                    requete += $" AND ae.IDAnneeScolaire = {anneeScolaireId}";
                }

                DataTable table = outil.GetDataTable(requete);

                comboBoxMatieres.DataSource = table;
                comboBoxMatieres.DisplayMember = "NomMatiere";
                comboBoxMatieres.ValueMember = "IDMatiere";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des matières : {ex.Message}", "Erreur");
            }
        }


        private void chargerNotes(int idClasse, int idMatiere, int trimestre)
        {
            try
            {
                string requete = $@"
                    SELECT e.IDEleve, e.Nom AS NomEleve, n.ValeurNote
                    FROM Eleve e
                    LEFT JOIN Note n ON e.IDEleve = n.IDEleve 
                        AND n.IDMatiere = {idMatiere} 
                        AND n.Trimestre = {trimestre}
                        AND n.IDAnneeScolaire = {comboBoxAnneeScolaire.SelectedValue}
                    WHERE e.IDEleve IN (
                        SELECT IDEleve 
                        FROM AffectationEleve 
                        WHERE IDClasse = {idClasse} 
                        AND IDAnneeScolaire = {comboBoxAnneeScolaire.SelectedValue})"; // Requête SQL pour récupérer les notes.

                DataTable table = outil.GetDataTable(requete);

                dataGridViewNotes.DataSource = table;
                dataGridViewNotes.Columns["IDEleve"].HeaderText = "ID Élève";
                dataGridViewNotes.Columns["NomEleve"].HeaderText = "Nom Élève";
                dataGridViewNotes.Columns["ValeurNote"].HeaderText = "Note";

                dataGridViewNotes.Columns["IDEleve"].ReadOnly = true; // Rend la colonne ID Élève non modifiable.
                dataGridViewNotes.Columns["NomEleve"].ReadOnly = true; // Rend la colonne Nom Élève non modifiable.
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des notes : {ex.Message}", "Erreur");
            }
        }

        // Événement déclenché lors du changement de sélection dans le ComboBox des années scolaires.
        private void comboBoxAnneeScolaire_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxAnneeScolaire.SelectedValue != null)
            {
                chargerNiveaux(); // Recharge les niveaux avec le filtre par année scolaire.
                comboBoxClasses.DataSource = null; // Réinitialise les classes.
                comboBoxMatieres.DataSource = null; // Réinitialise les matières.
                dataGridViewNotes.DataSource = null; // Réinitialise les notes.
            }
        }

        // Événement déclenché lors du changement de sélection dans le ComboBox des niveaux.
        private void comboBoxNiveau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxNiveau.SelectedValue != null &&
                int.TryParse(comboBoxNiveau.SelectedValue.ToString(), out int idNiveau))
            {
                chargerClasses(idNiveau); // Charge les classes correspondantes.
                chargerMatieres(idNiveau); // Charge les matières correspondantes.
                comboBoxClasses.SelectedIndex = -1; // Réinitialise la sélection des classes.
                comboBoxMatieres.SelectedIndex = -1; // Réinitialise la sélection des matières.
                dataGridViewNotes.DataSource = null; // Réinitialise les notes.
            }
        }

        // Méthode générique pour recharger les notes quand les sélections changent.
        private void chargerNotesSiSelectionComplete()
        {
            if (comboBoxAnneeScolaire.SelectedValue != null &&
                comboBoxClasses.SelectedValue != null &&
                comboBoxMatieres.SelectedValue != null &&
                comboBoxTrimestre.SelectedItem != null &&
                int.TryParse(comboBoxClasses.SelectedValue.ToString(), out int idClasse) &&
                int.TryParse(comboBoxMatieres.SelectedValue.ToString(), out int idMatiere) &&
                int.TryParse(comboBoxTrimestre.SelectedItem.ToString(), out int trimestre))
            {
                chargerNotes(idClasse, idMatiere, trimestre); // Charge les notes si toutes les sélections sont complètes.
            }
            else
            {
                dataGridViewNotes.DataSource = null; // Réinitialise les notes si les sélections ne sont pas complètes.
            }
        }


        private void dataGridViewNotes_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewNotes.Columns["ValeurNote"].Index) // Vérifie si la cellule modifiée est dans la colonne Note.
            {
                DataGridViewCell cellule = dataGridViewNotes.Rows[e.RowIndex].Cells[e.ColumnIndex]; // Récupère la cellule modifiée.
                if (cellule.Value != null && (!float.TryParse(cellule.Value.ToString(), out float note) || note < 0 || note > 20))
                {
                    MessageBox.Show("Veuillez entrer une note valide entre 0 et 20 !", "Erreur"); // Affiche un message d’erreur.
                    cellule.Value = DBNull.Value; // Réinitialise la valeur si elle est invalide.
                }
            }
        }

        // Événement déclenché en cas d’erreur de format dans le DataGridView.
        private void dataGridViewNotes_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false; // Empêche l’application de planter.
            MessageBox.Show("Erreur de format : Veuillez utiliser des nombres valides (ex: 12,5).", "Erreur"); // Affiche un message d’erreur.
        }

        // Événement déclenché lors du clic sur le bouton d’enregistrement des notes.
        private void btnSaveNotes_Click(object sender, EventArgs e)
        {
            if (comboBoxAnneeScolaire.SelectedValue != null &&
                comboBoxClasses.SelectedValue != null &&
                comboBoxMatieres.SelectedValue != null &&
                comboBoxTrimestre.SelectedItem != null &&
                int.TryParse(comboBoxAnneeScolaire.SelectedValue.ToString(), out int anneeScolaireId) &&
                int.TryParse(comboBoxClasses.SelectedValue.ToString(), out int idClasse) &&
                int.TryParse(comboBoxMatieres.SelectedValue.ToString(), out int idMatiere) &&
                int.TryParse(comboBoxTrimestre.SelectedItem.ToString(), out int trimestre))
            {
                try // Bloc pour gérer les erreurs.
                {
                    foreach (DataGridViewRow ligne in dataGridViewNotes.Rows) // Parcourt toutes les lignes du DataGridView.
                    {
                        if (ligne.Cells["ValeurNote"].Value != null &&
                            float.TryParse(ligne.Cells["ValeurNote"].Value.ToString(), out float note))
                        {
                            int idEleve = Convert.ToInt32(ligne.Cells["IDEleve"].Value); // Récupère l’ID de l’élève.
                            string noteFormatee = note.ToString(System.Globalization.CultureInfo.InvariantCulture); // Formate la note pour éviter les problèmes de virgule.

                            // Requête SQL pour insérer ou mettre à jour une note.
                            string requete = $@"
                                IF EXISTS (
                                    SELECT 1 
                                    FROM Note 
                                    WHERE IDEleve = {idEleve} 
                                    AND IDMatiere = {idMatiere} 
                                    AND Trimestre = {trimestre} 
                                    AND IDAnneeScolaire = {anneeScolaireId}
                                )
                                BEGIN
                                    UPDATE Note 
                                    SET ValeurNote = {noteFormatee}, 
                                        ModifierPar = '{utilisateurActuel}', 
                                        DateModification = GETDATE()
                                    WHERE IDEleve = {idEleve} 
                                    AND IDMatiere = {idMatiere} 
                                    AND Trimestre = {trimestre} 
                                    AND IDAnneeScolaire = {anneeScolaireId}
                                END
                                ELSE
                                BEGIN
                                    INSERT INTO Note (
                                        IDEleve, 
                                        IDMatiere, 
                                        Trimestre, 
                                        IDAnneeScolaire, 
                                        ValeurNote, 
                                        CreerPar, 
                                        DateCreation
                                    )
                                    VALUES (
                                        {idEleve}, 
                                        {idMatiere}, 
                                        {trimestre}, 
                                        {anneeScolaireId}, 
                                        {noteFormatee}, 
                                        '{utilisateurActuel}', 
                                        GETDATE()
                                    )
                                END";

                            outil.RequtteMiseAjour(requete); // Exécute la requête d’insertion ou mise à jour.
                        }
                    }

                    chargerNotes(idClasse, idMatiere, trimestre); // Recharge les notes pour refléter les modifications.
                    MessageBox.Show("Notes enregistrées avec succès !", "Succès"); // Affiche un message de succès.
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'enregistrement des notes : {ex.Message}", "Erreur"); // Affiche un message d’erreur.
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une année scolaire, une classe, une matière et un trimestre.", "Erreur"); // Affiche un message d’erreur.
            }
        }

        // Événement déclenché lors du changement de sélection dans le ComboBox des classes.
        private void comboBoxClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            chargerNotesSiSelectionComplete(); // Recharge les notes si toutes les sélections sont complètes.
        }

        // Événement déclenché lors du changement de sélection dans le ComboBox des matières.
        private void comboBoxMatieres_SelectedIndexChanged(object sender, EventArgs e)
        {
            chargerNotesSiSelectionComplete(); // Recharge les notes si toutes les sélections sont complètes.
        }

        // Événement déclenché lors du changement de sélection dans le ComboBox des trimestres.
        private void comboBoxTrimestre_SelectedIndexChanged(object sender, EventArgs e)
        {
            chargerNotesSiSelectionComplete(); // Recharge les notes si toutes les sélections sont complètes.
        }
    }
}