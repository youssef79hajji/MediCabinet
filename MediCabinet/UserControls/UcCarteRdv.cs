using System;
using System.Windows.Forms;
using MediCabinet.Models;

namespace MediCabinet.UserControls
{
    // Carte "Prochains rendez-vous" (panneau de droite du calendrier)
    public partial class UcCarteRdv : UserControl
    {
        public UcCarteRdv()
        {
            InitializeComponent();
        }

        public void Afficher(RendezVous r)
        {
            lblPatient.Text = r.Patient;
            lblHeure.Text = r.Horaire;
            lblDate.Text = r.DateHeure.ToString("d MMM", new System.Globalization.CultureInfo("fr-FR"));
        }
    }
}
