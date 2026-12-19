using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace WordRainGame.Data
{
    public class DatabaseHelper
    {
        //Program.cs  == WordRainGame.Data.DatabaseHelper.Baslat(); ekelnerek ilk once burayi calistiriz
        public static void Baslat()
        {


        }

        //KayitOl fonksiyonun temel hali 1.0
        public static bool KayitOl(string kadi, string sifre,out string hata)
        {

        }

        //GirisYap fonksiyonun temel hali 1.0
        public static (bool Basarili , int Id, string KullaniciAdi) GirisYap(string kadi, string sifre)
        {
            //devam edicek....
        }
    }
}
