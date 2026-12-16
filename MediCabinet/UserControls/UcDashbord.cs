using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediCabinet.UserControls
{
    public partial class UcDashbord : UserControl
    {
        public UcDashbord()
        {
            InitializeComponent();
            MettreAJourDates();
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
