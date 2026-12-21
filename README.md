# 🎭 PerdeArkası – Tiyatro Otomasyon Sistemi

Tiyatro oyunları, salonlar, oyuncular, etkinlikler, seyirciler ve biletlerin tek bir masaüstü uygulamasından yönetildiği bir otomasyon sistemi. Veritabanı **Microsoft SQL Server** üzerinde çalışır, tüm işlemler stored procedure'lerle yapılır. Arayüz **C# Windows Forms** ile geliştirilmiştir.

## 🛠️ Teknolojiler

| Katman | Teknoloji |
|---|---|
| Veritabanı | SQL Server (T-SQL, SSMS) |
| Uygulama | C# – Windows Forms (.NET Framework 4.7.2) |
| Araçlar | Visual Studio, MSBuild, Git & GitHub |

## ✨ Özellikler

- **Yönetici girişi:** `sp_YoneticiGiris` ile SQL Server'da doğrulama, SHA-256 hash'li şifre, onaylı çıkış
- **Ana sayfa:** oyun, etkinlik, oyuncu ve bilet sayaçları (`sp_AnaSayfaSayilari`); yaklaşan etkinlikler listesi (`vw_YaklasanEtkinlikler` + `sp_YaklasanEtkinlikleriGetir`)
- **6 yönetim ekranı:** Oyunlar, Salonlar, Oyuncular, Etkinlikler, Seyirciler, Biletler
  - Her ekranda ayrı **Ekle, Güncelle, Sil, Temizle, Yenile** butonları ve DataGridView
  - Satır seçilince alanların dolması, silme öncesi onay, zorunlu alan kontrolü
  - SQL hatalarının Türkçe mesajlarla gösterilmesi (yabancı anahtar, tekrar eden kayıt vb.)
- **Biletler:** satış ve silme trigger'ları; `BiletSatisLoglari` tablosu ekranda ayrı grid olarak izlenir ("Logları Yenile")
- **Veritabanı nesneleri:** 28 stored procedure, 2 trigger, 4 view, 6 index, 6 raporlama sorgusu
- **Demo veriler:** tekrar çalıştırılabilir `PERDEARKASI_DEMO_VERILER.sql` script'i
- **Test:** tüm CRUD akışları otomatik testle doğrulandı (26/26 adım)

## 📸 Ekran Görüntüleri

### Giriş ve Ana Sayfa

| Giriş Ekranı | Hatalı Giriş Uyarısı |
|---|---|
| ![Giriş Ekranı](Ekran_Goruntuleri/01_giris_ekrani.png) | ![Hatalı Giriş](Ekran_Goruntuleri/02_hatali_sifre.png) |

| Ana Sayfa | Çıkış Onayı |
|---|---|
| ![Ana Sayfa](Ekran_Goruntuleri/03_ana_sayfa.png) | ![Çıkış Onayı](Ekran_Goruntuleri/04_cikis_onayi.png) |

### Yönetim Ekranları

Görüntüler demo verilerle alınmıştır.

| Oyunlar | Salonlar |
|---|---|
| ![Oyunlar](Ekran_Goruntuleri/05_oyunlar.png) | ![Salonlar](Ekran_Goruntuleri/06_salonlar.png) |

| Oyuncular | Etkinlikler |
|---|---|
| ![Oyuncular](Ekran_Goruntuleri/07_oyuncular.png) | ![Etkinlikler](Ekran_Goruntuleri/08_etkinlikler.png) |

| Seyirciler | Biletler (bilet + trigger logları) |
|---|---|
| ![Seyirciler](Ekran_Goruntuleri/09_seyirciler.png) | ![Biletler](Ekran_Goruntuleri/10_biletler.png) |

## 🗄️ Veritabanı

![Veritabanı Diyagramı](Veritabani_Diyagrami.png)

**8 tablo:** `Oyunlar`, `Salonlar`, `Oyuncular`, `Etkinlikler`, `Seyirciler`, `Biletler`, `BiletSatisLoglari` (trigger logları), `Yoneticiler`.

**Stored procedure'ler (28):**

| Tablo | Ekle | Listele | Güncelle | Sil |
|---|---|---|---|---|
| Oyunlar | `sp_OyunEkle` | `sp_OyunlariListele` | `sp_OyunGuncelle` | `sp_OyunSil` |
| Salonlar | `sp_SalonEkle` | `sp_SalonlariListele` | `sp_SalonGuncelle` | `sp_SalonSil` |
| Oyuncular | `sp_OyuncuEkle` | `sp_OyunculariListele` | `sp_OyuncuGuncelle` | `sp_OyuncuSil` |
| Etkinlikler | `sp_EtkinlikEkle` | `sp_EtkinlikleriListele` | `sp_EtkinlikGuncelle` | `sp_EtkinlikSil` |
| Seyirciler | `sp_SeyirciEkle` | `sp_SeyircileriListele` | `sp_SeyirciGuncelle` | `sp_SeyirciSil` |
| Biletler | `sp_BiletEkle` | `sp_BiletleriListele` | `sp_BiletGuncelle` | `sp_BiletSil` |

