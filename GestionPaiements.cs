using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GestionEcoleLes4Colombes
{
    public partial class GestionPaiements : Form
    {
        private string utilisateurActuel; // Nom de l'utilisateur connecté.

        // Constructeur du formulaire.
        public GestionPaiements(string utilisateur)
        {
            InitializeComponent();
            utilisateurActuel = utilisateur;
        }
        
    }
}