using Gospodarie ;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gospodarie
{
    public partial class MainForm : Form
    {
        private int userId;
        private string numeComplet;
        private string rol;
        private Button btnActiv = null;

        public MainForm(int userId, string numeComplet, string rol)
        {
            InitializeComponent();
            this.userId = userId;
            this.numeComplet = numeComplet;
            lblUser.Text = "👤 " + numeComplet;
            SetupSidebar();

            IncarcaStatistici();
        }

        private void IncarcaStatistici()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // Animale
                    MySqlCommand cmdAnimale = new MySqlCommand(
                        "SELECT COUNT(*) FROM animale WHERE id_utilizator = @id", conn);
                    cmdAnimale.Parameters.AddWithValue("@id", userId);
                    lblTotalAnimale.Text = cmdAnimale.ExecuteScalar().ToString();

                    // Tratamente
                    MySqlCommand cmdTratamente = new MySqlCommand(
                        "SELECT COUNT(*) FROM tratamente WHERE id_utilizator = @id AND status = 'Activ'", conn);
                    cmdTratamente.Parameters.AddWithValue("@id", userId);
                    lblTotalTratamente.Text = cmdTratamente.ExecuteScalar().ToString();

                    // Producție azi — separat pe tip
                    string sqlProductie =
                        @"SELECT tip_productie,
                    COALESCE(SUM(cantitate), 0) AS total
                  FROM productie
                  WHERE id_utilizator = @id2
                    AND DATE(data_productie) = CURDATE()
                  GROUP BY tip_productie";

                    MySqlCommand cmdProd = new MySqlCommand(sqlProductie, conn);
                    cmdProd.Parameters.AddWithValue("@id2", userId);

                    // Valori default
                    double lapteAzi = 0, carneAzi = 0;
                    int ouaAzi = 0;

                    using (MySqlDataReader reader = cmdProd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tip = reader["tip_productie"].ToString();
                            double total = Convert.ToDouble(reader["total"]);

                            if (tip == "Lapte") lapteAzi = total;
                            else if (tip == "Carne") carneAzi = total;
                            else if (tip == "Oua") ouaAzi = (int)total;
                        }
                    }

                    // Actualizează cardul de producție
                    label5.Text = lapteAzi + " L  |  " + carneAzi + " kg  |  " + ouaAzi + " buc";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcarea statisticilor: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupSidebar()
        {
            btnAnimale.Click += btnAnimale_Click;
            btnUtilizatori.Click += btnUtilizatori_Click;
            btnTratamente.Click += btnTratamente_Click;
            btnProductie.Click += btnProductie_Click;
            btnSetari.Click += btnSetari_Click;

            // ── Restricții pe rol ──────────────────────────────────
            if (rol == "Ingrijitor")
            {
                btnUtilizatori.Visible = false;
                btnSetari.Visible = false;
            }
            else if (rol == "Veterinar")
            {
                btnUtilizatori.Visible = false;
                btnProductie.Visible = false;
                btnSetari.Visible = false;
            }

            // Stil butoane
            Button[] buttons = { btnAnimale, btnUtilizatori, btnTratamente, btnProductie, btnSetari };
            foreach (Button btn in buttons)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
                btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(15, 0, 0, 0);
                btn.Font = new System.Drawing.Font("Segoe UI", 10);
                btn.Cursor = Cursors.Hand;
            }

            // Buton Acasa
            Button btnAcasa = new Button();
            btnAcasa.Text = "🏘️Acasa";
            btnAcasa.ForeColor = System.Drawing.Color.White;
            btnAcasa.BackColor = System.Drawing.Color.FromArgb(45, 45, 45);
            btnAcasa.FlatStyle = FlatStyle.Flat;
            btnAcasa.FlatAppearance.BorderSize = 0;
            btnAcasa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAcasa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnAcasa.Padding = new Padding(15, 0, 0, 0);
            btnAcasa.Font = new System.Drawing.Font("Segoe UI", 10);
            btnAcasa.Cursor = Cursors.Hand;
            btnAcasa.Size = new System.Drawing.Size(170, 50);
            btnAcasa.Location = new System.Drawing.Point(0, 0);
            btnAcasa.Click += (s, e) =>
            {
                pnlContent.Controls.Clear();
                pnlContent.Controls.Add(tableLayoutPanel1);
                pnlContent.Controls.Add(label6);
                tableLayoutPanel1.Visible = true;
                label6.Visible = true;
                IncarcaStatistici();
            };

            btnAnimale.Location = new System.Drawing.Point(0, 55);
            btnTratamente.Location = new System.Drawing.Point(0, 110);
            btnUtilizatori.Location = new System.Drawing.Point(0, 165);
            btnProductie.Location = new System.Drawing.Point(0, 220);
            btnSetari.Location = new System.Drawing.Point(0, 275);

            pnlSidebar.Controls.Add(btnAcasa);

            // Panel utilizator jos
            Panel pnlUserInfo = new Panel();
            pnlUserInfo.Dock = DockStyle.Bottom;
            pnlUserInfo.Height = 80;
            pnlUserInfo.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            Label lblNume = new Label();
            lblNume.Text = numeComplet;
            lblNume.ForeColor = System.Drawing.Color.White;
            lblNume.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            lblNume.Location = new System.Drawing.Point(10, 10);
            lblNume.AutoSize = true;

            Label lblRolInfo = new Label();
            lblRolInfo.Text = rol;
            lblRolInfo.ForeColor = System.Drawing.Color.FromArgb(150, 200, 150);
            lblRolInfo.Font = new System.Drawing.Font("Segoe UI", 8);
            lblRolInfo.Location = new System.Drawing.Point(10, 30);
            lblRolInfo.AutoSize = true;

            Button btnLogoutSidebar = new Button();
            btnLogoutSidebar.Text = "Deconectare";
            btnLogoutSidebar.ForeColor = System.Drawing.Color.White;
            btnLogoutSidebar.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            btnLogoutSidebar.FlatStyle = FlatStyle.Flat;
            btnLogoutSidebar.FlatAppearance.BorderSize = 0;
            btnLogoutSidebar.Size = new System.Drawing.Size(150, 30);
            btnLogoutSidebar.Location = new System.Drawing.Point(10, 45);
            btnLogoutSidebar.Click += BtnLogout_Click;

            pnlUserInfo.Controls.Add(lblNume);
            pnlUserInfo.Controls.Add(lblRolInfo);
            pnlUserInfo.Controls.Add(btnLogoutSidebar);
            pnlSidebar.Controls.Add(pnlUserInfo);
        }
        private void DeschidePagina(Form form)
        {
            // Curata zona centrala
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ești sigur că vrei să te deconectezi?",
                "Deconectare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void btnAnimale_Click(object sender, EventArgs e)
        {
            DeschidePagina(new AnimaleForm(userId, rol));
        }

        private void btnTratamente_Click(object sender, EventArgs e)
        {
            DeschidePagina(new TratamenteForm(userId, rol));
        }

        private void btnProductie_Click(object sender, EventArgs e)
        {
            // Ingrijitorul poate accesa Productie, Veterinarul nu (butonul e ascuns)
            DeschidePagina(new ProductieForm(userId));
        }

        private void btnUtilizatori_Click(object sender, EventArgs e)
        {
            // Doar Administrator (butonul e ascuns pentru ceilalți)
            DeschidePagina(new UtilizatoriForm(userId));
        }

        private void btnSetari_Click(object sender, EventArgs e)
        {
            // Doar Administrator (butonul e ascuns pentru ceilalți)
            DeschidePagina(new SetariForm(userId));
        }

        private void MainForm_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void btnSetari_Click_1(object sender, EventArgs e) { }
        private void btnTratamente_Click_1(object sender, EventArgs e) { }
        private void btnAnimale_Click_1(object sender, EventArgs e) { }
        private void pnlContent_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void lblTotalTratamente_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void lblTotalAnimale_Click(object sender, EventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}