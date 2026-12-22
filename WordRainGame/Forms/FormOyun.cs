using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WordRainGame.Data;
using WordRainGame.Models;

namespace WordRainGame.Forms
{
    public partial class FormOyun : Form
    {

        private readonly OturumBilgisi _oturum;
        private string _baslangicZorluk;

        private List<string> _kelimeHavuzu = new List<string>();
        private readonly List<Label> _aktifKelimeler = new List<Label>();
        private readonly Random _rnd = new Random();


        private int _skor = 0;
        private int _can = 5;
        private int _seviye = 1;
        private int _dusmeHizi = 2; // Dusme hizi .. tick
        private bool _duraklatildi = false;
        private bool _oyunBitti = false;


        /// <summary>
        /// 
        /// </summary>
        /// <param name="oturum"></param>
        /// <param name="Zorluk"></param>
        public FormOyun(OturumBilgisi oturum, string Zorluk)
        {
            InitializeComponent();
            _oturum = oturum;
            _baslangicZorluk = Zorluk;
        }

        private void FormOyun_Load(object sender, EventArgs e)
        {
            //Baslangic zorluga gore baslangic seviyesini ve hizi ayarla..
            switch (_baslangicZorluk) 
            {
                case "Orta":
                    _seviye = 2;
                    _dusmeHizi = 3;
                    tmrUret.Interval = 1700;
                    break;

                case "Zor":
                    _seviye = 3;
                    _dusmeHizi = 4;
                    tmrUret.Interval = 1200;
                    break;

                default:
                    _seviye = 1;
                    _dusmeHizi = 1;
                    tmrUret.Interval = 2200;
                    break;
             }

            _kelimeHavuzu = DatabaseHelper.KelimeleriGetir(_baslangicZorluk);
            //Eger o zorlukta veritabaninda kelime kalmamamissa guvenlik yeedk liste
            if (_kelimeHavuzu.Count == 0)
                _kelimeHavuzu = new List<string> { "kod", "veri", "yazilim", "oyun", "klavye", "ekran" };
            
            ArayuzuGuncelle();

            //Gorunur olmayan bir kontol oldugu icin Focus() parametersi false doner ve odklanma uygulanmaz. 
            //ActiveControl özelliği, form ekrana geldiğinde imlecin doğrudan txtGiris kutusuna gitmesini sağlar
            this.ActiveControl = txtGiris; //Focus()..ActiveControl fonk imleci txtbox a tasir.. 
            

            YeniKelimelerUret(); // Oyun basladiginda ilk kelimeler gelsin 
            tmrUret.Start();
            tmrHareket.Start();
        }

        private void ArayuzuGuncelle()
        {
            lblSkor.Text = $"Skor {_skor}";
            lblSeviye.Text = $"Seviye: {_seviye} ({_baslangicZorluk})";
            lblcan.Text = "Can: " + new string('♥', Math.Max(0, _can));
        }

        private void YeniKelimelerUret()
        {
            string Kelime = _kelimeHavuzu[_rnd.Next(_kelimeHavuzu.Count)];

            Label lbl = new Label
            {
                Text = Kelime,
                AutoSize = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 248, 242),
                BackColor = Color.Transparent,
                Tag = Kelime
            };

            pnlOyunAlani.Controls.Add(lbl);
            lbl.PerformLayout();

            int maxX = Math.Max(10, pnlOyunAlani.Width - lbl.Width - 20);
            lbl.Location = new Point(_rnd.Next(10, maxX), 0);

            _aktifKelimeler.Add(lbl);
        }

        private void SeviyeKontrol()
        {
            //Her 10 dogru kelimeden zorluk +1 olcak
            if (_skor > 0 && _skor % 10 == 0)
            {
                _seviye++;
                _dusmeHizi++;
                if (tmrUret.Interval > 700) tmrUret.Interval -= 200;
                if (_seviye == 2 && _baslangicZorluk == "Kolay")
                {
                    _baslangicZorluk = "Orta";
                    var yeniKelimeler = DatabaseHelper.KelimeleriGetir("Orta");
                    if (yeniKelimeler.Count > 0) _kelimeHavuzu = yeniKelimeler;
                }
                else if (_seviye == 3 && _baslangicZorluk == "Orta")
                {
                    _baslangicZorluk = "Zor";
                    var yeniKelimeler = DatabaseHelper.KelimeleriGetir("Zor");
                    if (yeniKelimeler.Count > 0) _kelimeHavuzu = yeniKelimeler;
                }
            }
        }



