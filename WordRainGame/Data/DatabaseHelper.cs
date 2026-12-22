using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using WordRainGame.Models;

namespace WordRainGame.Data
{
    public class DatabaseHelper
    {

        private static readonly string DByolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "oyun.db");
        private static readonly string ConnectionString = $"Data Source={DByolu}";


        //Program.cs  == WordRainGame.Data.DatabaseHelper.Baslat(); ekelnerek ilk once burayi calistiriz
        public static void Baslat()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            //Sorgu tablolarini olusturuyoruz...
            string tabloSorgualari = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar(
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    SifreHash TEXT NOT NULL,
                    KayitTarihi TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Kelimeler (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Metin TEXT NOT NULL UNIQUE,
                    Zorluk TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Skorlar (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciId INTEGER NOT NULL,
                    Skor INTEGER NOT NULL,
                    UlasilanSeviye INTEGER NOT NULL,
                    Tarih TEXT NOT NULL,
                    FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                );";

            using (var cmd = new SqliteCommand(tabloSorgualari, conn))
            {
                cmd.ExecuteNonQuery();
            }

            VarsayilanKelimeleriEkle(conn);//Bir sonraki fonksiyona buna baglidir....
            
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="conn"></param>
        public static void VarsayilanKelimeleriEkle(SqliteConnection conn)
        {
            using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Kelimeler", conn);
            long adet = (long)(checkCmd.ExecuteScalar() ?? 0);
            if (adet > 0) return;

            var kelimeler = new(string metin,string Zorluk)[]
            {
                ("kod", "Kolay"), ("veri", "Kolay"), ("ekran", "Kolay"), ("fare", "Kolay"),
                ("tus", "Kolay"), ("oyun", "Kolay"), ("hiz", "Kolay"), ("dosya", "Kolay"),
                ("algoritma", "Orta"), ("degisken", "Orta"), ("arayuz", "Orta"), ("klavye", "Orta"),
                ("islemci", "Orta"), ("bellek", "Orta"), ("fonksiyon", "Orta"), ("dizi", "Orta"),
                ("polimorfizm", "Zor"), ("kapsulleme", "Zor"), ("asenkron", "Zor"), ("derleyici", "Zor"),
                ("optimizasyon", "Zor"), ("kutuphane", "Zor"), ("veritabani", "Zor"), ("mimarisi", "Zor")
            };

            foreach(var k in kelimeler)
            {
                using var insertCmd = new SqliteCommand(
                    "INSERT OR IGNORE INTO Kelimeler (Metin, Zorluk) VALUES (@metin, @zorluk)", conn);
                insertCmd.Parameters.AddWithValue("@metin", k.metin);
                insertCmd.Parameters.AddWithValue("@zorluk", k.Zorluk);
                insertCmd.ExecuteNonQuery();
            }
        }



        //kullanici Islemleri....

        /// <summary>
        /// Kullanici sifrelerin guvenligi icin SHA256 cevirmeyi 
        /// </summary>
        /// <param name="sifre"></param>
        /// <returns></returns>
        public static string SifreHashle(string sifre)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(bytes);
        }



        /// <summary>
        /// KayitOl fonksiyonun temel hali 2.0
        /// </summary>
        /// <param name="kadi"></param>
        /// <param name="sifre"></param>
        /// <param name="hata"></param>
        /// <returns></returns>
        public static bool KayitOl(string kadi, string sifre,out string hata)
        {
            hata = "";
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = new SqliteCommand(
                    "INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, KayitTarihi) VALUES (@k, @s, @t)", conn);
                cmd.Parameters.AddWithValue("@k", kadi.Trim());
                cmd.Parameters.AddWithValue("@s", SifreHashle(sifre));
                cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                cmd.ExecuteNonQuery();
                return true;//islem onaylanmistir.
            }
            catch (SqliteException)
            {
                hata = "Bu kullanici adi zaten alinmistir";
                return false;//islem onaylanmazsa
            }
        }



     
        /// <summary>
        /// GirisYap fonksiyonun temel hali 2.0
        /// </summary>
        /// <param name="kadi"></param>
        /// <param name="sifre"></param>
        /// <returns></returns>
        public static (bool Basarili , int Id, string KullaniciAdi) GirisYap(string kadi, string sifre)
        {
            //devam edicek....
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT Id, KullaniciAdi FROM Kullanicilar WHERE KullaniciAdi = @k AND SifreHash = @s", conn);
            cmd.Parameters.AddWithValue("@k", kadi.Trim());
            cmd.Parameters.AddWithValue("@s", SifreHashle(sifre));
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return (true, reader.GetInt32(0), reader.GetString(1));
            return (false, 0, "");
        }



