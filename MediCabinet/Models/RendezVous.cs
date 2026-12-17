using System;

namespace MediCabinet.Models
{
    // Correspond à la table dbo.RendezVous (+ noms du patient et du médecin)
    public class RendezVous
    {
        public int IdRdv { get; set; }
        public DateTime DateHeure { get; set; }      // date_rdv + debut_rdv
        public int DureeMin { get; set; }            // duree_rdv
        public string Motif { get; set; }            // motif_rdv
        public string Statut { get; set; }           // statut_rdv

        public string Patient { get; set; }          // ex : "Mme. Fatima Amrani"
        public string Medecin { get; set; }          // ex : "Dr. Alaoui"
        public string Specialite { get; set; }

        public DateTime Fin => DateHeure.AddMinutes(DureeMin);
        public string Horaire => DateHeure.ToString("HH:mm") + " - " + Fin.ToString("HH:mm");
        public bool EstActif => Statut != Statuts.Termine && Statut != Statuts.Annule;
    }

    // Valeurs utilisées dans la colonne statut_rdv
    public static class Statuts
    {
        public const string Planifie = "Planifié";
        public const string Confirme = "Confirmé";
        public const string EnAttente = "En attente";
        public const string EnConsultation = "En consultation";
        public const string Termine = "Terminé";
        public const string Annule = "Annulé";
    }

    public class StatistiquesJour
    {
        public int Total { get; set; }
        public int EnAttente { get; set; }
        public int EnConsultation { get; set; }
        public int Termines { get; set; }
        public int AVenir { get; set; }
        public int DelaiMoyenMin { get; set; }
    }
}