        private void FormOyun_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Space) DuraklatDegistir();
        }

        private void FormOyun_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrUret.Stop();
            tmrHareket.Stop();
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            DuraklatDegistir();
        }



        // Yazilan harflerle eslesen kelimleyi vurgula..
        private void txtGiris_TextChanged(object sender, EventArgs e)
        {
            string yazilan = txtGiris.Text.Trim();

            foreach (var lbl in _aktifKelimeler)
                lbl.ForeColor = Color.FromArgb(248, 248, 242);

            if (string.IsNullOrEmpty(yazilan)) return; //bos donsun

            var hedef = _aktifKelimeler
                .Where(l => l.Text.StartsWith(yazilan, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(l => l.Top)
                .FirstOrDefault();

            if (hedef != null)
                hedef.ForeColor = Color.FromArgb(139, 233, 253);
        }


        private void txtGiris_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string yazilan = txtGiris.Text.Trim();
                if (string.IsNullOrEmpty(yazilan)) return;

                var eslesen = _aktifKelimeler
                    .Where(l => l.Text.Equals(yazilan, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(l => l.Top)
                    .FirstOrDefault();

                if (eslesen != null)
                {
                    pnlOyunAlani.Controls.Remove(eslesen);
                    eslesen.Dispose();
                    _aktifKelimeler.Remove(eslesen);

                    _skor++;
                    SeviyeKontrol();
                    ArayuzuGuncelle();
                }
                txtGiris.Clear();
            }
        }


        private void tmrUret_Tick(object sender, EventArgs e)
        {
            YeniKelimelerUret();
        }


        /// <summary>
        /// Burdaki fonksiyon kelimelerin asagi dogru inmesini sagliyor
        /// </summary>
        private void tmrHareket_Tick(object sender, EventArgs e)
        {
            int altsinir = pnlOyunAlani.Height - pnlTehlikeCizgisi.Height;

            for(int i = _aktifKelimeler.Count-1; i >=0; i--)
            {

                Label lbl = _aktifKelimeler[i];
                lbl.Top += _dusmeHizi;

                //Kelime alt cizgiye ulasirsa can azalsin
                if (lbl.Bottom >= altsinir)
                {
                    pnlOyunAlani.Controls.Remove(lbl);
                    lbl.Dispose();
                    _aktifKelimeler.RemoveAt(i);



                    _can--;
                    ArayuzuGuncelle();
                    if (_can <= 0)
                    {
                        OyunuBitir();
                        break;
                    }
                }           
            }
        }

        private void DuraklatDegistir()
        {
            if (_oyunBitti) return;

            _duraklatildi = !_duraklatildi;
            if (_duraklatildi)
            {
                tmrUret.Stop();
                tmrHareket.Stop();
                txtGiris.Enabled = false;
                btnDuraklat.Text = "Devam et (p)";
            }
            else
            {
                tmrUret.Start();
                tmrHareket.Start();
                txtGiris.Enabled = true;
                txtGiris.Focus();
                btnDuraklat.Text = "Duraklat (p)";
            }
        }

        private void OyunuBitir()
        {
            if (_oyunBitti) return;
            _oyunBitti = true;

            tmrUret.Stop();
            tmrHareket.Stop();
            txtGiris.Enabled = false;

            DatabaseHelper.Skorkaydet(_oturum.KullaniciId, _skor, _seviye);

            MessageBox.Show(
                $"Oyun Bitti!\n\nToplam Skor: {_skor}\nUlaşılan Seviye: {_seviye}",
                "Word Rain",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );

            this.Close();


        }
    }
}
