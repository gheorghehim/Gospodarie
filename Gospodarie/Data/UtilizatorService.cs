using System;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public class UtilizatorService
    {
        public static bool Autentificare(string username, string parola,
            out int userId, out string numeComplet, out string rol, out string numeFerma)
        {
            userId = 0;
            numeComplet = "";
            rol = "";
            numeFerma = "";

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT id, nume_complet, rol, nume_ferma FROM utilizatori " +
                                   "WHERE username = @username AND parola = @parola AND activ = 1";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@parola", parola);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        userId = reader.GetInt32("id");
                        numeComplet = reader.GetString("nume_complet");
                        rol = reader.GetString("rol");
                        numeFerma = reader["nume_ferma"] == DBNull.Value ? "" : reader.GetString("nume_ferma");
                        reader.Close();
                        return true;
                    }
                    reader.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Eroare la autentificare: " + ex.Message, "Eroare",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool UsernameExista(string username)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM utilizatori WHERE username = @username", conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch { return false; }
        }

        public static bool Inregistrare(string numeComplet, string username,
            string email, string parola, string rol, string numeFerma = "")
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "INSERT INTO utilizatori (nume_complet, username, email, parola, rol, nume_ferma, activ) " +
                        "VALUES (@nume, @username, @email, @parola, @rol, @ferma, 1)", conn);
                    cmd.Parameters.AddWithValue("@nume", numeComplet);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@parola", parola);
                    cmd.Parameters.AddWithValue("@rol", rol);
                    cmd.Parameters.AddWithValue("@ferma", numeFerma);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Eroare la inregistrare: " + ex.Message, "Eroare",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
}