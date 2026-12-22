using System;
using System.Windows.Forms;
using WordRainGame.Data;
using WordRainGame.Models;

namespace WordRainGame.Forms
{
    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
            //Enter tusuna basildiginda otomatik olarak btnGiris Id li butonun tiklanmasini saglar...
            this.AcceptButton = btnGiris;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // Girilen bilgileri tutariz...
            string kadi = txtGirisYap.Text.Trim();
            string sifre = txtGSifre.Text.Trim();

            //Eger bos kalirsa uyari dondur..
            if(string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre))
            {
                //Hata mesaj kutusunu gonder...
                MessageBox.Show("Lutfen kullanici adi veya sifreyi doldurun", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //DatabaseHelper e aldigimiz bilgileri gonderiyoruz.
            var sonuc = DatabaseHelper.GirisYap(kadi, sifre);

            if (sonuc.Basarili)
            {
                //oturum bilgileri olusturup FormAna ya gonderiyoruz..
                OturumBilgisi oturum = new OturumBilgisi(sonuc.Id, sonuc.KullaniciAdi);
                FormAna formAna = new FormAna(oturum);

                this.Hide();
                formAna.FormClosed += (s, args) => this.Close(); //FormAna kapaninca uygulama tamamamen kapatilir..
                formAna.Show(); // FormuAna penceresini acar..
            }
            else
            {
                //hata mesajini goster..
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Kayitolbtn_Click(object sender, EventArgs e)
        {
            //kayit bilgileri almak....
            string kadi = txtKKadi.Text.Trim();
            string sifre = txtKSifre.Text;
            string sifreTekrar = txtKSifreTekrar.Text;

            //Hata mesaji dondur..
            if(string.IsNullOrWhiteSpace(kadi) || string.IsNullOrWhiteSpace(sifre) || string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MessageBox.Show("Lutfen tum alanlari doldurunuz.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Gereksinimler..
            if(kadi.Length<3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // sifre dogru aliniyormu deBug : MessageBox.Show($"Şifre: [{sifre}] (Uzunluk: {sifre.Length})\nTekrar: [{sifreTekrar}] (Uzunluk: {sifreTekrar.Length})");
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle eşleşmiyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool basarili = DatabaseHelper.KayitOl(kadi, sifre, out string hata);

            if (basarili)
            {
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //Kullanici yi giris yap kismina yonlendirip adini dolduralim..
                txtGirisYap.Text = kadi;
                txtGSifre.Clear();
                txtKKadi.Clear();
                txtKSifre.Clear();
                txtKSifreTekrar.Clear();
                TabControlGiris.SelectedTab = tabGiris;
                txtGSifre.Focus();
            }
            else
            {
                MessageBox.Show(hata, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
