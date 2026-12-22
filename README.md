# 🎭 PerdeArkası – Tiyatro Otomasyon Sistemi

Tiyatro oyunları, salonlar, oyuncular, etkinlikler, seyirciler ve biletlerin tek bir masaüstü uygulamasından yönetildiği bir otomasyon sistemi. Veritabanı **Microsoft SQL Server** üzerinde çalışır, tüm işlemler stored procedure'lerle yapılır. Arayüz **C# Windows Forms** ile geliştirilmiştir.

## 🛠️ Teknolojiler

| Katman | Teknoloji |
|---|---|
| Veritabanı | SQL Server (T-SQL, SSMS) |
| Uygulama | C# – Windows Forms (.NET Framework 4.7.2) |
| Araçlar | Visual Studio, MSBuild, Git & GitHub |

## ✅ Proje Planı – Aşama Aşama Yapılanlar

Tüm aşamalar tamamlandı ve her biri bittiği anda bu dosyaya **✅ Yapıldı** olarak görseliyle birlikte işlendi. **Durum: 12 / 12 tamamlandı** (son güncelleme: 22.12.2026).

| # | Aşama | Durum |
|---|---|---|
| 1 | Veritabanı ve tablolar | ✅ Yapıldı |
| 2 | Stored procedure'ler | ✅ Yapıldı |
| 3 | Trigger'lar ve bilet logları | ✅ Yapıldı |
| 4 | View'lar | ✅ Yapıldı |
| 5 | Index'ler | ✅ Yapıldı |
| 6 | Özel raporlama sorguları | ✅ Yapıldı |
| 7 | Demo veriler | ✅ Yapıldı |
| 8 | Yönetici girişi ve çıkış | ✅ Yapıldı |
| 9 | Ana sayfa (sayaçlar ve yaklaşan etkinlikler) | ✅ Yapıldı |
| 10 | Yönetim ekranları (6 CRUD formu) ve bilet log ekranı | ✅ Yapıldı |
| 11 | Otomatik CRUD testleri (26/26) | ✅ Yapıldı |
| 12 | Ana sayfanın stored procedure / view'a taşınması | ✅ Yapıldı |

![Veritabanı Nesneleri](Ekran_Goruntuleri/11_veritabani_nesneleri.png)

### 1. Veritabanı ve Tablolar — ✅ Yapıldı

- `SQL proje kodları/00_VeritabaniKurulum.sql` çalıştırıldı; `PERDEARKASI` veritabanı oluşturuldu.
- **8 tablo:** `Oyunlar`, `Salonlar`, `Oyuncular`, `Etkinlikler`, `Seyirciler`, `Biletler`, `BiletSatisLoglari`, `Yoneticiler`.
- **İlişkiler:** `Oyuncular → Oyunlar`; `Etkinlikler → Oyunlar, Salonlar`; `Biletler → Etkinlikler, Seyirciler`. `Yoneticiler.KullaniciAdi` benzersiz (UNIQUE) tanımlandı.
- **Varsayılanlar:** `Yoneticiler.Aktif = 1`, `BiletSatisLoglari.IslemTuru = 'Satış'`, `BiletSatisLoglari.KayitTarihi = SYSDATETIME()`.
- **Varsayılan yönetici:** `zehranuryanmaz` (şifre düz metin değil, SHA-256 hash olarak saklanır).

![Veritabanı Diyagramı](Veritabani_Diyagrami.png)

### 2. Stored Procedure'ler — ✅ Yapıldı

6 tablo için 24 CRUD prosedürü (her tabloya Ekle / Listele / Güncelle / Sil) ve 4 ek prosedür olmak üzere toplam **28 stored procedure** oluşturuldu. Script'ler `CREATE OR ALTER PROCEDURE` yapısındadır; uygulamadaki tüm işlemler bu prosedürler üzerinden yürütülür.