Ek prosedürler: `sp_YoneticiGiris` (giriş), `sp_BiletSatisLoglariniListele` (bilet logları), `sp_AnaSayfaSayilari` (ana sayfa sayaçları), `sp_YaklasanEtkinlikleriGetir` (yaklaşan etkinlikler).

- **Trigger'lar:** `trg_BiletSatisLogu` (bilet eklenince `Satış` logu), `trg_BiletSilmeLogu` (bilet silinince `Silme` logu)
- **View'lar:** `vw_OyunOyuncuListesi`, `vw_EtkinlikSalonListesi`, `vw_BiletSeyirciListesi`, `vw_YaklasanEtkinlikler`
- **Index'ler (6):** `Biletler` (EtkinlikID, SeyirciID), `Etkinlikler` (Tarih, OyunID, SalonID), `Oyuncular` (OyunID)
- **Raporlama sorguları (6):** `Özel Sorgular/` klasöründe (en çok satan oyunlar, etkinlik gelirleri, oyun kadrosu, salon doluluğu, tarih aralığı etkinlikleri, seyirci bilet geçmişi)

## 🚀 Kurulum

1. `SQL proje kodları/00_VeritabaniKurulum.sql` dosyasını SSMS'te çalıştırın (veritabanı, 8 tablo, PK/FK ilişkileri ve varsayılan yönetici hesabı oluşur).
2. `SQL proje kodları` altındaki prosedür, trigger, view ve index script'lerini çalıştırın (script'ler tekrar çalıştırılabilir).
3. (İsteğe bağlı) `PERDEARKASI_DEMO_VERILER.sql` ile demo verileri yükleyin.
4. `PerdeArkasi/App.config` içindeki bağlantı cümlesinde sunucu adını düzenleyin:
   ```xml
   Data Source=localhost\MSSQLSERVER02;Initial Catalog=PERDEARKASI;Integrated Security=True;TrustServerCertificate=True
   ```
5. `PerdeArkasi.slnx` dosyasını Visual Studio'da açıp derleyin ve çalıştırın.
6. Giriş bilgileri: **`zehranuryanmaz` / `150825`**

> Şifre değiştirmek için:
> ```sql
> UPDATE dbo.Yoneticiler
> SET SifreHash = HASHBYTES('SHA2_256', N'yeniSifre')
> WHERE KullaniciAdi = N'zehranuryanmaz';
> ```

## 🧪 Demo Veriler

`PERDEARKASI_DEMO_VERILER.sql` tekrar çalıştırılabilir; mevcut kayıtları silmez, yalnızca eksik demo kayıtlarını ekler.

| Tablo | Eklenen kayıtlar |
|---|---|
| Oyunlar | 6 oyun: Romeo ve Juliet, Hastalık Hastası, Ah Şu Gençler, Küçük Prens, Macbeth, Vatan Kurtaran Şaban |
| Salonlar | 4 salon: Büyük Sahne (600), Stüdyo Sahne (180), Kara Kutu Sahne (120), Açık Hava Sahnesi (400) |
| Oyuncular | 12 oyuncu: Ozan Can Atacan, Elif Karakuş, Zilan Taşcı, Emir Bulutbeyaz, Emirhan Şimşek, Ezgi Kurt, Tuğsem Ercan, Deniz Aksoy, Selin Yıldız, Burak Demir, Melis Kaya, Caner Öztürk |
| Seyirciler | 10 seyirci |
| Etkinlikler | 13 etkinlik (Aralık 2026 – Mayıs 2027) |
| Biletler | 33 bilet (29 Satıldı, 4 Rezerve, 2 İptal) + 33 otomatik satış logu |

Güncel veritabanı: **13 oyun, 6 salon, 19 oyuncu, 11 seyirci, 15 etkinlik, 35 bilet, 37 log**.

## 📂 Proje Yapısı

```text
PerdeArkasi/
├── PerdeArkasi/                 C# Windows Forms uygulaması
│   ├── frmGiris, Form1 (ana sayfa), frmOyunlar … frmBiletler (6 yönetim ekranı)
│   ├── VeriErisim.cs, Secenekler.cs, Tasarim.cs, Program.cs, App.config
│   └── Properties/
├── SQL proje kodları/
│   ├── 00_VeritabaniKurulum.sql, PERDEARKASI_DEMO_VERILER.sql
│   ├── AnaSayfa/ Biletler/ Etkinlikler/ Oyuncular/ Oyunlar/ Salonlar/ Seyirciler/ Yonetici/   (stored procedure'ler)
│   └── Trigger/ Views/ Index/ Özel Sorgular/
├── Ekran_Goruntuleri/           10 ekran görüntüsü
├── Veritabani_Diyagrami.png
└── README.md
```

## 🚧 Planlananlar

- Özel sorgular için raporlar ekranı
- Bilet güncellemelerinin de loglanması (UPDATE trigger)

## 👩‍💻 Geliştirici

Zehra Nur Yanmaz