        /// <summary>
        /// Skor liderlik islemleri...
        /// </summary>
        /// <param name="kullaniciId"></param>
        /// <param name="skor"></param>
        /// <param name="seviye"></param>
        public static void Skorkaydet(int kullaniciId, int skor, int seviye)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "INSERT INTO Skorlar (KullaniciId, Skor, UlasilanSeviye, Tarih) VALUES (@u, @s, @l, @t)", conn);
            cmd.Parameters.AddWithValue("@u", kullaniciId);
            cmd.Parameters.AddWithValue("@s", skor);
            cmd.Parameters.AddWithValue("@l", seviye);
            cmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            cmd.ExecuteNonQuery();
        }


        /// <summary>
        /// Kullanici rekorunu  getirme fonksiyonu
        /// </summary>
        /// <param name="kullaniciId"></param>
        /// <returns></returns>
        public static int KullaniciRekorGetir(int kullaniciId)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT IFNULL(MAX(Skor), 0) FROM Skorlar WHERE KullaniciId = @u", conn);
            cmd.Parameters.AddWithValue("@u", kullaniciId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        
        /// <summary>
        /// En iyi skoru getiren fonksiyon
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>

        public static List<SkorKaydi> EnIyiSkorlariGetir(int limit = 10)
        {
            var liste = new List<SkorKaydi>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            string sql = @"
                SELECT k.KullaniciAdi, s.Skor, s.UlasilanSeviye, s.Tarih
                FROM Skorlar s
                INNER JOIN Kullanicilar k ON s.KullaniciId = k.Id
                ORDER BY s.Skor DESC
                LIMIT @limit";

            using var cmd = new SqliteCommand(sql,conn);
            cmd.Parameters.AddWithValue("@limit", limit);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(new SkorKaydi
                {
                    OyuncuAdi = reader.GetString(0),
                    Skor = reader.GetInt32(1),
                    UlasilanSeviye = reader.GetInt32(2),
                    Tarih = reader.GetString(3)
                });
            }
            return liste;
        }




        /// <summary>
        /// //Kullanici skorunu getir
        /// </summary>
        /// <param name="kullaniciId">Kullanici id yi getirir</param>
        /// <returns></returns>
        public static List<SkorKaydi> KullaniciSkorlariniGetir(int kullaniciId)
        {
            var liste = new List<SkorKaydi>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            string sql = @"
                SELECT k.KullaniciAdi, s.Skor, s.UlasilanSeviye, s.Tarih
                FROM Skorlar s
                INNER JOIN Kullanicilar k ON s.KullaniciId = k.Id
                WHERE s.KullaniciId = @u
                ORDER BY s.Id DESC";
            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", kullaniciId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(new SkorKaydi
                {
                    OyuncuAdi = reader.GetString(0),
                    Skor = reader.GetInt32(1),
                    UlasilanSeviye = reader.GetInt32(2),
                    Tarih = reader.GetString(3)
                });
            }
            return liste;
        }



        //Kelime CRUD Islemleri...

        /// <summary>
        /// Kelimeleri ceker
        /// </summary>
        /// <param name="zorluk">Kelimelrin zorluklarini ceker</param>
        /// <returns></returns>
        public static List<string> KelimeleriGetir(string zorluk)
        {
            var liste = new List<string>();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Metin FROM Kelimeler WHERE Zorluk = @z", conn);
            cmd.Parameters.AddWithValue("@z", zorluk);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(reader.GetString(0));
            }

            return liste;

        }

        //Kelimeler getir ekle sil fonksiyonalri eklenecektir....
        

        public static DataTable TumKelimleriGetir()
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("Metin", typeof(string));
            dt.Columns.Add("Zorluk", typeof(string));

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("SELECT Id, Metin, Zorluk FROM Kelimeler ORDER BY Zorluk, Metin", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dt.Rows.Add(reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
            }
            return dt;
        }


        //Kelime islemleri


        /// <summary>
        /// Kelime ekleme fonksiyonu
        /// </summary>
        /// <param name="metin"></param>
        /// <param name="zorluk"></param>
        /// <returns></returns>
        /// 

        public static bool KelimeEkle(string metin , string zorluk)
        {
            try
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = new SqliteCommand("INSERT INTO Kelimeler (Metin, Zorluk) VALUES (@m, @z)", conn);
                cmd.Parameters.AddWithValue("@m", metin.Trim().ToLower());
                cmd.Parameters.AddWithValue("@z", zorluk);
                cmd.ExecuteNonQuery();
                return true;

            }
            catch (SqliteException)
            {
                return false;
            }
        }

        /// <summary>
        /// Kelime Guncelleme fonksiyonu
        /// </summary>
        /// <param name="id"></param>
        /// <param name="metin"></param>
        /// <param name="zorluk"></param>
        /// 
        public static void KelimeGuncelle(int id, string metin , string zorluk)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("UPDATE Kelimeler SET Metin = @m, Zorluk = @z WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@m", metin.Trim().ToLower());
            cmd.Parameters.AddWithValue("@z", zorluk);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Kelime silme fonksiyonu
        /// </summary>
        /// <param name="id"></param>
        /// 
        public static void KelimeSil(int id)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand("DELETE FROM Kelimeler WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }


    }
}
