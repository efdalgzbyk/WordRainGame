using DevExpress.Drawing.Internal.Fonts.Interop;
using System;
using System.Collections.Generic;
using System.Text;

namespace WordRainGame.Models
{
    public class SkorKaydi
    {
        public string OyuncuAdi { get; set; } = string.Empty;
        public int Skor { get; set; }
        public int UlasilanSeviye { get; set; }
        public string tarih { get; set; } = string.Empty;
    }
}
