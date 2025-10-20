using System;
using System.Windows.Forms;

namespace GestionEcoleLes4Colombes
{
    public partial class Menu : Form
    {
        // Variables pour les infos de l'utilisateur
        private string utilisateurActuel;
        private int identifiantUtilisateur;
        private string roleUtilisateur;

        // Tableau des boutons défini une seule fois
        private Button[] boutonsMenu;

        // Constructeur
        public Menu(string roleUtilisateurParam, string utilisateur, int identifiant)
        {
            InitializeComponent();
            utilisateurActuel = utilisateur;
            identifiantUtilisateur = identifiant;
            roleUtilisateur = roleUtilisateurParam;

            // Initialisation du tableau des boutons une seule fois
            boutonsMenu = new Button[] {
                btnDashboard, btnNiveaux, btnClasses, btnEnseignants, btnMatieres,
                btnInscription, btnAffectation, btnPaiement,
                btnUtilisateur, BtnAbsence, btnNotes, btnLogout
            };

            // Désactiver tous les boutons au démarrage
            foreach (var bouton in boutonsMenu)
            {
                DesactiverBouton(bouton);
            }

            // Activer le bouton About par défaut
            btnAbout.Enabled = true;
            btnAbout.BackColor = SystemColors.Control;
            btnAbout.ForeColor = SystemColors.ControlText;
        }

        // Événement de chargement du formulaire
        private void Menu_Load(object sender, EventArgs e)
        {
            AfficherFormulaireLogin();
        }

        // Afficher le formulaire de login
        private void AfficherFormulaireLogin()
        {
            Login formulaireLogin = new Login(this);
            AfficherFormulaireDansPanneau(formulaireLogin);
        }

        // Gérer la connexion réussie
        public void HandleLoginSuccess(string utilisateur, int identifiant, string role)
        {
            utilisateurActuel = utilisateur;
            identifiantUtilisateur = identifiant;
            roleUtilisateur = role;

            // Configurer les boutons selon le rôle
            ConfigurerAccesSelonRole(roleUtilisateur);

            // Activer le bouton Logout
            btnLogout.Enabled = true;
            btnLogout.BackColor = SystemColors.Control;
            btnLogout.ForeColor = SystemColors.ControlText;

            // Message de bienvenue
            MessageBox.Show("Bienvenue " + utilisateurActuel + "!");

            // Afficher une interface selon le rôle
            if (roleUtilisateur == "Admin" || roleUtilisateur == "Secritaire")
            {
                AfficherFormulaireDansPanneau(new Dashbord());
            }
            else if (roleUtilisateur == "Enseignant")
            {
                AfficherFormulaireDansPanneau(new GestionNotes(utilisateurActuel, identifiantUtilisateur));
            }
            else if (roleUtilisateur == "GestionAbsent")
            {
                AfficherFormulaireDansPanneau(new GestionAbsences(utilisateurActuel));
            }
            else if (roleUtilisateur == "GestionPaiement")
            {
                AfficherFormulaireDansPanneau(new GestionPaiements(utilisateurActuel));
            }
            else
            {
                mainPanel.Controls.Clear();
            }
        }

        // Méthode pour ouvrir un formulaire (remplace les méthodes individuelles des boutons)
        private void OuvrirFormulaire(object sender, EventArgs e)
        {
            // Conversion de l'objet sender en Button (technique avancée de type casting)
            // Le mot-clé "as" permet de convertir de manière sûre, retourne null si la conversion échoue
            Button bouton = sender as Button;
            string nomBouton = bouton.Name;

            Form formulaire = null;
            switch (nomBouton)
            {
                case "btnDashboard":
                    formulaire = new Dashbord();
                    break;
                case "btnNiveaux":
                    formulaire = new GestionNiveaux(utilisateurActuel);
                    break;
                case "btnClasses":
                    formulaire = new GestionClasses(utilisateurActuel);
                    break;
                case "btnEnseignants":
                    formulaire = new AffectationEnseignants(utilisateurActuel);
                    break;
                case "btnMatieres":
                    formulaire = new GestionMatieres(utilisateurActuel);
                    break;
                case "btnInscription":
                    formulaire = new InscriptionEleves(utilisateurActuel);
                    break;
                case "btnAffectation":
                    formulaire = new AffectationEleves();
                    break;
                case "btnNotes":
                    formulaire = new GestionNotes(utilisateurActuel, identifiantUtilisateur);
                    break;
                case "btnPaiement":
                    formulaire = new GestionPaiements(utilisateurActuel);
                    break;
                case "btnUtilisateur":
                    formulaire = new GestionUtilisateurs(utilisateurActuel);
                    break;
                case "BtnAbsence":
                    formulaire = new GestionAbsences(utilisateurActuel);
                    break;
            }

            if (formulaire != null)
            {
                AfficherFormulaireDansPanneau(formulaire);
            }
        }

