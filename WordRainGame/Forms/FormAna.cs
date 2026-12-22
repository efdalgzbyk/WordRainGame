using System;
using System.Windows.Forms;
using WordRainGame.Data;
using WordRainGame.Models;

namespace WordRainGame.Forms
{
    public partial class FormAna : Form
    {
        private readonly OturumBilgisi _oturum;
        public FormAna(Models.OturumBilgisi oturum) //oturum args yerlestiriyoruz..
        {
            InitializeComponent();
            _oturum = oturum;
        }

        private void FormAna_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = $"Hos geldin , {_oturum.KullaniciAdi}";
            cmbZorluk.SelectedIndex = 0;
            VerileriYenile();
        }

        private void VerileriYenile()
        {
            int rekor = DatabaseHelper.KullaniciRekorGetir(_oturum.KullaniciId);
            lblRekor.Text = $"En yuksek skor :{rekor}";

            dgvLiderlik.DataSource = null;
            dgvLiderlik.DataSource = DatabaseHelper.EnIyiSkorlariGetir(10);

            if (dgvLiderlik.Columns.Count > 0)
            {
                dgvLiderlik.Columns["OyuncuAdi"].HeaderText = "Oyuncu";
                dgvLiderlik.Columns["Skor"].HeaderText = "Skor";
                dgvLiderlik.Columns["UlasilanSeviye"].HeaderText = "Seviye";
                dgvLiderlik.Columns["Tarih"].HeaderText = "Tarih";
            }
        }

        private void OyunuBaslat()
        {
            string seciliZorluk = cmbZorluk.SelectedItem?.ToString() ?? "Kolay";
            FormOyun formOyun = new FormOyun(_oturum, seciliZorluk); //FormOyun a parametreleri koyulacak

            formOyun.ShowDialog();
            VerileriYenile();
        }

        private void btnOyna_Click(object sender, EventArgs e) => OyunuBaslat();

        private void menuYeniOyun_Click(object sender, EventArgs e) => OyunuBaslat();

        private void menuIstatistik_Click(object sender, EventArgs e)
        {
            FormIstatistik formIstatistik = new FormIstatistik(_oturum);
            formIstatistik.ShowDialog();
        }

        private void menuKelimeler_Click(object sender, EventArgs e)
        {
            FormKelimeler formKelimeler = new FormKelimeler();
            formKelimeler.ShowDialog();
        }

        private void menuOturumKapat_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void menuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
