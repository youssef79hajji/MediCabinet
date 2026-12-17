using System;
using System.Collections.Generic;
using System.Linq;
using MediCabinet.Models;
using Microsoft.Data.SqlClient;

namespace MediCabinet.Data
{
    // Accès à la table dbo.RendezVous de la base GestionCabinet
    public static class RendezVousRepository
    {
        private const string SelectRdv = @"
            SELECT r.idRdv,
                   CAST(r.date_rdv AS datetime) + CAST(r.debut_rdv AS datetime) AS DateHeure,
                   ISNULL(r.duree_rdv, 30)            AS Duree,
                   ISNULL(r.motif_rdv, N'')           AS Motif,
                   ISNULL(r.statut_rdv, N'Planifié')  AS Statut,
                   CASE p.sexe_patient WHEN N'Femme' THEN N'Mme. ' WHEN N'Homme' THEN N'M. ' ELSE N'' END
                       + p.prenom_patient + N' ' + p.nom_patient AS Patient,
                   ISNULL(N'Dr. ' + m.nom_medecin, N'Médecin non affecté') AS Medecin,
                   ISNULL(m.specialite_medecin, N'')  AS Specialite
            FROM dbo.RendezVous r
            JOIN dbo.Patient p      ON p.id_patient = r.id_patient
            LEFT JOIN dbo.Medecin m ON m.id_medecin = r.id_medecin ";

        // RDV (non annulés) dont la date est entre debut (inclus) et fin (exclu)
        public static List<RendezVous> ParPeriode(DateTime debut, DateTime fin)
        {
            using var cn = Db.Ouvrir();
            using var cmd = new SqlCommand(SelectRdv +
                @"WHERE r.date_rdv >= @debut AND r.date_rdv < @fin
                    AND ISNULL(r.statut_rdv, N'') <> N'Annulé'
                  ORDER BY r.date_rdv, r.debut_rdv", cn);
            cmd.Parameters.AddWithValue("@debut", debut.Date);
            cmd.Parameters.AddWithValue("@fin", fin.Date);
            return Lire(cmd);
        }

        public static List<RendezVous> DuJour(DateTime jour) => ParPeriode(jour.Date, jour.Date.AddDays(1));

        // Salle d'attente = RDV du jour au statut "En attente", par heure de RDV
        public static List<RendezVous> SalleAttente()
        {
            return DuJour(DateTime.Today).Where(r => r.Statut == Statuts.EnAttente).ToList();
        }

        public static StatistiquesJour Statistiques(DateTime jour)
        {
            List<RendezVous> rdvs = DuJour(jour);
            List<RendezVous> attente = rdvs.Where(r => r.Statut == Statuts.EnAttente).ToList();
            return new StatistiquesJour
            {
                Total = rdvs.Count,
                EnAttente = attente.Count,
                EnConsultation = rdvs.Count(r => r.Statut == Statuts.EnConsultation),
                Termines = rdvs.Count(r => r.Statut == Statuts.Termine),
                AVenir = rdvs.Count(r => r.Statut == Statuts.Planifie || r.Statut == Statuts.Confirme),
                DelaiMoyenMin = attente.Count == 0 ? 0 : (int)attente.Average(r => MinutesAttente(r))
            };
        }

        // Temps écoulé depuis l'heure prévue du RDV
        public static int MinutesAttente(RendezVous r) => Math.Max(0, (int)(DateTime.Now - r.DateHeure).TotalMinutes);

        public static void ChangerStatut(int idRdv, string statut)
        {
            using var cn = Db.Ouvrir();
            using var cmd = new SqlCommand("UPDATE dbo.RendezVous SET statut_rdv = @statut WHERE idRdv = @id", cn);
            cmd.Parameters.AddWithValue("@statut", statut);
            cmd.Parameters.AddWithValue("@id", idRdv);
            cmd.ExecuteNonQuery();
        }

        public static void Ajouter(int idPatient, int idMedecin, DateTime debut, int duree, string motif, string statut)
        {
            using var cn = Db.Ouvrir();
            using var cmd = new SqlCommand(@"INSERT INTO dbo.RendezVous (date_rdv, debut_rdv, duree_rdv, motif_rdv, statut_rdv, id_patient, id_medecin)
                                             VALUES (@date, @debut, @duree, @motif, @statut, @patient, @medecin)", cn);
            cmd.Parameters.AddWithValue("@date", debut.Date);
            cmd.Parameters.AddWithValue("@debut", debut.TimeOfDay);
            cmd.Parameters.AddWithValue("@duree", duree);
            cmd.Parameters.AddWithValue("@motif", string.IsNullOrEmpty(motif) ? (object)DBNull.Value : motif);
            cmd.Parameters.AddWithValue("@statut", statut);
            cmd.Parameters.AddWithValue("@patient", idPatient);
            cmd.Parameters.AddWithValue("@medecin", idMedecin);
            cmd.ExecuteNonQuery();
        }

        // Vrai si le médecin a déjà un RDV (non annulé) qui chevauche ce créneau
        public static bool MedecinOccupe(int idMedecin, DateTime debut, int duree)
        {
            DateTime fin = debut.AddMinutes(duree);
            using var cn = Db.Ouvrir();
            using var cmd = new SqlCommand(@"
                SELECT COUNT(*) FROM dbo.RendezVous
                WHERE id_medecin = @medecin AND date_rdv = @date AND ISNULL(statut_rdv, N'') <> N'Annulé'
                  AND debut_rdv < @fin AND DATEADD(MINUTE, ISNULL(duree_rdv, 30), debut_rdv) > @debut", cn);
            cmd.Parameters.AddWithValue("@medecin", idMedecin);
            cmd.Parameters.AddWithValue("@date", debut.Date);
            cmd.Parameters.AddWithValue("@debut", debut.TimeOfDay);
            cmd.Parameters.AddWithValue("@fin", fin.TimeOfDay);
            return (int)cmd.ExecuteScalar() > 0;
        }

        private static List<RendezVous> Lire(SqlCommand cmd)
        {
            var liste = new List<RendezVous>();
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                liste.Add(new RendezVous
                {
                    IdRdv = rd.GetInt32(0),
                    DateHeure = rd.GetDateTime(1),
                    DureeMin = rd.GetInt32(2),
                    Motif = rd.GetString(3),
                    Statut = rd.GetString(4),
                    Patient = rd.GetString(5),
                    Medecin = rd.GetString(6),
                    Specialite = rd.GetString(7)
                });
            }
            return liste;
        }
    }
}
