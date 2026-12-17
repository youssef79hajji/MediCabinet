using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MediCabinet.Data
{
    public static class Db
    {
        // >>> Adapter le nom du serveur si besoin (voir "Nom du serveur" dans SSMS) <<<
        public static string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=GestionCabinet;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Ouvrir()
        {
            var cn = new SqlConnection(ConnectionString);
            cn.Open();
            return cn;
        }

        private static bool erreurAffichee;

        // Affiche une seule fois par session le message de connexion impossible.
        public static void Signaler(Exception ex)
        {
            if (erreurAffichee) return;
            erreurAffichee = true;
            MessageBox.Show("Connexion à la base MediCabinet impossible.\n\n" + ex.Message +
                            "\n\nVérifiez le serveur dans Data\\Db.cs et vérifiez que la base GestionCabinet existe.",
                            "MediCabinet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
