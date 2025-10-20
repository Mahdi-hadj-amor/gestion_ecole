using System.Data;
using GestionEcolePrimaire;

namespace GestionEcoleLes4Colombes
{
    public partial class Login : Form
    {
        public string roleUtilisateur = ""; // Champ pour stocker le rôle de l'utilisateur
        public string utilisateurActuel = ""; // Champ pour stocker l'utilisateur actuel
        public int identifiantUtilisateur = 0; // Champ pour stocker l'ID de l'utilisateur
        private Menu formulaireMenu; // Référence au formulaire Menu

        // Instance de la classe Outil pour interagir avec la base de données
        private Outil outil = new Outil();


        public Login(Menu menu)
        {
            InitializeComponent();
            formulaireMenu = menu;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string courriel = txtEmail.Text; // Récupère l'email depuis la zone de texte
            string motDePasse = txtPassword.Text; // Récupère le mot de passe depuis la zone de texte

            // Valide les informations de connexion
            bool estValide = ValiderConnexion(courriel, motDePasse);
            if (estValide)
            {
                lblErrorMessage.Text = ""; // Efface tout message d'erreur précédent
                MessageBox.Show("Connexion réussie !"); // Affiche un message de succès

                // Appelle une méthode dans le formulaire Menu pour gérer la connexion réussie
                formulaireMenu.HandleLoginSuccess(utilisateurActuel, identifiantUtilisateur, roleUtilisateur);
            }
            else
            {
                lblErrorMessage.Text = "Courriel ou mot de passe invalide.";
            }
        }

        // Méthode pour valider les informations de connexion et obtenir le rôle et l'utilisateur
        private bool ValiderConnexion(string courriel, string motDePasse)
        {
            // ❌ CODE NON SÉCURISÉ (NE PAS UTILISER EN PRODUCTION) ❌
            string requete = "SELECT IDUtilisateur, Role, Nom FROM Utilisateur WHERE Email = '" + courriel + "' AND MotDePasse = '" + motDePasse + "'";

            // Exécute la requête et vérifie le résultat
            if (outil.RequttedeRecherche(requete)) // Si la requête retourne true (un utilisateur existe)
            {
                DataTable table = outil.GetDataTable(requete); // Récupère les données dans une table
                if (table.Rows.Count > 0)
                {
                    DataRow ligne = table.Rows[0];
                    roleUtilisateur = ligne["Role"]?.ToString() ?? string.Empty; // Récupère le rôle de l'utilisateur, gère les valeurs nulles
                    utilisateurActuel = ligne["Nom"]?.ToString() ?? string.Empty; // Récupère le nom de l'utilisateur, gère les valeurs nulles
                    identifiantUtilisateur = Convert.ToInt32(ligne["IDUtilisateur"]); // Récupère l'ID de l'utilisateur
                    return true; // Retourne vrai pour indiquer une connexion réussie
                }
                return false; // Retourne faux si aucune donnée trouvée
            }
            return false; // Retourne faux si la requête échoue
        }

        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            // Bascule la visibilité des caractères du mot de passe
            txtPassword.PasswordChar = txtPassword.PasswordChar == '•' ? '\0' : '•';
        }

        private void Btn_ExitLogin_Click(object sender, EventArgs e)
        {
            DialogResult resultat = MessageBox.Show("Êtes-vous sûr de vouloir quitter l'application?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultat == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}