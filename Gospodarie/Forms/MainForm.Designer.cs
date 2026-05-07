namespace Gospodarie
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSetari = new System.Windows.Forms.Button();
            this.btnUtilizatori = new System.Windows.Forms.Button();
            this.btnTratamente = new System.Windows.Forms.Button();
            this.btnProductie = new System.Windows.Forms.Button();
            this.btnAnimale = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(250, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(332, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "🐄 Gospodărie Animale";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.pnlSidebar.Controls.Add(this.btnSetari);
            this.pnlSidebar.Controls.Add(this.btnUtilizatori);
            this.pnlSidebar.Controls.Add(this.btnTratamente);
            this.pnlSidebar.Controls.Add(this.btnProductie);
            this.pnlSidebar.Controls.Add(this.btnAnimale);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 60);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(150, 390);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnSetari
            // 
            this.btnSetari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetari.ForeColor = System.Drawing.Color.White;
            this.btnSetari.Location = new System.Drawing.Point(0, 220);
            this.btnSetari.Name = "btnSetari";
            this.btnSetari.Size = new System.Drawing.Size(150, 45);
            this.btnSetari.TabIndex = 4;
            this.btnSetari.Text = "⚙️ Setări";
            this.btnSetari.UseVisualStyleBackColor = true;
            this.btnSetari.Click += new System.EventHandler(this.btnSetari_Click_1);
            // 
            // btnUtilizatori
            // 
            this.btnUtilizatori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUtilizatori.ForeColor = System.Drawing.Color.White;
            this.btnUtilizatori.Location = new System.Drawing.Point(0, 170);
            this.btnUtilizatori.Name = "btnUtilizatori";
            this.btnUtilizatori.Size = new System.Drawing.Size(150, 45);
            this.btnUtilizatori.TabIndex = 3;
            this.btnUtilizatori.Text = "🥛 Producție";
            this.btnUtilizatori.UseVisualStyleBackColor = true;
            this.btnUtilizatori.Click += new System.EventHandler(this.btnUtilizatori_Click);
            // 
            // btnTratamente
            // 
            this.btnTratamente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTratamente.ForeColor = System.Drawing.Color.White;
            this.btnTratamente.Location = new System.Drawing.Point(0, 120);
            this.btnTratamente.Name = "btnTratamente";
            this.btnTratamente.Size = new System.Drawing.Size(150, 45);
            this.btnTratamente.TabIndex = 2;
            this.btnTratamente.Text = "💊 Tratamente";
            this.btnTratamente.UseVisualStyleBackColor = true;
            this.btnTratamente.Click += new System.EventHandler(this.btnTratamente_Click_1);
            // 
            // btnProductie
            // 
            this.btnProductie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductie.ForeColor = System.Drawing.Color.White;
            this.btnProductie.Location = new System.Drawing.Point(0, 70);
            this.btnProductie.Name = "btnProductie";
            this.btnProductie.Size = new System.Drawing.Size(150, 45);
            this.btnProductie.TabIndex = 1;
            this.btnProductie.Text = "👤 Utilizatori";
            this.btnProductie.UseVisualStyleBackColor = true;
            this.btnProductie.Click += new System.EventHandler(this.btnProductie_Click);
            // 
            // btnAnimale
            // 
            this.btnAnimale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnimale.ForeColor = System.Drawing.Color.White;
            this.btnAnimale.Location = new System.Drawing.Point(0, 20);
            this.btnAnimale.Name = "btnAnimale";
            this.btnAnimale.Size = new System.Drawing.Size(150, 45);
            this.btnAnimale.TabIndex = 0;
            this.btnAnimale.Text = "🐄 Animale";
            this.btnAnimale.UseVisualStyleBackColor = true;
            this.btnAnimale.Click += new System.EventHandler(this.btnAnimale_Click_1);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.White;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(150, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(650, 390);
            this.pnlContent.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnSetari;
        private System.Windows.Forms.Button btnUtilizatori;
        private System.Windows.Forms.Button btnTratamente;
        private System.Windows.Forms.Button btnProductie;
        private System.Windows.Forms.Button btnAnimale;
        private System.Windows.Forms.Panel pnlContent;
    }
}