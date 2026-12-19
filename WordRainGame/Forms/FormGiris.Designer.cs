namespace WordRainGame.Forms
{
    partial class FormGiris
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
            tabsecim = new TabControl();
            tabGiris = new TabPage();
            Girisbtn = new TextBox();
            btnGiris = new Button();
            txtGirisSifre = new Label();
            txtGirisKadi = new Label();
            tabKayit = new TabPage();
            textBox3 = new TextBox();
            txtKayitSifreTekrar = new Label();
            txtKayitSifre = new Label();
            txtKayitKadi = new Label();
            Kayitolbtn = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblKayit = new TextBox();
            tabsecim.SuspendLayout();
            tabGiris.SuspendLayout();
            tabKayit.SuspendLayout();
            SuspendLayout();
            // 
            // tabsecim
            // 
            tabsecim.Controls.Add(tabGiris);
            tabsecim.Controls.Add(tabKayit);
            tabsecim.Dock = DockStyle.Fill;
            tabsecim.Location = new Point(0, 0);
            tabsecim.Name = "tabsecim";
            tabsecim.SelectedIndex = 0;
            tabsecim.Size = new Size(404, 321);
            tabsecim.TabIndex = 0;
            // 
            // tabGiris
            // 
            tabGiris.Controls.Add(lblKayit);
            tabGiris.Controls.Add(Girisbtn);
            tabGiris.Controls.Add(btnGiris);
            tabGiris.Controls.Add(txtGirisSifre);
            tabGiris.Controls.Add(txtGirisKadi);
            tabGiris.Location = new Point(4, 24);
            tabGiris.Name = "tabGiris";
            tabGiris.Padding = new Padding(3);
            tabGiris.Size = new Size(396, 293);
            tabGiris.TabIndex = 0;
            tabGiris.Text = "Giris yap";
            tabGiris.UseVisualStyleBackColor = true;
            // 
            // Girisbtn
            // 
            Girisbtn.Location = new Point(155, 47);
            Girisbtn.Name = "Girisbtn";
            Girisbtn.Size = new Size(100, 23);
            Girisbtn.TabIndex = 3;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(168, 124);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(75, 23);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "Giris Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // txtGirisSifre
            // 
            txtGirisSifre.AutoSize = true;
            txtGirisSifre.Location = new Point(48, 93);
            txtGirisSifre.Name = "txtGirisSifre";
            txtGirisSifre.Size = new Size(30, 15);
            txtGirisSifre.TabIndex = 1;
            txtGirisSifre.Text = "Sifre";
            // 
            // txtGirisKadi
            // 
            txtGirisKadi.AutoSize = true;
            txtGirisKadi.Location = new Point(48, 47);
            txtGirisKadi.Name = "txtGirisKadi";
            txtGirisKadi.Size = new Size(73, 15);
            txtGirisKadi.TabIndex = 0;
            txtGirisKadi.Text = "Kullanici Adi";
            // 
            // tabKayit
            // 
            tabKayit.Controls.Add(textBox3);
            tabKayit.Controls.Add(txtKayitSifreTekrar);
            tabKayit.Controls.Add(txtKayitSifre);
            tabKayit.Controls.Add(txtKayitKadi);
            tabKayit.Controls.Add(Kayitolbtn);
            tabKayit.Controls.Add(textBox2);
            tabKayit.Controls.Add(textBox1);
            tabKayit.Location = new Point(4, 24);
            tabKayit.Name = "tabKayit";
            tabKayit.Padding = new Padding(3);
            tabKayit.Size = new Size(396, 293);
            tabKayit.TabIndex = 1;
            tabKayit.Text = "Kayit ol";
            tabKayit.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(148, 135);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 6;
            textBox3.UseSystemPasswordChar = true;
            // 
            // txtKayitSifreTekrar
            // 
            txtKayitSifreTekrar.AutoSize = true;
            txtKayitSifreTekrar.Location = new Point(45, 143);
            txtKayitSifreTekrar.Name = "txtKayitSifreTekrar";
            txtKayitSifreTekrar.Size = new Size(65, 15);
            txtKayitSifreTekrar.TabIndex = 5;
            txtKayitSifreTekrar.Text = "Sifre Tekrar";
            // 
            // txtKayitSifre
            // 
            txtKayitSifre.AutoSize = true;
            txtKayitSifre.Location = new Point(45, 99);
            txtKayitSifre.Name = "txtKayitSifre";
            txtKayitSifre.Size = new Size(30, 15);
            txtKayitSifre.TabIndex = 4;
            txtKayitSifre.Text = "Sifre";
            txtKayitSifre.Click += label2_Click;
            // 
            // txtKayitKadi
            // 
            txtKayitKadi.AutoSize = true;
            txtKayitKadi.Location = new Point(45, 50);
            txtKayitKadi.Name = "txtKayitKadi";
            txtKayitKadi.Size = new Size(38, 15);
            txtKayitKadi.TabIndex = 3;
            txtKayitKadi.Text = "label1";
            // 
            // Kayitolbtn
            // 
            Kayitolbtn.Location = new Point(162, 164);
            Kayitolbtn.Name = "Kayitolbtn";
            Kayitolbtn.Size = new Size(75, 23);
            Kayitolbtn.TabIndex = 2;
            Kayitolbtn.Text = "Kayit ol";
            Kayitolbtn.UseVisualStyleBackColor = true;
            Kayitolbtn.Click += Kayitolbtn_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(148, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 1;
            textBox2.UseSystemPasswordChar = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(148, 42);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // lblKayit
            // 
            lblKayit.Location = new Point(155, 95);
            lblKayit.Name = "lblKayit";
            lblKayit.Size = new Size(100, 23);
            lblKayit.TabIndex = 4;
            // 
            // FormGiris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 46);
            ClientSize = new Size(404, 321);
            Controls.Add(tabsecim);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Word Rain - Giriş";
            tabsecim.ResumeLayout(false);
            tabGiris.ResumeLayout(false);
            tabGiris.PerformLayout();
            tabKayit.ResumeLayout(false);
            tabKayit.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabsecim;
        private TabPage tabGiris;
        private Label txtGirisSifre;
        private Label txtGirisKadi;
        private TabPage tabKayit;
        private TextBox Girisbtn;

        public TextBox Passbtn { get; private set; }

        private Button btnGiris;
        private Label txtKayitSifre;
        private Label txtKayitKadi;
        private Button Kayitolbtn;
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox textBox3;
        private Label txtKayitSifreTekrar;
        private TextBox lblKayit;
    }
}