        // Bouton Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult resultat = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Confirmation de déconnexion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultat == DialogResult.Yes)
            {
                foreach (var bouton in boutonsMenu)
                {
                    DesactiverBouton(bouton);
                }

                utilisateurActuel = "";
                identifiantUtilisateur = 0;
                roleUtilisateur = "";

                AfficherFormulaireLogin();
            }
        }

        // Bouton About
        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("School Management System\nVersion 1.0\nDeveloped by Team", "About");
        }

        // Afficher un formulaire dans le panneau
        private void AfficherFormulaireDansPanneau(Form formulaire)
        {
            formulaire.TopLevel = false;
            formulaire.FormBorderStyle = FormBorderStyle.None;
            formulaire.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(formulaire);
            formulaire.Show();
        }

        // Variable pour l'état de la barre latérale
        bool estEtendu = false;

        // Animation de la barre latérale (technique avancée : utilisation d'un Timer pour animer)
        // Le Timer déclenche cet événement à intervalles réguliers pour ajuster la largeur
        private void SideBarTimer_Tick(object sender, EventArgs e)
        {
            if (estEtendu)
            {
                sidePanel.Width -= 10;
                if (sidePanel.Width <= sidePanel.MinimumSize.Width)
                {
                    sidePanel.Width = sidePanel.MinimumSize.Width;
                    SideBarTimer.Stop();
                }
            }
            else
            {
                sidePanel.Width += 10;
                if (sidePanel.Width >= sidePanel.MaximumSize.Width)
                {
                    sidePanel.Width = sidePanel.MaximumSize.Width;
                    SideBarTimer.Stop();
                }
            }
        }

        // Bouton pour ouvrir/fermer la barre latérale
        private void MenuButton_Click(object sender, EventArgs e)
        {
            if (!SideBarTimer.Enabled)
            {
                estEtendu = !estEtendu;
                SideBarTimer.Start();
            }
        }

        // Configurer l'accès selon le rôle
        private void ConfigurerAccesSelonRole(string role)
        {
            foreach (var bouton in boutonsMenu)
            {
                DesactiverBouton(bouton);
            }

            if (role == "Admin")
            {
                foreach (var bouton in boutonsMenu)
                {
                    ActiverBouton(bouton);
                }
            }
            else if (role == "Enseignant")
            {
                ActiverBouton(btnNotes);
            }
            else if (role == "GestionAbsent")
            {
                ActiverBouton(BtnAbsence);
            }
            else if (role == "GestionPaiement")
            {
                ActiverBouton(btnPaiement);
            }
            else if (role == "Secritaire")
            {
                ActiverBouton(btnInscription);
                ActiverBouton(btnAffectation);
                ActiverBouton(btnDashboard);
            }
            else
            {
                MessageBox.Show("Rôle inconnu : " + role);
            }
        }

        // Activer un bouton
        private void ActiverBouton(Button bouton)
        {
            bouton.Enabled = true;
            bouton.BackColor = SystemColors.Control;
            bouton.ForeColor = SystemColors.ControlText;
        }

        // Désactiver un bouton
        private void DesactiverBouton(Button bouton)
        {
            bouton.Enabled = false;
            bouton.BackColor = SystemColors.ControlDark;
            bouton.ForeColor = SystemColors.GrayText;
        }
    }
}