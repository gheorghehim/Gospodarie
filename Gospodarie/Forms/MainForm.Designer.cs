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
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSetari = new System.Windows.Forms.Button();
            this.btnUtilizatori = new System.Windows.Forms.Button();
            this.btnTratamente = new System.Windows.Forms.Button();
            this.btnProductie = new System.Windows.Forms.Button();
            this.btnAnimale = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalAnimale = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTotalTratamente = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1237, 78);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.AutoEllipsis = true;
            this.btnLogout.AutoSize = true;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1140, 32);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(95, 40);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Ieșire";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(0, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Padding = new System.Windows.Forms.Padding(5, 10, 0, 0);
            this.lblUser.Size = new System.Drawing.Size(152, 32);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "👤 Gheorghe C";
            this.lblUser.Click += new System.EventHandler(this.lblUser_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(432, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(485, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "🐄 Gospodărie Animale";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoEllipsis = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.label6.Location = new System.Drawing.Point(339, 155);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(389, 36);
            this.label6.TabIndex = 3;
            this.label6.Text = "🌿 Bun venit în AgriManager!";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.pnlSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSidebar.Controls.Add(this.btnSetari);
            this.pnlSidebar.Controls.Add(this.btnUtilizatori);
            this.pnlSidebar.Controls.Add(this.btnTratamente);
            this.pnlSidebar.Controls.Add(this.btnProductie);
            this.pnlSidebar.Controls.Add(this.btnAnimale);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 78);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(170, 358);
            this.pnlSidebar.TabIndex = 1;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // btnSetari
            // 
            this.btnSetari.FlatAppearance.BorderSize = 0;
            this.btnSetari.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen;
            this.btnSetari.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetari.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSetari.ForeColor = System.Drawing.Color.White;
            this.btnSetari.Location = new System.Drawing.Point(-2, 224);
            this.btnSetari.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSetari.Name = "btnSetari";
            this.btnSetari.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnSetari.Size = new System.Drawing.Size(171, 50);
            this.btnSetari.TabIndex = 4;
            this.btnSetari.Text = "⚙️ Setări";
            this.btnSetari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetari.UseVisualStyleBackColor = true;
            this.btnSetari.Click += new System.EventHandler(this.btnSetari_Click_1);
            // 
            // btnUtilizatori
            // 
            this.btnUtilizatori.FlatAppearance.BorderSize = 0;
            this.btnUtilizatori.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen;
            this.btnUtilizatori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUtilizatori.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnUtilizatori.ForeColor = System.Drawing.Color.White;
            this.btnUtilizatori.Location = new System.Drawing.Point(-2, 174);
            this.btnUtilizatori.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUtilizatori.Name = "btnUtilizatori";
            this.btnUtilizatori.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnUtilizatori.Size = new System.Drawing.Size(171, 50);
            this.btnUtilizatori.TabIndex = 3;
            this.btnUtilizatori.Text = "👤 Utilizatori";
            this.btnUtilizatori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUtilizatori.UseVisualStyleBackColor = true;
            this.btnUtilizatori.Click += new System.EventHandler(this.btnUtilizatori_Click);
            // 
            // btnTratamente
            // 
            this.btnTratamente.FlatAppearance.BorderSize = 0;
            this.btnTratamente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen;
            this.btnTratamente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTratamente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTratamente.ForeColor = System.Drawing.Color.White;
            this.btnTratamente.Location = new System.Drawing.Point(-2, 125);
            this.btnTratamente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTratamente.Name = "btnTratamente";
            this.btnTratamente.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnTratamente.Size = new System.Drawing.Size(171, 50);
            this.btnTratamente.TabIndex = 2;
            this.btnTratamente.Text = "💊 Tratamente";
            this.btnTratamente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTratamente.UseVisualStyleBackColor = true;
            this.btnTratamente.Click += new System.EventHandler(this.btnTratamente_Click_1);
            // 
            // btnProductie
            // 
            this.btnProductie.FlatAppearance.BorderSize = 0;
            this.btnProductie.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen;
            this.btnProductie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductie.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnProductie.ForeColor = System.Drawing.Color.White;
            this.btnProductie.Location = new System.Drawing.Point(-2, 74);
            this.btnProductie.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnProductie.Name = "btnProductie";
            this.btnProductie.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnProductie.Size = new System.Drawing.Size(171, 50);
            this.btnProductie.TabIndex = 1;
            this.btnProductie.Text = "🥛 Producție";
            this.btnProductie.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductie.UseVisualStyleBackColor = true;
            this.btnProductie.Click += new System.EventHandler(this.btnProductie_Click);
            // 
            // btnAnimale
            // 
            this.btnAnimale.FlatAppearance.BorderSize = 0;
            this.btnAnimale.FlatAppearance.MouseOverBackColor = System.Drawing.Color.ForestGreen;
            this.btnAnimale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnimale.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAnimale.ForeColor = System.Drawing.Color.White;
            this.btnAnimale.Location = new System.Drawing.Point(-2, 24);
            this.btnAnimale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAnimale.Name = "btnAnimale";
            this.btnAnimale.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnAnimale.Size = new System.Drawing.Size(171, 50);
            this.btnAnimale.TabIndex = 0;
            this.btnAnimale.Text = "🐄 Animale";
            this.btnAnimale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnimale.UseVisualStyleBackColor = true;
            this.btnAnimale.Click += new System.EventHandler(this.btnAnimale_Click_1);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContent.Controls.Add(this.label6);
            this.pnlContent.Controls.Add(this.tableLayoutPanel1);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(170, 78);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1067, 358);
            this.pnlContent.TabIndex = 2;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1065, 148);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblTotalAnimale);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(13, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(328, 124);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(326, 62);
            this.label2.TabIndex = 0;
            this.label2.Text = "🐄 Animale";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalAnimale
            // 
            this.lblTotalAnimale.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalAnimale.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalAnimale.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTotalAnimale.Location = new System.Drawing.Point(0, 60);
            this.lblTotalAnimale.Name = "lblTotalAnimale";
            this.lblTotalAnimale.Size = new System.Drawing.Size(326, 62);
            this.lblTotalAnimale.TabIndex = 1;
            this.lblTotalAnimale.Text = "0";
            this.lblTotalAnimale.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalAnimale.Click += new System.EventHandler(this.lblTotalAnimale_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.lblTotalTratamente);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(367, 12);
            this.panel2.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(329, 124);
            this.panel2.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(327, 62);
            this.label3.TabIndex = 0;
            this.label3.Text = "💊 Tratamente active";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblTotalTratamente
            // 
            this.lblTotalTratamente.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalTratamente.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalTratamente.ForeColor = System.Drawing.Color.Orange;
            this.lblTotalTratamente.Location = new System.Drawing.Point(0, 60);
            this.lblTotalTratamente.Name = "lblTotalTratamente";
            this.lblTotalTratamente.Size = new System.Drawing.Size(327, 62);
            this.lblTotalTratamente.TabIndex = 1;
            this.lblTotalTratamente.Text = "0";
            this.lblTotalTratamente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalTratamente.Click += new System.EventHandler(this.lblTotalTratamente_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(722, 12);
            this.panel3.Margin = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(330, 124);
            this.panel3.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(328, 62);
            this.label4.TabIndex = 0;
            this.label4.Text = "🥛 Producție azi";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.label5.Location = new System.Drawing.Point(0, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(328, 62);
            this.label5.TabIndex = 1;
            this.label5.Text = "0 L  |  0 kg  |  0 buc";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1237, 436);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTotalAnimale;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalTratamente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnSetari;
        private System.Windows.Forms.Button btnUtilizatori;
        private System.Windows.Forms.Button btnTratamente;
        private System.Windows.Forms.Button btnProductie;
        private System.Windows.Forms.Button btnAnimale;
        private System.Windows.Forms.Label lblUser;
    }
}