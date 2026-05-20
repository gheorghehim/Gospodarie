using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class ProductieForm : Form
    {
        private int userId;
        private string numeFerma;
        private DataGridView dgvProductie;
        private Label lblLapteAzi, lblCarneAzi, lblOuaAzi;
        private Label lblLapteSapt, lblCarneSapt, lblOuaSapt;

        public ProductieForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            this.numeFerma = "";
            SetupForm();
            IncarcaProductie();
        }

        public ProductieForm(int userId, string numeFerma)
        {
            InitializeComponent();
            this.userId = userId;
            this.numeFerma = numeFerma;
            SetupForm();
            IncarcaProductie();
        }

        private void SetupForm()
        {
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            TableLayoutPanel tlpTop = new TableLayoutPanel();
            tlpTop.Dock = DockStyle.Fill;
            tlpTop.ColumnCount = 2;
            tlpTop.RowCount = 1;
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlpTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            tlpTop.Padding = new Padding(5, 8, 5, 8);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Productie";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.Dock = DockStyle.Fill;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            Button btnAdauga = new Button();
            btnAdauga.Text = "+ Inregistreaza Productie";
            btnAdauga.Dock = DockStyle.Fill;
            btnAdauga.BackColor = System.Drawing.Color.White;
            btnAdauga.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            btnAdauga.Click += BtnAdauga_Click;

            tlpTop.Controls.Add(lblTitlu, 0, 0);
            tlpTop.Controls.Add(btnAdauga, 1, 0);
            pnlTop.Controls.Add(tlpTop);

            Panel pnlStats = new Panel();
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Height = 230;
            pnlStats.BackColor = System.Drawing.Color.WhiteSmoke;

            var categorii = new[]
            {
                new { Nume = "Lapte", Unitate = "L",   Culoare = System.Drawing.Color.FromArgb(0, 120, 215) },
                new { Nume = "Carne", Unitate = "kg",  Culoare = System.Drawing.Color.FromArgb(180, 60, 60) },
                new { Nume = "Oua",   Unitate = "buc", Culoare = System.Drawing.Color.FromArgb(200, 140, 0) },
            };

            int cardW = 160, cardH = 70, marginX = 15;
            int yAzi = 25, ySaptLabel = 25 + 70 + 8, ySapt = 25 + 70 + 8 + 20;

            Label lblTitluAzi = new Label();
            lblTitluAzi.Text = "AZI";
            lblTitluAzi.Size = new System.Drawing.Size(3 * cardW + 2 * marginX, 18);
            lblTitluAzi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitluAzi.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblTitluAzi.ForeColor = System.Drawing.Color.Gray;
            pnlStats.Controls.Add(lblTitluAzi);

            Label lblTitluSapt = new Label();
            lblTitluSapt.Text = "ACEASTA SAPTAMANA";
            lblTitluSapt.Size = new System.Drawing.Size(3 * cardW + 2 * marginX, 18);
            lblTitluSapt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitluSapt.Font = new System.Drawing.Font("Segoe UI", 8, System.Drawing.FontStyle.Bold);
            lblTitluSapt.ForeColor = System.Drawing.Color.Gray;
            pnlStats.Controls.Add(lblTitluSapt);

            for (int i = 0; i < categorii.Length; i++)
            {
                var cat = categorii[i];
                Panel card = CreeazaCard(
                    cat.Nume + " azi", "0 " + cat.Unitate, cat.Culoare,
                    System.Drawing.Point.Empty,
                    new System.Drawing.Size(cardW, cardH),
                    out Label lblVal);

                if (cat.Nume == "Lapte") lblLapteAzi = lblVal;
                if (cat.Nume == "Carne") lblCarneAzi = lblVal;
                if (cat.Nume == "Oua") lblOuaAzi = lblVal;

                card.Tag = "0," + i;
                pnlStats.Controls.Add(card);
            }

            for (int i = 0; i < categorii.Length; i++)
            {
                var cat = categorii[i];
                Panel card = CreeazaCard(
                    cat.Nume + " sapt.", "0 " + cat.Unitate, cat.Culoare,
                    System.Drawing.Point.Empty,
                    new System.Drawing.Size(cardW, cardH),
                    out Label lblVal);

                if (cat.Nume == "Lapte") lblLapteSapt = lblVal;
                if (cat.Nume == "Carne") lblCarneSapt = lblVal;
                if (cat.Nume == "Oua") lblOuaSapt = lblVal;

                card.Tag = "1," + i;
                pnlStats.Controls.Add(card);
            }

            pnlStats.Resize += (s, e) =>
            {
                int totalW = 3 * cardW + 2 * marginX;
                int startX = (pnlStats.Width - totalW) / 2;
                if (startX < 10) startX = 10;

                lblTitluAzi.Location = new System.Drawing.Point(startX, 5);
                lblTitluSapt.Location = new System.Drawing.Point(startX, ySaptLabel);

                foreach (Control c in pnlStats.Controls)
                {
                    if (c is Panel card && card.Tag is string tag && tag.Contains(","))
                    {
                        string[] parts = tag.Split(',');
                        int rand = int.Parse(parts[0]);
                        int index = int.Parse(parts[1]);
                        int x = startX + index * (cardW + marginX);
                        int y = rand == 0 ? yAzi : ySapt;
                        card.Location = new System.Drawing.Point(x, y);
                    }
                }
            };

            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 45;
            pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;

            Button btnSterge = new Button();
            btnSterge.Text = "Sterge";
            btnSterge.Size = new System.Drawing.Size(120, 30);
            btnSterge.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnSterge.ForeColor = System.Drawing.Color.White;
            btnSterge.FlatStyle = FlatStyle.Flat;
            btnSterge.Font = new System.Drawing.Font("Segoe UI", 9);
            btnSterge.Click += BtnSterge_Click;

            pnlBottom.Controls.Add(btnSterge);
            pnlBottom.Resize += (s, e) =>
            {
                btnSterge.Location = new System.Drawing.Point(pnlBottom.Width / 2 - 60, 8);
            };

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

            this.Shown += (s, e) =>
            {
                int totalW = 3 * cardW + 2 * marginX;
                int startX = (pnlStats.Width - totalW) / 2;
                if (startX < 10) startX = 10;

                lblTitluAzi.Location = new System.Drawing.Point(startX, 5);
                lblTitluSapt.Location = new System.Drawing.Point(startX, ySaptLabel);

                foreach (Control c in pnlStats.Controls)
                {
                    if (c is Panel card && card.Tag is string tag && tag.Contains(","))
                    {
                        string[] parts = tag.Split(',');
                        int rand = int.Parse(parts[0]);
                        int index = int.Parse(parts[1]);
                        int x = startX + index * (cardW + marginX);
                        int y = rand == 0 ? yAzi : ySapt;
                        card.Location = new System.Drawing.Point(x, y);
                    }
                }
            };
        }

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

        private void IncarcaProductie()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string sqlStats;
                    MySqlCommand cmdStats;

                    if (!string.IsNullOrEmpty(numeFerma))
                    {
                        sqlStats =
                            @"SELECT p.tip_productie,
                              COALESCE(SUM(CASE WHEN DATE(p.data_productie) = CURDATE() THEN p.cantitate ELSE 0 END), 0) AS azi,
                              COALESCE(SUM(CASE WHEN YEARWEEK(p.data_productie) = YEARWEEK(NOW()) THEN p.cantitate ELSE 0 END), 0) AS sapt
                              FROM productie p
                              JOIN utilizatori u ON p.id_utilizator = u.id
                              WHERE u.nume_ferma = @numeFerma
                              GROUP BY p.tip_productie";
                        cmdStats = new MySqlCommand(sqlStats, conn);
                        cmdStats.Parameters.AddWithValue("@numeFerma", numeFerma);
                    }
                    else
                    {
                        sqlStats =
                            @"SELECT tip_productie,
                              COALESCE(SUM(CASE WHEN DATE(data_productie) = CURDATE() THEN cantitate ELSE 0 END), 0) AS azi,
                              COALESCE(SUM(CASE WHEN YEARWEEK(data_productie) = YEARWEEK(NOW()) THEN cantitate ELSE 0 END), 0) AS sapt
                              FROM productie
                              WHERE id_utilizator = @id
                              GROUP BY tip_productie";
                        cmdStats = new MySqlCommand(sqlStats, conn);
                        cmdStats.Parameters.AddWithValue("@id", userId);
                    }

                    using (MySqlDataReader reader = cmdStats.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tip = reader["tip_productie"].ToString().ToLower();
                            double azi = Convert.ToDouble(reader["azi"]);
                            double sapt = Convert.ToDouble(reader["sapt"]);

                            if (tip == "lapte") { lblLapteAzi.Text = azi + " L"; lblLapteSapt.Text = sapt + " L"; }
                            else if (tip == "carne") { lblCarneAzi.Text = azi + " kg"; lblCarneSapt.Text = sapt + " kg"; }
                            else if (tip == "oua") { lblOuaAzi.Text = (int)azi + " buc"; lblOuaSapt.Text = (int)sapt + " buc"; }
                        }
                    }

                    string query;
                    MySqlCommand cmd;

                    if (!string.IsNullOrEmpty(numeFerma))
                    {
                        query =
                            "SELECT p.id, a.nume AS animal, p.tip_productie, " +
                            "p.cantitate, p.unitate_masura, " +
                            "DATE_FORMAT(p.data_productie, '%d.%m.%Y') AS data " +
                            "FROM productie p " +
                            "JOIN animale a ON p.id_animal = a.id " +
                            "JOIN utilizatori u ON p.id_utilizator = u.id " +
                            "WHERE u.nume_ferma = @numeFerma2 " +
                            "ORDER BY p.data_productie DESC";
                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@numeFerma2", numeFerma);
                    }
                    else
                    {
                        query =
                            "SELECT p.id, a.nume AS animal, p.tip_productie, " +
                            "p.cantitate, p.unitate_masura, " +
                            "DATE_FORMAT(p.data_productie, '%d.%m.%Y') AS data " +
                            "FROM productie p " +
                            "JOIN animale a ON p.id_animal = a.id " +
                            "WHERE p.id_utilizator = @id2 " +
                            "ORDER BY p.data_productie DESC";
                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id2", userId);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvProductie.DataSource = dt;

                    if (dgvProductie.Columns.Count > 0)
                    {
                        dgvProductie.Columns["id"].Visible = false;
                        dgvProductie.Columns["animal"].HeaderText = "Animal";
                        dgvProductie.Columns["tip_productie"].HeaderText = "Tip productie";
                        dgvProductie.Columns["cantitate"].HeaderText = "Cantitate";
                        dgvProductie.Columns["unitate_masura"].HeaderText = "Unitate";
                        dgvProductie.Columns["data"].HeaderText = "Data";
                        dgvProductie.Columns["tip_productie"].DefaultCellStyle.Font =
                            new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdauga_Click(object sender, EventArgs e)
        {
            using (Form frmAdauga = new Form())
            {
                frmAdauga.Text = "Inregistreaza Productie";
                frmAdauga.Size = new System.Drawing.Size(420, 380);
                frmAdauga.StartPosition = FormStartPosition.CenterParent;
                frmAdauga.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmAdauga.MaximizeBox = false;
                frmAdauga.BackColor = System.Drawing.Color.White;

                int lx = 20, ly = 20, lw = 120, fw = 230, fh = 28, gap = 42;

                Label lblAnimal = new Label { Text = "Animal:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblTip = new Label { Text = "Tip productie:", Location = new System.Drawing.Point(lx, ly + gap), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblCant = new Label { Text = "Cantitate:", Location = new System.Drawing.Point(lx, ly + gap * 2), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblUnitate = new Label { Text = "Unitate:", Location = new System.Drawing.Point(lx, ly + gap * 3), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblData = new Label { Text = "Data:", Location = new System.Drawing.Point(lx, ly + gap * 4), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblObs = new Label { Text = "Observatii:", Location = new System.Drawing.Point(lx, ly + gap * 5), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

                ComboBox cmbAnimal = new ComboBox { Location = new System.Drawing.Point(150, ly), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                ComboBox cmbTip = new ComboBox { Location = new System.Drawing.Point(150, ly + gap), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbTip.Items.AddRange(new object[] { "Lapte", "Carne", "Oua" });
                cmbTip.SelectedIndex = 0;

                TextBox txtCantitate = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 2), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtUnitate = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 3), Size = new System.Drawing.Size(fw, fh), Text = "litri", ReadOnly = true, BackColor = System.Drawing.Color.FromArgb(240, 240, 240) };
                DateTimePicker dtpData = new DateTimePicker { Location = new System.Drawing.Point(150, ly + gap * 4), Size = new System.Drawing.Size(fw, fh), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
                TextBox txtObs = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 5), Size = new System.Drawing.Size(fw, fh) };

                cmbTip.SelectedIndexChanged += (s, ev) =>
                {
                    switch (cmbTip.SelectedItem.ToString())
                    {
                        case "Lapte": txtUnitate.Text = "litri"; break;
                        case "Carne": txtUnitate.Text = "kg"; break;
                        case "Oua": txtUnitate.Text = "bucati"; break;
                    }
                };

                // Incarca animale din ferma
                try
                {
                    using (MySqlConnection conn2 = DatabaseConnection.GetConnection())
                    {
                        conn2.Open();
                        MySqlCommand cmdAnimale;

                        if (!string.IsNullOrEmpty(numeFerma))
                        {
                            cmdAnimale = new MySqlCommand(
                                "SELECT a.id, a.nume, a.specie FROM animale a " +
                                "JOIN utilizatori u ON a.id_utilizator = u.id " +
                                "WHERE u.nume_ferma = @numeFerma ORDER BY a.nume", conn2);
                            cmdAnimale.Parameters.AddWithValue("@numeFerma", numeFerma);
                        }
                        else
                        {
                            cmdAnimale = new MySqlCommand(
                                "SELECT id, nume, specie FROM animale WHERE id_utilizator = @id ORDER BY nume", conn2);
                            cmdAnimale.Parameters.AddWithValue("@id", userId);
                        }

                        MySqlDataReader reader = cmdAnimale.ExecuteReader();
                        while (reader.Read())
                            cmbAnimal.Items.Add(new { Id = reader.GetInt32("id"), Display = reader.GetString("nume") + " (" + reader.GetString("specie") + ")" });
                        reader.Close();
                        cmbAnimal.DisplayMember = "Display";
                        cmbAnimal.ValueMember = "Id";
                        if (cmbAnimal.Items.Count > 0) cmbAnimal.SelectedIndex = 0;
                    }
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }

                Button btnSalveaza = new Button
                {
                    Text = "Salveaza",
                    Location = new System.Drawing.Point(150, ly + gap * 6 + 10),
                    Size = new System.Drawing.Size(110, 32),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    if (cmbAnimal.SelectedItem == null) { MessageBox.Show("Selectati un animal!"); return; }
                    if (string.IsNullOrWhiteSpace(txtCantitate.Text)) { MessageBox.Show("Introduceti cantitatea!"); return; }
                    if (!double.TryParse(txtCantitate.Text.Replace(",", "."),
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double cantitate) || cantitate <= 0)
                    { MessageBox.Show("Cantitatea trebuie sa fie un numar pozitiv!"); return; }

                    try
                    {
                        dynamic animalSelectat = cmbAnimal.SelectedItem;
                        using (MySqlConnection conn3 = DatabaseConnection.GetConnection())
                        {
                            conn3.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "INSERT INTO productie (id_animal, tip_productie, cantitate, data_productie, observatii, id_utilizator) " +
                                "VALUES (@animal, @tip, @cantitate, @data, @obs, @userId)", conn3);
                            cmd.Parameters.AddWithValue("@animal", animalSelectat.Id);
                            cmd.Parameters.AddWithValue("@tip", cmbTip.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@cantitate", cantitate);
                            cmd.Parameters.AddWithValue("@data", dtpData.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@obs", txtObs.Text.Trim());
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Productia a fost inregistrata cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmAdauga.DialogResult = DialogResult.OK;
                        frmAdauga.Close();
                    }
                    catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
                };

                frmAdauga.Controls.AddRange(new Control[] { lblAnimal, lblTip, lblCant, lblUnitate, lblData, lblObs, cmbAnimal, cmbTip, txtCantitate, txtUnitate, dtpData, txtObs, btnSalveaza });
                if (frmAdauga.ShowDialog() == DialogResult.OK) IncarcaProductie();
            }
        }

        private void BtnSterge_Click(object sender, EventArgs e)
        {
            if (dgvProductie.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati o inregistrare pentru stergere!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Esti sigur ca vrei sa stergi aceasta inregistrare?", "Confirmare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(dgvProductie.SelectedRows[0].Cells["id"].Value);
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        new MySqlCommand("DELETE FROM productie WHERE id = @id", conn)
                        { Parameters = { new MySqlParameter("@id", id) } }
                            .ExecuteNonQuery();
                    }
                    MessageBox.Show("Inregistrarea a fost stearsa!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IncarcaProductie();
                }
                catch (Exception ex) { MessageBox.Show("Eroare: " + ex.Message); }
            }
        }
    }
}