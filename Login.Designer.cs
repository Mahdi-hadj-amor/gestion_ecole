using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace GestionEcoleLes4Colombes
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblErrorMessage;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel panelEmail;
        private System.Windows.Forms.Panel panelPassword;
        private System.Windows.Forms.Button btnShowPassword;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            lblEmail = new Label();
            panelEmail = new Panel();
            txtEmail = new TextBox();
            lblPassword = new Label();
            panelPassword = new Panel();
            txtPassword = new TextBox();
            btnShowPassword = new Button();
            lblErrorMessage = new Label();
            btnLogin = new Button();
            panelHeader = new Panel();
            lblHeader = new Label();
            Homehead = new Label();
            pictureBoxLogo = new PictureBox();
            pictureBox1 = new PictureBox();
            Btn_ExitLogin = new Button();
            panelEmail.SuspendLayout();
            panelPassword.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.Font = new System.Drawing.Font("Arial", 10F);
            lblEmail.ForeColor = Color.Gray;
            lblEmail.Location = new Point(600, 215);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(114, 22);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // panelEmail
            // 
            panelEmail.BackColor = Color.LightGray;
            panelEmail.BorderStyle = BorderStyle.FixedSingle;
            panelEmail.Controls.Add(txtEmail);
            panelEmail.Location = new Point(600, 241);
            panelEmail.Margin = new Padding(3, 4, 3, 4);
            panelEmail.Name = "panelEmail";
            panelEmail.Size = new Size(343, 53);
            panelEmail.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new System.Drawing.Font("Arial", 12F);
            txtEmail.Location = new Point(11, 15);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 23);
            txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.Font = new System.Drawing.Font("Arial", 10F);
            lblPassword.ForeColor = Color.Gray;
            lblPassword.Location = new Point(600, 303);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(114, 23);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // panelPassword
            // 
            panelPassword.BackColor = Color.LightGray;
            panelPassword.BorderStyle = BorderStyle.FixedSingle;
            panelPassword.Controls.Add(txtPassword);
            panelPassword.Controls.Add(btnShowPassword);
            panelPassword.Location = new Point(600, 330);
            panelPassword.Margin = new Padding(3, 4, 3, 4);
            panelPassword.Name = "panelPassword";
            panelPassword.Size = new Size(343, 53);
            panelPassword.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new System.Drawing.Font("Arial", 12F);
            txtPassword.Location = new Point(11, 13);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(274, 23);
            txtPassword.TabIndex = 0;
            // 
            // btnShowPassword
            // 
            btnShowPassword.FlatStyle = FlatStyle.Flat;
            btnShowPassword.ForeColor = Color.Black;
            btnShowPassword.Location = new Point(297, 7);
            btnShowPassword.Margin = new Padding(3, 4, 3, 4);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(34, 40);
            btnShowPassword.TabIndex = 1;
            btnShowPassword.Text = "👁";
            btnShowPassword.UseVisualStyleBackColor = true;
            btnShowPassword.Click += BtnShowPassword_Click;
            // 
            // lblErrorMessage
            // 
            lblErrorMessage.AutoSize = true;
            lblErrorMessage.Font = new System.Drawing.Font("Arial", 9F, FontStyle.Bold);
            lblErrorMessage.ForeColor = Color.Red;
            lblErrorMessage.Location = new Point(600, 446);
            lblErrorMessage.Name = "lblErrorMessage";
            lblErrorMessage.Size = new Size(0, 18);
            lblErrorMessage.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.DeepSkyBlue;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new System.Drawing.Font("Arial", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(600, 524);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(343, 53);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.LightSkyBlue;
            panelHeader.Controls.Add(lblHeader);
            panelHeader.Controls.Add(Homehead);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1619, 80);
            panelHeader.TabIndex = 18;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(548, 19);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(398, 41);
            lblHeader.TabIndex = 2;
            lblHeader.Text = "GestionEcoleLes4Colombes";
            // 
            // Homehead
            // 
            Homehead.AutoSize = true;
            Homehead.Font = new System.Drawing.Font("Segoe UI", 18F, FontStyle.Bold);
            Homehead.ForeColor = Color.White;
            Homehead.Location = new Point(18, 19);
            Homehead.Name = "Homehead";
            Homehead.Size = new Size(97, 41);
            Homehead.TabIndex = 1;
            Homehead.Text = "Login";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBoxLogo.BackgroundImage");
            pictureBoxLogo.BackgroundImageLayout = ImageLayout.None;
            pictureBoxLogo.Location = new Point(551, 330);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(43, 53);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 19;
            pictureBoxLogo.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(551, 241);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 53);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 20;
            pictureBox1.TabStop = false;
            // 
            // Btn_ExitLogin
            // 
            Btn_ExitLogin.BackColor = Color.Transparent;
            Btn_ExitLogin.BackgroundImage = Properties.Resources.Logout;
            Btn_ExitLogin.BackgroundImageLayout = ImageLayout.None;
            Btn_ExitLogin.Cursor = Cursors.Hand;
            Btn_ExitLogin.Font = new System.Drawing.Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_ExitLogin.Location = new Point(723, 649);
            Btn_ExitLogin.Name = "Btn_ExitLogin";
            Btn_ExitLogin.Size = new Size(119, 48);
            Btn_ExitLogin.TabIndex = 21;
            Btn_ExitLogin.Text = "      Exit";
            Btn_ExitLogin.UseVisualStyleBackColor = false;
            Btn_ExitLogin.Click += Btn_ExitLogin_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1619, 888);
            Controls.Add(Btn_ExitLogin);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBoxLogo);
            Controls.Add(panelHeader);
            Controls.Add(btnLogin);
            Controls.Add(lblErrorMessage);
            Controls.Add(panelPassword);
            Controls.Add(lblPassword);
            Controls.Add(panelEmail);
            Controls.Add(lblEmail);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panelEmail.ResumeLayout(false);
            panelEmail.PerformLayout();
            panelPassword.ResumeLayout(false);
            panelPassword.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel panelHeader;
        private Label Homehead;
        private Label lblHeader;
        private PictureBox pictureBoxLogo;
        private PictureBox pictureBox1;
        private Button Btn_ExitLogin;
    }
}
