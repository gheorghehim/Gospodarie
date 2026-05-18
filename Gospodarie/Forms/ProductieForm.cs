using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class ProductieForm : Form
    {
        private int userId;
        private DataGridView dgvProductie;

        // Labels pentru statistici - câte 2 perioade x 3 categorii
        private Label lblLapteAzi, lblCarneAzi, lblOuaAzi;
        private Label lblLapteSapt, lblCarneSapt, lblOuaSapt;

        public ProductieForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            SetupForm();
            IncarcaProductie();
        }

        private void SetupForm()
        {
            // ── Panel sus ──────────────────────────────────────────────
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            Label lblTitlu = new Label();
            lblTitlu.Text = "🥛 Producție";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.AutoSize = true;
            lblTitlu.Location = new System.Drawing.Point(300, 10);

            Button btnAdauga = new Button();
            btnAdauga.Text = "+ Înregistrează Producție";
            btnAdauga.Location = new System.Drawing.Point(550, 12);
            btnAdauga.Size = new System.Drawing.Size(180, 28);
            btnAdauga.BackColor = System.Drawing.Color.White;
            btnAdauga.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Click += BtnAdauga_Click;

            pnlTop.Controls.Add(lblTitlu);
            pnlTop.Controls.Add(btnAdauga);

            // ── Panel statistici ───────────────────────────────────────
            Panel pnlStats = new Panel();
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Height = 230;
            pnlStats.BackColor = System.Drawing.Color.WhiteSmoke;

            // Definiții categorii
            var categorii = new[]
            {
        new { Emoji = "🥛", Nume = "Lapte", Unitate = "L",   Culoare = System.Drawing.Color.FromArgb(0, 120, 215)  },
        new { Emoji = "🥩", Nume = "Carne", Unitate = "kg",  Culoare = System.Drawing.Color.FromArgb(180, 60, 60)  },
        new { Emoji = "🥚", Nume = "Ouă",   Unitate = "buc", Culoare = System.Drawing.Color.FromArgb(200, 140, 0)  },
    };

            int cardW = 160;
            int cardH = 70;
            int marginX = 15;
            int startX = 20;

            // ── Rând 1: AZI ──────────────────────────────────────────
            Label lblTitluAzi = new Label();
            lblTitluAzi.Text = "AZI";
            lblTitluAzi.Location = new System.Drawing.Point(startX, 5);
            lblTitluAzi.Size = new System.Drawing.Size(3 * cardW + 2 * marginX, 18);
            lblTitluAzi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitluAzi.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblTitluAzi.ForeColor = System.Drawing.Color.Gray;
            pnlStats.Controls.Add(lblTitluAzi);

            int yAzi = 25;
            for (int i = 0; i < categorii.Length; i++)
            {
                var cat = categorii[i];
                int x = startX + i * (cardW + marginX);
                Panel card = CreeazaCard(
                    cat.Emoji + " " + cat.Nume + " azi",
                    "0 " + cat.Unitate,
                    cat.Culoare,
                    new System.Drawing.Point(x, yAzi),
                    new System.Drawing.Size(cardW, cardH),
                    out Label lblVal);

                if (cat.Nume == "Lapte") lblLapteAzi = lblVal;
                if (cat.Nume == "Carne") lblCarneAzi = lblVal;
                if (cat.Nume == "Ouă") lblOuaAzi = lblVal;

                pnlStats.Controls.Add(card);
            }

            // ── Rând 2: ACEASTĂ SĂPTĂMÂNĂ ────────────────────────────
            int ySaptLabel = yAzi + cardH + 8;

            Label lblTitluSapt = new Label();
            lblTitluSapt.Text = "ACEASTĂ SĂPTĂMÂNĂ";
            lblTitluSapt.Location = new System.Drawing.Point(startX, ySaptLabel);
            lblTitluSapt.Size = new System.Drawing.Size(3 * cardW + 2 * marginX, 18);
            lblTitluSapt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitluSapt.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblTitluSapt.ForeColor = System.Drawing.Color.Gray;
            pnlStats.Controls.Add(lblTitluSapt);

            int ySapt = ySaptLabel + 20;
            for (int i = 0; i < categorii.Length; i++)
            {
                var cat = categorii[i];
                int x = startX + i * (cardW + marginX);
                Panel card = CreeazaCard(
                    cat.Emoji + " " + cat.Nume + " săpt.",
                    "0 " + cat.Unitate,
                    cat.Culoare,
                    new System.Drawing.Point(x, ySapt),
                    new System.Drawing.Size(cardW, cardH),
                    out Label lblVal);

                if (cat.Nume == "Lapte") lblLapteSapt = lblVal;
                if (cat.Nume == "Carne") lblCarneSapt = lblVal;
                if (cat.Nume == "Ouă") lblOuaSapt = lblVal;

                pnlStats.Controls.Add(card);
            }

            // ── Panel jos ──────────────────────────────────────────────
            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 45;
            pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;

            Button btnSterge = new Button();
            btnSterge.Text = "🗑️ Șterge";
            btnSterge.Size = new System.Drawing.Size(120, 30);
            btnSterge.Location = new System.Drawing.Point(350, 8);
            btnSterge.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnSterge.ForeColor = System.Drawing.Color.White;
            btnSterge.FlatStyle = FlatStyle.Flat;
            btnSterge.Click += BtnSterge_Click;

            pnlBottom.Controls.Add(btnSterge);

            // ── DataGridView ───────────────────────────────────────────
            dgvProductie = new DataGridView();
            dgvProductie.Dock = DockStyle.Fill;
            dgvProductie.ReadOnly = true;
            dgvProductie.AllowUserToAddRows = false;
            dgvProductie.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductie.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductie.BackgroundColor = System.Drawing.Color.White;
            dgvProductie.BorderStyle = BorderStyle.None;
            dgvProductie.RowHeadersVisible = false;
            dgvProductie.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvProductie.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvProductie.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            dgvProductie.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 240);
            dgvProductie.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvProductie.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            this.Controls.Add(dgvProductie);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlStats);
            this.Controls.Add(pnlTop);
        }

        // ── Helper: creează un card de statistică ─────────────────────
        private Panel CreeazaCard(string titlu, string valoareImplicita,
            System.Drawing.Color culoare, System.Drawing.Point locatie,
            System.Drawing.Size dimensiune, out Label lblValoare)
        {
            Panel card = new Panel();
            card.Size = dimensiune;
            card.Location = locatie;
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label lblTitlu = new Label();
            lblTitlu.Text = titlu;
            lblTitlu.Dock = DockStyle.Top;
            lblTitlu.Height = 22;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 8);
            lblTitlu.ForeColor = System.Drawing.Color.DimGray;

            lblValoare = new Label();
            lblValoare.Text = valoareImplicita;
            lblValoare.Dock = DockStyle.Fill;
            lblValoare.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblValoare.Font = new System.Drawing.Font("Segoe UI", 13, System.Drawing.FontStyle.Bold);
            lblValoare.ForeColor = culoare;

            card.Controls.Add(lblValoare);
            card.Controls.Add(lblTitlu);

            return card;
        }

        // ── Încarcă date din DB ────────────────────────────────────────
        private void IncarcaProductie()
        {
            if (dgvProductie.Columns.Count > 0)
            {
                dgvProductie.Columns["id"].Visible = false;
                dgvProductie.Columns["animal"].HeaderText = "Animal";
                dgvProductie.Columns["tip_productie"].HeaderText = "Tip producție";
                dgvProductie.Columns["cantitate"].HeaderText = "Cantitate";
                dgvProductie.Columns["unitate_masura"].HeaderText = "Unitate";
                dgvProductie.Columns["data"].HeaderText = "Data";

                // ── Bold pe coloana Tip producție ──
                dgvProductie.Columns["tip_productie"].DefaultCellStyle.Font =
                    new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            }
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // ── Statistici pe tip_productie ──────────────────
                    // Interogare generală: sumă pe tip, azi și săptămâna
                    string sqlStats =
                        @"SELECT
                            tip_productie,
                            COALESCE(SUM(CASE WHEN DATE(data_productie) = CURDATE() THEN cantitate ELSE 0 END), 0) AS azi,
                            COALESCE(SUM(CASE WHEN YEARWEEK(data_productie) = YEARWEEK(NOW()) THEN cantitate ELSE 0 END), 0) AS sapt
                          FROM productie
                          WHERE id_utilizator = @id
                          GROUP BY tip_productie";

                    MySqlCommand cmdStats = new MySqlCommand(sqlStats, conn);
                    cmdStats.Parameters.AddWithValue("@id", userId);

                    using (MySqlDataReader reader = cmdStats.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tip = reader["tip_productie"].ToString().ToLower();
                            double azi = Convert.ToDouble(reader["azi"]);
                            double sapt = Convert.ToDouble(reader["sapt"]);

                            if (tip.Contains("lapte"))
                            {
                                lblLapteAzi.Text = azi + " L";
                                lblLapteSapt.Text = sapt + " L";
                            }
                            else if (tip.Contains("carne"))
                            {
                                lblCarneAzi.Text = azi + " kg";
                                lblCarneSapt.Text = sapt + " kg";
                            }
                            else if (tip.Contains("ou"))
                            {
                                lblOuaAzi.Text = (int)azi + " buc";
                                lblOuaSapt.Text = (int)sapt + " buc";
                            }
                        }
                    }

                    // ── Tabel principal ──────────────────────────────
                    string query =
                        "SELECT p.id, a.nume AS animal, p.tip_productie, " +
                        "p.cantitate, p.unitate_masura, " +
                        "DATE_FORMAT(p.data_productie, '%d.%m.%Y') AS data " +
                        "FROM productie p " +
                        "JOIN animale a ON p.id_animal = a.id " +
                        "WHERE p.id_utilizator = @id2 " +
                        "ORDER BY p.data_productie DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id2", userId);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvProductie.DataSource = dt;

                    if (dgvProductie.Columns.Count > 0)
                    {
                        dgvProductie.Columns["id"].Visible = false;
                        dgvProductie.Columns["animal"].HeaderText = "Animal";
                        dgvProductie.Columns["tip_productie"].HeaderText = "Tip producție";
                        dgvProductie.Columns["cantitate"].HeaderText = "Cantitate";
                        dgvProductie.Columns["unitate_masura"].HeaderText = "Unitate";
                        dgvProductie.Columns["data"].HeaderText = "Data";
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
            MessageBox.Show("Formular adăugare producție — în construcție!",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            IncarcaProductie();
        }

        private void BtnSterge_Click(object sender, EventArgs e)
        {
            if (dgvProductie.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectați o înregistrare pentru ștergere!",
                    "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Ești sigur că vrei să ștergi această înregistrare?",
                "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvProductie.SelectedRows[0].Cells["id"].Value);
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM productie WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Înregistrarea a fost ștearsă!",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IncarcaProductie();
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