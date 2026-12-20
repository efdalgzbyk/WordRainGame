namespace WordRainGame.Forms
{
    partial class FormOyun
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
            components = new System.ComponentModel.Container();
            pnlUst = new Panel();
            lblSkor = new Label();
            lblSeviye = new Label();
            lblcan = new Label();
            btnDuraklat = new Button();
            pnlOyunAlani = new Panel();
            pnlAlt = new Panel();
            pnlTehlikeCizgisi = new Panel();
            tmrUret = new System.Windows.Forms.Timer(components);
            tmrHareket = new System.Windows.Forms.Timer(components);
            txtGiris = new TextBox();
            pnlUst.SuspendLayout();
            pnlOyunAlani.SuspendLayout();
            pnlAlt.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(43, 43, 60);
            pnlUst.Controls.Add(btnDuraklat);
            pnlUst.Controls.Add(lblcan);
            pnlUst.Controls.Add(lblSeviye);
            pnlUst.Controls.Add(lblSkor);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.MaximumSize = new Size(0, 50);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(884, 50);
            pnlUst.TabIndex = 0;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Location = new Point(37, 16);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(42, 15);
            lblSkor.TabIndex = 0;
            lblSkor.Text = "Skor: 0";
            // 
            // lblSeviye
            // 
            lblSeviye.AutoSize = true;
            lblSeviye.Location = new Point(275, 16);
            lblSeviye.Name = "lblSeviye";
            lblSeviye.Size = new Size(92, 15);
            lblSeviye.TabIndex = 1;
            lblSeviye.Text = "Seviye: 1 (Kolay)";
            // 
            // lblcan
            // 
            lblcan.AutoSize = true;
            lblcan.BackColor = Color.FromArgb(255, 85, 85);
            lblcan.Location = new Point(499, 16);
            lblcan.Name = "lblcan";
            lblcan.Size = new Size(74, 15);
            lblcan.TabIndex = 2;
            lblcan.Text = "Can: ♥♥♥♥♥";
            // 
            // btnDuraklat
            // 
            btnDuraklat.Location = new Point(774, 12);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(98, 23);
            btnDuraklat.TabIndex = 3;
            btnDuraklat.Text = "Duraklat (P)";
            btnDuraklat.UseVisualStyleBackColor = true;
            btnDuraklat.Click += btnDuraklat_Click;
            // 
            // pnlOyunAlani
            // 
            pnlOyunAlani.Controls.Add(pnlTehlikeCizgisi);
            pnlOyunAlani.Controls.Add(pnlAlt);
            pnlOyunAlani.Dock = DockStyle.Fill;
            pnlOyunAlani.Location = new Point(0, 50);
            pnlOyunAlani.Name = "pnlOyunAlani";
            pnlOyunAlani.Size = new Size(884, 531);
            pnlOyunAlani.TabIndex = 1;
            // 
            // pnlAlt
            // 
            pnlAlt.BackColor = Color.FromArgb(43, 43, 60);
            pnlAlt.Controls.Add(txtGiris);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 466);
            pnlAlt.MaximumSize = new Size(0, 65);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(884, 65);
            pnlAlt.TabIndex = 0;
            // 
            // pnlTehlikeCizgisi
            // 
            pnlTehlikeCizgisi.BackColor = Color.FromArgb(255, 85, 85);
            pnlTehlikeCizgisi.Dock = DockStyle.Bottom;
            pnlTehlikeCizgisi.Location = new Point(0, 462);
            pnlTehlikeCizgisi.MaximumSize = new Size(0, 4);
            pnlTehlikeCizgisi.Name = "pnlTehlikeCizgisi";
            pnlTehlikeCizgisi.Size = new Size(884, 4);
            pnlTehlikeCizgisi.TabIndex = 1;
            // 
            // tmrUret
            // 
            tmrUret.Interval = 2200;
            tmrUret.Tick += tmrUret_Tick;
            // 
            // tmrHareket
            // 
            tmrHareket.Interval = 40;
            tmrHareket.Tick += tmrHareket_Tick;
            // 
            // txtGiris
            // 
            txtGiris.Font = new Font("Segoe UI", 16F);
            txtGiris.Location = new Point(385, 6);
            txtGiris.Name = "txtGiris";
            txtGiris.Size = new Size(100, 36);
            txtGiris.TabIndex = 0;
            txtGiris.TextChanged += txtGiris_TextChanged;
            txtGiris.KeyDown += txtGiris_KeyDown;
            // 
            // FormOyun
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 46);
            ClientSize = new Size(884, 581);
            Controls.Add(pnlOyunAlani);
            Controls.Add(pnlUst);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            Name = "FormOyun";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WordRain - Oyun";
            FormClosing += FormOyun_FormClosing;
            Load += FormOyun_Load;
            KeyDown += FormOyun_KeyDown;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlOyunAlani.ResumeLayout(false);
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUst;
        private Label lblcan;
        private Label lblSeviye;
        private Label lblSkor;
        private Button btnDuraklat;
        private Panel pnlOyunAlani;
        private Panel pnlTehlikeCizgisi;
        private Panel pnlAlt;
        private System.Windows.Forms.Timer tmrUret;
        private System.Windows.Forms.Timer tmrHareket;
        private TextBox txtGiris;
    }
}