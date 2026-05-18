using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class TratamenteForm : Form
    {
        private int userId;
        private string rol;
        private DataGridView dgvTratamente;

        // Constructor fara rol
        public TratamenteForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            this.rol = "Administrator";
            SetupForm();
            IncarcaTratamente();
        }

        // Constructor cu rol
        public TratamenteForm(int userId, string rol)
        {
            InitializeComponent();
            this.userId = userId;
            this.rol = rol;
            SetupForm();
            IncarcaTratamente();
        }

        private void SetupForm()
        {
            // ── Panel sus ──────────────────────────────────────────────
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Tratamente";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.AutoSize = true;
            lblTitlu.Location = new System.Drawing.Point(300, 10);

            Button btnAdauga = new Button();
            btnAdauga.Text = "+ Adauga Tratament";
            btnAdauga.Location = new System.Drawing.Point(600, 12);
            btnAdauga.Size = new System.Drawing.Size(150, 28);
            btnAdauga.BackColor = System.Drawing.Color.White;
            btnAdauga.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Click += BtnAdauga_Click;

            // Ingrijitorul nu poate adauga tratamente
            if (rol == "Ingrijitor")
                btnAdauga.Visible = false;

            pnlTop.Controls.Add(lblTitlu);
            pnlTop.Controls.Add(btnAdauga);

            // ── Panel jos ──────────────────────────────────────────────
            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 45;
            pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;

            Button btnEditeaza = new Button();
            btnEditeaza.Text = "Editeaza";
            btnEditeaza.Size = new System.Drawing.Size(120, 30);
            btnEditeaza.Location = new System.Drawing.Point(250, 8);
            btnEditeaza.BackColor = System.Drawing.Color.Orange;
            btnEditeaza.ForeColor = System.Drawing.Color.White;
            btnEditeaza.FlatStyle = FlatStyle.Flat;
            btnEditeaza.Click += BtnEditeaza_Click;

            Button btnSterge = new Button();
            btnSterge.Text = "Sterge";
            btnSterge.Size = new System.Drawing.Size(120, 30);
            btnSterge.Location = new System.Drawing.Point(400, 8);
            btnSterge.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnSterge.ForeColor = System.Drawing.Color.White;
            btnSterge.FlatStyle = FlatStyle.Flat;
            btnSterge.Click += BtnSterge_Click;

            // Ingrijitorul nu poate edita sau sterge tratamente
            if (rol == "Ingrijitor")
            {
                btnEditeaza.Visible = false;
                btnSterge.Visible = false;
            }

            pnlBottom.Controls.Add(btnEditeaza);
            pnlBottom.Controls.Add(btnSterge);

            // ── DataGridView ───────────────────────────────────────────
            dgvTratamente = new DataGridView();
            dgvTratamente.Dock = DockStyle.Fill;
            dgvTratamente.ReadOnly = true;
            dgvTratamente.AllowUserToAddRows = false;
            dgvTratamente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTratamente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTratamente.BackgroundColor = System.Drawing.Color.White;
            dgvTratamente.BorderStyle = BorderStyle.None;
            dgvTratamente.RowHeadersVisible = false;
            dgvTratamente.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvTratamente.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvTratamente.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            dgvTratamente.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 240);
            dgvTratamente.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvTratamente.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            this.Controls.Add(dgvTratamente);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);
        }

        private void IncarcaTratamente()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT t.id, a.nume as animal, t.denumire_tratament, " +
                                   "t.medicament, t.doza, " +
                                   "DATE_FORMAT(t.data_start, '%d.%m.%Y') as data_start, " +
                                   "DATE_FORMAT(t.data_sfarsit, '%d.%m.%Y') as data_sfarsit, " +
                                   "t.status FROM tratamente t " +
                                   "JOIN animale a ON t.id_animal = a.id " +
                                   "WHERE t.id_utilizator = @id " +
                                   "ORDER BY t.data_start DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", userId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvTratamente.DataSource = dt;

                    if (dgvTratamente.Columns.Count > 0)
                    {
                        dgvTratamente.Columns["id"].Visible = false;
                        dgvTratamente.Columns["animal"].HeaderText = "Animal";
                        dgvTratamente.Columns["denumire_tratament"].HeaderText = "Tratament";
                        dgvTratamente.Columns["medicament"].HeaderText = "Medicament";
                        dgvTratamente.Columns["doza"].HeaderText = "Doza";
                        dgvTratamente.Columns["data_start"].HeaderText = "Data inceput";
                        dgvTratamente.Columns["data_sfarsit"].HeaderText = "Data sfarsit";
                        dgvTratamente.Columns["status"].HeaderText = "Status";

                        dgvTratamente.Columns["status"].DefaultCellStyle.Font =
                            new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdauga_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Formular adaugare tratament — in constructie!",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvTratamente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un tratament pentru editare!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Editare tratament — in constructie!",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSterge_Click(object sender, EventArgs e)
        {
            if (dgvTratamente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un tratament pentru stergere!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Esti sigur ca vrei sa stergi acest tratament?",
                "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvTratamente.SelectedRows[0].Cells["id"].Value);
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM tratamente WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Tratamentul a fost sters!",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IncarcaTratamente();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message,
                        "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}