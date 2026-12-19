using DevExpress.Entity.Model.Metadata;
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
                CREATE TABLE IF NOT EXISTS kullanicilar(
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

        public static void VarsayilanKelimeleriEkle(SqliteConnection conn)
        {
            using var checkCmd = new SqliteCommand("SELECT COUNT(*) FROM Kelimeler", conn);
            long adet = (long)(checkCmd.ExecuteScalar() ?? 0);
            if (adet < 0) return;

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

        //Kullanici sifrelerin guvenligi icin SHA256 cevirmeyi 
        public static string SifreHashle(string sifre)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(bytes);
        }



        //KayitOl fonksiyonun temel hali 2.0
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



        //GirisYap fonksiyonun temel hali 2.0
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


        //Skor liderlik islemleri...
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

        public static int KullaniciRekorGetir(int kullaniciId)
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = new SqliteCommand(
                "SELECT IFNULL(MAX(Skor), 0) FROM Skorlar WHERE KullaniciId = @u", conn);
            cmd.Parameters.AddWithValue("@u", kullaniciId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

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
            cmd.Parameters.AddWithValue("@Limit", limit);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                liste.Add(new SkorKaydi
                {
                    OyuncuAdi = reader.GetString(0),
                    Skor = reader.GetInt32(1),
                    UlasilanSeviye = reader.GetInt32(2),
                    tarih = reader.GetString(3)
                });
            }
            return liste;
        }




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
                    tarih = reader.GetString(3)
                });
            }
            return liste;
        }



        //Kelime CRUD Islemleri...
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



    }
}
