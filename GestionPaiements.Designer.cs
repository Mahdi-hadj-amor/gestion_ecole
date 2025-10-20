using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;

namespace GestionEcoleLes4Colombes
{
    partial class GestionPaiements
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewPaiements;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeader;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dataGridViewPaiements = new DataGridView();
            panelHeader = new Panel();
            lblHeader = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPaiements).BeginInit();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewPaiements
            // 
            dataGridViewPaiements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPaiements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPaiements.Location = new Point(50, 136);
            dataGridViewPaiements.MultiSelect = false;
            dataGridViewPaiements.Name = "dataGridViewPaiements";
            dataGridViewPaiements.RowHeadersWidth = 51;
            dataGridViewPaiements.RowTemplate.Height = 24;
            dataGridViewPaiements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPaiements.Size = new Size(1226, 233);
            dataGridViewPaiements.TabIndex = 5;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1344, 80);
            panelHeader.TabIndex = 14;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(18, 19);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(333, 41);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Gestion des Paiements";
            // 
            // GestionPaiements
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1344, 722);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewPaiements);
            Name = "GestionPaiements";
            Text = "Gestion des Paiements";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPaiements).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}