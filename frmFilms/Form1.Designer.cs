namespace frmFilms
{
    partial class FrmMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grbActeur = new GroupBox();
            btnValider = new Button();
            txtAnneeNaissance = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            txtID = new TextBox();
            lblanneeNaissance = new Label();
            lblPrenom = new Label();
            lblNom = new Label();
            lbID = new Label();
            grbFilm = new GroupBox();
            btnValiderF = new Button();
            txtActeurPrincipal = new TextBox();
            txtResume = new TextBox();
            txtGenre = new TextBox();
            txtTitre = new TextBox();
            txtAnnee = new TextBox();
            txtIDf = new TextBox();
            lblActeurPrincipal = new Label();
            lblResume = new Label();
            lblGenre = new Label();
            lblTitre = new Label();
            lblAnnee = new Label();
            lblIDf = new Label();
            grbActeur.SuspendLayout();
            grbFilm.SuspendLayout();
            SuspendLayout();
            // 
            // grbActeur
            // 
            grbActeur.BackColor = SystemColors.ButtonFace;
            grbActeur.Controls.Add(btnValider);
            grbActeur.Controls.Add(txtAnneeNaissance);
            grbActeur.Controls.Add(txtPrenom);
            grbActeur.Controls.Add(txtNom);
            grbActeur.Controls.Add(txtID);
            grbActeur.Controls.Add(lblanneeNaissance);
            grbActeur.Controls.Add(lblPrenom);
            grbActeur.Controls.Add(lblNom);
            grbActeur.Controls.Add(lbID);
            grbActeur.Location = new Point(70, 60);
            grbActeur.Name = "grbActeur";
            grbActeur.Size = new Size(288, 186);
            grbActeur.TabIndex = 0;
            grbActeur.TabStop = false;
            grbActeur.Text = "Acteur";
            // 
            // btnValider
            // 
            btnValider.Location = new Point(94, 157);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 8;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // txtAnneeNaissance
            // 
            txtAnneeNaissance.Location = new Point(163, 123);
            txtAnneeNaissance.Name = "txtAnneeNaissance";
            txtAnneeNaissance.Size = new Size(100, 23);
            txtAnneeNaissance.TabIndex = 7;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(163, 94);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(100, 23);
            txtPrenom.TabIndex = 6;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(163, 61);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(100, 23);
            txtNom.TabIndex = 5;
            // 
            // txtID
            // 
            txtID.Location = new Point(163, 28);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 4;
            // 
            // lblanneeNaissance
            // 
            lblanneeNaissance.AutoSize = true;
            lblanneeNaissance.Location = new Point(41, 123);
            lblanneeNaissance.Name = "lblanneeNaissance";
            lblanneeNaissance.Size = new Size(116, 15);
            lblanneeNaissance.TabIndex = 3;
            lblanneeNaissance.Text = "Année de Naissance ";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(41, 91);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(49, 15);
            lblPrenom.TabIndex = 2;
            lblPrenom.Text = "Prénom";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(41, 64);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(34, 15);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom";
            lblNom.Click += label2_Click;
            // 
            // lbID
            // 
            lbID.AutoSize = true;
            lbID.Location = new Point(41, 31);
            lbID.Name = "lbID";
            lbID.Size = new Size(18, 15);
            lbID.TabIndex = 0;
            lbID.Text = "ID";
            lbID.Click += label1_Click;
            // 
            // grbFilm
            // 
            grbFilm.Controls.Add(btnValiderF);
            grbFilm.Controls.Add(txtActeurPrincipal);
            grbFilm.Controls.Add(txtResume);
            grbFilm.Controls.Add(txtGenre);
            grbFilm.Controls.Add(txtTitre);
            grbFilm.Controls.Add(txtAnnee);
            grbFilm.Controls.Add(txtIDf);
            grbFilm.Controls.Add(lblActeurPrincipal);
            grbFilm.Controls.Add(lblResume);
            grbFilm.Controls.Add(lblGenre);
            grbFilm.Controls.Add(lblTitre);
            grbFilm.Controls.Add(lblAnnee);
            grbFilm.Controls.Add(lblIDf);
            grbFilm.Location = new Point(384, 60);
            grbFilm.Name = "grbFilm";
            grbFilm.Size = new Size(278, 247);
            grbFilm.TabIndex = 1;
            grbFilm.TabStop = false;
            grbFilm.Text = "Film";
            // 
            // btnValiderF
            // 
            btnValiderF.Location = new Point(100, 214);
            btnValiderF.Name = "btnValiderF";
            btnValiderF.Size = new Size(75, 23);
            btnValiderF.TabIndex = 12;
            btnValiderF.Text = "Valider";
            btnValiderF.UseVisualStyleBackColor = true;
            btnValiderF.Click += button1_Click;
            // 
            // txtActeurPrincipal
            // 
            txtActeurPrincipal.Location = new Point(100, 185);
            txtActeurPrincipal.Name = "txtActeurPrincipal";
            txtActeurPrincipal.Size = new Size(100, 23);
            txtActeurPrincipal.TabIndex = 11;
            // 
            // txtResume
            // 
            txtResume.Location = new Point(100, 152);
            txtResume.Name = "txtResume";
            txtResume.Size = new Size(100, 23);
            txtResume.TabIndex = 10;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(100, 117);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(100, 23);
            txtGenre.TabIndex = 9;
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(100, 88);
            txtTitre.Name = "txtTitre";
            txtTitre.Size = new Size(100, 23);
            txtTitre.TabIndex = 8;
            // 
            // txtAnnee
            // 
            txtAnnee.Location = new Point(100, 56);
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(100, 23);
            txtAnnee.TabIndex = 7;
            // 
            // txtIDf
            // 
            txtIDf.Location = new Point(100, 24);
            txtIDf.Name = "txtIDf";
            txtIDf.Size = new Size(100, 23);
            txtIDf.TabIndex = 6;
            // 
            // lblActeurPrincipal
            // 
            lblActeurPrincipal.AutoSize = true;
            lblActeurPrincipal.Location = new Point(0, 185);
            lblActeurPrincipal.Name = "lblActeurPrincipal";
            lblActeurPrincipal.Size = new Size(91, 15);
            lblActeurPrincipal.TabIndex = 5;
            lblActeurPrincipal.Text = "Acteur Principal";
            // 
            // lblResume
            // 
            lblResume.AutoSize = true;
            lblResume.Location = new Point(40, 155);
            lblResume.Name = "lblResume";
            lblResume.Size = new Size(49, 15);
            lblResume.TabIndex = 4;
            lblResume.Text = "Résumé";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(39, 122);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(38, 15);
            lblGenre.TabIndex = 3;
            lblGenre.Text = "Genre";
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(39, 91);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(30, 15);
            lblTitre.TabIndex = 2;
            lblTitre.Text = "Titre";
            // 
            // lblAnnee
            // 
            lblAnnee.AutoSize = true;
            lblAnnee.Location = new Point(36, 57);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(41, 15);
            lblAnnee.TabIndex = 1;
            lblAnnee.Text = "Année";
            // 
            // lblIDf
            // 
            lblIDf.AutoSize = true;
            lblIDf.Location = new Point(40, 27);
            lblIDf.Name = "lblIDf";
            lblIDf.Size = new Size(18, 15);
            lblIDf.TabIndex = 0;
            lblIDf.Text = "ID";
            lblIDf.Click += label1_Click_1;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grbFilm);
            Controls.Add(grbActeur);
            Name = "FrmMenu";
            Text = "Menu";
            Load += FrmMenu_Load;
            grbActeur.ResumeLayout(false);
            grbActeur.PerformLayout();
            grbFilm.ResumeLayout(false);
            grbFilm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grbActeur;
        private Label lblanneeNaissance;
        private Label lblPrenom;
        private Label lblNom;
        private Label lbID;
        private TextBox txtAnneeNaissance;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private TextBox txtID;
        private GroupBox grbFilm;
        private Label lblTitre;
        private Label lblAnnee;
        private Label lblIDf;
        private Label lblResume;
        private Label lblGenre;
        private TextBox txtActeurPrincipal;
        private TextBox txtResume;
        private TextBox txtGenre;
        private TextBox txtTitre;
        private TextBox txtAnnee;
        private TextBox txtIDf;
        private Label lblActeurPrincipal;
        private Button btnValider;
        private Button btnValiderF;
    }
}
