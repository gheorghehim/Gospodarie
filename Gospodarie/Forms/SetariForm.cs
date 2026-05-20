using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gospodarie
{
    public partial class SetariForm : Form
    {
        private int userId;

        public SetariForm(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            SetupForm();
            IncarcaSetari();
        }

        private TextBox txtNumeFerma;
        private TextBox txtParolaNoua;
        private TextBox txtConfirmaParola;
        private TextBox txtParolaVeche;

        private void SetupForm()
        {
            // ── Panel sus ──────────────────────────────────────────────
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Setari";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            lblTitlu.Dock = DockStyle.Fill;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            pnlTop.Controls.Add(lblTitlu);

            // ── Panel continut ─────────────────────────────────────────
            Panel pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.BackColor = System.Drawing.Color.WhiteSmoke;
            pnlContent.AutoScroll = true;

            // ── Card Ferma ─────────────────────────────────────────────
            Panel cardFerma = new Panel();
            cardFerma.Size = new System.Drawing.Size(450, 120);
            cardFerma.BackColor = System.Drawing.Color.White;
            cardFerma.BorderStyle = BorderStyle.FixedSingle;

            Label lblCardFerma = new Label();
            lblCardFerma.Text = "Informatii Ferma";
            lblCardFerma.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            lblCardFerma.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            lblCardFerma.Location = new System.Drawing.Point(10, 10);
            lblCardFerma.AutoSize = true;

            Label lblNumeFerma = new Label();
            lblNumeFerma.Text = "Nume ferma:";
            lblNumeFerma.Location = new System.Drawing.Point(10, 50);
            lblNumeFerma.Size = new System.Drawing.Size(100, 25);
            lblNumeFerma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            txtNumeFerma = new TextBox();
            txtNumeFerma.Location = new System.Drawing.Point(120, 50);
            txtNumeFerma.Size = new System.Drawing.Size(280, 25);

            Button btnSalvezaFerma = new Button();
            btnSalvezaFerma.Text = "Salveaza";
            btnSalvezaFerma.Location = new System.Drawing.Point(120, 83);
            btnSalvezaFerma.Size = new System.Drawing.Size(100, 28);
            btnSalvezaFerma.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnSalvezaFerma.ForeColor = System.Drawing.Color.White;
            btnSalvezaFerma.FlatStyle = FlatStyle.Flat;
            btnSalvezaFerma.Click += BtnSalveazaFerma_Click;

            cardFerma.Controls.Add(lblCardFerma);
            cardFerma.Controls.Add(lblNumeFerma);
            cardFerma.Controls.Add(txtNumeFerma);
            cardFerma.Controls.Add(btnSalvezaFerma);

            // ── Card Parola ────────────────────────────────────────────
            Panel cardParola = new Panel();
            cardParola.Size = new System.Drawing.Size(450, 210);
            cardParola.BackColor = System.Drawing.Color.White;
            cardParola.BorderStyle = BorderStyle.FixedSingle;

            Label lblCardParola = new Label();
            lblCardParola.Text = "Schimba Parola";
            lblCardParola.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            lblCardParola.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            lblCardParola.Location = new System.Drawing.Point(10, 10);
            lblCardParola.AutoSize = true;

            Label lblVeche = new Label { Text = "Parola actuala:", Location = new System.Drawing.Point(10, 50), Size = new System.Drawing.Size(110, 25), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            Label lblNoua = new Label { Text = "Parola noua:", Location = new System.Drawing.Point(10, 85), Size = new System.Drawing.Size(110, 25), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            Label lblConfirma = new Label { Text = "Confirma parola:", Location = new System.Drawing.Point(10, 120), Size = new System.Drawing.Size(110, 25), TextAlign = System.Drawing.ContentAlignment.MiddleLeft };

            txtParolaVeche = new TextBox { Location = new System.Drawing.Point(130, 50), Size = new System.Drawing.Size(280, 25), PasswordChar = '*' };
            txtParolaNoua = new TextBox { Location = new System.Drawing.Point(130, 85), Size = new System.Drawing.Size(280, 25), PasswordChar = '*' };
            txtConfirmaParola = new TextBox { Location = new System.Drawing.Point(130, 120), Size = new System.Drawing.Size(280, 25), PasswordChar = '*' };

            Button btnSchimbaParola = new Button();
            btnSchimbaParola.Text = "Schimba parola";
            btnSchimbaParola.Location = new System.Drawing.Point(130, 160);
            btnSchimbaParola.Size = new System.Drawing.Size(130, 30);
            btnSchimbaParola.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            btnSchimbaParola.ForeColor = System.Drawing.Color.White;
            btnSchimbaParola.FlatStyle = FlatStyle.Flat;
            btnSchimbaParola.Click += BtnSchimbaParola_Click;

            cardParola.Controls.Add(lblCardParola);
            cardParola.Controls.Add(lblVeche);
            cardParola.Controls.Add(txtParolaVeche);
            cardParola.Controls.Add(lblNoua);
            cardParola.Controls.Add(txtParolaNoua);
            cardParola.Controls.Add(lblConfirma);
            cardParola.Controls.Add(txtConfirmaParola);
            cardParola.Controls.Add(btnSchimbaParola);

            // ── Card Tema ──────────────────────────────────────────────
            Panel cardTema = new Panel();
            cardTema.Size = new System.Drawing.Size(450, 90);
            cardTema.BackColor = System.Drawing.Color.White;
            cardTema.BorderStyle = BorderStyle.FixedSingle;

            Label lblCardTema = new Label();
            lblCardTema.Text = "Tema aplicatie";
            lblCardTema.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            lblCardTema.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            lblCardTema.Location = new System.Drawing.Point(10, 10);
            lblCardTema.AutoSize = true;

            Label lblTema = new Label();
            lblTema.Text = "Selecteaza tema:";
            lblTema.Location = new System.Drawing.Point(10, 50);
            lblTema.Size = new System.Drawing.Size(120, 25);
            lblTema.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ComboBox cmbTema = new ComboBox();
            cmbTema.Location = new System.Drawing.Point(140, 50);
            cmbTema.Size = new System.Drawing.Size(150, 25);
            cmbTema.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTema.Items.AddRange(new object[] { "light", "dark" });
            cmbTema.SelectedIndex = 0;

            try
            {
                using (MySqlConnection connTema = DatabaseConnection.GetConnection())
                {
                    connTema.Open();
                    MySqlCommand cmdTema = new MySqlCommand(
                        "SELECT tema FROM setari WHERE id_utilizator = @id", connTema);
                    cmdTema.Parameters.AddWithValue("@id", userId);
                    object temaVal = cmdTema.ExecuteScalar();
                    if (temaVal != null && temaVal.ToString() == "dark")
                        cmbTema.SelectedIndex = 1;
                }
            }
            catch { }

            Button btnSalveazaTema = new Button();
            btnSalveazaTema.Text = "Salveaza";
            btnSalveazaTema.Location = new System.Drawing.Point(300, 48);
            btnSalveazaTema.Size = new System.Drawing.Size(80, 28);
            btnSalveazaTema.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnSalveazaTema.ForeColor = System.Drawing.Color.White;
            btnSalveazaTema.FlatStyle = FlatStyle.Flat;
            btnSalveazaTema.Click += (s, ev) =>
            {
                try
                {
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "INSERT INTO setari (id_utilizator, tema) VALUES (@id, @tema) " +
                            "ON DUPLICATE KEY UPDATE tema = @tema", conn);
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.Parameters.AddWithValue("@tema", cmbTema.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Tema salvata cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            cardTema.Controls.Add(lblCardTema);
            cardTema.Controls.Add(lblTema);
            cardTema.Controls.Add(cmbTema);
            cardTema.Controls.Add(btnSalveazaTema);

            // ── Adauga carduri in content ──────────────────────────────
            pnlContent.Controls.Add(cardFerma);
            pnlContent.Controls.Add(cardParola);


            // ── Centrare carduri la resize ─────────────────────────────
            pnlContent.Resize += (s, e) =>
            {
                int centerX = pnlContent.Width / 2;
                int cardW = 450;
                int x = centerX - cardW / 2;
                if (x < 10) x = 10;

                cardFerma.Location = new System.Drawing.Point(x, 20);
                cardParola.Location = new System.Drawing.Point(x, 155);
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlTop);

            // ── Centrare imediata ──────────────────────────────────────
            this.Shown += (s, e) =>
            {
                int centerX = pnlContent.Width / 2;
                int cardW = 450;
                int x = centerX - cardW / 2;
                if (x < 10) x = 10;

                cardFerma.Location = new System.Drawing.Point(x, 20);
                cardParola.Location = new System.Drawing.Point(x, 155);
            };
        }

        private void IncarcaSetari()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT nume_ferma FROM utilizatori WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", userId);
                    object result = cmd.ExecuteScalar();
                    txtNumeFerma.Text = result != null ? result.ToString() : "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSalveazaFerma_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        "UPDATE utilizatori SET nume_ferma = @ferma WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@ferma", txtNumeFerma.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Numele fermei a fost salvat!",
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSchimbaParola_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtParolaVeche.Text) ||
                string.IsNullOrWhiteSpace(txtParolaNoua.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmaParola.Text))
            {
                MessageBox.Show("Completati toate campurile!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtParolaNoua.Text != txtConfirmaParola.Text)
            {
                MessageBox.Show("Parola noua nu coincide cu confirmarea!",
                    "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Verifica parola veche
                    MySqlCommand cmdVerif = new MySqlCommand(
                        "SELECT COUNT(*) FROM utilizatori WHERE id = @id AND parola = @parola", conn);
                    cmdVerif.Parameters.AddWithValue("@id", userId);
                    cmdVerif.Parameters.AddWithValue("@parola", txtParolaVeche.Text);
                    int count = Convert.ToInt32(cmdVerif.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show("Parola actuala este incorecta!",
                            "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Actualizeaza parola
                    MySqlCommand cmdUpdate = new MySqlCommand(
                        "UPDATE utilizatori SET parola = @parolaNoua WHERE id = @id", conn);
                    cmdUpdate.Parameters.AddWithValue("@parolaNoua", txtParolaNoua.Text);
                    cmdUpdate.Parameters.AddWithValue("@id", userId);
                    cmdUpdate.ExecuteNonQuery();
                }

                MessageBox.Show("Parola a fost schimbata cu succes!",
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtParolaVeche.Text = "";
                txtParolaNoua.Text = "";
                txtConfirmaParola.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}