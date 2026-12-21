using DevExpress.Charts.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WordRainGame.Data;
using WordRainGame.Models;

namespace WordRainGame.Forms
{
    public partial class FormIstatistik : Form
    {
        /// <summary>
        /// bilgi eklenecek....
        /// </summary>
        private readonly OturumBilgisi _oturum;
        private List<SkorKaydi> _kullaniciSkorlari = new List<SkorKaydi>(); 
        
        /// <summary>
        /// bilgi eklenecek....
        /// </summary>
        /// <param name="oturum"></param>
        public FormIstatistik(OturumBilgisi oturum)
        {
            InitializeComponent();
            _oturum = oturum;
        }

        private void FormIstatistik_Load(object sender, EventArgs e)
        {
            _kullaniciSkorlari = DatabaseHelper.KullaniciSkorlariniGetir(_oturum.KullaniciId);
            TabloyuDoldur();
            PuanGelisimiGrafigiCiz();
            SeviyeDagilimiGrafigiCiz();
        }

        private void TabloyuDoldur()
        {
            dgvGecmis.DataSource = null;
            dgvGecmis.DataSource = _kullaniciSkorlari;

            if (dgvGecmis.Columns.Count > 0)
            {
                dgvGecmis.Columns["OyuncuAdi"].HeaderText = "Oyuncu";
                dgvGecmis.Columns["Skor"].HeaderText = "Skor";
                dgvGecmis.Columns["UlasilanSeviye"].HeaderText = "Seviye";
                dgvGecmis.Columns["Tarih"].HeaderText = "Tarih";
            }
        }

        private void PuanGelisimiGrafigiCiz()
        {
            chartPuanGelisimi.Series.Clear();
            chartPuanGelisimi.Titles.Clear();
            chartPuanGelisimi.Titles.Add("Son 10 oyundaki puan gelisimi");

            var seri = new Series("skor")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(139, 233, 253), 
                IsValueShownAsLabel = true
            };
            var sonOnOyun = _kullaniciSkorlari.Take(10).Reverse().ToList();

            for(int i = 0; i < sonOnOyun.Count; i++)
            {
                seri.Points.AddXY($"Oyun {i + 1}", sonOnOyun[i].Skor);
            }

            chartPuanGelisimi.Series.Add(seri);

        }

        private void SeviyeDagilimiGrafigiCiz()
        {
            chartSeviyeDagilim.Series.Clear();
            chartSeviyeDagilim.Titles.Clear();
            chartSeviyeDagilim.Titles.Add("Ulasilan seviye daiglimi");

            var seri = new Series("Seviyeler")
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            var gruplar = _kullaniciSkorlari
                .GroupBy(s => s.UlasilanSeviye)
                .OrderBy(g => g.Key);

            foreach (var g in gruplar)
            {
                seri.Points.AddXY($"Seviye {g.Key}", g.Count());
            }
            chartSeviyeDagilim.Series.Add(seri);
        }


        private void btnRaporIndir_Click(object sender, EventArgs e)
        {
            FileExportHelper.SkorlariDisaAktar(_kullaniciSkorlari, _oturum.KullaniciAdi);
        }
    }
}
