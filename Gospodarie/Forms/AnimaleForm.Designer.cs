namespace Gospodarie
{
    partial class AnimaleForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCautare = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.dgvAnimale = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnEditeaza = new System.Windows.Forms.Button();
            this.btnSterge = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnimale)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();

            // ── panel1 (sus) ───────────────────────────────────────────
            this.panel1.BackColor = System.Drawing.Color.ForestGreen;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Height = 50;
            this.panel1.Name = "panel1";
            this.panel1.TabIndex = 0;

            // TableLayoutPanel pentru 3 zone: [search] [titlu] [buton]
            System.Windows.Forms.TableLayoutPanel tlpTop = new System.Windows.Forms.TableLayoutPanel();
            tlpTop.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpTop.ColumnCount = 3;
            tlpTop.RowCount = 1;
            tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300)); // search
            tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100)); // titlu
            tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150)); // buton
            tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100));
            tlpTop.BackColor = System.Drawing.Color.ForestGreen;
            tlpTop.Padding = new System.Windows.Forms.Padding(5, 8, 5, 8);

            // ── txtCautare (coloana 0) ─────────────────────────────────
            this.txtCautare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCautare.Name = "txtCautare";
            this.txtCautare.TabIndex = 1;
            this.txtCautare.Text = "🔍Cauta dupa nume...";
            this.txtCautare.ForeColor = System.Drawing.Color.Gray;
            this.txtCautare.TextChanged += new System.EventHandler(this.txtCautare_TextChanged);
            this.txtCautare.Enter += (s, e) => {
                if (this.txtCautare.Text == "🔍Cauta dupa nume...")
                {
                    this.txtCautare.Text = "";
                    this.txtCautare.ForeColor = System.Drawing.Color.Black;
                }
            };
            this.txtCautare.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(this.txtCautare.Text))
                {
                    this.txtCautare.Text = "🔍Cauta dupa nume...";
                    this.txtCautare.ForeColor = System.Drawing.Color.Gray;
                }
            };

            // ── label1 titlu (coloana 1) ───────────────────────────────
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.BackColor = System.Drawing.Color.ForestGreen;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Text = "Animale";
            this.label1.TabIndex = 0;

            // ── btnAdauga (coloana 2) ──────────────────────────────────
            this.btnAdauga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Text = "+ Adauga";
            this.btnAdauga.BackColor = System.Drawing.Color.White;
            this.btnAdauga.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnAdauga.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdauga.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnAdauga.TabIndex = 2;
            this.btnAdauga.Click += new System.EventHandler(this.btnAdauga_Click);

            tlpTop.Controls.Add(this.txtCautare, 0, 0);
            tlpTop.Controls.Add(this.label1, 1, 0);
            tlpTop.Controls.Add(this.btnAdauga, 2, 0);

            this.panel1.Controls.Add(tlpTop);

            // ── dgvAnimale (mijloc, fill) ──────────────────────────────
            this.dgvAnimale.AllowUserToOrderColumns = true;
            this.dgvAnimale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnimale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAnimale.Name = "dgvAnimale";
            this.dgvAnimale.TabIndex = 1;

            // ── panel2 (jos) ───────────────────────────────────────────
            this.panel2.Controls.Add(this.btnEditeaza);
            this.panel2.Controls.Add(this.btnSterge);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Height = 45;
            this.panel2.Name = "panel2";
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.TabIndex = 2;

            // ── btnEditeaza (centru-stanga) ────────────────────────────
            this.btnEditeaza.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEditeaza.Size = new System.Drawing.Size(120, 30);
            this.btnEditeaza.Name = "btnEditeaza";
            this.btnEditeaza.Text = "Editeaza";
            this.btnEditeaza.BackColor = System.Drawing.Color.Orange;
            this.btnEditeaza.ForeColor = System.Drawing.Color.White;
            this.btnEditeaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditeaza.Font = new System.Drawing.Font("Segoe UI", 9);
            this.btnEditeaza.TabIndex = 0;
            this.btnEditeaza.Click += new System.EventHandler(this.btnEditeaza_Click);

            // ── btnSterge (centru-dreapta) ─────────────────────────────
            this.btnSterge.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSterge.Size = new System.Drawing.Size(120, 30);
            this.btnSterge.Name = "btnSterge";
            this.btnSterge.Text = "Sterge";
            this.btnSterge.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnSterge.ForeColor = System.Drawing.Color.White;
            this.btnSterge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSterge.Font = new System.Drawing.Font("Segoe UI", 9);
            this.btnSterge.TabIndex = 1;
            this.btnSterge.Click += new System.EventHandler(this.btnSterge_Click);

            // ── Pozitionare butoane panel2 la resize ───────────────────
            this.panel2.Resize += (s, e) => {
                int centerX = this.panel2.Width / 2;
                this.btnEditeaza.Location = new System.Drawing.Point(centerX - 130, 8);
                this.btnSterge.Location = new System.Drawing.Point(centerX + 10, 8);
            };

            // ── AnimaleForm ────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.dgvAnimale);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AnimaleForm";
            this.Text = "Animale";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnimale)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.TextBox txtCautare;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvAnimale;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnSterge;
        private System.Windows.Forms.Button btnEditeaza;
    }
}