| Tablo | Ekle | Listele | Güncelle | Sil |
|---|---|---|---|---|
| Oyunlar | `sp_OyunEkle` | `sp_OyunlariListele` | `sp_OyunGuncelle` | `sp_OyunSil` |
| Salonlar | `sp_SalonEkle` | `sp_SalonlariListele` | `sp_SalonGuncelle` | `sp_SalonSil` |
| Oyuncular | `sp_OyuncuEkle` | `sp_OyunculariListele` | `sp_OyuncuGuncelle` | `sp_OyuncuSil` |
| Etkinlikler | `sp_EtkinlikEkle` | `sp_EtkinlikleriListele` | `sp_EtkinlikGuncelle` | `sp_EtkinlikSil` |
| Seyirciler | `sp_SeyirciEkle` | `sp_SeyircileriListele` | `sp_SeyirciGuncelle` | `sp_SeyirciSil` |
| Biletler | `sp_BiletEkle` | `sp_BiletleriListele` | `sp_BiletGuncelle` | `sp_BiletSil` |

Ek prosedürler: `sp_YoneticiGiris` (giriş), `sp_BiletSatisLoglariniListele` (bilet logları), `sp_AnaSayfaSayilari` (ana sayfa sayaçları), `sp_YaklasanEtkinlikleriGetir` (yaklaşan etkinlikler).

### 3. Trigger'lar ve Bilet Logları — ✅ Yapıldı

- `BiletSatisLoglari` tablosu: `LogID`, `BiletID`, `EtkinlikID`, `SeyirciID`, `SatisTarihi`, `Durum`, `KayitTarihi`, `IslemTuru`.
- `trg_BiletSatisLogu` (`AFTER INSERT`): yeni bilet için `IslemTuru = 'Satış'` logu yazar.
- `trg_BiletSilmeLogu` (`AFTER DELETE`): silinen bilet için `IslemTuru = 'Silme'` logu yazar.
- `sp_BiletSatisLoglariniListele` logları listeler; uygulamada **Logları Yenile** butonuyla yenilenir.

![Biletler ve Trigger Logları](Ekran_Goruntuleri/10_biletler.png)

### 4. View'lar — ✅ Yapıldı

| View | Açıklama |
|---|---|
| `vw_OyunOyuncuListesi` | Oyunlar ve kadrolarındaki oyuncular |
| `vw_EtkinlikSalonListesi` | Etkinlikler ve salonları |
| `vw_BiletSeyirciListesi` | Biletler ve seyirci bilgileri |
| `vw_YaklasanEtkinlikler` | Bugün ve sonrasındaki etkinlikler (12. aşamada eklendi) |

### 5. Index'ler — ✅ Yapıldı

| Tablo | Index | Kolon |
|---|---|---|
| Biletler | `IX_Biletler_EtkinlikID` | `EtkinlikID` |
| Biletler | `IX_Biletler_SeyirciID` | `SeyirciID` |
| Etkinlikler | `IX_Etkinlikler_Tarih` | `Tarih` |
| Etkinlikler | `IX_Etkinlikler_OyunID` | `OyunID` |
| Etkinlikler | `IX_Etkinlikler_SalonID` | `SalonID` |
| Oyuncular | `IX_Oyuncular_OyunID` | `OyunID` |

### 6. Özel Raporlama Sorguları — ✅ Yapıldı

`SQL proje kodları/Özel Sorgular/` klasöründe 6 raporlama sorgusu hazırlandı:

| Dosya | Rapor |
|---|---|
| `01_EnCokBiletSatilanOyunlar.sql` | En çok bilet satılan oyunlar |
| `02_EtkinlikBazindaGelir.sql` | Etkinlik bazında bilet sayısı ve toplam gelir |
| `03_OyunOyuncuKadroListesi.sql` | Oyun–oyuncu kadro listesi |
| `04_SalonDolulukOrani.sql` | Salon doluluk oranı (%) |
| `05_TarihAraligindakiEtkinlikler.sql` | Belirli tarih aralığındaki etkinlikler |
| `06_SeyirciBiletGecmisi.sql` | Seyirci bilet geçmişi |

