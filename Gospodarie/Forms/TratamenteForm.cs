using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class TratamenteForm : Form
    {
        private string numeFerma;
        private int userId;
        private string rol;
        private DataGridView dgvTratamente;

        // Constructor fara rol
        public TratamenteForm(int userId, string numeFerma)
        {
            InitializeComponent();
            this.userId = userId;
            this.rol = "Administrator";
            this.numeFerma = numeFerma;
            SetupForm();
            IncarcaTratamente();
        }

      

        private void SetupForm()
        {
            // ── Panel sus cu TableLayoutPanel ─────────────────────────
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            TableLayoutPanel tlpTop = new TableLayoutPanel();
            tlpTop.Dock = DockStyle.Fill;
            tlpTop.ColumnCount = 2;
            tlpTop.RowCount = 1;
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // titlu
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170)); // buton
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlpTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            tlpTop.Padding = new Padding(5, 8, 5, 8);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Tratamente";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.Dock = DockStyle.Fill;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            Button btnAdauga = new Button();
            btnAdauga.Text = "+ Adauga Tratament";
            btnAdauga.Dock = DockStyle.Fill;
            btnAdauga.BackColor = System.Drawing.Color.White;
            btnAdauga.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            btnAdauga.Click += BtnAdauga_Click;

            if (rol == "Ingrijitor")
                btnAdauga.Visible = false;

            tlpTop.Controls.Add(lblTitlu, 0, 0);
            tlpTop.Controls.Add(btnAdauga, 1, 0);
            pnlTop.Controls.Add(tlpTop);

            // ── Panel jos ──────────────────────────────────────────────
            Panel pnlBottom = new Panel();
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 45;
            pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;

            Button btnEditeaza = new Button();
            btnEditeaza.Text = "Editeaza";
            btnEditeaza.Size = new System.Drawing.Size(120, 30);
            btnEditeaza.BackColor = System.Drawing.Color.Orange;
            btnEditeaza.ForeColor = System.Drawing.Color.White;
            btnEditeaza.FlatStyle = FlatStyle.Flat;
            btnEditeaza.Font = new System.Drawing.Font("Segoe UI", 9);
            btnEditeaza.Click += BtnEditeaza_Click;

            Button btnSterge = new Button();
            btnSterge.Text = "Sterge";
            btnSterge.Size = new System.Drawing.Size(120, 30);
            btnSterge.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnSterge.ForeColor = System.Drawing.Color.White;
            btnSterge.FlatStyle = FlatStyle.Flat;
            btnSterge.Font = new System.Drawing.Font("Segoe UI", 9);
            btnSterge.Click += BtnSterge_Click;

            if (rol == "Ingrijitor")
            {
                btnEditeaza.Visible = false;
                btnSterge.Visible = false;
            }

            // Pozitionare centru la resize
            pnlBottom.Controls.Add(btnEditeaza);
            pnlBottom.Controls.Add(btnSterge);
            pnlBottom.Resize += (s, e) =>
            {
                int centerX = pnlBottom.Width / 2;
                btnEditeaza.Location = new System.Drawing.Point(centerX - 130, 8);
                btnSterge.Location = new System.Drawing.Point(centerX + 10, 8);
            };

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
            string query;
            MySqlCommand cmd;

            if (!string.IsNullOrEmpty(numeFerma))
            {
                query = "SELECT t.id, a.nume as animal, t.denumire_tratament, " +
                        "t.medicament, t.doza, " +
                        "DATE_FORMAT(t.data_start, '%d.%m.%Y') as data_start, " +
                        "DATE_FORMAT(t.data_sfarsit, '%d.%m.%Y') as data_sfarsit, " +
                        "t.status FROM tratamente t " +
                        "JOIN animale a ON t.id_animal = a.id " +
                        "JOIN utilizatori u ON t.id_utilizator = u.id " +
                        "WHERE u.nume_ferma = @numeFerma " +
                        "ORDER BY t.data_start DESC";
                cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@numeFerma", numeFerma);
            }
            else
            {
                query = "SELECT t.id, a.nume as animal, t.denumire_tratament, " +
                        "t.medicament, t.doza, " +
                        "DATE_FORMAT(t.data_start, '%d.%m.%Y') as data_start, " +
                        "DATE_FORMAT(t.data_sfarsit, '%d.%m.%Y') as data_sfarsit, " +
                        "t.status FROM tratamente t " +
                        "JOIN animale a ON t.id_animal = a.id " +
                        "WHERE t.id_utilizator = @id " +
                        "ORDER BY t.data_start DESC";
                cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userId);
            }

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
            using (Form frmAdauga = new Form())
            {
                frmAdauga.Text = "Adauga Tratament";
                frmAdauga.Size = new System.Drawing.Size(420, 460);
                frmAdauga.StartPosition = FormStartPosition.CenterParent;
                frmAdauga.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmAdauga.MaximizeBox = false;
                frmAdauga.BackColor = System.Drawing.Color.White;

                int lx = 20, ly = 20, lw = 130, fw = 220, fh = 28, gap = 42;

                // ── Labels ────────────────────────────────────────────
                Label lblAnimal = new Label { Text = "Animal:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblDenumire = new Label { Text = "Tratament:", Location = new System.Drawing.Point(lx, ly + gap), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblMed = new Label { Text = "Medicament:", Location = new System.Drawing.Point(lx, ly + gap * 2), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblDoza = new Label { Text = "Doza:", Location = new System.Drawing.Point(lx, ly + gap * 3), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblStart = new Label { Text = "Data inceput:", Location = new System.Drawing.Point(lx, ly + gap * 4), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblSfarsit = new Label { Text = "Data sfarsit:", Location = new System.Drawing.Point(lx, ly + gap * 5), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblStatus = new Label { Text = "Status:", Location = new System.Drawing.Point(lx, ly + gap * 6), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblObs = new Label { Text = "Observatii:", Location = new System.Drawing.Point(lx, ly + gap * 7), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

                // ── Controale ─────────────────────────────────────────
                ComboBox cmbAnimal = new ComboBox { Location = new System.Drawing.Point(160, ly), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                TextBox txtDenumire = new TextBox { Location = new System.Drawing.Point(160, ly + gap), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtMed = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 2), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtDoza = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 3), Size = new System.Drawing.Size(fw, fh) };

                DateTimePicker dtpStart = new DateTimePicker { Location = new System.Drawing.Point(160, ly + gap * 4), Size = new System.Drawing.Size(fw, fh), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
                DateTimePicker dtpSfarsit = new DateTimePicker { Location = new System.Drawing.Point(160, ly + gap * 5), Size = new System.Drawing.Size(fw, fh), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(7) };

                ComboBox cmbStatus = new ComboBox { Location = new System.Drawing.Point(160, ly + gap * 6), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                cmbStatus.Items.AddRange(new object[] { "Activ", "Programat", "Finalizat" });
                cmbStatus.SelectedIndex = 0;

                TextBox txtObs = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 7), Size = new System.Drawing.Size(fw, fh) };

                // ── Incarca animale din DB ─────────────────────────────
                try
                {
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmdAnimale = new MySqlCommand(
                            "SELECT id, nume, specie FROM animale WHERE id_utilizator = @id ORDER BY nume", conn);
                        cmdAnimale.Parameters.AddWithValue("@id", userId);
                        MySqlDataReader reader = cmdAnimale.ExecuteReader();
                        while (reader.Read())
                        {
                            cmbAnimal.Items.Add(new
                            {
                                Id = reader.GetInt32("id"),
                                Display = reader.GetString("nume") + " (" + reader.GetString("specie") + ")"
                            });
                        }
                        reader.Close();
                        cmbAnimal.DisplayMember = "Display";
                        cmbAnimal.ValueMember = "Id";
                        if (cmbAnimal.Items.Count > 0) cmbAnimal.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare la incarcarea animalelor: " + ex.Message,
                        "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // ── Buton Salveaza ─────────────────────────────────────
                Button btnSalveaza = new Button
                {
                    Text = "Salveaza",
                    Location = new System.Drawing.Point(160, ly + gap * 8 + 5),
                    Size = new System.Drawing.Size(110, 32),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    if (cmbAnimal.SelectedItem == null)
                    {
                        MessageBox.Show("Selectati un animal!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txtDenumire.Text))
                    {
                        MessageBox.Show("Introduceti denumirea tratamentului!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        dynamic animalSelectat = cmbAnimal.SelectedItem;
                        int animalId = animalSelectat.Id;

                        using (MySqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "INSERT INTO tratamente (id_animal, denumire_tratament, medicament, doza, " +
                                "data_start, data_sfarsit, status, observatii, id_utilizator) " +
                                "VALUES (@animal, @denumire, @med, @doza, @start, @sfarsit, @status, @obs, @userId)", conn);
                            cmd.Parameters.AddWithValue("@animal", animalId);
                            cmd.Parameters.AddWithValue("@denumire", txtDenumire.Text.Trim());
                            cmd.Parameters.AddWithValue("@med", txtMed.Text.Trim());
                            cmd.Parameters.AddWithValue("@doza", txtDoza.Text.Trim());
                            cmd.Parameters.AddWithValue("@start", dtpStart.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@sfarsit", dtpSfarsit.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@obs", txtObs.Text.Trim());
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Tratamentul a fost salvat cu succes!",
                            "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmAdauga.DialogResult = DialogResult.OK;
                        frmAdauga.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                frmAdauga.Controls.AddRange(new Control[]
                {
            lblAnimal, lblDenumire, lblMed, lblDoza, lblStart, lblSfarsit, lblStatus, lblObs,
            cmbAnimal, txtDenumire, txtMed, txtDoza, dtpStart, dtpSfarsit, cmbStatus, txtObs,
            btnSalveaza
                });

                if (frmAdauga.ShowDialog() == DialogResult.OK)
                    IncarcaTratamente();
            }
        }

        private void BtnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvTratamente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un tratament pentru editare!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvTratamente.SelectedRows[0].Cells["id"].Value);

            // Citeste datele curente din DB
            string denumire = "", medicament = "", doza = "", status = "", observatii = "";
            int animalId = 0;
            DateTime dataStart = DateTime.Today, dataSfarsit = DateTime.Today;

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT * FROM tratamente WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        animalId = reader.GetInt32("id_animal");
                        denumire = reader["denumire_tratament"].ToString();
                        medicament = reader["medicament"].ToString();
                        doza = reader["doza"].ToString();
                        dataStart = reader.GetDateTime("data_start");
                        dataSfarsit = reader["data_sfarsit"] == DBNull.Value ? DateTime.Today : reader.GetDateTime("data_sfarsit");
                        status = reader["status"].ToString();
                        observatii = reader["observatii"].ToString();
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (Form frmEdit = new Form())
            {
                frmEdit.Text = "Editeaza Tratament";
                frmEdit.Size = new System.Drawing.Size(420, 460);
                frmEdit.StartPosition = FormStartPosition.CenterParent;
                frmEdit.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmEdit.MaximizeBox = false;
                frmEdit.BackColor = System.Drawing.Color.White;

                int lx = 20, ly = 20, lw = 130, fw = 220, fh = 28, gap = 42;

                Label lblAnimal = new Label { Text = "Animal:", Location = new System.Drawing.Point(lx, ly), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblDenumire = new Label { Text = "Tratament:", Location = new System.Drawing.Point(lx, ly + gap), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblMed = new Label { Text = "Medicament:", Location = new System.Drawing.Point(lx, ly + gap * 2), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblDoza = new Label { Text = "Doza:", Location = new System.Drawing.Point(lx, ly + gap * 3), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblStart = new Label { Text = "Data inceput:", Location = new System.Drawing.Point(lx, ly + gap * 4), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblSfarsit = new Label { Text = "Data sfarsit:", Location = new System.Drawing.Point(lx, ly + gap * 5), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblStatus = new Label { Text = "Status:", Location = new System.Drawing.Point(lx, ly + gap * 6), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                Label lblObs = new Label { Text = "Observatii:", Location = new System.Drawing.Point(lx, ly + gap * 7), Size = new System.Drawing.Size(lw, fh), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

                ComboBox cmbAnimal = new ComboBox { Location = new System.Drawing.Point(160, ly), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                TextBox txtDenumire = new TextBox { Location = new System.Drawing.Point(160, ly + gap), Size = new System.Drawing.Size(fw, fh), Text = denumire };
                TextBox txtMed = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 2), Size = new System.Drawing.Size(fw, fh), Text = medicament };
                TextBox txtDoza = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 3), Size = new System.Drawing.Size(fw, fh), Text = doza };
                DateTimePicker dtpStart = new DateTimePicker { Location = new System.Drawing.Point(160, ly + gap * 4), Size = new System.Drawing.Size(fw, fh), Format = DateTimePickerFormat.Short, Value = dataStart };
                DateTimePicker dtpSfarsit = new DateTimePicker { Location = new System.Drawing.Point(160, ly + gap * 5), Size = new System.Drawing.Size(fw, fh), Format = DateTimePickerFormat.Short, Value = dataSfarsit };
                ComboBox cmbStatus = new ComboBox { Location = new System.Drawing.Point(160, ly + gap * 6), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                TextBox txtObs = new TextBox { Location = new System.Drawing.Point(160, ly + gap * 7), Size = new System.Drawing.Size(fw, fh), Text = observatii };

                cmbStatus.Items.AddRange(new object[] { "Activ", "Programat", "Finalizat" });
                cmbStatus.SelectedItem = status;
                if (cmbStatus.SelectedIndex < 0) cmbStatus.SelectedIndex = 0;

                // Incarca animale
                try
                {
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmdAnimale = new MySqlCommand(
                            "SELECT id, nume, specie FROM animale WHERE id_utilizator = @id ORDER BY nume", conn);
                        cmdAnimale.Parameters.AddWithValue("@id", userId);
                        MySqlDataReader reader = cmdAnimale.ExecuteReader();
                        while (reader.Read())
                        {
                            cmbAnimal.Items.Add(new
                            {
                                Id = reader.GetInt32("id"),
                                Display = reader.GetString("nume") + " (" + reader.GetString("specie") + ")"
                            });
                        }
                        reader.Close();
                        cmbAnimal.DisplayMember = "Display";
                        cmbAnimal.ValueMember = "Id";

                        // Selecteaza animalul curent
                        foreach (var item in cmbAnimal.Items)
                        {
                            dynamic d = item;
                            if (d.Id == animalId) { cmbAnimal.SelectedItem = item; break; }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                Button btnSalveaza = new Button
                {
                    Text = "Salveaza",
                    Location = new System.Drawing.Point(160, ly + gap * 8 + 5),
                    Size = new System.Drawing.Size(110, 32),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(txtDenumire.Text))
                    {
                        MessageBox.Show("Introduceti denumirea tratamentului!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        dynamic animalSelectat = cmbAnimal.SelectedItem;
                        int animalIdNou = animalSelectat.Id;

                        using (MySqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "UPDATE tratamente SET id_animal=@animal, denumire_tratament=@denumire, " +
                                "medicament=@med, doza=@doza, data_start=@start, data_sfarsit=@sfarsit, " +
                                "status=@status, observatii=@obs WHERE id=@id", conn);
                            cmd.Parameters.AddWithValue("@animal", animalIdNou);
                            cmd.Parameters.AddWithValue("@denumire", txtDenumire.Text.Trim());
                            cmd.Parameters.AddWithValue("@med", txtMed.Text.Trim());
                            cmd.Parameters.AddWithValue("@doza", txtDoza.Text.Trim());
                            cmd.Parameters.AddWithValue("@start", dtpStart.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@sfarsit", dtpSfarsit.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@obs", txtObs.Text.Trim());
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Tratamentul a fost actualizat cu succes!",
                            "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmEdit.DialogResult = DialogResult.OK;
                        frmEdit.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                frmEdit.Controls.AddRange(new Control[]
                {
            lblAnimal, lblDenumire, lblMed, lblDoza, lblStart, lblSfarsit, lblStatus, lblObs,
            cmbAnimal, txtDenumire, txtMed, txtDoza, dtpStart, dtpSfarsit, cmbStatus, txtObs,
            btnSalveaza
                });

                if (frmEdit.ShowDialog() == DialogResult.OK)
                    IncarcaTratamente();
            }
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