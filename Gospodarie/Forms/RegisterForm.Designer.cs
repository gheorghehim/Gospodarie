namespace Gospodarie
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblNumeFerma = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtRegUsername = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNumeFerma = new System.Windows.Forms.TextBox();
            this.cmbRol = new System.Windows.Forms.ComboBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.Înapoi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            int lx = 30, fx = 170, fw = 200, fh = 26, gap = 48, ly = 70;

            // ── Titlu ──────────────────────────────────────────────────
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(100, 15);
            this.label1.Size = new System.Drawing.Size(260, 35);
            this.label1.Text = "Inregistrare";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(34, 139, 34);

            // ── Nume complet ───────────────────────────────────────────
            this.label2.Text = "Nume complet:";
            this.label2.Location = new System.Drawing.Point(lx, ly);
            this.label2.Size = new System.Drawing.Size(130, fh);
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtNume.Location = new System.Drawing.Point(fx, ly);
            this.txtNume.Size = new System.Drawing.Size(fw, fh);
            this.txtNume.TabIndex = 1;

            // ── Username ───────────────────────────────────────────────
            this.label3.Text = "Utilizator:";
            this.label3.Location = new System.Drawing.Point(lx, ly + gap);
            this.label3.Size = new System.Drawing.Size(130, fh);
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtRegUsername.Location = new System.Drawing.Point(fx, ly + gap);
            this.txtRegUsername.Size = new System.Drawing.Size(fw, fh);
            this.txtRegUsername.TabIndex = 2;

            // ── Email ──────────────────────────────────────────────────
            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(lx, ly + gap * 2);
            this.lblEmail.Size = new System.Drawing.Size(130, fh);
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtEmail.Location = new System.Drawing.Point(fx, ly + gap * 2);
            this.txtEmail.Size = new System.Drawing.Size(fw, fh);
            this.txtEmail.TabIndex = 3;

            // ── Parola ─────────────────────────────────────────────────
            this.label4.Text = "Parola:";
            this.label4.Location = new System.Drawing.Point(lx, ly + gap * 3);
            this.label4.Size = new System.Drawing.Size(130, fh);
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtRegPassword.Location = new System.Drawing.Point(fx, ly + gap * 3);
            this.txtRegPassword.Size = new System.Drawing.Size(fw, fh);
            this.txtRegPassword.PasswordChar = '*';
            this.txtRegPassword.TabIndex = 4;

            // ── Confirma parola ────────────────────────────────────────
            this.label5.Text = "Confirma parola:";
            this.label5.Location = new System.Drawing.Point(lx, ly + gap * 4);
            this.label5.Size = new System.Drawing.Size(130, fh);
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtConfirmPassword.Location = new System.Drawing.Point(fx, ly + gap * 4);
            this.txtConfirmPassword.Size = new System.Drawing.Size(fw, fh);
            this.txtConfirmPassword.PasswordChar = '*';
            this.txtConfirmPassword.TabIndex = 5;

            // ── Rol ────────────────────────────────────────────────────
            this.label6.Text = "Rol:";
            this.label6.Location = new System.Drawing.Point(lx, ly + gap * 5);
            this.label6.Size = new System.Drawing.Size(130, fh);
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbRol.Location = new System.Drawing.Point(fx, ly + gap * 5);
            this.cmbRol.Size = new System.Drawing.Size(fw, fh);
            this.cmbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRol.TabIndex = 6;

            // ── Nume ferma ─────────────────────────────────────────────
            this.lblNumeFerma.Text = "Nume ferma:";
            this.lblNumeFerma.Location = new System.Drawing.Point(lx, ly + gap * 6);
            this.lblNumeFerma.Size = new System.Drawing.Size(130, fh);
            this.lblNumeFerma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtNumeFerma.Location = new System.Drawing.Point(fx, ly + gap * 6);
            this.txtNumeFerma.Size = new System.Drawing.Size(fw, fh);
            this.txtNumeFerma.TabIndex = 7;

            // ── Butoane ────────────────────────────────────────────────
            this.btnRegister.Text = "Inregistrare";
            this.btnRegister.Location = new System.Drawing.Point(fx, ly + gap * 7 + 10);
            this.btnRegister.Size = new System.Drawing.Size(fw, 35);
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.Înapoi.Text = "Inapoi";
            this.Înapoi.Location = new System.Drawing.Point(fx, ly + gap * 7 + 50);
            this.Înapoi.Size = new System.Drawing.Size(fw, 32);
            this.Înapoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Înapoi.TabIndex = 9;
            this.Înapoi.Click += new System.EventHandler(this.btnBack_Click);

            // ── Form ───────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, ly + gap * 7 + 100);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.label1,
                this.label2, this.txtNume,
                this.label3, this.txtRegUsername,
                this.lblEmail, this.txtEmail,
                this.label4, this.txtRegPassword,
                this.label5, this.txtConfirmPassword,
                this.label6, this.cmbRol,
                this.lblNumeFerma, this.txtNumeFerma,
                this.btnRegister, this.Înapoi
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inregistrare - Gospodarie Animale";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6;
        private System.Windows.Forms.Label lblEmail, lblNumeFerma;
        private System.Windows.Forms.TextBox txtNume, txtRegUsername, txtRegPassword, txtConfirmPassword;
        private System.Windows.Forms.TextBox txtEmail, txtNumeFerma;
        private System.Windows.Forms.ComboBox cmbRol;
        private System.Windows.Forms.Button btnRegister, Înapoi;
    }
}