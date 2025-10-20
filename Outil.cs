using System.Data;
using Microsoft.Data.SqlClient;

namespace GestionEcolePrimaire
{
    internal class Outil
    {
        private string connectionString = "Data Source=LAPTOP-ODCPSS87;Initial Catalog=DB_EcoleLes4Colombes;Integrated Security=True;Trust Server Certificate=True";

        public DataTable GetDataTable(string query)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                    // gee
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'exécution de la requête SQL : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            return dataTable;
        }

        public void RequtteMiseAjour(string req)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand(req, cn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'exécution de la requête de mise à jour : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public bool RequttedeRecherche(string req)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    using (SqlCommand cmd = new SqlCommand(req, cn))
                    {

                        if (cmd.ExecuteScalar() == null)
                        {
                            return false;
                        }
                        int count = (int)cmd.ExecuteScalar();

                        return count > 0; 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'exécution de la requête de recherche : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public void ChargementCBM(string req, ComboBox cbm)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlDataAdapter cmd_exe = new SqlDataAdapter(req, cn))
                    {
                        DataTable tab = new DataTable();
                        cmd_exe.Fill(tab);
                        List<element> E = new List<element>();
                        for (int i = 0; i < tab.Rows.Count; i++)
                        {
                            element e = new element();
                            e.Identifiant = tab.Rows[i][0].ToString();
                            e.NomElement = tab.Rows[i][1].ToString();
                            E.Add(e);
                        }
                        cbm.DataSource = E.Count > 0 ? E : null;
                        cbm.DisplayMember = "NomElement";
                        cbm.ValueMember = "Identifiant";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur SQL : {ex.Message}\nRequête : {req}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}\nRequête : {req}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nouvelle méthode pour remplir un ListBox
        public void ChargementListBox(string req, ListBox lb)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlDataAdapter cmd_exe = new SqlDataAdapter(req, cn))
                    {
                        DataTable tab = new DataTable();
                        cmd_exe.Fill(tab);
                        List<element> E = new List<element>();
                        for (int i = 0; i < tab.Rows.Count; i++)
                        {
                            element e = new element();
                            e.Identifiant = tab.Rows[i][0].ToString();
                            e.NomElement = tab.Rows[i][1].ToString();
                            E.Add(e);
                        }
                        lb.DataSource = E.Count > 0 ? E : null;
                        lb.DisplayMember = "NomElement";
                        lb.ValueMember = "Identifiant";
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Erreur SQL : {ex.Message}\nRequête : {req}", "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}\nRequête : {req}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public string Selection(string req)
        {
            using (SqlConnection cn = new SqlConnection(connectionString))
            {
                try
                {
                    cn.Open();
                    using (SqlDataAdapter cmd_exe = new SqlDataAdapter(req, cn))
                    {
                        DataTable tab = new DataTable();
                        cmd_exe.Fill(tab);
                        if (tab.Rows.Count > 0)
                        {
                            return tab.Rows[0][0].ToString();
                        }
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la sélection : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
        }
    }
}