Sorguların tamamı `PERDEARKASI` veritabanında çalıştırıldı ve dönen sonuçlar görselleştirildi (toplam **61 satır**). Her görselde sorgunun SQL kodu ve SQL Server'dan dönen gerçek sonuç tablosu yer alır.

| 1. En Çok Bilet Satılan Oyunlar (13 satır) | 2. Etkinlik Bazında Gelir (15 satır) |
|---|---|
| ![Özel Sorgu 1](Ekran_Goruntuleri/12_ozel_sorgu_01.png) | ![Özel Sorgu 2](Ekran_Goruntuleri/13_ozel_sorgu_02.png) |

| 3. Oyun–Oyuncu Kadro Listesi (19 satır) | 4. Salon Doluluk Oranı (5 satır) |
|---|---|
| ![Özel Sorgu 3](Ekran_Goruntuleri/14_ozel_sorgu_03.png) | ![Özel Sorgu 4](Ekran_Goruntuleri/15_ozel_sorgu_04.png) |

| 5. Tarih Aralığındaki Etkinlikler (7 satır) | 6. Seyirci Bilet Geçmişi (2 satır) |
|---|---|
| ![Özel Sorgu 5](Ekran_Goruntuleri/16_ozel_sorgu_05.png) | ![Özel Sorgu 6](Ekran_Goruntuleri/17_ozel_sorgu_06.png) |

### 7. Demo Veriler — ✅ Yapıldı

`PERDEARKASI_DEMO_VERILER.sql` tekrar çalıştırılabilir; mevcut kayıtları silmez, yalnızca eksik demo kayıtlarını ekler.

| Tablo | Eklenen kayıtlar |
|---|---|
| Oyunlar | 6 oyun: Romeo ve Juliet, Hastalık Hastası, Ah Şu Gençler, Küçük Prens, Macbeth, Vatan Kurtaran Şaban |
| Salonlar | 4 salon: Büyük Sahne (600), Stüdyo Sahne (180), Kara Kutu Sahne (120), Açık Hava Sahnesi (400) |
| Oyuncular | 12 oyuncu: Ozan Can Atacan, Elif Karakuş, Zilan Taşcı, Emir Bulutbeyaz, Emirhan Şimşek, Ezgi Kurt, Tuğsem Ercan, Deniz Aksoy, Selin Yıldız, Burak Demir, Melis Kaya, Caner Öztürk |
| Seyirciler | 10 seyirci |
| Etkinlikler | 13 etkinlik (Aralık 2026 – Mayıs 2027) |
| Biletler | 33 bilet (29 Satıldı, 4 Rezerve, 2 İptal) + 33 otomatik satış logu |

Güncel veritabanı: **13 oyun, 6 salon, 19 oyuncu, 11 seyirci, 15 etkinlik, 35 bilet, 37 log** (36 Satış + 1 Silme). 7 istenen oyuncunun tamamı doğru oyunlarda; koltuk çakışması ve yetim kayıt yok. 9. ve 10. aşamadaki ekran görüntüleri demo verilerle alınmıştır.

### 8. Yönetici Girişi ve Çıkış — ✅ Yapıldı

- `frmGiris`: kullanıcı adı ve şifre `sp_YoneticiGiris` ile SQL Server'da doğrulanır; hatalı girişte uyarı gösterilir.
- **Çıkış Yap:** onay istenir; onaylanırsa oturum kapanır ve giriş ekranına dönülür.

| Giriş Ekranı | Hatalı Giriş Uyarısı |
|---|---|
| ![Giriş Ekranı](Ekran_Goruntuleri/01_giris_ekrani.png) | ![Hatalı Giriş](Ekran_Goruntuleri/02_hatali_sifre.png) |

### 9. Ana Sayfa (Sayaçlar ve Yaklaşan Etkinlikler) — ✅ Yapıldı

- Oyun, etkinlik, oyuncu ve bilet sayaçları; yaklaşan etkinlikler tablosu (oyun, salon, tarih, bilet fiyatı).
- Menüden 6 yönetim ekranı açılır; her ekrandan dönüşte sayaçlar ve liste otomatik yenilenir.
- Veritabanı bağlantısı kurulamazsa tek bir hata mesajı gösterilir.

