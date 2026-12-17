namespace MediCabinet.UserControls
{
    partial class UcCalendrier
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tmrActualisation = new System.Windows.Forms.Timer(components);
            lblTitre = new System.Windows.Forms.Label();
            cardCalendrier = new Guna.UI2.WinForms.Guna2Panel();
            lblMois = new System.Windows.Forms.Label();
            btnPrecedent = new Guna.UI2.WinForms.Guna2Button();
            btnSuivant = new Guna.UI2.WinForms.Guna2Button();
            pnlEntete = new Guna.UI2.WinForms.Guna2Panel();
            tlpEntete = new System.Windows.Forms.TableLayoutPanel();
            lblLun = new System.Windows.Forms.Label();
            lblMar = new System.Windows.Forms.Label();
            lblMer = new System.Windows.Forms.Label();
            lblJeu = new System.Windows.Forms.Label();
            lblVen = new System.Windows.Forms.Label();
            lblSam = new System.Windows.Forms.Label();
            lblDim = new System.Windows.Forms.Label();
            tlpGrille = new System.Windows.Forms.TableLayoutPanel();
            jour01 = new MediCabinet.UserControls.UcJourCalendrier();
            jour02 = new MediCabinet.UserControls.UcJourCalendrier();
            jour03 = new MediCabinet.UserControls.UcJourCalendrier();
            jour04 = new MediCabinet.UserControls.UcJourCalendrier();
            jour05 = new MediCabinet.UserControls.UcJourCalendrier();
            jour06 = new MediCabinet.UserControls.UcJourCalendrier();
            jour07 = new MediCabinet.UserControls.UcJourCalendrier();
            jour08 = new MediCabinet.UserControls.UcJourCalendrier();
            jour09 = new MediCabinet.UserControls.UcJourCalendrier();
            jour10 = new MediCabinet.UserControls.UcJourCalendrier();
            jour11 = new MediCabinet.UserControls.UcJourCalendrier();
            jour12 = new MediCabinet.UserControls.UcJourCalendrier();
            jour13 = new MediCabinet.UserControls.UcJourCalendrier();
            jour14 = new MediCabinet.UserControls.UcJourCalendrier();
            jour15 = new MediCabinet.UserControls.UcJourCalendrier();
            jour16 = new MediCabinet.UserControls.UcJourCalendrier();
            jour17 = new MediCabinet.UserControls.UcJourCalendrier();
            jour18 = new MediCabinet.UserControls.UcJourCalendrier();
            jour19 = new MediCabinet.UserControls.UcJourCalendrier();
            jour20 = new MediCabinet.UserControls.UcJourCalendrier();
            jour21 = new MediCabinet.UserControls.UcJourCalendrier();
            jour22 = new MediCabinet.UserControls.UcJourCalendrier();
            jour23 = new MediCabinet.UserControls.UcJourCalendrier();
            jour24 = new MediCabinet.UserControls.UcJourCalendrier();
            jour25 = new MediCabinet.UserControls.UcJourCalendrier();
            jour26 = new MediCabinet.UserControls.UcJourCalendrier();
            jour27 = new MediCabinet.UserControls.UcJourCalendrier();
            jour28 = new MediCabinet.UserControls.UcJourCalendrier();
            jour29 = new MediCabinet.UserControls.UcJourCalendrier();
            jour30 = new MediCabinet.UserControls.UcJourCalendrier();
            jour31 = new MediCabinet.UserControls.UcJourCalendrier();
            jour32 = new MediCabinet.UserControls.UcJourCalendrier();
            jour33 = new MediCabinet.UserControls.UcJourCalendrier();
            jour34 = new MediCabinet.UserControls.UcJourCalendrier();
            jour35 = new MediCabinet.UserControls.UcJourCalendrier();
            jour36 = new MediCabinet.UserControls.UcJourCalendrier();
            jour37 = new MediCabinet.UserControls.UcJourCalendrier();
            jour38 = new MediCabinet.UserControls.UcJourCalendrier();
            jour39 = new MediCabinet.UserControls.UcJourCalendrier();
            jour40 = new MediCabinet.UserControls.UcJourCalendrier();
            jour41 = new MediCabinet.UserControls.UcJourCalendrier();
            jour42 = new MediCabinet.UserControls.UcJourCalendrier();
            cardProchains = new Guna.UI2.WinForms.Guna2Panel();
            lblProchains = new System.Windows.Forms.Label();
            flpProchains = new System.Windows.Forms.FlowLayoutPanel();
            lblSection1 = new System.Windows.Forms.Label();
            carte1 = new MediCabinet.UserControls.UcCarteRdv();
            carte2 = new MediCabinet.UserControls.UcCarteRdv();
            carte3 = new MediCabinet.UserControls.UcCarteRdv();
            lblAucun1 = new System.Windows.Forms.Label();
            lblSection2 = new System.Windows.Forms.Label();
            carte4 = new MediCabinet.UserControls.UcCarteRdv();
            carte5 = new MediCabinet.UserControls.UcCarteRdv();
            carte6 = new MediCabinet.UserControls.UcCarteRdv();
            lblAucun2 = new System.Windows.Forms.Label();
            cardCalendrier.SuspendLayout();
            pnlEntete.SuspendLayout();
            tlpEntete.SuspendLayout();
            tlpGrille.SuspendLayout();
            cardProchains.SuspendLayout();
            flpProchains.SuspendLayout();
            SuspendLayout();
            // 
            // tmrActualisation
            // 
            tmrActualisation.Enabled = true;
            tmrActualisation.Interval = 60000;
            tmrActualisation.Tick += tmrActualisation_Tick;
            // 
            // lblTitre
            // 
            lblTitre.BackColor = System.Drawing.Color.Transparent;
            lblTitre.Font = new System.Drawing.Font("Poppins Medium", 16F);
            lblTitre.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblTitre.Location = new System.Drawing.Point(24, 6);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new System.Drawing.Size(600, 50);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Calendrier des rendez-vous";
            // 
            // cardCalendrier
            // 
            cardCalendrier.BackColor = System.Drawing.Color.Transparent;
            cardCalendrier.BorderColor = System.Drawing.Color.FromArgb(226, 232, 238);
            cardCalendrier.BorderThickness = 1;
            cardCalendrier.BorderRadius = 15;
            cardCalendrier.Controls.Add(tlpGrille);
            cardCalendrier.Controls.Add(pnlEntete);
            cardCalendrier.Controls.Add(btnSuivant);
            cardCalendrier.Controls.Add(btnPrecedent);
            cardCalendrier.Controls.Add(lblMois);
            cardCalendrier.FillColor = System.Drawing.Color.White;
            cardCalendrier.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cardCalendrier.Location = new System.Drawing.Point(24, 64);
            cardCalendrier.Name = "cardCalendrier";
            cardCalendrier.Size = new System.Drawing.Size(680, 650);
            cardCalendrier.TabIndex = 1;
            // 
            // lblMois
            // 
            lblMois.BackColor = System.Drawing.Color.Transparent;
            lblMois.Font = new System.Drawing.Font("Poppins Medium", 12F);
            lblMois.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblMois.Location = new System.Drawing.Point(24, 16);
            lblMois.Name = "lblMois";
            lblMois.Size = new System.Drawing.Size(360, 38);
            lblMois.TabIndex = 0;
            lblMois.Text = "Décembre 2026";
            // 
            // btnPrecedent
            // 
            btnPrecedent.BackColor = System.Drawing.Color.Transparent;
            btnPrecedent.BorderRadius = 10;
            btnPrecedent.FillColor = System.Drawing.Color.Transparent;
            btnPrecedent.Font = new System.Drawing.Font("Poppins Light", 16F);
            btnPrecedent.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            btnPrecedent.HoverState.FillColor = System.Drawing.Color.FromArgb(238, 241, 244);
            btnPrecedent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnPrecedent.Cursor = System.Windows.Forms.Cursors.Hand;
            btnPrecedent.Location = new System.Drawing.Point(572, 16);
            btnPrecedent.Name = "btnPrecedent";
            btnPrecedent.Size = new System.Drawing.Size(42, 38);
            btnPrecedent.TabIndex = 1;
            btnPrecedent.Text = "‹";
            btnPrecedent.Click += btnPrecedent_Click;
            // 
            // btnSuivant
            // 
            btnSuivant.BackColor = System.Drawing.Color.Transparent;
            btnSuivant.BorderRadius = 10;
            btnSuivant.FillColor = System.Drawing.Color.Transparent;
            btnSuivant.Font = new System.Drawing.Font("Poppins Light", 16F);
            btnSuivant.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            btnSuivant.HoverState.FillColor = System.Drawing.Color.FromArgb(238, 241, 244);
            btnSuivant.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnSuivant.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSuivant.Location = new System.Drawing.Point(618, 16);
            btnSuivant.Name = "btnSuivant";
            btnSuivant.Size = new System.Drawing.Size(42, 38);
            btnSuivant.TabIndex = 2;
            btnSuivant.Text = "›";
            btnSuivant.Click += btnSuivant_Click;
            // 
            // pnlEntete
            // 
            pnlEntete.BackColor = System.Drawing.Color.Transparent;
            pnlEntete.BorderRadius = 10;
            pnlEntete.Controls.Add(tlpEntete);
            pnlEntete.FillColor = System.Drawing.Color.FromArgb(240, 247, 248);
            pnlEntete.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            pnlEntete.Location = new System.Drawing.Point(16, 64);
            pnlEntete.Name = "pnlEntete";
            pnlEntete.Size = new System.Drawing.Size(648, 40);
            pnlEntete.TabIndex = 3;
            // 
            // tlpEntete
            // 
            tlpEntete.BackColor = System.Drawing.Color.Transparent;
            tlpEntete.ColumnCount = 7;
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpEntete.Controls.Add(lblLun, 0, 0);
            tlpEntete.Controls.Add(lblMar, 1, 0);
            tlpEntete.Controls.Add(lblMer, 2, 0);
            tlpEntete.Controls.Add(lblJeu, 3, 0);
            tlpEntete.Controls.Add(lblVen, 4, 0);
            tlpEntete.Controls.Add(lblSam, 5, 0);
            tlpEntete.Controls.Add(lblDim, 6, 0);
            tlpEntete.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpEntete.Margin = new System.Windows.Forms.Padding(0);
            tlpEntete.Name = "tlpEntete";
            tlpEntete.RowCount = 1;
            tlpEntete.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpEntete.TabIndex = 0;
            // 
            // lblLun
            // 
            lblLun.BackColor = System.Drawing.Color.Transparent;
            lblLun.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblLun.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblLun.Dock = System.Windows.Forms.DockStyle.Fill;
            lblLun.Margin = new System.Windows.Forms.Padding(0);
            lblLun.Name = "lblLun";
            lblLun.TabIndex = 0;
            lblLun.Text = "Lun";
            lblLun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMar
            // 
            lblMar.BackColor = System.Drawing.Color.Transparent;
            lblMar.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblMar.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblMar.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMar.Margin = new System.Windows.Forms.Padding(0);
            lblMar.Name = "lblMar";
            lblMar.TabIndex = 1;
            lblMar.Text = "Mar";
            lblMar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMer
            // 
            lblMer.BackColor = System.Drawing.Color.Transparent;
            lblMer.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblMer.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblMer.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMer.Margin = new System.Windows.Forms.Padding(0);
            lblMer.Name = "lblMer";
            lblMer.TabIndex = 2;
            lblMer.Text = "Mer";
            lblMer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblJeu
            // 
            lblJeu.BackColor = System.Drawing.Color.Transparent;
            lblJeu.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblJeu.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblJeu.Dock = System.Windows.Forms.DockStyle.Fill;
            lblJeu.Margin = new System.Windows.Forms.Padding(0);
            lblJeu.Name = "lblJeu";
            lblJeu.TabIndex = 3;
            lblJeu.Text = "Jeu";
            lblJeu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVen
            // 
            lblVen.BackColor = System.Drawing.Color.Transparent;
            lblVen.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblVen.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblVen.Dock = System.Windows.Forms.DockStyle.Fill;
            lblVen.Margin = new System.Windows.Forms.Padding(0);
            lblVen.Name = "lblVen";
            lblVen.TabIndex = 4;
            lblVen.Text = "Ven";
            lblVen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSam
            // 
            lblSam.BackColor = System.Drawing.Color.Transparent;
            lblSam.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblSam.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblSam.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSam.Margin = new System.Windows.Forms.Padding(0);
            lblSam.Name = "lblSam";
            lblSam.TabIndex = 5;
            lblSam.Text = "Sam";
            lblSam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDim
            // 
            lblDim.BackColor = System.Drawing.Color.Transparent;
            lblDim.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblDim.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblDim.Dock = System.Windows.Forms.DockStyle.Fill;
            lblDim.Margin = new System.Windows.Forms.Padding(0);
            lblDim.Name = "lblDim";
            lblDim.TabIndex = 6;
            lblDim.Text = "Dim";
            lblDim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpGrille
            // 
            tlpGrille.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tlpGrille.BackColor = System.Drawing.Color.White;
            tlpGrille.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            tlpGrille.ColumnCount = 7;
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            tlpGrille.Controls.Add(jour01, 0, 0);
            tlpGrille.Controls.Add(jour02, 1, 0);
            tlpGrille.Controls.Add(jour03, 2, 0);
            tlpGrille.Controls.Add(jour04, 3, 0);
            tlpGrille.Controls.Add(jour05, 4, 0);
            tlpGrille.Controls.Add(jour06, 5, 0);
            tlpGrille.Controls.Add(jour07, 6, 0);
            tlpGrille.Controls.Add(jour08, 0, 1);
            tlpGrille.Controls.Add(jour09, 1, 1);
            tlpGrille.Controls.Add(jour10, 2, 1);
            tlpGrille.Controls.Add(jour11, 3, 1);
            tlpGrille.Controls.Add(jour12, 4, 1);
            tlpGrille.Controls.Add(jour13, 5, 1);
            tlpGrille.Controls.Add(jour14, 6, 1);
            tlpGrille.Controls.Add(jour15, 0, 2);
            tlpGrille.Controls.Add(jour16, 1, 2);
            tlpGrille.Controls.Add(jour17, 2, 2);
            tlpGrille.Controls.Add(jour18, 3, 2);
            tlpGrille.Controls.Add(jour19, 4, 2);
            tlpGrille.Controls.Add(jour20, 5, 2);
            tlpGrille.Controls.Add(jour21, 6, 2);
            tlpGrille.Controls.Add(jour22, 0, 3);
            tlpGrille.Controls.Add(jour23, 1, 3);
            tlpGrille.Controls.Add(jour24, 2, 3);
            tlpGrille.Controls.Add(jour25, 3, 3);
            tlpGrille.Controls.Add(jour26, 4, 3);
            tlpGrille.Controls.Add(jour27, 5, 3);
            tlpGrille.Controls.Add(jour28, 6, 3);
            tlpGrille.Controls.Add(jour29, 0, 4);
            tlpGrille.Controls.Add(jour30, 1, 4);
            tlpGrille.Controls.Add(jour31, 2, 4);
            tlpGrille.Controls.Add(jour32, 3, 4);
            tlpGrille.Controls.Add(jour33, 4, 4);
            tlpGrille.Controls.Add(jour34, 5, 4);
            tlpGrille.Controls.Add(jour35, 6, 4);
            tlpGrille.Controls.Add(jour36, 0, 5);
            tlpGrille.Controls.Add(jour37, 1, 5);
            tlpGrille.Controls.Add(jour38, 2, 5);
            tlpGrille.Controls.Add(jour39, 3, 5);
            tlpGrille.Controls.Add(jour40, 4, 5);
            tlpGrille.Controls.Add(jour41, 5, 5);
            tlpGrille.Controls.Add(jour42, 6, 5);
            tlpGrille.Location = new System.Drawing.Point(16, 112);
            tlpGrille.Margin = new System.Windows.Forms.Padding(0);
            tlpGrille.Name = "tlpGrille";
            tlpGrille.RowCount = 6;
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            tlpGrille.Size = new System.Drawing.Size(648, 522);
            tlpGrille.TabIndex = 4;
            // 
            // jour01
            // 
            jour01.Dock = System.Windows.Forms.DockStyle.Fill;
            jour01.Margin = new System.Windows.Forms.Padding(0);
            jour01.Name = "jour01";
            jour01.Size = new System.Drawing.Size(91, 86);
            jour01.TabIndex = 0;
            jour01.JourClique += Jour_Click;
            // 
            // jour02
            // 
            jour02.Dock = System.Windows.Forms.DockStyle.Fill;
            jour02.Margin = new System.Windows.Forms.Padding(0);
            jour02.Name = "jour02";
            jour02.Size = new System.Drawing.Size(91, 86);
            jour02.TabIndex = 1;
            jour02.JourClique += Jour_Click;
            // 
            // jour03
            // 
            jour03.Dock = System.Windows.Forms.DockStyle.Fill;
            jour03.Margin = new System.Windows.Forms.Padding(0);
            jour03.Name = "jour03";
            jour03.Size = new System.Drawing.Size(91, 86);
            jour03.TabIndex = 2;
            jour03.JourClique += Jour_Click;
            // 
            // jour04
            // 
            jour04.Dock = System.Windows.Forms.DockStyle.Fill;
            jour04.Margin = new System.Windows.Forms.Padding(0);
            jour04.Name = "jour04";
            jour04.Size = new System.Drawing.Size(91, 86);
            jour04.TabIndex = 3;
            jour04.JourClique += Jour_Click;
            // 
            // jour05
            // 
            jour05.Dock = System.Windows.Forms.DockStyle.Fill;
            jour05.Margin = new System.Windows.Forms.Padding(0);
            jour05.Name = "jour05";
            jour05.Size = new System.Drawing.Size(91, 86);
            jour05.TabIndex = 4;
            jour05.JourClique += Jour_Click;
            // 
            // jour06
            // 
            jour06.Dock = System.Windows.Forms.DockStyle.Fill;
            jour06.Margin = new System.Windows.Forms.Padding(0);
            jour06.Name = "jour06";
            jour06.Size = new System.Drawing.Size(91, 86);
            jour06.TabIndex = 5;
            jour06.JourClique += Jour_Click;
            // 
            // jour07
            // 
            jour07.Dock = System.Windows.Forms.DockStyle.Fill;
            jour07.Margin = new System.Windows.Forms.Padding(0);
            jour07.Name = "jour07";
            jour07.Size = new System.Drawing.Size(91, 86);
            jour07.TabIndex = 6;
            jour07.JourClique += Jour_Click;
            // 
            // jour08
            // 
            jour08.Dock = System.Windows.Forms.DockStyle.Fill;
            jour08.Margin = new System.Windows.Forms.Padding(0);
            jour08.Name = "jour08";
            jour08.Size = new System.Drawing.Size(91, 86);
            jour08.TabIndex = 7;
            jour08.JourClique += Jour_Click;
            // 
            // jour09
            // 
            jour09.Dock = System.Windows.Forms.DockStyle.Fill;
            jour09.Margin = new System.Windows.Forms.Padding(0);
            jour09.Name = "jour09";
            jour09.Size = new System.Drawing.Size(91, 86);
            jour09.TabIndex = 8;
            jour09.JourClique += Jour_Click;
            // 
            // jour10
            // 
            jour10.Dock = System.Windows.Forms.DockStyle.Fill;
            jour10.Margin = new System.Windows.Forms.Padding(0);
            jour10.Name = "jour10";
            jour10.Size = new System.Drawing.Size(91, 86);
            jour10.TabIndex = 9;
            jour10.JourClique += Jour_Click;
            // 
            // jour11
            // 
            jour11.Dock = System.Windows.Forms.DockStyle.Fill;
            jour11.Margin = new System.Windows.Forms.Padding(0);
            jour11.Name = "jour11";
            jour11.Size = new System.Drawing.Size(91, 86);
            jour11.TabIndex = 10;
            jour11.JourClique += Jour_Click;
            // 
            // jour12
            // 
            jour12.Dock = System.Windows.Forms.DockStyle.Fill;
            jour12.Margin = new System.Windows.Forms.Padding(0);
            jour12.Name = "jour12";
            jour12.Size = new System.Drawing.Size(91, 86);
            jour12.TabIndex = 11;
            jour12.JourClique += Jour_Click;
            // 
            // jour13
            // 
            jour13.Dock = System.Windows.Forms.DockStyle.Fill;
            jour13.Margin = new System.Windows.Forms.Padding(0);
            jour13.Name = "jour13";
            jour13.Size = new System.Drawing.Size(91, 86);
            jour13.TabIndex = 12;
            jour13.JourClique += Jour_Click;
            // 
            // jour14
            // 
            jour14.Dock = System.Windows.Forms.DockStyle.Fill;
            jour14.Margin = new System.Windows.Forms.Padding(0);
            jour14.Name = "jour14";
            jour14.Size = new System.Drawing.Size(91, 86);
            jour14.TabIndex = 13;
            jour14.JourClique += Jour_Click;
            // 
            // jour15
            // 
            jour15.Dock = System.Windows.Forms.DockStyle.Fill;
            jour15.Margin = new System.Windows.Forms.Padding(0);
            jour15.Name = "jour15";
            jour15.Size = new System.Drawing.Size(91, 86);
            jour15.TabIndex = 14;
            jour15.JourClique += Jour_Click;
            // 
            // jour16
            // 
            jour16.Dock = System.Windows.Forms.DockStyle.Fill;
            jour16.Margin = new System.Windows.Forms.Padding(0);
            jour16.Name = "jour16";
            jour16.Size = new System.Drawing.Size(91, 86);
            jour16.TabIndex = 15;
            jour16.JourClique += Jour_Click;
            // 
            // jour17
            // 
            jour17.Dock = System.Windows.Forms.DockStyle.Fill;
            jour17.Margin = new System.Windows.Forms.Padding(0);
            jour17.Name = "jour17";
            jour17.Size = new System.Drawing.Size(91, 86);
            jour17.TabIndex = 16;
            jour17.JourClique += Jour_Click;
            // 
            // jour18
            // 
            jour18.Dock = System.Windows.Forms.DockStyle.Fill;
            jour18.Margin = new System.Windows.Forms.Padding(0);
            jour18.Name = "jour18";
            jour18.Size = new System.Drawing.Size(91, 86);
            jour18.TabIndex = 17;
            jour18.JourClique += Jour_Click;
            // 
            // jour19
            // 
            jour19.Dock = System.Windows.Forms.DockStyle.Fill;
            jour19.Margin = new System.Windows.Forms.Padding(0);
            jour19.Name = "jour19";
            jour19.Size = new System.Drawing.Size(91, 86);
            jour19.TabIndex = 18;
            jour19.JourClique += Jour_Click;
            // 
            // jour20
            // 
            jour20.Dock = System.Windows.Forms.DockStyle.Fill;
            jour20.Margin = new System.Windows.Forms.Padding(0);
            jour20.Name = "jour20";
            jour20.Size = new System.Drawing.Size(91, 86);
            jour20.TabIndex = 19;
            jour20.JourClique += Jour_Click;
            // 
            // jour21
            // 
            jour21.Dock = System.Windows.Forms.DockStyle.Fill;
            jour21.Margin = new System.Windows.Forms.Padding(0);
            jour21.Name = "jour21";
            jour21.Size = new System.Drawing.Size(91, 86);
            jour21.TabIndex = 20;
            jour21.JourClique += Jour_Click;
            // 
            // jour22
            // 
            jour22.Dock = System.Windows.Forms.DockStyle.Fill;
            jour22.Margin = new System.Windows.Forms.Padding(0);
            jour22.Name = "jour22";
            jour22.Size = new System.Drawing.Size(91, 86);
            jour22.TabIndex = 21;
            jour22.JourClique += Jour_Click;
            // 
            // jour23
            // 
            jour23.Dock = System.Windows.Forms.DockStyle.Fill;
            jour23.Margin = new System.Windows.Forms.Padding(0);
            jour23.Name = "jour23";
            jour23.Size = new System.Drawing.Size(91, 86);
            jour23.TabIndex = 22;
            jour23.JourClique += Jour_Click;
            // 
            // jour24
            // 
            jour24.Dock = System.Windows.Forms.DockStyle.Fill;
            jour24.Margin = new System.Windows.Forms.Padding(0);
            jour24.Name = "jour24";
            jour24.Size = new System.Drawing.Size(91, 86);
            jour24.TabIndex = 23;
            jour24.JourClique += Jour_Click;
            // 
            // jour25
            // 
            jour25.Dock = System.Windows.Forms.DockStyle.Fill;
            jour25.Margin = new System.Windows.Forms.Padding(0);
            jour25.Name = "jour25";
            jour25.Size = new System.Drawing.Size(91, 86);
            jour25.TabIndex = 24;
            jour25.JourClique += Jour_Click;
            // 
            // jour26
            // 
            jour26.Dock = System.Windows.Forms.DockStyle.Fill;
            jour26.Margin = new System.Windows.Forms.Padding(0);
            jour26.Name = "jour26";
            jour26.Size = new System.Drawing.Size(91, 86);
            jour26.TabIndex = 25;
            jour26.JourClique += Jour_Click;
            // 
            // jour27
            // 
            jour27.Dock = System.Windows.Forms.DockStyle.Fill;
            jour27.Margin = new System.Windows.Forms.Padding(0);
            jour27.Name = "jour27";
            jour27.Size = new System.Drawing.Size(91, 86);
            jour27.TabIndex = 26;
            jour27.JourClique += Jour_Click;
            // 
            // jour28
            // 
            jour28.Dock = System.Windows.Forms.DockStyle.Fill;
            jour28.Margin = new System.Windows.Forms.Padding(0);
            jour28.Name = "jour28";
            jour28.Size = new System.Drawing.Size(91, 86);
            jour28.TabIndex = 27;
            jour28.JourClique += Jour_Click;
            // 
            // jour29
            // 
            jour29.Dock = System.Windows.Forms.DockStyle.Fill;
            jour29.Margin = new System.Windows.Forms.Padding(0);
            jour29.Name = "jour29";
            jour29.Size = new System.Drawing.Size(91, 86);
            jour29.TabIndex = 28;
            jour29.JourClique += Jour_Click;
            // 
            // jour30
            // 
            jour30.Dock = System.Windows.Forms.DockStyle.Fill;
            jour30.Margin = new System.Windows.Forms.Padding(0);
            jour30.Name = "jour30";
            jour30.Size = new System.Drawing.Size(91, 86);
            jour30.TabIndex = 29;
            jour30.JourClique += Jour_Click;
            // 
            // jour31
            // 
            jour31.Dock = System.Windows.Forms.DockStyle.Fill;
            jour31.Margin = new System.Windows.Forms.Padding(0);
            jour31.Name = "jour31";
            jour31.Size = new System.Drawing.Size(91, 86);
            jour31.TabIndex = 30;
            jour31.JourClique += Jour_Click;
            // 
            // jour32
            // 
            jour32.Dock = System.Windows.Forms.DockStyle.Fill;
            jour32.Margin = new System.Windows.Forms.Padding(0);
            jour32.Name = "jour32";
            jour32.Size = new System.Drawing.Size(91, 86);
            jour32.TabIndex = 31;
            jour32.JourClique += Jour_Click;
            // 
            // jour33
            // 
            jour33.Dock = System.Windows.Forms.DockStyle.Fill;
            jour33.Margin = new System.Windows.Forms.Padding(0);
            jour33.Name = "jour33";
            jour33.Size = new System.Drawing.Size(91, 86);
            jour33.TabIndex = 32;
            jour33.JourClique += Jour_Click;
            // 
            // jour34
            // 
            jour34.Dock = System.Windows.Forms.DockStyle.Fill;
            jour34.Margin = new System.Windows.Forms.Padding(0);
            jour34.Name = "jour34";
            jour34.Size = new System.Drawing.Size(91, 86);
            jour34.TabIndex = 33;
            jour34.JourClique += Jour_Click;
            // 
            // jour35
            // 
            jour35.Dock = System.Windows.Forms.DockStyle.Fill;
            jour35.Margin = new System.Windows.Forms.Padding(0);
            jour35.Name = "jour35";
            jour35.Size = new System.Drawing.Size(91, 86);
            jour35.TabIndex = 34;
            jour35.JourClique += Jour_Click;
            // 
            // jour36
            // 
            jour36.Dock = System.Windows.Forms.DockStyle.Fill;
            jour36.Margin = new System.Windows.Forms.Padding(0);
            jour36.Name = "jour36";
            jour36.Size = new System.Drawing.Size(91, 86);
            jour36.TabIndex = 35;
            jour36.JourClique += Jour_Click;
            // 
            // jour37
            // 
            jour37.Dock = System.Windows.Forms.DockStyle.Fill;
            jour37.Margin = new System.Windows.Forms.Padding(0);
            jour37.Name = "jour37";
            jour37.Size = new System.Drawing.Size(91, 86);
            jour37.TabIndex = 36;
            jour37.JourClique += Jour_Click;
            // 
            // jour38
            // 
            jour38.Dock = System.Windows.Forms.DockStyle.Fill;
            jour38.Margin = new System.Windows.Forms.Padding(0);
            jour38.Name = "jour38";
            jour38.Size = new System.Drawing.Size(91, 86);
            jour38.TabIndex = 37;
            jour38.JourClique += Jour_Click;
            // 
            // jour39
            // 
            jour39.Dock = System.Windows.Forms.DockStyle.Fill;
            jour39.Margin = new System.Windows.Forms.Padding(0);
            jour39.Name = "jour39";
            jour39.Size = new System.Drawing.Size(91, 86);
            jour39.TabIndex = 38;
            jour39.JourClique += Jour_Click;
            // 
            // jour40
            // 
            jour40.Dock = System.Windows.Forms.DockStyle.Fill;
            jour40.Margin = new System.Windows.Forms.Padding(0);
            jour40.Name = "jour40";
            jour40.Size = new System.Drawing.Size(91, 86);
            jour40.TabIndex = 39;
            jour40.JourClique += Jour_Click;
            // 
            // jour41
            // 
            jour41.Dock = System.Windows.Forms.DockStyle.Fill;
            jour41.Margin = new System.Windows.Forms.Padding(0);
            jour41.Name = "jour41";
            jour41.Size = new System.Drawing.Size(91, 86);
            jour41.TabIndex = 40;
            jour41.JourClique += Jour_Click;
            // 
            // jour42
            // 
            jour42.Dock = System.Windows.Forms.DockStyle.Fill;
            jour42.Margin = new System.Windows.Forms.Padding(0);
            jour42.Name = "jour42";
            jour42.Size = new System.Drawing.Size(91, 86);
            jour42.TabIndex = 41;
            jour42.JourClique += Jour_Click;
            // 
            // cardProchains
            // 
            cardProchains.BackColor = System.Drawing.Color.Transparent;
            cardProchains.BorderColor = System.Drawing.Color.FromArgb(226, 232, 238);
            cardProchains.BorderThickness = 1;
            cardProchains.BorderRadius = 15;
            cardProchains.Controls.Add(flpProchains);
            cardProchains.Controls.Add(lblProchains);
            cardProchains.FillColor = System.Drawing.Color.White;
            cardProchains.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cardProchains.Location = new System.Drawing.Point(720, 64);
            cardProchains.Name = "cardProchains";
            cardProchains.Size = new System.Drawing.Size(284, 650);
            cardProchains.TabIndex = 2;
            // 
            // lblProchains
            // 
            lblProchains.BackColor = System.Drawing.Color.Transparent;
            lblProchains.Font = new System.Drawing.Font("Poppins Medium", 12F);
            lblProchains.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblProchains.Location = new System.Drawing.Point(20, 16);
            lblProchains.Name = "lblProchains";
            lblProchains.Size = new System.Drawing.Size(240, 38);
            lblProchains.TabIndex = 0;
            lblProchains.Text = "À venir";
            // 
            // flpProchains
            // 
            flpProchains.AutoScroll = true;
            flpProchains.BackColor = System.Drawing.Color.Transparent;
            flpProchains.Controls.Add(lblSection1);
            flpProchains.Controls.Add(carte1);
            flpProchains.Controls.Add(carte2);
            flpProchains.Controls.Add(carte3);
            flpProchains.Controls.Add(lblAucun1);
            flpProchains.Controls.Add(lblSection2);
            flpProchains.Controls.Add(carte4);
            flpProchains.Controls.Add(carte5);
            flpProchains.Controls.Add(carte6);
            flpProchains.Controls.Add(lblAucun2);
            flpProchains.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            flpProchains.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            flpProchains.Location = new System.Drawing.Point(6, 62);
            flpProchains.Name = "flpProchains";
            flpProchains.Size = new System.Drawing.Size(272, 576);
            flpProchains.TabIndex = 1;
            flpProchains.WrapContents = false;
            // 
            // lblSection1
            // 
            lblSection1.BackColor = System.Drawing.Color.Transparent;
            lblSection1.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblSection1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblSection1.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            lblSection1.Name = "lblSection1";
            lblSection1.Size = new System.Drawing.Size(214, 36);
            lblSection1.TabIndex = 0;
            lblSection1.Text = "Aujourd'hui";
            lblSection1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // carte1
            // 
            carte1.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte1.Name = "carte1";
            carte1.Size = new System.Drawing.Size(214, 84);
            carte1.TabIndex = 1;
            // 
            // carte2
            // 
            carte2.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte2.Name = "carte2";
            carte2.Size = new System.Drawing.Size(214, 84);
            carte2.TabIndex = 2;
            // 
            // carte3
            // 
            carte3.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte3.Name = "carte3";
            carte3.Size = new System.Drawing.Size(214, 84);
            carte3.TabIndex = 3;
            // 
            // lblAucun1
            // 
            lblAucun1.BackColor = System.Drawing.Color.Transparent;
            lblAucun1.Font = new System.Drawing.Font("Poppins Light", 8F);
            lblAucun1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblAucun1.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            lblAucun1.Name = "lblAucun1";
            lblAucun1.Size = new System.Drawing.Size(214, 30);
            lblAucun1.TabIndex = 4;
            lblAucun1.Visible = false;
            lblAucun1.Text = "Aucun rendez-vous";
            lblAucun1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSection2
            // 
            lblSection2.BackColor = System.Drawing.Color.Transparent;
            lblSection2.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblSection2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblSection2.Margin = new System.Windows.Forms.Padding(8, 6, 0, 6);
            lblSection2.Name = "lblSection2";
            lblSection2.Size = new System.Drawing.Size(214, 36);
            lblSection2.TabIndex = 5;
            lblSection2.Text = "Demain";
            lblSection2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // carte4
            // 
            carte4.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte4.Name = "carte4";
            carte4.Size = new System.Drawing.Size(214, 84);
            carte4.TabIndex = 6;
            // 
            // carte5
            // 
            carte5.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte5.Name = "carte5";
            carte5.Size = new System.Drawing.Size(214, 84);
            carte5.TabIndex = 7;
            // 
            // carte6
            // 
            carte6.Margin = new System.Windows.Forms.Padding(8, 0, 0, 10);
            carte6.Name = "carte6";
            carte6.Size = new System.Drawing.Size(214, 84);
            carte6.TabIndex = 8;
            // 
            // lblAucun2
            // 
            lblAucun2.BackColor = System.Drawing.Color.Transparent;
            lblAucun2.Font = new System.Drawing.Font("Poppins Light", 8F);
            lblAucun2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblAucun2.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            lblAucun2.Name = "lblAucun2";
            lblAucun2.Size = new System.Drawing.Size(214, 30);
            lblAucun2.TabIndex = 9;
            lblAucun2.Visible = false;
            lblAucun2.Text = "Aucun rendez-vous";
            lblAucun2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UcCalendrier
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            Controls.Add(cardProchains);
            Controls.Add(cardCalendrier);
            Controls.Add(lblTitre);
            Font = new System.Drawing.Font("Poppins Light", 8F);
            Margin = new System.Windows.Forms.Padding(0);
            Name = "UcCalendrier";
            Size = new System.Drawing.Size(1021, 734);
            Load += UcCalendrier_Load;
            flpProchains.ResumeLayout(false);
            flpProchains.PerformLayout();
            cardProchains.ResumeLayout(false);
            cardProchains.PerformLayout();
            tlpGrille.ResumeLayout(false);
            tlpGrille.PerformLayout();
            tlpEntete.ResumeLayout(false);
            tlpEntete.PerformLayout();
            pnlEntete.ResumeLayout(false);
            pnlEntete.PerformLayout();
            cardCalendrier.ResumeLayout(false);
            cardCalendrier.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer tmrActualisation;
        private System.Windows.Forms.Label lblTitre;
        private Guna.UI2.WinForms.Guna2Panel cardCalendrier;
        private System.Windows.Forms.Label lblMois;
        private Guna.UI2.WinForms.Guna2Button btnPrecedent;
        private Guna.UI2.WinForms.Guna2Button btnSuivant;
        private Guna.UI2.WinForms.Guna2Panel pnlEntete;
        private System.Windows.Forms.TableLayoutPanel tlpEntete;
        private System.Windows.Forms.Label lblLun;
        private System.Windows.Forms.Label lblMar;
        private System.Windows.Forms.Label lblMer;
        private System.Windows.Forms.Label lblJeu;
        private System.Windows.Forms.Label lblVen;
        private System.Windows.Forms.Label lblSam;
        private System.Windows.Forms.Label lblDim;
        private System.Windows.Forms.TableLayoutPanel tlpGrille;
        private MediCabinet.UserControls.UcJourCalendrier jour01;
        private MediCabinet.UserControls.UcJourCalendrier jour02;
        private MediCabinet.UserControls.UcJourCalendrier jour03;
        private MediCabinet.UserControls.UcJourCalendrier jour04;
        private MediCabinet.UserControls.UcJourCalendrier jour05;
        private MediCabinet.UserControls.UcJourCalendrier jour06;
        private MediCabinet.UserControls.UcJourCalendrier jour07;
        private MediCabinet.UserControls.UcJourCalendrier jour08;
        private MediCabinet.UserControls.UcJourCalendrier jour09;
        private MediCabinet.UserControls.UcJourCalendrier jour10;
        private MediCabinet.UserControls.UcJourCalendrier jour11;
        private MediCabinet.UserControls.UcJourCalendrier jour12;
        private MediCabinet.UserControls.UcJourCalendrier jour13;
        private MediCabinet.UserControls.UcJourCalendrier jour14;
        private MediCabinet.UserControls.UcJourCalendrier jour15;
        private MediCabinet.UserControls.UcJourCalendrier jour16;
        private MediCabinet.UserControls.UcJourCalendrier jour17;
        private MediCabinet.UserControls.UcJourCalendrier jour18;
        private MediCabinet.UserControls.UcJourCalendrier jour19;
        private MediCabinet.UserControls.UcJourCalendrier jour20;
        private MediCabinet.UserControls.UcJourCalendrier jour21;
        private MediCabinet.UserControls.UcJourCalendrier jour22;
        private MediCabinet.UserControls.UcJourCalendrier jour23;
        private MediCabinet.UserControls.UcJourCalendrier jour24;
        private MediCabinet.UserControls.UcJourCalendrier jour25;
        private MediCabinet.UserControls.UcJourCalendrier jour26;
        private MediCabinet.UserControls.UcJourCalendrier jour27;
        private MediCabinet.UserControls.UcJourCalendrier jour28;
        private MediCabinet.UserControls.UcJourCalendrier jour29;
        private MediCabinet.UserControls.UcJourCalendrier jour30;
        private MediCabinet.UserControls.UcJourCalendrier jour31;
        private MediCabinet.UserControls.UcJourCalendrier jour32;
        private MediCabinet.UserControls.UcJourCalendrier jour33;
        private MediCabinet.UserControls.UcJourCalendrier jour34;
        private MediCabinet.UserControls.UcJourCalendrier jour35;
        private MediCabinet.UserControls.UcJourCalendrier jour36;
        private MediCabinet.UserControls.UcJourCalendrier jour37;
        private MediCabinet.UserControls.UcJourCalendrier jour38;
        private MediCabinet.UserControls.UcJourCalendrier jour39;
        private MediCabinet.UserControls.UcJourCalendrier jour40;
        private MediCabinet.UserControls.UcJourCalendrier jour41;
        private MediCabinet.UserControls.UcJourCalendrier jour42;
        private Guna.UI2.WinForms.Guna2Panel cardProchains;
        private System.Windows.Forms.Label lblProchains;
        private System.Windows.Forms.FlowLayoutPanel flpProchains;
        private System.Windows.Forms.Label lblSection1;
        private MediCabinet.UserControls.UcCarteRdv carte1;
        private MediCabinet.UserControls.UcCarteRdv carte2;
        private MediCabinet.UserControls.UcCarteRdv carte3;
        private System.Windows.Forms.Label lblAucun1;
        private System.Windows.Forms.Label lblSection2;
        private MediCabinet.UserControls.UcCarteRdv carte4;
        private MediCabinet.UserControls.UcCarteRdv carte5;
        private MediCabinet.UserControls.UcCarteRdv carte6;
        private System.Windows.Forms.Label lblAucun2;
    }
}
