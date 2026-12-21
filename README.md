# WordRainGame
C#, **.NET 10** ve **Windows Forms** kullanılarak geliştirilmiş, **SQLite** veritabanı destekli masaüstü hızlı yazma ve refleks oyunudur.
## Özellikler

- **Kullanıcı Kayıt & Giriş Sistemi:** SHA-256 hash algoritmasıyla güvenli şifre saklama ve oturum yönetimi.
- **Düşen Kelimeler Mekaniği (Word Rain):** Çift `Timer` tabanlı dinamik kelime akışı, can sistemi ve her 10 doğru kelimede otomatik hız/seviye artışı (Seviye 1 → 2 → 3).
- **Çoklu Form Mimarisi:** 5 farklı form (`FormGiris`, `FormAna`, `FormOyun`, `FormIstatistik`, `FormKelimeler`) arasında `OturumBilgisi` modeliyle veri aktarımı.
- **Menü & Liderlik Tablosu:** `MenuStrip` navigasyonu ve `DataGridView` üzerinde en yüksek 10 skorun listelenmesi.
- **Grafik & İstatistik (`Chart`):** `WinForms.DataVisualization` ile son 10 oyunun puan gelişimi (sütun grafiği) ve seviye dağılımı (pasta grafiği).
- **Dosyalama İşlemleri:**
  - `SaveFileDialog` ile skor geçmişini `.csv` veya `.txt` formatında dışa aktarma.
  - `OpenFileDialog` ile `.txt` dosyasından toplu kelime içe aktarma.
- **Kelime Yönetimi (CRUD):** Veritabanındaki kelimeleri ekleme, güncelleme ve silme ekranı.
