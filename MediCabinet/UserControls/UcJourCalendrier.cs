using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MediCabinet.Models;

namespace MediCabinet.UserControls
{
    // Une case du calendrier : numéro du jour + jusqu'à 3 pastilles de rendez-vous.
    // Toute l'apparence est réglée dans le Designer (DisabledState = jours hors du mois).
    public partial class UcJourCalendrier : UserControl
    {
        public DateTime Date { get; private set; }

        public event EventHandler JourClique;

        public UcJourCalendrier()
        {
            InitializeComponent();
        }

        public void Afficher(DateTime date, bool dansLeMois, bool aujourdhui, IList<RendezVous> rdvs)
        {
            Date = date;
            lblNumero.Text = date.Day.ToString("00");
            lblNumeroAujourdhui.Text = lblNumero.Text;
            lblNumero.Visible = !aujourdhui;
            pnlAujourdhui.Visible = aujourdhui;
            Enabled = dansLeMois;

            Guna.UI2.WinForms.Guna2Button[] chips = { btnChip1, btnChip2, btnChip3 };
            for (int i = 0; i < chips.Length; i++)
            {
                chips[i].Visible = i < rdvs.Count;
                if (!chips[i].Visible) continue;
                chips[i].Text = rdvs[i].DateHeure.ToString("HH");
                toolTip.SetToolTip(chips[i], rdvs[i].Horaire + "\n" + rdvs[i].Patient + "\n" + rdvs[i].Medecin);
            }
            if (rdvs.Count > chips.Length)       // trop de RDV : la 3e pastille devient "+N"
            {
                btnChip3.Text = "+" + (rdvs.Count - 2);
                toolTip.SetToolTip(btnChip3, string.Join("\n", rdvs.Skip(2).Select(r => r.DateHeure.ToString("HH:mm") + "  " + r.Patient)));
            }
        }

        private void Jour_Click(object sender, EventArgs e)
        {
            JourClique?.Invoke(this, EventArgs.Empty);
        }
    }
}
