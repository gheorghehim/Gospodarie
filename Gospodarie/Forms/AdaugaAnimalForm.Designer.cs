namespace Gospodarie
{
    partial class AdaugaAnimalForm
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
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.lblSpecie = new System.Windows.Forms.Label();
            this.txtSpecie = new System.Windows.Forms.TextBox();
            this.lblSex = new System.Windows.Forms.Label();
            this.cmbSex = new System.Windows.Forms.ComboBox();
            this.lblDataNastere = new System.Windows.Forms.Label();
            this.dtpDataNastere = new System.Windows.Forms.DateTimePicker();
            this.lblGreutate = new System.Windows.Forms.Label();
            this.txtGreutate = new System.Windows.Forms.TextBox();
            this.lblStare = new System.Windows.Forms.Label();
            this.cmbStareSanatate = new System.Windows.Forms.ComboBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblNume
            this.lblNume.Location = new System.Drawing.Point(20, 20);
            this.lblNume.Text = "Nume:";
            this.lblNume.Size = new System.Drawing.Size(120, 20);

            // txtNume
            this.txtNume.Location = new System.Drawing.Point(150, 18);
            this.txtNume.Size = new System.Drawing.Size(200, 20);
            this.txtNume.Name = "txtNume";

            // lblSpecie
            this.lblSpecie.Location = new System.Drawing.Point(20, 60);
            this.lblSpecie.Text = "Specie:";
            this.lblSpecie.Size = new System.Drawing.Size(120, 20);

            // txtSpecie
            this.txtSpecie.Location = new System.Drawing.Point(150, 58);
            this.txtSpecie.Size = new System.Drawing.Size(200, 20);
            this.txtSpecie.Name = "txtSpecie";

            // lblSex
            this.lblSex.Location = new System.Drawing.Point(20, 100);
            this.lblSex.Text = "Sex:";
            this.lblSex.Size = new System.Drawing.Size(120, 20);

            // cmbSex
            this.cmbSex.Location = new System.Drawing.Point(150, 98);
            this.cmbSex.Size = new System.Drawing.Size(200, 20);
            this.cmbSex.Name = "cmbSex";
            this.cmbSex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSex.Items.AddRange(new object[] { "Mascul", "Femelă" });

            // lblDataNastere
            this.lblDataNastere.Location = new System.Drawing.Point(20, 140);
            this.lblDataNastere.Text = "Data nașterii:";
            this.lblDataNastere.Size = new System.Drawing.Size(120, 20);

            // dtpDataNastere
            this.dtpDataNastere.Location = new System.Drawing.Point(150, 138);
            this.dtpDataNastere.Size = new System.Drawing.Size(200, 20);
            this.dtpDataNastere.Name = "dtpDataNastere";
            this.dtpDataNastere.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblGreutate
            this.lblGreutate.Location = new System.Drawing.Point(20, 180);
            this.lblGreutate.Text = "Greutate (kg):";
            this.lblGreutate.Size = new System.Drawing.Size(120, 20);

            // txtGreutate
            this.txtGreutate.Location = new System.Drawing.Point(150, 178);
            this.txtGreutate.Size = new System.Drawing.Size(200, 20);
            this.txtGreutate.Name = "txtGreutate";

            // lblStare
            this.lblStare.Location = new System.Drawing.Point(20, 220);
            this.lblStare.Text = "Stare sănătate:";
            this.lblStare.Size = new System.Drawing.Size(120, 20);

            // cmbStareSanatate
            this.cmbStareSanatate.Location = new System.Drawing.Point(150, 218);
            this.cmbStareSanatate.Size = new System.Drawing.Size(200, 20);
            this.cmbStareSanatate.Name = "cmbStareSanatate";
            this.cmbStareSanatate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStareSanatate.Items.AddRange(new object[] { "Sanatos", "Bolnav", "In tratament" });

            // btnSalveaza
            this.btnSalveaza.Location = new System.Drawing.Point(80, 270);
            this.btnSalveaza.Size = new System.Drawing.Size(120, 35);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Text = "💾 Salvează";
            this.btnSalveaza.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSalveaza.ForeColor = System.Drawing.Color.White;
            this.btnSalveaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);

            // btnAnuleaza
            this.btnAnuleaza.Location = new System.Drawing.Point(230, 270);
            this.btnAnuleaza.Size = new System.Drawing.Size(120, 35);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Text = "❌ Anulează";
            this.btnAnuleaza.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnAnuleaza.ForeColor = System.Drawing.Color.White;
            this.btnAnuleaza.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);

            // AdaugaAnimalForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 340);
            this.Controls.Add(this.lblNume);
            this.Controls.Add(this.txtNume);
            this.Controls.Add(this.lblSpecie);
            this.Controls.Add(this.txtSpecie);
            this.Controls.Add(this.lblSex);
            this.Controls.Add(this.cmbSex);
            this.Controls.Add(this.lblDataNastere);
            this.Controls.Add(this.dtpDataNastere);
            this.Controls.Add(this.lblGreutate);
            this.Controls.Add(this.txtGreutate);
            this.Controls.Add(this.lblStare);
            this.Controls.Add(this.cmbStareSanatate);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.btnAnuleaza);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdaugaAnimalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adaugă Animal";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.Label lblSpecie;
        private System.Windows.Forms.TextBox txtSpecie;
        private System.Windows.Forms.Label lblSex;
        private System.Windows.Forms.ComboBox cmbSex;
        private System.Windows.Forms.Label lblDataNastere;
        private System.Windows.Forms.DateTimePicker dtpDataNastere;
        private System.Windows.Forms.Label lblGreutate;
        private System.Windows.Forms.TextBox txtGreutate;
        private System.Windows.Forms.Label lblStare;
        private System.Windows.Forms.ComboBox cmbStareSanatate;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
    }
}