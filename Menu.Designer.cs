namespace GestionEcoleLes4Colombes
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidePanel;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Button btnNiveaux;
        private System.Windows.Forms.Button btnClasses;
        private System.Windows.Forms.Button btnEnseignants;
        private System.Windows.Forms.Button btnMatieres;
        private System.Windows.Forms.Button btnInscription;
        private System.Windows.Forms.Button btnAffectation;
        private System.Windows.Forms.Button btnNotes;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox MenuButton;
        private System.Windows.Forms.Timer SideBarTimer;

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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            sidePanel = new Panel();
            BtnAbsence = new Button();
            btnUtilisateur = new Button();
            btnPaiement = new Button();
            btnLogout = new Button();
            label4 = new Label();
            MenuButton = new PictureBox();
            btnDashboard = new Button();
            btnNiveaux = new Button();
            btnClasses = new Button();
            btnEnseignants = new Button();
            btnMatieres = new Button();
            btnInscription = new Button();
            btnAffectation = new Button();
            btnNotes = new Button();
            btnAbout = new Button();
            mainPanel = new Panel();
            panelHeader = new Panel();
            Homehead = new Label();
            lblHeader = new Label();
            label3 = new Label();
            label2 = new Label();
            SideBarTimer = new System.Windows.Forms.Timer(components);
            sidePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MenuButton).BeginInit();
            mainPanel.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.White;
            sidePanel.BorderStyle = BorderStyle.Fixed3D;
            sidePanel.Controls.Add(BtnAbsence);
            sidePanel.Controls.Add(btnUtilisateur);
            sidePanel.Controls.Add(btnPaiement);
            sidePanel.Controls.Add(btnLogout);
            sidePanel.Controls.Add(label4);
            sidePanel.Controls.Add(MenuButton);
            sidePanel.Controls.Add(btnDashboard);
            sidePanel.Controls.Add(btnNiveaux);
            sidePanel.Controls.Add(btnClasses);
            sidePanel.Controls.Add(btnEnseignants);
            sidePanel.Controls.Add(btnMatieres);
            sidePanel.Controls.Add(btnInscription);
            sidePanel.Controls.Add(btnAffectation);
            sidePanel.Controls.Add(btnNotes);
            sidePanel.Controls.Add(btnAbout);
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            sidePanel.Location = new Point(0, 0);
            sidePanel.Margin = new Padding(3, 4, 3, 4);
            sidePanel.MaximumSize = new Size(184, 1000);
            sidePanel.MinimumSize = new Size(56, 1000);
            sidePanel.Name = "sidePanel";
            sidePanel.RightToLeft = RightToLeft.No;
            sidePanel.Size = new Size(184, 1000);
            sidePanel.TabIndex = 0;
            // 
            // BtnAbsence
            // 
            BtnAbsence.BackColor = Color.White;
            BtnAbsence.BackgroundImage = (Image)resources.GetObject("BtnAbsence.BackgroundImage");
            BtnAbsence.BackgroundImageLayout = ImageLayout.None;
            BtnAbsence.Cursor = Cursors.Hand;
            BtnAbsence.FlatStyle = FlatStyle.Flat;
            BtnAbsence.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAbsence.Location = new Point(3, 627);
            BtnAbsence.Margin = new Padding(3, 4, 3, 4);
            BtnAbsence.Name = "BtnAbsence";
            BtnAbsence.Size = new Size(172, 46);
            BtnAbsence.TabIndex = 12;
            BtnAbsence.Text = "           Gestion Absences";
            BtnAbsence.UseVisualStyleBackColor = false;
            BtnAbsence.Click += OuvrirFormulaire;
            // 
            // btnUtilisateur
            // 
            btnUtilisateur.BackColor = Color.White;
            btnUtilisateur.BackgroundImage = (Image)resources.GetObject("btnUtilisateur.BackgroundImage");
            btnUtilisateur.BackgroundImageLayout = ImageLayout.None;
            btnUtilisateur.Cursor = Cursors.Hand;
            btnUtilisateur.FlatStyle = FlatStyle.Flat;
            btnUtilisateur.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUtilisateur.Location = new Point(5, 206);
            btnUtilisateur.Margin = new Padding(3, 4, 3, 4);
            btnUtilisateur.Name = "btnUtilisateur";
            btnUtilisateur.Size = new Size(173, 44);
            btnUtilisateur.TabIndex = 11;
            btnUtilisateur.Text = "GestionUtilisateur";
            btnUtilisateur.TextAlign = ContentAlignment.MiddleRight;
            btnUtilisateur.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUtilisateur.UseVisualStyleBackColor = false;
            btnUtilisateur.Click += OuvrirFormulaire;
            // 
            // btnPaiement
            // 
            btnPaiement.BackColor = Color.White;
            btnPaiement.BackgroundImage = Properties.Resources.GestionPaiement;
            btnPaiement.BackgroundImageLayout = ImageLayout.None;
            btnPaiement.Cursor = Cursors.Hand;
            btnPaiement.FlatStyle = FlatStyle.Flat;
            btnPaiement.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPaiement.Location = new Point(4, 572);
            btnPaiement.Margin = new Padding(3, 4, 3, 4);
            btnPaiement.Name = "btnPaiement";
            btnPaiement.Size = new Size(172, 47);
            btnPaiement.TabIndex = 10;
            btnPaiement.Text = "       GestionPaiements";
            btnPaiement.TextAlign = ContentAlignment.MiddleRight;
            btnPaiement.UseVisualStyleBackColor = false;
            btnPaiement.Click += OuvrirFormulaire;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.BackgroundImage = Properties.Resources.Logout;
            btnLogout.BackgroundImageLayout = ImageLayout.None;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(5, 952);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(173, 40);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 17);
            label4.Name = "label4";
            label4.Size = new Size(76, 31);
            label4.TabIndex = 9;
            label4.Text = "Menu";
            // 
            // MenuButton
            // 
            MenuButton.BackgroundImage = (Image)resources.GetObject("MenuButton.BackgroundImage");
            MenuButton.Cursor = Cursors.Hand;
            MenuButton.Location = new Point(3, 10);
            MenuButton.Name = "MenuButton";
            MenuButton.Size = new Size(50, 47);
            MenuButton.SizeMode = PictureBoxSizeMode.StretchImage;
            MenuButton.TabIndex = 8;
            MenuButton.TabStop = false;
            MenuButton.Click += MenuButton_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.White;
            btnDashboard.BackgroundImage = (Image)resources.GetObject("btnDashboard.BackgroundImage");
            btnDashboard.BackgroundImageLayout = ImageLayout.None;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(4, 153);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(173, 46);
            btnDashboard.TabIndex = 7;
            btnDashboard.Text = "    Statistiques";
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += OuvrirFormulaire;
            // 
            // btnNiveaux
            // 
            btnNiveaux.BackColor = Color.White;
            btnNiveaux.BackgroundImage = Properties.Resources.LevelManagment;
            btnNiveaux.BackgroundImageLayout = ImageLayout.None;
            btnNiveaux.Cursor = Cursors.Hand;
            btnNiveaux.FlatStyle = FlatStyle.Flat;
            btnNiveaux.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNiveaux.ForeColor = Color.Black;
            btnNiveaux.ImageAlign = ContentAlignment.MiddleLeft;
            btnNiveaux.Location = new Point(4, 358);
            btnNiveaux.Margin = new Padding(3, 4, 3, 4);
            btnNiveaux.Name = "btnNiveaux";
            btnNiveaux.Size = new Size(173, 46);
            btnNiveaux.TabIndex = 0;
            btnNiveaux.Text = "         Gestion Niveaux";
            btnNiveaux.TextAlign = ContentAlignment.MiddleRight;
            btnNiveaux.UseVisualStyleBackColor = false;
            btnNiveaux.Click += OuvrirFormulaire;
            // 
            // btnClasses
            // 
            btnClasses.BackColor = Color.White;
            btnClasses.BackgroundImage = Properties.Resources.ClassroomManagment;
            btnClasses.BackgroundImageLayout = ImageLayout.None;
            btnClasses.Cursor = Cursors.Hand;
            btnClasses.FlatStyle = FlatStyle.Flat;
            btnClasses.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClasses.Location = new Point(4, 310);
            btnClasses.Margin = new Padding(3, 4, 3, 4);
            btnClasses.Name = "btnClasses";
            btnClasses.Size = new Size(173, 40);
            btnClasses.TabIndex = 1;
            btnClasses.Text = "Gestion Classes";
            btnClasses.TextAlign = ContentAlignment.MiddleRight;
            btnClasses.UseVisualStyleBackColor = false;
            btnClasses.Click += OuvrirFormulaire;
            // 
            // btnEnseignants
            // 
            btnEnseignants.BackColor = Color.White;
            btnEnseignants.BackgroundImage = (Image)resources.GetObject("btnEnseignants.BackgroundImage");
            btnEnseignants.BackgroundImageLayout = ImageLayout.None;
            btnEnseignants.Cursor = Cursors.Hand;
            btnEnseignants.FlatStyle = FlatStyle.Flat;
            btnEnseignants.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnseignants.Location = new Point(5, 258);
            btnEnseignants.Margin = new Padding(3, 4, 3, 4);
            btnEnseignants.Name = "btnEnseignants";
            btnEnseignants.Size = new Size(173, 44);
            btnEnseignants.TabIndex = 2;
            btnEnseignants.Text = "            Affectation               Enseignants";
            btnEnseignants.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnEnseignants.UseVisualStyleBackColor = false;
            btnEnseignants.Click += OuvrirFormulaire;
            // 
            // btnMatieres
            // 
            btnMatieres.BackColor = Color.White;
            btnMatieres.BackgroundImage = Properties.Resources.MatirelManagment;
            btnMatieres.BackgroundImageLayout = ImageLayout.None;
            btnMatieres.Cursor = Cursors.Hand;
            btnMatieres.FlatStyle = FlatStyle.Flat;
            btnMatieres.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMatieres.Location = new Point(5, 412);
            btnMatieres.Margin = new Padding(3, 4, 3, 4);
            btnMatieres.Name = "btnMatieres";
            btnMatieres.Size = new Size(173, 46);
            btnMatieres.TabIndex = 3;
            btnMatieres.Text = "  Gestion Matières";
            btnMatieres.TextAlign = ContentAlignment.MiddleRight;
            btnMatieres.UseVisualStyleBackColor = false;
            btnMatieres.Click += OuvrirFormulaire;
            // 
            // btnInscription
            // 
            btnInscription.BackColor = Color.White;
            btnInscription.BackgroundImage = Properties.Resources.Inscription;
            btnInscription.BackgroundImageLayout = ImageLayout.None;
            btnInscription.Cursor = Cursors.Hand;
            btnInscription.FlatStyle = FlatStyle.Flat;
            btnInscription.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInscription.Location = new Point(3, 466);
            btnInscription.Margin = new Padding(3, 4, 3, 4);
            btnInscription.Name = "btnInscription";
            btnInscription.Size = new Size(174, 46);
            btnInscription.TabIndex = 4;
            btnInscription.Text = "Inscription Eleves";
            btnInscription.TextAlign = ContentAlignment.MiddleRight;
            btnInscription.UseVisualStyleBackColor = false;
            btnInscription.Click += OuvrirFormulaire;
            // 
            // btnAffectation
            // 
            btnAffectation.BackColor = Color.White;
            btnAffectation.BackgroundImage = Properties.Resources.Assignment;
            btnAffectation.BackgroundImageLayout = ImageLayout.None;
            btnAffectation.Cursor = Cursors.Hand;
            btnAffectation.FlatStyle = FlatStyle.Flat;
            btnAffectation.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAffectation.Location = new Point(4, 520);
            btnAffectation.Margin = new Padding(3, 4, 3, 4);
            btnAffectation.Name = "btnAffectation";
            btnAffectation.Size = new Size(173, 44);
            btnAffectation.TabIndex = 5;
            btnAffectation.Text = "Affectation Elèves";
            btnAffectation.TextAlign = ContentAlignment.MiddleRight;
            btnAffectation.UseVisualStyleBackColor = false;
            btnAffectation.Click += OuvrirFormulaire;
            // 
            // btnNotes
            // 
            btnNotes.BackColor = Color.White;
            btnNotes.BackgroundImage = Properties.Resources.NoteManagment;
            btnNotes.BackgroundImageLayout = ImageLayout.None;
            btnNotes.Cursor = Cursors.Hand;
            btnNotes.FlatStyle = FlatStyle.Flat;
            btnNotes.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNotes.Location = new Point(3, 681);
            btnNotes.Margin = new Padding(3, 4, 3, 4);
            btnNotes.Name = "btnNotes";
            btnNotes.Size = new Size(172, 46);
            btnNotes.TabIndex = 6;
            btnNotes.Text = "      Gestion Notes";
            btnNotes.UseVisualStyleBackColor = false;
            btnNotes.Click += OuvrirFormulaire;
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.White;
            btnAbout.BackgroundImage = Properties.Resources.about;
            btnAbout.BackgroundImageLayout = ImageLayout.None;
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAbout.Location = new Point(5, 902);
            btnAbout.Margin = new Padding(3, 4, 3, 4);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(173, 42);
            btnAbout.TabIndex = 8;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(panelHeader);
            mainPanel.Controls.Add(label3);
            mainPanel.Controls.Add(label2);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(184, 0);
            mainPanel.Margin = new Padding(3, 4, 3, 4);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1435, 1018);
            mainPanel.TabIndex = 1;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(Homehead);
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1435, 80);
            panelHeader.TabIndex = 3;
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(102, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Home";
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(427, 19);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(398, 41);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "GestionEcoleLes4Colombes";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Castellar", 13.8F);
            label3.Location = new Point(251, 312);
            label3.Name = "label3";
            label3.Size = new Size(700, 27);
            label3.TabIndex = 2;
            label3.Text = "Gestion de l'école - Simplifiez Vos Transactions!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(8, 171);
            label2.Name = "label2";
            label2.Size = new Size(1473, 38);
            label2.TabIndex = 1;
            label2.Text = "Bienvenue à l'application de gestion de l'école. Utilisez le menu pour naviguer à travers les différentes fonctionnalités.";
            // 
            // SideBarTimer
            // 
            SideBarTimer.Interval = 1;
            SideBarTimer.Tick += SideBarTimer_Tick;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1619, 1018);
            Controls.Add(mainPanel);
            Controls.Add(sidePanel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Menu";
            Text = "Menu Principal";
            Load += Menu_Load;
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)MenuButton).EndInit();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }
        private Button btnPaiement;
        private Button btnUtilisateur;
        private Panel panelHeader;
        private Label lblHeader;
        private Label Homehead;
        private Button BtnAbsence;
    }
}