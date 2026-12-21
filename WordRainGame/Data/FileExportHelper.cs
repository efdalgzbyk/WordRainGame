using DevExpress.Drawing.Internal.Fonts.Interop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using WordRainGame.Models;

namespace WordRainGame.Data
{
    public class FileExportHelper
    {
        /// <summary>
        /// Skor kayıtlarını belirtilen kullanıcı adına göre dışa aktarır.
        /// </summary>
        /// <param name="skorlar">Dışa aktarılacak skor kayıtlarının listesi.</param>
        /// <param name="kullaniciAdi">Skorların dışa aktarılacağı dosya veya kullanıcı adı.</param>
        public static void SkorlariDisaAktar(List<SkorKaydi> skorlar, string kullaniciAdi)
        {
            if (skorlar == null || skorlar.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak skor kaydı bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Skor raporunu kaydet",
                Filter = "CSV Dosyası (*.csv)|*.csv|Metin Dosyası (*.txt)|*.txt",
                FileName = $"WordRain_Skorlar_{kullaniciAdi}_{DateTime.Now:yyyyMMdd}" //Kulanici adini ve tarihi alir
            };


            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var satirlar = new List<string>();
                bool csvMi = Path.GetExtension(sfd.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase);

                if (csvMi)
                {
                    satirlar.Add("Oyuncu;Skor;UlasilanSeviye;Tarih");
                    foreach (var s in skorlar)
                    {
                        satirlar.Add($"{s.OyuncuAdi};{s.Skor};{s.UlasilanSeviye};{s.Tarih}");
                    }
                }
                else
                {

                    satirlar.Add($"=== WORD RAIN SKOR RAPORU ({kullaniciAdi}) ===");
                    satirlar.Add($"Rapor Tarihi: {DateTime.Now:yyyy-MM-dd HH:mm}");
                    satirlar.Add(new string('-', 45));
                    foreach (var s in skorlar)
                    {
                        satirlar.Add($"Tarih: {s.Tarih} | Skor: {s.Skor} | Seviye: {s.UlasilanSeviye}");
                    }
                }

                // UTF-8 BOM ile kaydediyoruz ki Türkçe karakterler Excel'de bozulmasın
                File.WriteAllLines(sfd.FileName, satirlar, new UTF8Encoding(true));
                MessageBox.Show("Skor raporu başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya kaydedilirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        //FormKelimeler icin hazir kelime yukleme
        public static List<string> DosyadanKelimeOku()
        {
            var kelimeler = new List<string>();
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Kelime listesi sec (.txt)",
                Filter = "Metin dosyasi (*.txt) | *.txt"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return kelimeler;

            foreach (var satir in File.ReadAllLines(ofd.FileName, Encoding.UTF8))
            {
                string temiz = satir.Trim().ToLower();
                if (!string.IsNullOrWhiteSpace(temiz))
                {
                    kelimeler.Add(temiz);
                }
            }
            return kelimeler;
        }
    }
}
