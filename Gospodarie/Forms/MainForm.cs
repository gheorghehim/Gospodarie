using Gospodarie;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gospodarie
{
    public partial class MainForm : Form
    {
        private Panel pnlAnunturi;
        private ListBox lstAnunturi;
        private int userId;
        private string numeComplet;
        private string rol;
        private string numeFerma;
        private Button btnActiv = null;

        public MainForm(int userId, string numeComplet, string rol, string numeFerma)
        {
            InitializeComponent();
            this.userId = userId;
            this.numeComplet = numeComplet;
            this.rol = rol;
            this.numeFerma = numeFerma;
            ThemeManager.LoadThemeForUser(userId);

            lblUser.Text = "👤  " + numeComplet + "  |  " + rol;
            lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            lblUser.ForeColor = System.Drawing.Color.White;
            lblUser.Location = new System.Drawing.Point(10, 0);
            lblUser.AutoSize = false;
            lblUser.Size = new System.Drawing.Size(350, 50);
            lblUser.Dock = DockStyle.None;

            pnlContent.Controls.Add(CreeazaPanouAnunturi());
            pnlContent.Controls.Add(label6);
            pnlContent.Controls.Add(tableLayoutPanel1);
            IncarcaStatistici();
            IncarcaAnunturi();
            SetupSidebar();
            ThemeManager.ApplyTheme(this);
        }

        private Panel CreeazaPanouAnunturi()
        {
            pnlAnunturi = new Panel();
            pnlAnunturi.Dock = DockStyle.Fill;
            pnlAnunturi.Padding = new Padding(0);
            pnlAnunturi.Location = new System.Drawing.Point(20, 210);
            pnlAnunturi.Size = new System.Drawing.Size(860, 300);
            pnlAnunturi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlAnunturi.BackColor = System.Drawing.Color.White;
            pnlAnunturi.BorderStyle = BorderStyle.FixedSingle;

            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 40;
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);

            Label lblTitlu = new Label();
            lblTitlu.Text = "Panou de Anunturi";
            lblTitlu.ForeColor = System.Drawing.Color.White;
            lblTitlu.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            lblTitlu.Dock = DockStyle.Fill;
            lblTitlu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTitlu.Padding = new Padding(10, 0, 0, 0);

            Button btnAdaugaAnunt = new Button();
            btnAdaugaAnunt.Text = "+ Adauga";
            btnAdaugaAnunt.Dock = DockStyle.Right;
            btnAdaugaAnunt.Width = 90;
            btnAdaugaAnunt.BackColor = System.Drawing.Color.White;
            btnAdaugaAnunt.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);
            btnAdaugaAnunt.FlatStyle = FlatStyle.Flat;
            btnAdaugaAnunt.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            btnAdaugaAnunt.Click += BtnAdaugaAnunt_Click;

            pnlHeader.Controls.Add(lblTitlu);
            pnlHeader.Controls.Add(btnAdaugaAnunt);

            lstAnunturi = new ListBox();
            lstAnunturi.Dock = DockStyle.Fill;
            lstAnunturi.Font = new System.Drawing.Font("Segoe UI", 10);
            lstAnunturi.BorderStyle = BorderStyle.None;
            lstAnunturi.ItemHeight = 40;
            lstAnunturi.DrawMode = DrawMode.OwnerDrawFixed;
            lstAnunturi.DrawItem += LstAnunturi_DrawItem;

            Panel pnlFooter = new Panel();
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 36;
            pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;

            Button btnStergeAnunt = new Button();
            btnStergeAnunt.Text = "Sterge anunt selectat";
            btnStergeAnunt.Location = new System.Drawing.Point(10, 4);
            btnStergeAnunt.Size = new System.Drawing.Size(160, 28);
            btnStergeAnunt.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnStergeAnunt.ForeColor = System.Drawing.Color.White;
            btnStergeAnunt.FlatStyle = FlatStyle.Flat;
            btnStergeAnunt.Font = new System.Drawing.Font("Segoe UI", 9);
            btnStergeAnunt.Click += BtnStergeAnunt_Click;

            pnlFooter.Controls.Add(btnStergeAnunt);

            pnlAnunturi.Controls.Add(lstAnunturi);
            pnlAnunturi.Controls.Add(pnlFooter);
            pnlAnunturi.Controls.Add(pnlHeader);

            return pnlAnunturi;
        }

        private void LstAnunturi_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            string item = lstAnunturi.Items[e.Index].ToString();

            e.Graphics.DrawLine(System.Drawing.Pens.LightGray,
                e.Bounds.Left, e.Bounds.Bottom - 1,
                e.Bounds.Right, e.Bounds.Bottom - 1);

            System.Drawing.Color textColor = (e.State & DrawItemState.Selected) != 0
                ? System.Drawing.Color.White
                : System.Drawing.Color.Black;

            e.Graphics.DrawString(item, e.Font, new System.Drawing.SolidBrush(textColor),
                new System.Drawing.RectangleF(e.Bounds.X + 8, e.Bounds.Y + 4,
                e.Bounds.Width - 8, e.Bounds.Height - 4));

            e.DrawFocusRectangle();
        }

        private void IncarcaAnunturi()
        {
            if (lstAnunturi == null) return;
            lstAnunturi.Items.Clear();

            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(
                        @"SELECT a.id, u.nume_complet, u.rol, a.mesaj, 
                  DATE_FORMAT(a.data_creare, '%d.%m.%Y %H:%i') as data
                  FROM anunturi a
                  JOIN utilizatori u ON a.id_utilizator = u.id
                  ORDER BY a.data_creare DESC", conn);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        int idAnunt = reader.GetInt32("id");
                        string linie = string.Format("[{0}] {1} ({2}): {3}",
                            reader["data"],
                            reader["nume_complet"],
                            reader["rol"],
                            reader["mesaj"]);

                        lstAnunturi.Items.Add(new AnuntItem { Id = idAnunt, Display = linie });
                    }
                    reader.Close();

                    if (lstAnunturi.Items.Count == 0)
                        lstAnunturi.Items.Add(new AnuntItem { Id = -1, Display = "  Nu exista anunturi." });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la incarcarea anunturilor: " + ex.Message,
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdaugaAnunt_Click(object sender, EventArgs e)
        {
            using (Form frmAnunt = new Form())
            {
                frmAnunt.Text = "Adauga Anunt";
                frmAnunt.Size = new System.Drawing.Size(420, 200);
                frmAnunt.StartPosition = FormStartPosition.CenterParent;
                frmAnunt.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmAnunt.MaximizeBox = false;
                frmAnunt.BackColor = System.Drawing.Color.White;

                Label lbl = new Label
                {
                    Text = "Mesaj:",
                    Location = new System.Drawing.Point(15, 20),
                    Size = new System.Drawing.Size(60, 25),
                    TextAlign = System.Drawing.ContentAlignment.MiddleLeft
                };

                TextBox txtMesaj = new TextBox
                {
                    Location = new System.Drawing.Point(80, 20),
                    Size = new System.Drawing.Size(300, 25),
                    MaxLength = 300
                };

                Button btnSalveaza = new Button
                {
                    Text = "Trimite",
                    Location = new System.Drawing.Point(80, 60),
                    Size = new System.Drawing.Size(100, 30),
                    BackColor = System.Drawing.Color.FromArgb(34, 139, 34),
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnSalveaza.Click += (s, ev) =>
                {
                    if (string.IsNullOrWhiteSpace(txtMesaj.Text))
                    {
                        MessageBox.Show("Introduceti un mesaj!", "Atentie",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        using (MySqlConnection conn = DatabaseConnection.GetConnection())
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(
                                "INSERT INTO anunturi (id_utilizator, mesaj) VALUES (@id, @mesaj)", conn);
                            cmd.Parameters.AddWithValue("@id", userId);
                            cmd.Parameters.AddWithValue("@mesaj", txtMesaj.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Anuntul a fost trimis!", "Succes",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmAnunt.DialogResult = DialogResult.OK;
                        frmAnunt.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare: " + ex.Message, "Eroare",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                frmAnunt.Controls.AddRange(new Control[] { lbl, txtMesaj, btnSalveaza });

                if (frmAnunt.ShowDialog() == DialogResult.OK)
                    IncarcaAnunturi();
            }
        }

        private void BtnStergeAnunt_Click(object sender, EventArgs e)
        {
            if (lstAnunturi.SelectedItem == null) return;

            AnuntItem item = lstAnunturi.SelectedItem as AnuntItem;
            if (item == null || item.Id == -1) return;

            DialogResult result = MessageBox.Show(
                "Stergi acest anunt?", "Confirmare",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = DatabaseConnection.GetConnection())
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(
                            "DELETE FROM anunturi WHERE id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", item.Id);
                        cmd.ExecuteNonQuery();
                    }
                    IncarcaAnunturi();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Eroare: " + ex.Message, "Eroare",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void IncarcaStatistici()
        {
            try
            {
                using (MySqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmdAnimale = new MySqlCommand(
                        "SELECT COUNT(*) FROM animale a " +
                        "JOIN utilizatori u ON a.id_utilizator = u.id " +
                        "WHERE u.nume_ferma = @ferma", conn);
                    cmdAnimale.Parameters.AddWithValue("@ferma", numeFerma);
                    lblTotalAnimale.Text = cmdAnimale.ExecuteScalar().ToString();

                    MySqlCommand cmdTratamente = new MySqlCommand(
                        "SELECT COUNT(*) FROM tratamente t " +
                        "JOIN utilizatori u ON t.id_utilizator = u.id " +
                        "WHERE u.nume_ferma = @ferma AND t.status = 'Activ'", conn);
                    cmdTratamente.Parameters.AddWithValue("@ferma", numeFerma);
                    lblTotalTratamente.Text = cmdTratamente.ExecuteScalar().ToString();

                    string sqlProductie =
                        @"SELECT tip_productie,
                    COALESCE(SUM(cantitate), 0) AS total
                  FROM productie p
                  JOIN utilizatori u ON p.id_utilizator = u.id
                  WHERE u.nume_ferma = @ferma2
                    AND DATE(data_productie) = CURDATE()
                  GROUP BY tip_productie";

                    MySqlCommand cmdProd = new MySqlCommand(sqlProductie, conn);
                    cmdProd.Parameters.AddWithValue("@ferma2", numeFerma);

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
                pnlContent.Controls.Add(CreeazaPanouAnunturi());
                tableLayoutPanel1.Visible = true;
                label6.Visible = true;
                IncarcaStatistici();
                IncarcaAnunturi();
                ThemeManager.ApplyTheme(this);
            };

            btnAnimale.Location = new System.Drawing.Point(0, 55);
            btnTratamente.Location = new System.Drawing.Point(0, 110);
            btnUtilizatori.Location = new System.Drawing.Point(0, 165);
            btnProductie.Location = new System.Drawing.Point(0, 220);
            btnSetari.Location = new System.Drawing.Point(0, 275);

            pnlSidebar.Controls.Add(btnAcasa);
        }

        private void DeschidePagina(Form form)
        {
            pnlContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
            ThemeManager.ApplyTheme(form);
            ThemeManager.ApplyTheme(this);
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
            DeschidePagina(new AnimaleForm(userId, numeFerma));
        }

        private void btnTratamente_Click(object sender, EventArgs e)
        {
            DeschidePagina(new TratamenteForm(userId, numeFerma));
        }

        private void btnProductie_Click(object sender, EventArgs e)
        {
            DeschidePagina(new ProductieForm(userId, numeFerma));
        }
        private void btnUtilizatori_Click(object sender, EventArgs e)
        {
            DeschidePagina(new UtilizatoriForm(userId));
        }

        private void btnSetari_Click(object sender, EventArgs e)
        {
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
        private void label5_Click(object sender, EventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
    }

    public class AnuntItem
    {
        public int Id { get; set; }
        public string Display { get; set; }
        public override string ToString() => Display;
    }
}