using System;
using System.Collections.Generic;
using System.Text;

namespace WordRainGame.Models
{
    public class OturumBilgisi
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }

        /// <summary>
        /// Kullanıcı kimliği ve kullanıcı adı ile oturum bilgisini başlatır.
        /// </summary>
        /// <param name="kullaniciId">Oturuma ait kullanıcı kimliği.</param>
        /// <param name="kullaniciAdi">Oturumu açan kullanıcının adı.</param>
        public OturumBilgisi(int kullaniciId, string kullaniciAdi)
        {
            KullaniciId = kullaniciId;
            KullaniciAdi = kullaniciAdi;
        }
    }
}
