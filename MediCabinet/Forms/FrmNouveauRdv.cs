using System;
using System.Windows.Forms;
using MediCabinet.Data;
using MediCabinet.Models;

namespace MediCabinet.Forms
{
    public partial class FrmNouveauRdv : Form
    {
        private readonly DateTime dateInitiale;

        public FrmNouveauRdv() : this(DateTime.Today) { }

        public FrmNouveauRdv(DateTime date)
        {
            InitializeComponent();
            dateInitiale = date.Date;
        }

        private void FrmNouveauRdv_Load(object sender, EventArgs e)
        {
            dtpDate.Value = dateInitiale < DateTime.Today ? DateTime.Today : dateInitiale;
            dtpHeure.Value = DateTime.Today.AddHours(Math.Max(9, DateTime.Now.Hour + 1));
            try
            {
                cmbPatient.DisplayMember = "Nom";
                cmbPatient.ValueMember = "Id";
                cmbPatient.DataSource = ReferenceRepository.Patients();
                cmbMedecin.DisplayMember = "Nom";
                cmbMedecin.ValueMember = "Id";
                cmbMedecin.DataSource = ReferenceRepository.Medecins();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedValue == null || cmbMedecin.SelectedValue == null)
            {
                MessageBox.Show("Choisissez un patient et un médecin.", "Nouveau rendez-vous", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime debut = dtpDate.Value.Date + dtpHeure.Value.TimeOfDay;
            int idMedecin = (int)cmbMedecin.SelectedValue;
            try
            {
                if (RendezVousRepository.MedecinOccupe(idMedecin, debut, (int)nudDuree.Value) &&
                    MessageBox.Show("Ce médecin a déjà un rendez-vous sur ce créneau. Enregistrer quand même ?", "Conflit",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                RendezVousRepository.Ajouter((int)cmbPatient.SelectedValue, idMedecin, debut, (int)nudDuree.Value,
                                             txtMotif.Text.Trim(), cmbStatut.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
