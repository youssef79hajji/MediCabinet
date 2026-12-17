namespace MediCabinet.Forms
{
    partial class FrmNouveauRdv
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            borderless = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            lblTitre = new System.Windows.Forms.Label();
            lblPatient = new System.Windows.Forms.Label();
            cmbPatient = new Guna.UI2.WinForms.Guna2ComboBox();
            lblMedecin = new System.Windows.Forms.Label();
            cmbMedecin = new Guna.UI2.WinForms.Guna2ComboBox();
            lblDate = new System.Windows.Forms.Label();
            dtpDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblHeure = new System.Windows.Forms.Label();
            dtpHeure = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblDuree = new System.Windows.Forms.Label();
            nudDuree = new Guna.UI2.WinForms.Guna2NumericUpDown();
            lblStatut = new System.Windows.Forms.Label();
            cmbStatut = new Guna.UI2.WinForms.Guna2ComboBox();
            lblMotif = new System.Windows.Forms.Label();
            txtMotif = new Guna.UI2.WinForms.Guna2TextBox();
            btnAnnuler = new Guna.UI2.WinForms.Guna2Button();
            btnEnregistrer = new Guna.UI2.WinForms.Guna2Button();
            SuspendLayout();
            // 
            // borderless
            // 
            borderless.BorderRadius = 15;
            borderless.ContainerControl = this;
            borderless.DockIndicatorTransparencyValue = 0.6D;
            borderless.TransparentWhileDrag = true;
            // 
            // lblTitre
            // 
            lblTitre.BackColor = System.Drawing.Color.Transparent;
            lblTitre.Font = new System.Drawing.Font("Poppins Medium", 14F);
            lblTitre.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblTitre.Location = new System.Drawing.Point(32, 20);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new System.Drawing.Size(480, 52);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Nouveau rendez-vous";
            // 
            // lblPatient
            // 
            lblPatient.BackColor = System.Drawing.Color.Transparent;
            lblPatient.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblPatient.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblPatient.Location = new System.Drawing.Point(32, 84);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new System.Drawing.Size(236, 30);
            lblPatient.TabIndex = 1;
            lblPatient.Text = "Patient";
            // 
            // cmbPatient
            // 
            cmbPatient.BackColor = System.Drawing.Color.Transparent;
            cmbPatient.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            cmbPatient.BorderRadius = 10;
            cmbPatient.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPatient.FocusedColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbPatient.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbPatient.Font = new System.Drawing.Font("Poppins Light", 9F);
            cmbPatient.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            cmbPatient.ItemHeight = 38;
            cmbPatient.Location = new System.Drawing.Point(32, 116);
            cmbPatient.Name = "cmbPatient";
            cmbPatient.Size = new System.Drawing.Size(496, 44);
            cmbPatient.TabIndex = 2;
            // 
            // lblMedecin
            // 
            lblMedecin.BackColor = System.Drawing.Color.Transparent;
            lblMedecin.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblMedecin.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblMedecin.Location = new System.Drawing.Point(32, 172);
            lblMedecin.Name = "lblMedecin";
            lblMedecin.Size = new System.Drawing.Size(236, 30);
            lblMedecin.TabIndex = 3;
            lblMedecin.Text = "Médecin";
            // 
            // cmbMedecin
            // 
            cmbMedecin.BackColor = System.Drawing.Color.Transparent;
            cmbMedecin.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            cmbMedecin.BorderRadius = 10;
            cmbMedecin.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cmbMedecin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMedecin.FocusedColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbMedecin.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbMedecin.Font = new System.Drawing.Font("Poppins Light", 9F);
            cmbMedecin.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            cmbMedecin.ItemHeight = 38;
            cmbMedecin.Location = new System.Drawing.Point(32, 204);
            cmbMedecin.Name = "cmbMedecin";
            cmbMedecin.Size = new System.Drawing.Size(496, 44);
            cmbMedecin.TabIndex = 4;
            // 
            // lblDate
            // 
            lblDate.BackColor = System.Drawing.Color.Transparent;
            lblDate.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblDate.Location = new System.Drawing.Point(32, 260);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(236, 30);
            lblDate.TabIndex = 5;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            dtpDate.BorderRadius = 10;
            dtpDate.BorderThickness = 1;
            dtpDate.Checked = true;
            dtpDate.FillColor = System.Drawing.Color.White;
            dtpDate.Font = new System.Drawing.Font("Poppins Light", 9F);
            dtpDate.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            dtpDate.CustomFormat = "dddd dd/MM/yyyy";
            dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDate.Location = new System.Drawing.Point(32, 292);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new System.Drawing.Size(236, 44);
            dtpDate.TabIndex = 6;
            // 
            // lblHeure
            // 
            lblHeure.BackColor = System.Drawing.Color.Transparent;
            lblHeure.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblHeure.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblHeure.Location = new System.Drawing.Point(292, 260);
            lblHeure.Name = "lblHeure";
            lblHeure.Size = new System.Drawing.Size(236, 30);
            lblHeure.TabIndex = 7;
            lblHeure.Text = "Heure de début";
            // 
            // dtpHeure
            // 
            dtpHeure.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            dtpHeure.BorderRadius = 10;
            dtpHeure.BorderThickness = 1;
            dtpHeure.Checked = true;
            dtpHeure.FillColor = System.Drawing.Color.White;
            dtpHeure.Font = new System.Drawing.Font("Poppins Light", 9F);
            dtpHeure.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            dtpHeure.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpHeure.CustomFormat = "HH:mm";
            dtpHeure.Location = new System.Drawing.Point(292, 292);
            dtpHeure.Name = "dtpHeure";
            dtpHeure.ShowUpDown = true;
            dtpHeure.Size = new System.Drawing.Size(236, 44);
            dtpHeure.TabIndex = 8;
            // 
            // lblDuree
            // 
            lblDuree.BackColor = System.Drawing.Color.Transparent;
            lblDuree.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblDuree.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblDuree.Location = new System.Drawing.Point(32, 348);
            lblDuree.Name = "lblDuree";
            lblDuree.Size = new System.Drawing.Size(236, 30);
            lblDuree.TabIndex = 9;
            lblDuree.Text = "Durée (minutes)";
            // 
            // nudDuree
            // 
            nudDuree.BackColor = System.Drawing.Color.Transparent;
            nudDuree.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            nudDuree.BorderRadius = 10;
            nudDuree.Font = new System.Drawing.Font("Poppins Light", 9F);
            nudDuree.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            nudDuree.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudDuree.Location = new System.Drawing.Point(32, 380);
            nudDuree.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            nudDuree.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudDuree.Name = "nudDuree";
            nudDuree.Size = new System.Drawing.Size(236, 44);
            nudDuree.TabIndex = 10;
            nudDuree.UpDownButtonFillColor = System.Drawing.Color.FromArgb(240, 247, 248);
            nudDuree.UpDownButtonForeColor = System.Drawing.Color.FromArgb(14, 110, 128);
            nudDuree.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblStatut
            // 
            lblStatut.BackColor = System.Drawing.Color.Transparent;
            lblStatut.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblStatut.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblStatut.Location = new System.Drawing.Point(292, 348);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new System.Drawing.Size(236, 30);
            lblStatut.TabIndex = 11;
            lblStatut.Text = "Statut";
            // 
            // cmbStatut
            // 
            cmbStatut.BackColor = System.Drawing.Color.Transparent;
            cmbStatut.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            cmbStatut.BorderRadius = 10;
            cmbStatut.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cmbStatut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbStatut.FocusedColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbStatut.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 110, 128);
            cmbStatut.Font = new System.Drawing.Font("Poppins Light", 9F);
            cmbStatut.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            cmbStatut.ItemHeight = 38;
            cmbStatut.Items.AddRange(new object[] { "Planifié", "Confirmé", "En attente" });
            cmbStatut.Location = new System.Drawing.Point(292, 380);
            cmbStatut.Name = "cmbStatut";
            cmbStatut.Size = new System.Drawing.Size(236, 44);
            cmbStatut.StartIndex = 0;
            cmbStatut.TabIndex = 12;
            // 
            // lblMotif
            // 
            lblMotif.BackColor = System.Drawing.Color.Transparent;
            lblMotif.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblMotif.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblMotif.Location = new System.Drawing.Point(32, 436);
            lblMotif.Name = "lblMotif";
            lblMotif.Size = new System.Drawing.Size(236, 30);
            lblMotif.TabIndex = 13;
            lblMotif.Text = "Motif";
            // 
            // txtMotif
            // 
            txtMotif.BorderColor = System.Drawing.Color.FromArgb(213, 218, 223);
            txtMotif.BorderRadius = 10;
            txtMotif.Cursor = System.Windows.Forms.Cursors.IBeam;
            txtMotif.DefaultText = "";
            txtMotif.FocusedState.BorderColor = System.Drawing.Color.FromArgb(14, 110, 128);
            txtMotif.Font = new System.Drawing.Font("Poppins Light", 9F);
            txtMotif.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            txtMotif.Location = new System.Drawing.Point(32, 468);
            txtMotif.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            txtMotif.MaxLength = 50;
            txtMotif.Name = "txtMotif";
            txtMotif.PlaceholderText = "Ex : Consultation, Contrôle, Vaccination...";
            txtMotif.SelectedText = "";
            txtMotif.Size = new System.Drawing.Size(496, 44);
            txtMotif.TabIndex = 14;
            // 
            // btnAnnuler
            // 
            btnAnnuler.BackColor = System.Drawing.Color.Transparent;
            btnAnnuler.BorderRadius = 12;
            btnAnnuler.FillColor = System.Drawing.Color.FromArgb(238, 241, 244);
            btnAnnuler.Font = new System.Drawing.Font("Poppins Light", 9F);
            btnAnnuler.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            btnAnnuler.HoverState.FillColor = System.Drawing.Color.FromArgb(226, 232, 238);
            btnAnnuler.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAnnuler.Location = new System.Drawing.Point(266, 548);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new System.Drawing.Size(124, 48);
            btnAnnuler.TabIndex = 15;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.BackColor = System.Drawing.Color.Transparent;
            btnEnregistrer.BorderRadius = 12;
            btnEnregistrer.FillColor = System.Drawing.Color.FromArgb(14, 110, 128);
            btnEnregistrer.Font = new System.Drawing.Font("Poppins Light", 9F);
            btnEnregistrer.ForeColor = System.Drawing.Color.White;
            btnEnregistrer.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 91, 107);
            btnEnregistrer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEnregistrer.Location = new System.Drawing.Point(404, 548);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new System.Drawing.Size(124, 48);
            btnEnregistrer.TabIndex = 16;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // FrmNouveauRdv
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(560, 624);
            Controls.Add(btnEnregistrer);
            Controls.Add(btnAnnuler);
            Controls.Add(txtMotif);
            Controls.Add(lblMotif);
            Controls.Add(cmbStatut);
            Controls.Add(lblStatut);
            Controls.Add(nudDuree);
            Controls.Add(lblDuree);
            Controls.Add(dtpHeure);
            Controls.Add(lblHeure);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            Controls.Add(cmbMedecin);
            Controls.Add(lblMedecin);
            Controls.Add(cmbPatient);
            Controls.Add(lblPatient);
            Controls.Add(lblTitre);
            Font = new System.Drawing.Font("Poppins Light", 8F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "FrmNouveauRdv";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Nouveau rendez-vous";
            Load += FrmNouveauRdv_Load;
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderless;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblPatient;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPatient;
        private System.Windows.Forms.Label lblMedecin;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMedecin;
        private System.Windows.Forms.Label lblDate;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblHeure;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHeure;
        private System.Windows.Forms.Label lblDuree;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudDuree;
        private System.Windows.Forms.Label lblStatut;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatut;
        private System.Windows.Forms.Label lblMotif;
        private Guna.UI2.WinForms.Guna2TextBox txtMotif;
        private Guna.UI2.WinForms.Guna2Button btnAnnuler;
        private Guna.UI2.WinForms.Guna2Button btnEnregistrer;
    }
}
