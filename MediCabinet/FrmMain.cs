using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MediCabinet.UserControls;

namespace MediCabinet
{
    public partial class FrmMain : Form
    {
        private void btnDashboard_Click(object sender, EventArgs e) { AfficherPage(new UcDashbord()); }
        private void btnCalendrier_Click(object sender, EventArgs e) { AfficherPage(new UcCalendrier()); }
        private void btnPatients_Click(object sender, EventArgs e) { AfficherPage(new UcPatients()); }
        private void btnMedecins_Click(object sender, EventArgs e) { AfficherPage(new UcMedecin()); }
        private void btnMedicaments_Click(object sender, EventArgs e) { AfficherPage(new UcMedicament()); }
        private void btnQuitter_Click(object sender, EventArgs e) { Application.Exit(); }
        public FrmMain()
        {
            InitializeComponent();
            var fr = new System.Globalization.CultureInfo("fr-FR");
            string jour = DateTime.Now.ToString("dddd d MMMM", fr);
            lblDate.Text = char.ToUpper(jour[0]) + jour.Substring(1) + " · Cabinet Médical ISGA-FES";

        }
        private void AfficherPage(UserControl page)
        {
            while (pnlContent.Controls.Count > 0)
                pnlContent.Controls[0].Dispose();  // retire l'ancienne page
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
        public void AllerVersMedecin()
        {
            btnMedecin.Checked = true;
            AfficherPage(new UcMedecin());
        }
        public void AllerVersCalendrier()
        {
            guna2Button2.Checked = true;
            AfficherPage(new UcCalendrier());
        }
        public void AllerVersPatients()
        {
            guna2Button4.Checked = true;
            AfficherPage(new UcPatients());
        }
        private void btnNouveauRdv_Click(object sender, EventArgs e)
        {
            using (var frm = new MediCabinet.Forms.FrmNouveauRdv(DateTime.Today))
            {
                if (frm.ShowDialog(this) != DialogResult.OK) return;
            }
            // recharge la page affichée pour voir le nouveau rendez-vous
            if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is UcCalendrier) AfficherPage(new UcCalendrier());
            else if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is UcDashbord) AfficherPage(new UcDashbord());
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AfficherPage(new UcDashbord());   // page d'accueil
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pnlTopBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
