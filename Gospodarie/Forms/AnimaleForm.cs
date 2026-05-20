using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class AnimaleForm : Form
    {
        private int userId;
        private string rol;
        private string numeFerma;

        public AnimaleForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            this.rol = "Administrator";
            this.numeFerma = "";
            SetupGrid();
            AplicaRestrictii();
            IncarcaAnimale();
        }

        public AnimaleForm(int userId, string numeFerma)
        {
            InitializeComponent();
            this.userId = userId;
            this.rol = "Administrator";
            this.numeFerma = numeFerma;
            SetupGrid();
            AplicaRestrictii();
            IncarcaAnimale();
        }

        private void AplicaRestrictii()
        {
            if (rol == "Veterinar")
            {
                if (btnAdauga != null) btnAdauga.Visible = false;
                if (btnSterge != null) btnSterge.Visible = false;
                if (btnEditeaza != null) btnEditeaza.Visible = false;
            }
        }

        private void SetupGrid()
        {
            dgvAnimale.BackgroundColor = System.Drawing.Color.White;
            dgvAnimale.BorderStyle = BorderStyle.None;
            dgvAnimale.RowHeadersVisible = false;
            dgvAnimale.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnimale.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvAnimale.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvAnimale.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            dgvAnimale.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 240);
            dgvAnimale.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvAnimale.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvAnimale.AllowUserToAddRows = false;
            dgvAnimale.ReadOnly = true;
            dgvAnimale.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void IncarcaAnimale(string cautare = "")
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query;
                    MySqlCommand cmd;

                    if (!string.IsNullOrEmpty(numeFerma))
                    {
                        // Afiseaza toate animalele din aceeasi ferma
                        query = "SELECT a.id, a.nume, a.specie, a.sex, " +
                                "DATE_FORMAT(a.data_nastere, '%d.%m.%Y') as data_nastere, " +
                                "a.greutate, a.stare_sanatate FROM animale a " +
                                "JOIN utilizatori u ON a.id_utilizator = u.id " +
                                "WHERE u.nume_ferma = @numeFerma";

                        if (!string.IsNullOrEmpty(cautare))
                            query += " AND a.nume LIKE @cautare";

                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@numeFerma", numeFerma);
                    }
                    else
                    {
                        query = "SELECT id, nume, specie, sex, " +
                                "DATE_FORMAT(data_nastere, '%d.%m.%Y') as data_nastere, " +
                                "greutate, stare_sanatate FROM animale " +
                                "WHERE id_utilizator = @id";

                        if (!string.IsNullOrEmpty(cautare))
                            query += " AND nume LIKE @cautare";

                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", userId);
                    }

                    if (!string.IsNullOrEmpty(cautare))
                        cmd.Parameters.AddWithValue("@cautare", "%" + cautare + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvAnimale.DataSource = dt;

                    if (dgvAnimale.Columns.Count > 0)
                    {
                        dgvAnimale.Columns["id"].Visible = false;
                        dgvAnimale.Columns["nume"].HeaderText = "Nume";
                        dgvAnimale.Columns["specie"].HeaderText = "Specie";
                        dgvAnimale.Columns["sex"].HeaderText = "Sex";
                        dgvAnimale.Columns["data_nastere"].HeaderText = "Data nasterii";
                        dgvAnimale.Columns["greutate"].HeaderText = "Greutate (kg)";
                        dgvAnimale.Columns["stare_sanatate"].HeaderText = "Stare sanatate";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcarea animalelor: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            AdaugaAnimalForm form = new AdaugaAnimalForm(userId);
            form.ShowDialog();
            IncarcaAnimale();
        }

        private void btnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvAnimale.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un animal pentru editare!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int animalId = Convert.ToInt32(dgvAnimale.SelectedRows[0].Cells["id"].Value);
            AdaugaAnimalForm form = new AdaugaAnimalForm(userId, animalId);
            form.ShowDialog();
            IncarcaAnimale();
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (dgvAnimale.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un animal pentru stergere!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nume = dgvAnimale.SelectedRows[0].Cells["nume"].Value.ToString();
            DialogResult result = MessageBox.Show(
                "Esti sigur ca vrei sa stergi animalul '" + nume + "'?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int animalId = Convert.ToInt32(dgvAnimale.SelectedRows[0].Cells["id"].Value);
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM animale WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", animalId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Animalul a fost sters cu succes!",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IncarcaAnimale();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la stergere: " + ex.Message,
                        "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtCautare_TextChanged(object sender, EventArgs e)
        {
            string cautare = txtCautare.Text.Trim();
            if (cautare == "Cauta dupa nume...") cautare = "";
            IncarcaAnimale(cautare);
        }
    }
}