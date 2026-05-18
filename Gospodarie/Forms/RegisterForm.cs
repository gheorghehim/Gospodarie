using System;
using System.Windows.Forms;

namespace Gospodarie
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            cmbRol.Items.AddRange(new string[] { "Administrator", "Îngrijitor", "Veterinar" });
            cmbRol.SelectedIndex = 1;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string nume = txtNume.Text.Trim();
            string username = txtRegUsername.Text.Trim();
            string password = txtRegPassword.Text;
            string confirm = txtConfirmPassword.Text;
            string rol = cmbRol.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nume) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Completați toate câmpurile!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 4)
            {
                MessageBox.Show("Utilizatorul trebuie să aibă cel puțin 4 caractere!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Parola trebuie să aibă cel puțin 4 caractere!",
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

            if (UtilizatorService.UsernameExista(username))
            {
                MessageBox.Show("Acest nume de utilizator există deja!",
                    "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRegUsername.Focus();
                return;
            }

            if (UtilizatorService.Inregistrare(nume, username, password, rol))
            {
                MessageBox.Show($"Contul pentru '{username}' a fost creat cu succes!\nRol: {rol}",
                    "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}