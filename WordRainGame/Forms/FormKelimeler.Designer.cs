namespace WordRainGame.Forms
{
    partial class FormKelimeler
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
            panel1 = new Panel();
            btnTopluYukle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            cmbZorluk = new ComboBox();
            txtKelime = new TextBox();
            dgvKelimeler = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKelimeler).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnTopluYukle);
            panel1.Controls.Add(btnSil);
            panel1.Controls.Add(btnGuncelle);
            panel1.Controls.Add(btnEkle);
            panel1.Controls.Add(cmbZorluk);
            panel1.Controls.Add(txtKelime);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(644, 100);
            panel1.TabIndex = 0;
            // 
            // btnTopluYukle
            // 
            btnTopluYukle.Location = new Point(495, 59);
            btnTopluYukle.Name = "btnTopluYukle";
            btnTopluYukle.Size = new Size(137, 23);
            btnTopluYukle.TabIndex = 5;
            btnTopluYukle.Text = ".txt Dosyasından Yükle";
            btnTopluYukle.UseVisualStyleBackColor = true;
            btnTopluYukle.Click += btnTopluYukle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(399, 59);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(522, 12);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 23);
            btnGuncelle.TabIndex = 3;
            btnGuncelle.Text = "Guncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(399, 12);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 23);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // cmbZorluk
            // 
            cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbZorluk.FormattingEnabled = true;
            cmbZorluk.Items.AddRange(new object[] { "Kolay", "Orta", "Zor" });
            cmbZorluk.Location = new Point(187, 12);
            cmbZorluk.Name = "cmbZorluk";
            cmbZorluk.Size = new Size(121, 23);
            cmbZorluk.TabIndex = 1;
            // 
            // txtKelime
            // 
            txtKelime.Location = new Point(12, 12);
            txtKelime.Name = "txtKelime";
            txtKelime.Size = new Size(100, 23);
            txtKelime.TabIndex = 0;
            // 
            // dgvKelimeler
            // 
            dgvKelimeler.AllowUserToAddRows = false;
            dgvKelimeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKelimeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKelimeler.Location = new Point(12, 106);
            dgvKelimeler.MultiSelect = false;
            dgvKelimeler.Name = "dgvKelimeler";
            dgvKelimeler.ReadOnly = true;
            dgvKelimeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKelimeler.Size = new Size(240, 323);
            dgvKelimeler.TabIndex = 1;
            dgvKelimeler.CellClick += dgvKelimeler_CellClick;
            // 
            // FormKelimeler
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 46);
            ClientSize = new Size(644, 441);
            Controls.Add(dgvKelimeler);
            Controls.Add(panel1);
            Name = "FormKelimeler";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Word Rain - Kelime Yönetimi";
            Load += FormKelimeler_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKelimeler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnTopluYukle;
        private Button btnSil;
        private Button btnGuncelle;
        private Button btnEkle;
        private ComboBox cmbZorluk;
        private TextBox txtKelime;
        private DataGridView dgvKelimeler;
    }
}