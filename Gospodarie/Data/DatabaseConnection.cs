using System;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public class DatabaseConnection
    {
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=gospodarie_animale;" +
            "Uid=root;" +
            "Pwd=saresare;";  

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Eroare conexiune BD: " + ex.Message,
                    "Eroare",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
}