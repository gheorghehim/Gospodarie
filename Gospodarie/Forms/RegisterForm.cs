using System;
using System.Windows.Forms;

namespace Gospodarie
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            cmbRol.Items.AddRange(new string[] { "Administrator", "Ingrijitor", "Veterinar" });
            cmbRol.SelectedIndex = 1;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtRegPassword.Text;
            string confirm = txtConfirmPassword.Text;
            string rol = cmbRol.SelectedItem?.ToString();
            string numeFerma = txtNumeFerma.Text.Trim();

            // ── Validari ───────────────────────────────────────────────
            if (string.IsNullOrEmpty(nume) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Completati toate campurile obligatorii!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 4)
            {
                MessageBox.Show("Utilizatorul trebuie sa aiba cel putin 4 caractere!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Parola trebuie sa aiba cel putin 4 caractere!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Parolele nu coincid!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Clear();
                txtRegPassword.Focus();
                return;
            }

            if (!string.IsNullOrEmpty(email) && !email.Contains("@"))
            {
                MessageBox.Show("Adresa de email nu este valida!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (UtilizatorService.UsernameExista(username))
            {
                MessageBox.Show("Acest nume de utilizator exista deja!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRegUsername.Focus();
                return;
            }

            // ── Salvare ────────────────────────────────────────────────
            if (UtilizatorService.Inregistrare(nume, username, email, password, rol, numeFerma))
            {
                MessageBox.Show("Contul pentru '" + username + "' a fost creat cu succes!\nRol: " + rol,
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e) { }
    }
}