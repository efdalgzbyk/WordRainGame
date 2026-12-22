using System;
using System.Windows.Forms;
using WordRainGame.Data;

namespace WordRainGame.Forms
{
    public partial class FormKelimeler : Form
    {
        private int _seciliId = -1;

        public FormKelimeler()
        {
            InitializeComponent();
        }

        private void FormKelimeler_Load(object sender, EventArgs e)
        {
            cmbZorluk.SelectedIndex = 0;
            KelimeleriYukle();
        }


        private void KelimeleriYukle()
        {
            dgvKelimeler.DataSource = null;
            dgvKelimeler.DataSource = DatabaseHelper.TumKelimleriGetir();

            if (dgvKelimeler.Columns.Count > 0)
            {
                dgvKelimeler.Columns["Id"].Visible = false; //Id yi kullanici gormemesi icin
                dgvKelimeler.Columns["Metin"].HeaderText = "Kelime";
                dgvKelimeler.Columns["Zorluk"].HeaderText = "Zorluk Seviyesi";
            }

            _seciliId = -1;

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string kelime = txtKelime.Text.Trim();
            string Zorluk = cmbZorluk.SelectedItem?.ToString() ?? "Kolay";


            if (string.IsNullOrWhiteSpace(kelime))
            {
                MessageBox.Show("Lütfen eklenecek kelimeyi yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool eklendi = DatabaseHelper.KelimeEkle(kelime, Zorluk);
            if (eklendi)
            {
                txtKelime.Clear();
                KelimeleriYukle();
            }
            else
            {
                MessageBox.Show("Bu kelime zaten veritabanında mevcut.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliId == -1)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek kelimeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kelime = txtKelime.Text.Trim();
            string Zorluk = cmbZorluk.SelectedItem?.ToString() ?? "Kolay";

            if (string.IsNullOrWhiteSpace(kelime))
            {
                MessageBox.Show("Lütfen tablodan güncellenecek kelimeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DatabaseHelper.KelimeGuncelle(_seciliId, kelime, Zorluk);
            txtKelime.Clear();
            KelimeleriYukle();

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliId == -1)
            {
                MessageBox.Show("Lütfen tablodan silinecek kelimeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var onay = MessageBox.Show("Seçili kelimeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                DatabaseHelper.KelimeSil(_seciliId);
                txtKelime.Clear();
                KelimeleriYukle();
            }
        }

        private void btnTopluYukle_Click(object sender, EventArgs e)
        {
            string zorluk = cmbZorluk.SelectedItem?.ToString() ?? "Kolay";
            var kelimeler = FileExportHelper.DosyadanKelimeOku();

            if (kelimeler.Count == 0) return;

            int eklenenSayisi = 0;
            foreach (var k in kelimeler)
            {
                if (DatabaseHelper.KelimeEkle(k, zorluk))
                {
                    eklenenSayisi++;
                }
            }
            KelimeleriYukle();
            MessageBox.Show($"{eklenenSayisi} yeni kelime '{zorluk}' seviyesine eklendi.", "Toplu Yükleme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }

        private void dgvKelimeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            var row = dgvKelimeler.Rows[e.RowIndex];
            _seciliId = Convert.ToInt32(row.Cells["Id"].Value);
            txtKelime.Text = row.Cells["Metin"].Value?.ToString() ?? "";
            cmbZorluk.SelectedItem = row.Cells["Zorluk"].Value?.ToString() ?? "Kolay";

        }




    }
}