| Ana Sayfa | Çıkış Onayı |
|---|---|
| ![Ana Sayfa](Ekran_Goruntuleri/03_ana_sayfa.png) | ![Çıkış Onayı](Ekran_Goruntuleri/04_cikis_onayi.png) |

### 10. Yönetim Ekranları (6 CRUD Formu) ve Bilet Log Ekranı — ✅ Yapıldı

- `frmOyunlar`, `frmSalonlar`, `frmOyuncular`, `frmEtkinlikler`, `frmSeyirciler`, `frmBiletler`.
- Her ekranda ayrı **Ekle, Güncelle, Sil, Temizle, Yenile** butonları ve DataGridView bulunur.
- Satır seçilince alanlar otomatik dolar; silme öncesi onay istenir; zorunlu alanlar kontrol edilir.
- SQL hataları `VeriErisim.HataMesaji` ile Türkçe ve anlaşılır mesajlara çevrilir (yabancı anahtar, tekrar eden kayıt vb.).
- **Biletler ekranında** bilet listesinin altında trigger'ların yazdığı `BiletSatisLoglari` kayıtları ayrı grid olarak izlenir ("Logları Yenile").

| Oyunlar | Salonlar |
|---|---|
| ![Oyunlar](Ekran_Goruntuleri/05_oyunlar.png) | ![Salonlar](Ekran_Goruntuleri/06_salonlar.png) |

| Oyuncular | Etkinlikler |
|---|---|
| ![Oyuncular](Ekran_Goruntuleri/07_oyuncular.png) | ![Etkinlikler](Ekran_Goruntuleri/08_etkinlikler.png) |

| Seyirciler | Biletler (bilet + trigger logları) |
|---|---|
| ![Seyirciler](Ekran_Goruntuleri/09_seyirciler.png) | ![Biletler](Ekran_Goruntuleri/10_biletler.png) |

### 11. Otomatik CRUD Testleri — ✅ Yapıldı

6 ekranın tamamı otomatik test programıyla uçtan uca denendi: **26 / 26 adım başarılı, 0 hata**.

- Kapsam: Ekle / Güncelle / Sil / Listele akışları, zorunlu alan ve onay pencereleri, bilet trigger loglarının oluşması, "Logları Yenile".

### 12. Ana Sayfanın Stored Procedure / View'a Taşınması — ✅ Yapıldı

- `AnaSayfa/01_AnaSayfaSayilari.sql` → `sp_AnaSayfaSayilari` (sayaçlar)
- `Views/04_YaklasanEtkinlikler.sql` → `vw_YaklasanEtkinlikler` (bugün ve sonrasındaki etkinlikler)
- `AnaSayfa/02_YaklasanEtkinlikleriGetir.sql` → `sp_YaklasanEtkinlikleriGetir` (listeyi tarihe göre sıralı getirir)
- `Form1.cs` içindeki satır içi SQL sorguları kaldırıldı; ana sayfa artık `VeriErisim.TabloGetir` ile bu prosedürleri çağırıyor. C# tarafında satır içi SQL kalmadı.
- Doğrulama: sayaçlar **13 / 19 / 15 / 35**, yaklaşan etkinlik **15** kayıt; uygulama açılıp ana sayfa kontrol edildi.

![Ana Sayfa – son hâli](Ekran_Goruntuleri/03_ana_sayfa.png)

## 🚀 Kurulum

1. `SQL proje kodları/00_VeritabaniKurulum.sql` dosyasını SSMS'te çalıştırın (veritabanı, 8 tablo, PK/FK ilişkileri ve varsayılan yönetici hesabı oluşur).
2. `SQL proje kodları` altındaki prosedür, trigger, view ve index script'lerini çalıştırın.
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
├── Ekran_Goruntuleri/           17 görsel (ekran görüntüleri, veritabanı nesneleri, özel sorgu sonuçları)
├── Veritabani_Diyagrami.png
└── README.md
```

## 👩‍💻 Geliştirici

Zehra Nur Yanmaz
