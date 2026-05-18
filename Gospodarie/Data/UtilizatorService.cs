using System;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public class UtilizatorService
    {
        public static bool Autentificare(string username, string parola,
            out int userId, out string numeComplet, out string rol)
        {
            userId = 0;
            numeComplet = "";
            rol = "";

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = "SELECT id, nume_complet, rol FROM utilizatori " +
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
                    "Eroare la autentificare: " + ex.Message,
                    "Eroare",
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
                    string query = "SELECT COUNT(*) FROM utilizatori WHERE username = @username";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // Salveaza un utilizator nou in baza de date
        public static bool Inregistrare(string numeComplet, string username,
            string parola, string rol)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO utilizatori (nume_complet, username, email, parola, rol, activ) " +
                                   "VALUES (@nume, @username, @email, @parola, @rol, 1)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nume", numeComplet);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@email", "");
                    cmd.Parameters.AddWithValue("@parola", parola);
                    cmd.Parameters.AddWithValue("@rol", rol);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Eroare la înregistrare: " + ex.Message,
                    "Eroare",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
}