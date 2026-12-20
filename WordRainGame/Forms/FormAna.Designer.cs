namespace WordRainGame.Forms
{
    partial class FormAna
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
            MenuStrip = new MenuStrip();
            oYUNToolStripMenuItem = new ToolStripMenuItem();
            menuYeniOyun = new ToolStripMenuItem();
            menuCikis = new ToolStripMenuItem();
            vERILERToolStripMenuItem = new ToolStripMenuItem();
            menuIstatistik = new ToolStripMenuItem();
            menuKelimeler = new ToolStripMenuItem();
            hESAPToolStripMenuItem = new ToolStripMenuItem();
            menuOturumKapat = new ToolStripMenuItem();
            lblHosgeldin = new Label();
            lblRekor = new Label();
            cmbZorluk = new ComboBox();
            btnOyna = new Button();
            dgvLiderlik = new DataGridView();
            MenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiderlik).BeginInit();
            SuspendLayout();
            // 
            // MenuStrip
            // 
            MenuStrip.Items.AddRange(new ToolStripItem[] { oYUNToolStripMenuItem, vERILERToolStripMenuItem, hESAPToolStripMenuItem });
            MenuStrip.Location = new Point(0, 0);
            MenuStrip.Name = "MenuStrip";
            MenuStrip.Size = new Size(784, 24);
            MenuStrip.TabIndex = 0;
            MenuStrip.Text = "menuStrip1";
            // 
            // oYUNToolStripMenuItem
            // 
            oYUNToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuYeniOyun, menuCikis });
            oYUNToolStripMenuItem.Name = "oYUNToolStripMenuItem";
            oYUNToolStripMenuItem.Size = new Size(52, 20);
            oYUNToolStripMenuItem.Text = "OYUN";
            // 
            // menuYeniOyun
            // 
            menuYeniOyun.Name = "menuYeniOyun";
            menuYeniOyun.Size = new Size(180, 22);
            menuYeniOyun.Text = "Yeni Oyun Baslat";
            menuYeniOyun.Click += menuYeniOyun_Click;
            // 
            // menuCikis
            // 
            menuCikis.Name = "menuCikis";
            menuCikis.Size = new Size(180, 22);
            menuCikis.Text = "Cikis";
            menuCikis.Click += menuCikis_Click;
            // 
            // vERILERToolStripMenuItem
            // 
            vERILERToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuIstatistik, menuKelimeler });
            vERILERToolStripMenuItem.Name = "vERILERToolStripMenuItem";
            vERILERToolStripMenuItem.Size = new Size(61, 20);
            vERILERToolStripMenuItem.Text = "VERILER";
            // 
            // menuIstatistik
            // 
            menuIstatistik.Name = "menuIstatistik";
            menuIstatistik.Size = new Size(180, 22);
            menuIstatistik.Text = "İstatistikler & Grafikler";
            menuIstatistik.Click += menuIstatistik_Click;
            // 
            // menuKelimeler
            // 
            menuKelimeler.Name = "menuKelimeler";
            menuKelimeler.Size = new Size(180, 22);
            menuKelimeler.Text = "Kelime Yönetimi";
            menuKelimeler.Click += menuKelimeler_Click;
            // 
            // hESAPToolStripMenuItem
            // 
            hESAPToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menuOturumKapat });
            hESAPToolStripMenuItem.Name = "hESAPToolStripMenuItem";
            hESAPToolStripMenuItem.Size = new Size(55, 20);
            hESAPToolStripMenuItem.Text = "HESAP";
            // 
            // menuOturumKapat
            // 
            menuOturumKapat.Name = "menuOturumKapat";
            menuOturumKapat.Size = new Size(180, 22);
            menuOturumKapat.Text = "Oturumu Kapat";
            menuOturumKapat.Click += menuOturumKapat_Click;
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.AutoSize = true;
            lblHosgeldin.Location = new Point(20, 70);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(70, 15);
            lblHosgeldin.TabIndex = 1;
            lblHosgeldin.Text = "Oyuncu Adi";
            // 
            // lblRekor
            // 
            lblRekor.AutoSize = true;
            lblRekor.Location = new Point(20, 127);
            lblRekor.Name = "lblRekor";
            lblRekor.Size = new Size(85, 15);
            lblRekor.TabIndex = 2;
            lblRekor.Text = "En yuksek Skor";
            // 
            // cmbZorluk
            // 
            cmbZorluk.FormattingEnabled = true;
            cmbZorluk.Items.AddRange(new object[] { "Kolay", "Orta", "Zor" });
            cmbZorluk.Location = new Point(616, 70);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Size = new Size(121, 23);
            cmbZorluk.TabIndex = 3;
            // 
            // btnOyna
            // 
            btnOyna.Location = new Point(642, 153);
            btnOyna.Name = "btnOyna";
            btnOyna.Size = new Size(75, 23);
            btnOyna.TabIndex = 4;
            btnOyna.Text = "OyunBaslat";
            btnOyna.UseVisualStyleBackColor = true;
            btnOyna.Click += btnOyna_Click;
            // 
            // dgvLiderlik
            // 
            dgvLiderlik.AllowUserToAddRows = false;
            dgvLiderlik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiderlik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLiderlik.Location = new Point(249, 70);
            dgvLiderlik.Name = "dgvLiderlik";
            dgvLiderlik.ReadOnly = true;
            dgvLiderlik.Size = new Size(240, 150);
            dgvLiderlik.TabIndex = 5;
            // 
            // FormAna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 481);
            Controls.Add(dgvLiderlik);
            Controls.Add(btnOyna);
            Controls.Add(cmbZorluk);
            Controls.Add(lblRekor);
            Controls.Add(lblHosgeldin);
            Controls.Add(MenuStrip);
            MainMenuStrip = MenuStrip;
            Name = "FormAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Word Rain - Ana Menü";
            Load += FormAna_Load;
            MenuStrip.ResumeLayout(false);
            MenuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiderlik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MenuStrip;
        private ToolStripMenuItem oYUNToolStripMenuItem;
        private ToolStripMenuItem meniYeniOyunToolStripMenuItem;
        private ToolStripMenuItem vERILERToolStripMenuItem;
        private ToolStripMenuItem hESAPToolStripMenuItem;
        private ToolStripMenuItem menuCikis;
        private ToolStripMenuItem menuIstatistik;
        private ToolStripMenuItem menuKelimeler;
        private ToolStripMenuItem menuOturumKapat;
        private ToolStripMenuItem menuYeniOyun;
        private Label lblHosgeldin;
        private Label lblRekor;
        private ComboBox cmbZorluk;
        private Button btnOyna;
        private DataGridView dgvLiderlik;
    }
}