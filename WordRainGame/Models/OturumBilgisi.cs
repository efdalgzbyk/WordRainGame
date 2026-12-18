using System;
using System.Collections.Generic;
using System.Text;

namespace WordRainGame.Models
{
    public class OturumBilgisi
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }

        //Burda Tanimlama yapiyoruz...
        public OturumBilgisi(int KullaniciId,string KullaniciAdi)
        {
            KullaniciId = KullaniciId;
            KullaniciAdi = KullaniciAdi;

        }
    }
}
