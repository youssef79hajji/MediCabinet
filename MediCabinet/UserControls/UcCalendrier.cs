using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MediCabinet.Data;
using MediCabinet.Models;

namespace MediCabinet.UserControls
{
    public partial class UcCalendrier : UserControl
    {
        private static readonly CultureInfo fr = new CultureInfo("fr-FR");

        private DateTime moisAffiche = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private DateTime jourSelectionne = DateTime.Today;

        public UcCalendrier()
        {
            InitializeComponent();
        }

        private void UcCalendrier_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            ChargerMois();
        }

        // Remplit automatiquement les 42 cases (6 semaines, lundi en premier)
        private void ChargerMois()
        {
            lblMois.Text = Majuscule(moisAffiche.ToString("MMMM yyyy", fr));

            int decalage = ((int)moisAffiche.DayOfWeek + 6) % 7;      // lundi = 0
            DateTime debut = moisAffiche.AddDays(-decalage);

            List<RendezVous> rdvs = Charger(debut, debut.AddDays(42));

            for (int i = 0; i < 42; i++)
            {
                var jour = (UcJourCalendrier)tlpGrille.GetControlFromPosition(i % 7, i / 7);
                DateTime date = debut.AddDays(i);
                jour.Afficher(date, date.Month == moisAffiche.Month, date == DateTime.Today,
                              rdvs.Where(r => r.DateHeure.Date == date).ToList());
            }
            ChargerProchains();
        }

        // Panneau de droite : jour sélectionné + lendemain
        private void ChargerProchains()
        {
            DateTime j1 = jourSelectionne, j2 = jourSelectionne.AddDays(1);
            List<RendezVous> rdvs = Charger(j1, j2.AddDays(1));

            lblSection1.Text = Titre(j1);
            lblSection2.Text = Titre(j2);
            Remplir(rdvs.Where(r => r.DateHeure.Date == j1).ToList(), new[] { carte1, carte2, carte3 }, lblAucun1);
            Remplir(rdvs.Where(r => r.DateHeure.Date == j2).ToList(), new[] { carte4, carte5, carte6 }, lblAucun2);
        }

        private static void Remplir(List<RendezVous> rdvs, UcCarteRdv[] cartes, Label lblAucun)
        {
            for (int i = 0; i < cartes.Length; i++)
            {
                cartes[i].Visible = i < rdvs.Count;
                if (cartes[i].Visible) cartes[i].Afficher(rdvs[i]);
            }
            lblAucun.Visible = rdvs.Count == 0;
            if (rdvs.Count > cartes.Length)
            {
                lblAucun.Text = "+ " + (rdvs.Count - cartes.Length) + " autre(s) rendez-vous";
                lblAucun.Visible = true;
            }
            else lblAucun.Text = "Aucun rendez-vous";
        }

        private static List<RendezVous> Charger(DateTime debut, DateTime fin)
        {
            try { return RendezVousRepository.ParPeriode(debut, fin); }
            catch (Exception ex) { Db.Signaler(ex); return new List<RendezVous>(); }
        }

        private static string Titre(DateTime d)
        {
            if (d == DateTime.Today) return "Aujourd'hui";
            if (d == DateTime.Today.AddDays(1)) return "Demain";
            return Majuscule(d.ToString("dddd d MMMM", fr));
        }

        private static string Majuscule(string t) => char.ToUpper(t[0]) + t.Substring(1);

        // ============================ Actions ============================
        private void btnPrecedent_Click(object sender, EventArgs e)
        {
            moisAffiche = moisAffiche.AddMonths(-1);
            ChargerMois();
        }

        private void btnSuivant_Click(object sender, EventArgs e)
        {
            moisAffiche = moisAffiche.AddMonths(1);
            ChargerMois();
        }

        private void Jour_Click(object sender, EventArgs e)
        {
            jourSelectionne = ((UcJourCalendrier)sender).Date;
            ChargerProchains();
        }

        // Actualisation automatique chaque minute (nouveaux RDV, changement de jour)
        private void tmrActualisation_Tick(object sender, EventArgs e)
        {
            if (DesignMode || !Visible) return;
            ChargerMois();
        }
    }
}
