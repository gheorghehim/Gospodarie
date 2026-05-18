using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class AdaugaAnimalForm : Form
    {
        private int userId;
        private int animalId = 0;

        public AdaugaAnimalForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            this.Text = "Adaugă Animal";
        }

        public AdaugaAnimalForm(int userId, int animalId)
        {
            InitializeComponent();
            this.userId = userId;
            this.animalId = animalId;
            this.Text = "Editează Animal";
            IncarcaDate();
        }

        private void IncarcaDate()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT * FROM animale WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", animalId);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtNume.Text = reader["nume"].ToString();
                        txtSpecie.Text = reader["specie"].ToString();
                        cmbSex.SelectedItem = reader["sex"].ToString();
                        if (reader["data_nastere"] != DBNull.Value)
                            dtpDataNastere.Value = Convert.ToDateTime(reader["data_nastere"]);
                        txtGreutate.Text = reader["greutate"].ToString();
                        cmbStareSanatate.SelectedItem = reader["stare_sanatate"].ToString();
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message);
            }
        }

        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string specie = txtSpecie.Text.Trim();
            string sex = cmbSex.SelectedItem?.ToString();
            string stare = cmbStareSanatate.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nume) || string.IsNullOrEmpty(specie))
            {
                MessageBox.Show("Completați câmpurile obligatorii!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd;

                    if (animalId == 0)
                    {
                        cmd = new MySqlCommand(
                            "INSERT INTO animale (nume, specie, sex, data_nastere, greutate, stare_sanatate, id_utilizator) " +
                            "VALUES (@nume, @specie, @sex, @data, @greutate, @stare, @userId)", conn);
                    }
                    else
                    {
                        cmd = new MySqlCommand(
                            "UPDATE animale SET nume=@nume, specie=@specie, sex=@sex, " +
                            "data_nastere=@data, greutate=@greutate, stare_sanatate=@stare " +
                            "WHERE id=@animalId", conn);
                        cmd.Parameters.AddWithValue("@animalId", animalId);
                    }

                    cmd.Parameters.AddWithValue("@nume", nume);
                    cmd.Parameters.AddWithValue("@specie", specie);
                    cmd.Parameters.AddWithValue("@sex", sex ?? "Mascul");
                    cmd.Parameters.AddWithValue("@data", dtpDataNastere.Value.Date);
                    cmd.Parameters.AddWithValue("@greutate",
                        txtGreutate.Text == "" ? 0 : Convert.ToDecimal(txtGreutate.Text));
                    cmd.Parameters.AddWithValue("@stare", stare ?? "Sanatos");
                    cmd.Parameters.AddWithValue("@userId", userId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(animalId == 0 ?
                        "Animal adăugat cu succes!" : "Animal actualizat cu succes!",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}