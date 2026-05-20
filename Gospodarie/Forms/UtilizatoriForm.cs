using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class UtilizatoriForm : Form
    {
        private int userId;
        private DataGridView dgvUtilizatori;

        public UtilizatoriForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            SetupForm();
            IncarcaUtilizatori();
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
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); // buton
            tlpTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tlpTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            tlpTop.Padding = new Padding(5, 8, 5, 8);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Utilizatori";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.Dock = DockStyle.Fill;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            Button btnAdauga = new Button();
            btnAdauga.Text = "+ Adauga Utilizator";
            btnAdauga.Dock = DockStyle.Fill;
            btnAdauga.BackColor = System.Drawing.Color.White;
            btnAdauga.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdauga.FlatStyle = FlatStyle.Flat;
            btnAdauga.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            btnAdauga.Click += BtnAdauga_Click;

            tlpTop.Controls.Add(lblTitlu, 0, 0);
            tlpTop.Controls.Add(btnAdauga, 1, 0);
            pnlTop.Controls.Add(tlpTop);

            // ── Panel jos ──────────────────────────────────────────────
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

            Button btnEditeaza = new Button();
            btnEditeaza.Text = "Editeaza";
            btnEditeaza.Size = new System.Drawing.Size(120, 30);
            btnEditeaza.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnEditeaza.ForeColor = System.Drawing.Color.White;
            btnEditeaza.FlatStyle = FlatStyle.Flat;
            btnEditeaza.Font = new System.Drawing.Font("Segoe UI", 9);
            btnEditeaza.Click += BtnEditeaza_Click;

            pnlBottom.Controls.Add(btnSterge);
            pnlBottom.Controls.Add(btnEditeaza);
            pnlBottom.Resize += (s, e) =>
            {
                int centerX = pnlBottom.Width / 2;
                btnSterge.Location = new System.Drawing.Point(centerX - 130, 8);
                btnEditeaza.Location = new System.Drawing.Point(centerX + 10, 8);
            };

            // ── DataGridView ───────────────────────────────────────────
            dgvUtilizatori = new DataGridView();
            dgvUtilizatori.Dock = DockStyle.Fill;
            dgvUtilizatori.ReadOnly = true;
            dgvUtilizatori.AllowUserToAddRows = false;
            dgvUtilizatori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtilizatori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUtilizatori.BackgroundColor = System.Drawing.Color.White;
            dgvUtilizatori.BorderStyle = BorderStyle.None;
            dgvUtilizatori.RowHeadersVisible = false;
            dgvUtilizatori.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvUtilizatori.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvUtilizatori.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            dgvUtilizatori.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 248, 240);
            dgvUtilizatori.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            dgvUtilizatori.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;

            this.Controls.Add(dgvUtilizatori);
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlTop);
        }

        private void IncarcaUtilizatori()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query =
                        "SELECT id, nume_complet, username, email, rol, nume_ferma, " +
                        "CASE WHEN activ = 1 THEN 'Activ' ELSE 'Inactiv' END AS status, " +
                        "DATE_FORMAT(data_creare, '%d.%m.%Y') AS data_creare " +
                        "FROM utilizatori ORDER BY data_creare DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvUtilizatori.DataSource = dt;

                    if (dgvUtilizatori.Columns.Count > 0)
                    {
                        dgvUtilizatori.Columns["id"].Visible = false;
                        dgvUtilizatori.Columns["nume_complet"].HeaderText = "Nume complet";
                        dgvUtilizatori.Columns["username"].HeaderText = "Username";
                        dgvUtilizatori.Columns["email"].HeaderText = "Email";
                        dgvUtilizatori.Columns["rol"].HeaderText = "Rol";
                        dgvUtilizatori.Columns["nume_ferma"].HeaderText = "Ferma";
                        dgvUtilizatori.Columns["status"].HeaderText = "Status";
                        dgvUtilizatori.Columns["data_creare"].HeaderText = "Data creare";

                        dgvUtilizatori.Columns["rol"].DefaultCellStyle.Font =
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
                frmAdauga.Text = "Adauga Utilizator";
                frmAdauga.Size = new System.Drawing.Size(400, 420);
                frmAdauga.StartPosition = FormStartPosition.CenterParent;
                frmAdauga.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmAdauga.MaximizeBox = false;

                // Campuri
                int lx = 20, ly = 20, lw = 120, fw = 220, fh = 28, gap = 40;

                Label[] labels = {
                    new Label { Text = "Nume complet:", Location = new System.Drawing.Point(lx, ly),      Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Username:",     Location = new System.Drawing.Point(lx, ly+gap),  Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Email:",        Location = new System.Drawing.Point(lx, ly+gap*2),Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Parola:",       Location = new System.Drawing.Point(lx, ly+gap*3),Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Rol:",          Location = new System.Drawing.Point(lx, ly+gap*4),Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Ferma:",        Location = new System.Drawing.Point(lx, ly+gap*5),Size = new System.Drawing.Size(lw, fh) },
                };

                TextBox txtNume = new TextBox { Location = new System.Drawing.Point(150, ly), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtUsername = new TextBox { Location = new System.Drawing.Point(150, ly + gap), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtEmail = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 2), Size = new System.Drawing.Size(fw, fh) };
                TextBox txtParola = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 3), Size = new System.Drawing.Size(fw, fh), PasswordChar = '*' };
                ComboBox cmbRol = new ComboBox { Location = new System.Drawing.Point(150, ly + gap * 4), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                TextBox txtFerma = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 5), Size = new System.Drawing.Size(fw, fh) };

                cmbRol.Items.AddRange(new object[] { "Administrator", "Ingrijitor", "Veterinar" });
                cmbRol.SelectedIndex = 1;

                Button btnSalveaza = new Button
                {
                    Text = "Salveaza",
                    Location = new System.Drawing.Point(150, ly + gap * 6 + 10),
                    Size = new System.Drawing.Size(100, 32),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(txtNume.Text) ||
                        string.IsNullOrWhiteSpace(txtUsername.Text) ||
                        string.IsNullOrWhiteSpace(txtParola.Text))
                    {
                        MessageBox.Show("Completati toate campurile obligatorii!",
                            "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        using (MySqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "INSERT INTO utilizatori (nume_complet, username, email, parola, rol, nume_ferma) " +
                                "VALUES (@nume, @username, @email, @parola, @rol, @ferma)", conn);
                            cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                            cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@parola", txtParola.Text);
                            cmd.Parameters.AddWithValue("@rol", cmbRol.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@ferma", txtFerma.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Utilizator adaugat cu succes!",
                            "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmAdauga.DialogResult = DialogResult.OK;
                        frmAdauga.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                foreach (Label lbl in labels) frmAdauga.Controls.Add(lbl);
                frmAdauga.Controls.Add(txtNume);
                frmAdauga.Controls.Add(txtUsername);
                frmAdauga.Controls.Add(txtEmail);
                frmAdauga.Controls.Add(txtParola);
                frmAdauga.Controls.Add(cmbRol);
                frmAdauga.Controls.Add(txtFerma);
                frmAdauga.Controls.Add(btnSalveaza);

                if (frmAdauga.ShowDialog() == DialogResult.OK)
                    IncarcaUtilizatori();
            }
        }

        private void BtnEditeaza_Click(object sender, EventArgs e)
        {
            if (dgvUtilizatori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un utilizator pentru editare!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUtilizatori.SelectedRows[0].Cells["id"].Value);
            string numeVechi = dgvUtilizatori.SelectedRows[0].Cells["nume_complet"].Value.ToString();
            string usernameVechi = dgvUtilizatori.SelectedRows[0].Cells["username"].Value.ToString();
            string emailVechi = dgvUtilizatori.SelectedRows[0].Cells["email"].Value.ToString();
            string rolVechi = dgvUtilizatori.SelectedRows[0].Cells["rol"].Value.ToString();
            string fermaVeche = dgvUtilizatori.SelectedRows[0].Cells["nume_ferma"].Value?.ToString() ?? "";

            using (Form frmEdit = new Form())
            {
                frmEdit.Text = "Editeaza Utilizator";
                frmEdit.Size = new System.Drawing.Size(400, 380);
                frmEdit.StartPosition = FormStartPosition.CenterParent;
                frmEdit.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmEdit.MaximizeBox = false;

                int lx = 20, ly = 20, lw = 120, fw = 220, fh = 28, gap = 40;

                TextBox txtNume = new TextBox { Location = new System.Drawing.Point(150, ly), Size = new System.Drawing.Size(fw, fh), Text = numeVechi };
                TextBox txtUsername = new TextBox { Location = new System.Drawing.Point(150, ly + gap), Size = new System.Drawing.Size(fw, fh), Text = usernameVechi };
                TextBox txtEmail = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 2), Size = new System.Drawing.Size(fw, fh), Text = emailVechi };
                ComboBox cmbRol = new ComboBox { Location = new System.Drawing.Point(150, ly + gap * 3), Size = new System.Drawing.Size(fw, fh), DropDownStyle = ComboBoxStyle.DropDownList };
                TextBox txtFerma = new TextBox { Location = new System.Drawing.Point(150, ly + gap * 4), Size = new System.Drawing.Size(fw, fh), Text = fermaVeche };

                cmbRol.Items.AddRange(new object[] { "Administrator", "Ingrijitor", "Veterinar" });
                cmbRol.SelectedItem = rolVechi;

                Label[] labels = {
                    new Label { Text = "Nume complet:", Location = new System.Drawing.Point(lx, ly),       Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Username:",     Location = new System.Drawing.Point(lx, ly+gap),   Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Email:",        Location = new System.Drawing.Point(lx, ly+gap*2), Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Rol:",          Location = new System.Drawing.Point(lx, ly+gap*3), Size = new System.Drawing.Size(lw, fh) },
                    new Label { Text = "Ferma:",        Location = new System.Drawing.Point(lx, ly+gap*4), Size = new System.Drawing.Size(lw, fh) },
                };

                Button btnSalveaza = new Button
                {
                    Text = "Salveaza",
                    Location = new System.Drawing.Point(150, ly + gap * 5 + 10),
                    Size = new System.Drawing.Size(100, 32),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    try
                    {
                        using (MySqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "UPDATE utilizatori SET nume_complet=@nume, username=@username, " +
                                "email=@email, rol=@rol, nume_ferma=@ferma WHERE id=@id", conn);
                            cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                            cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@rol", cmbRol.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@ferma", txtFerma.Text.Trim());
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Utilizator actualizat cu succes!",
                            "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmEdit.DialogResult = DialogResult.OK;
                        frmEdit.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                foreach (Label lbl in labels) frmEdit.Controls.Add(lbl);
                frmEdit.Controls.Add(txtNume);
                frmEdit.Controls.Add(txtUsername);
                frmEdit.Controls.Add(txtEmail);
                frmEdit.Controls.Add(cmbRol);
                frmEdit.Controls.Add(txtFerma);
                frmEdit.Controls.Add(btnSalveaza);

                if (frmEdit.ShowDialog() == DialogResult.OK)
                    IncarcaUtilizatori();
            }
        }

        private void BtnSterge_Click(object sender, EventArgs e)
        {
            if (dgvUtilizatori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectati un utilizator pentru stergere!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nu permite stergerea propriului cont
            int id = Convert.ToInt32(dgvUtilizatori.SelectedRows[0].Cells["id"].Value);
            if (id == userId)
            {
                MessageBox.Show("Nu puteti sterge propriul cont!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Esti sigur ca vrei sa stergi acest utilizator?",
                "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM utilizatori WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Utilizator sters cu succes!",
                        "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    IncarcaUtilizatori();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}