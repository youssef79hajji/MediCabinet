using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MediCabinet.Data;
using MediCabinet.Models;

namespace MediCabinet.UserControls
{
    public partial class UcDashbord : UserControl
    {
        public UcDashbord()
        {
            InitializeComponent();
        }

        private static readonly System.Globalization.CultureInfo fr = new System.Globalization.CultureInfo("fr-FR");

        // ====================== Chargement des données ======================
        private void ChargerDonnees()
        {
            DateTime auj = DateTime.Today;
            lblDateRdv.Text = Majuscule(auj.ToString("dddd d MMMM yyyy", fr));
            try
            {
                List<RendezVous> rdvJour = RendezVousRepository.DuJour(auj);
                ChargerRdvDuJour(rdvJour);
                ChargerSalleAttente(RendezVousRepository.SalleAttente());
                ChargerStatistiques(RendezVousRepository.Statistiques(auj));
            }
            catch (Exception ex)
            {
                MettreAJourDates();          // garde les exemples du designer
                lblStatut.Text = "● Base non connectée ●";
                Db.Signaler(ex);
            }
        }

        private void ChargerRdvDuJour(List<RendezVous> rdvJour)
        {
            var lignes = new[] {
                (rdv1, lblNum1, lblJour1, lblPatient1, lblHoraire1, btndetails1),
                (rdv2, lblNum2, lblJour2, lblPatient2, lblHoraire2, btndetails2),
                (rdv3, lblNum3, lblJour3, lblPatient3, lblHoraire3, btndetails3),
                (rdv4, lblNum4, lblJour4, lblPatient4, lblHoraire4, btndetails4),
                (rdv5, lblNum5, lblJour5, lblPatient5, lblHoraire5, btndetails5) };

            // RDV pas encore terminés, du plus proche au plus lointain
            List<RendezVous> aVenir = rdvJour.Where(r => r.EstActif).OrderBy(r => r.DateHeure).ToList();
            for (int i = 0; i < lignes.Length; i++)
            {
                var (pnl, num, jour, patient, horaire, details) = lignes[i];
                pnl.Visible = i < aVenir.Count;
                if (!pnl.Visible) continue;
                RendezVous r = aVenir[i];
                num.Text = r.DateHeure.Day.ToString();
                jour.Text = r.DateHeure.ToString("ddd", fr).TrimEnd('.').ToUpper();
                patient.Text = r.Patient;
                horaire.Text = r.DateHeure.ToString("HH:mm") + "  · " + r.Medecin;
                details.Tag = r;
            }
            flpRdv.Top = 0;

            int enSalle = rdvJour.Count(r => r.Statut == Statuts.EnAttente);
            lblTexteBanniere.Text = rdvJour.Count + " consultations programmées aujourd'hui. " +
                                    enSalle + " patient(s) en salle d'attente.";
        }

        private void ChargerSalleAttente(List<RendezVous> attente)
        {
            var lignes = new[] {
                (att1, lblAttNom1, lblAttInfo1, lblAttDuree1, btnAppeler1),
                (att2, lblAttNom2, lblAttInfo2, lblAttDuree2, btnAppeler2),
                (att3, lblAttNom3, lblAttInfo3, lblAttDuree3, btnAppeler3),
                (att4, lblAttNom4, lblAttInfo4, lblAttDuree4, btnAppeler4) };

            for (int i = 0; i < lignes.Length; i++)
            {
                var (pnl, nom, info, duree, appeler) = lignes[i];
                pnl.Visible = i < attente.Count;
                if (!pnl.Visible) continue;
                RendezVous r = attente[i];
                int minutes = RendezVousRepository.MinutesAttente(r);
                nom.Text = r.Patient;
                info.Text = r.Medecin + " · " + r.Motif + " · RDV " + r.DateHeure.ToString("HH:mm");
                duree.Text = minutes + " min";
                appeler.Tag = r;
            }
            lblNbAttente.Text = attente.Count.ToString();
            lblAucunAttente.Visible = attente.Count == 0;
        }

        private void ChargerStatistiques(StatistiquesJour s)
        {
            lblValRdv.Text = s.Total.ToString();
            lblValAttente.Text = s.EnAttente.ToString();
            lblValTermines.Text = s.Termines.ToString();
            lblValAVenir.Text = s.AVenir.ToString();
            lblDelaiMoyen.Text = "Délai moyen : " + s.DelaiMoyenMin + " min";
            cpbProgression.Value = s.Total == 0 ? 0 : s.Termines * 100 / s.Total;
            lblProgDetail.Text = s.Termines + " sur " + s.Total + " rendez-vous";
        }

        private static string Majuscule(string t) => string.IsNullOrEmpty(t) ? t : char.ToUpper(t[0]) + t.Substring(1);

        // ============================ Actions ============================
        private void btnAppeler_Click(object sender, EventArgs e)
        {
            if ((sender as Control)?.Tag is not RendezVous r) return;
            if (MessageBox.Show("Appeler " + r.Patient + " en consultation chez " + r.Medecin + " ?", "Salle d'attente",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                RendezVousRepository.ChangerStatut(r.IdRdv, Statuts.EnConsultation);
                ChargerDonnees();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDetailsRdv_Click(object sender, EventArgs e)
        {
            if ((sender as Control)?.Tag is RendezVous r)
                MessageBox.Show(r.Patient + "\n" + r.Horaire + " · " + r.Medecin + " (" + r.Specialite + ")\n" +
                                "Motif : " + r.Motif + "\nStatut : " + r.Statut, "Rendez-vous",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkToutVoir_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            (FindForm() as FrmMain)?.AllerVersCalendrier();
        }

        private void addPatient_Click(object sender, EventArgs e)
        {
            (FindForm() as FrmMain)?.AllerVersPatients();
        }
        private void lnkPlanning_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            (FindForm() as FrmMain)?.AllerVersMedecin();
        }
        private void DefilerRdv(int sens)
        {
            int pas = 90;                                                
            int min = Math.Min(0, pnlFenetreRdv.Height - flpRdv.Height); 
            int haut = flpRdv.Top - sens * pas;
            flpRdv.Top = Math.Max(min, Math.Min(0, haut));              
        }
        private void MettreAJourDates()
        {
            var fr = new System.Globalization.CultureInfo("fr-FR");
            DateTime auj = DateTime.Today;

            string jour = auj.ToString("dddd", fr).Substring(0, 3).ToUpper();
            string numero = auj.Day.ToString();

            foreach (Control c in TousLesControles(flpRdv))
            {
                if (c is Label l)
                {
                    if (l.Text == "nrJ" || l.Text == "15") l.Text = numero;      // le numéro
                    else if (l.Text == "Nj" || l.Text == "MAR") l.Text = jour;   // le jour
                }
            }
        }

        private IEnumerable<Control> TousLesControles(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (Control enfant in TousLesControles(c))
                    yield return enfant;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UcDashbord_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            ChargerDonnees();
        }

        private void lblStatut_Click(object sender, EventArgs e)
        {

        }

        private void NameDoct1_Click(object sender, EventArgs e)
        {

        }

        private void btnRdvHaut_Click(object sender, EventArgs e)
        {
            
            DefilerRdv(-1);
        }

        private void btnRdvBas_Click(object sender, EventArgs e)
        {
            
            DefilerRdv(1);
        }

        private void rdv1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblHoraire1_Click(object sender, EventArgs e)
        {

        }

        private void btnfleche1_Click(object sender, EventArgs e)
        {

        }

        private void cardRdv_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
