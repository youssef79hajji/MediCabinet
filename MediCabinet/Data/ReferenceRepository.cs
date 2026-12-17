using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace MediCabinet.Data
{
    // Listes pour les ComboBox (patients, médecins)
    public class Element
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public override string ToString() => Nom;
    }

    public static class ReferenceRepository
    {
        public static List<Element> Patients() => Lister(
            "SELECT id_patient, nom_patient + N' ' + prenom_patient FROM dbo.Patient ORDER BY nom_patient, prenom_patient");

        public static List<Element> Medecins() => Lister(
            "SELECT id_medecin, N'Dr. ' + nom_medecin + N' ' + prenom_medecin + ISNULL(N' - ' + specialite_medecin, N'') " +
            "FROM dbo.Medecin ORDER BY nom_medecin");

        private static List<Element> Lister(string sql)
        {
            var liste = new List<Element>();
            using var cn = Db.Ouvrir();
            using var cmd = new SqlCommand(sql, cn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
                liste.Add(new Element { Id = rd.GetInt32(0), Nom = rd.GetString(1) });
            return liste;
        }
    }
}
