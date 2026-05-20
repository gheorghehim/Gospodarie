using System;
using System.Windows.Forms;

namespace Gospodarie
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Introduceți utilizatorul și parola!",
                    "Câmpuri goale", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId;
            string numeComplet, rol, numeFerma;

            if (UtilizatorService.Autentificare(username, password,
                out userId, out numeComplet, out rol, out numeFerma))
            {
                MainForm mainForm = new MainForm(userId, numeComplet, rol, numeFerma);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Utilizator sau parolă incorecte!",
                    "Eroare autentificare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e) { }

        private void LoginForm_Load(object sender, EventArgs e) { }
    }
}