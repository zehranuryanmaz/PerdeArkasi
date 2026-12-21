# 🎭 PerdeArkası – Tiyatro Otomasyon Sistemi

## 📌 Proje Hakkında
PerdeArkası, tiyatro organizasyonlarının yönetimini kolaylaştırmak amacıyla geliştirilen bir tiyatro otomasyon sistemidir. Sistem; tiyatro oyunları, oyuncular, salonlar, etkinlikler, seyirciler ve bilet işlemlerinin veritabanı üzerinden yönetilmesini hedefler.

Proje iki ana parçadan oluşur:

- **Veritabanı katmanı:** Microsoft SQL Server üzerinde tablolar, stored procedure'ler, view'lar, trigger'lar, index'ler ve özel sorgular.
- **Uygulama katmanı:** C# Windows Forms ile geliştirilmiş; yönetici girişi, yönetim paneli (ana sayfa) ve altı tablo için ekleme, güncelleme, silme, listeleme ekranları içeren masaüstü arayüzü.

## 🎯 Projenin Amacı
Tiyatro organizasyonlarında kullanılan bilgilerin düzenli, güvenilir ve ilişkisel bir veritabanı yapısında tutulmasını sağlamak ve temel yönetim işlemlerini kolaylaştırmaktır.

## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Veritabanı | Microsoft SQL Server |
| Yönetim aracı | SQL Server Management Studio (SSMS) |
| Sorgu dili | T-SQL |
| Uygulama | C# – Windows Forms (.NET Framework 4.7.2) |
| Derleme | Visual Studio / MSBuild |
| Sürüm kontrolü | Git ve GitHub |

## 📸 Ekran Görüntüleri

### Giriş Ekranı
![Giriş Ekranı](Ekran_Goruntuleri/01_giris_ekrani.png)

### Hatalı Giriş Uyarısı
Yanlış kullanıcı adı veya şifre girildiğinde SQL Server üzerinden doğrulama başarısız olur ve uyarı gösterilir.

![Hatalı Giriş Uyarısı](Ekran_Goruntuleri/02_hatali_sifre.png)

### Ana Sayfa (Yönetim Paneli)
Doğru giriş yapıldıktan sonra açılan ana sayfada toplam oyun, etkinlik, oyuncu ve bilet sayıları ile yaklaşan etkinlikler listelenir. (Görüntü, demo veriler yüklendikten sonra alınmıştır.)

![Ana Sayfa](Ekran_Goruntuleri/03_ana_sayfa.png)

### Çıkış Onayı
"Çıkış Yap" butonuna basıldığında onay istenir; onaylanırsa oturum kapanır ve giriş ekranına dönülür.

![Çıkış Onayı](Ekran_Goruntuleri/04_cikis_onayi.png)

### Yönetim Ekranları (CRUD)

Ana sayfadaki menü butonlarıyla açılan ekranlarda her tablo için listeleme, ekleme, güncelleme ve silme işlemleri ayrı butonlarla yapılır. Tüm işlemler SQL Server'daki stored procedure'ler üzerinden yürütülür; ekranlarda satır seçildiğinde alanlar otomatik doldurulur. Ekran görüntüleri demo veriler yüklendikten sonra alınmıştır.

**Oyunlar** (`sp_OyunEkle`, `sp_OyunGuncelle`, `sp_OyunSil`, `sp_OyunlariListele`)

![Oyunlar](Ekran_Goruntuleri/05_oyunlar.png)

**Salonlar** (`sp_SalonEkle`, `sp_SalonGuncelle`, `sp_SalonSil`, `sp_SalonlariListele`)

![Salonlar](Ekran_Goruntuleri/06_salonlar.png)

**Oyuncular** — oyun seçimi birleşik kutudan yapılır (`sp_OyuncuEkle`, `sp_OyuncuGuncelle`, `sp_OyuncuSil`, `sp_OyunculariListele`)

![Oyuncular](Ekran_Goruntuleri/07_oyuncular.png)

**Etkinlikler** — oyun, salon, tarih ve bilet fiyatı alanları (`sp_EtkinlikEkle`, `sp_EtkinlikGuncelle`, `sp_EtkinlikSil`, `sp_EtkinlikleriListele`)

![Etkinlikler](Ekran_Goruntuleri/08_etkinlikler.png)

**Seyirciler** (`sp_SeyirciEkle`, `sp_SeyirciGuncelle`, `sp_SeyirciSil`, `sp_SeyircileriListele`)

![Seyirciler](Ekran_Goruntuleri/09_seyirciler.png)

**Biletler** — bilet kayıtlarının yanında `BiletSatisLoglari` tablosu ayrı bir tabloda gösterilir. Bilet eklenince `trg_BiletSatisLogu`, silinince `trg_BiletSilmeLogu` tetiklenir; log listesi "Logları Yenile" butonuyla da yenilenebilir (`sp_BiletEkle`, `sp_BiletGuncelle`, `sp_BiletSil`, `sp_BiletleriListele`, `sp_BiletSatisLoglariniListele`)

![Biletler](Ekran_Goruntuleri/10_biletler.png)

## 🔄 Uygulama Akışı

```text
Uygulama açılır
   └──> Giriş ekranı (frmGiris)
          ├── kullanıcı adı + şifre  ──> dbo.sp_YoneticiGiris ile SQL Server'da kontrol
          │        ├── hatalı ──> "Kullanıcı adı veya şifre hatalı!" uyarısı, şifre temizlenir
          │        └── doğru ──> Ana sayfa (frmAnaSayfa)
          │                         ├── Oyunlar / Salonlar / Oyuncular / Etkinlikler / Seyirciler / Biletler
          │                         │      └── seçili yönetim ekranı (frmOyunlar, frmSalonlar, ...)
          │                         │             └── Ekle / Güncelle / Sil / Temizle / Yenile  ──> stored procedure'ler
          │                         └── "Çıkış Yap" ──> onay ──> tekrar giriş ekranı
          └── kapat ──> uygulama sonlanır
```

## 🔐 Yönetici Girişi

| Bilgi | Değer |
|---|---|
| Varsayılan kullanıcı adı | `zehranuryanmaz` |
| Varsayılan şifre | `150825` |
| Şifre saklama | `SHA2_256` hash (`VARBINARY(32)`) — düz metin tutulmaz |
| Doğrulama | `dbo.sp_YoneticiGiris` stored procedure |

Giriş bilgileri `dbo.Yoneticiler` tablosundadır ve yalnızca `Aktif = 1` olan hesaplar giriş yapabilir. Şifre değiştirmek için:

```sql
UPDATE dbo.Yoneticiler
SET SifreHash = HASHBYTES('SHA2_256', N'yeniSifre')
WHERE KullaniciAdi = N'zehranuryanmaz';
```

## 🗄️ Veritabanı Yapısı

Veritabanında **8 tablo** bulunmaktadır (6 ana tablo + bilet log tablosu + yönetici tablosu):

1. **Oyunlar:** Tiyatro oyunlarının bilgilerini tutar (`OyunID`, `OyunAdi`, `OyunTuru`, `Sure`, `Aciklama`).
2. **Salonlar:** Tiyatro salonlarının bilgilerini tutar (`SalonID`, `SalonAdi`, `Kapasite`).
3. **Oyuncular:** Oyunlarda görev alan oyuncuların bilgilerini tutar (`OyuncuID`, `OyunID`, `Ad`, `Soyad`, `Telefon`).
4. **Etkinlikler:** Oyunların sahneleneceği etkinlikleri tutar (`EtkinlikID`, `OyunID`, `SalonID`, `Tarih`, `BiletFiyatı`).
5. **Seyirciler:** Seyirci bilgilerini tutar (`SeyirciID`, `Ad`, `Soyad`, `Telefon`, `Eposta`).
6. **Biletler:** Satılan biletlerin bilgilerini tutar (`BiletID`, `EtkinlikID`, `SeyirciID`, `SiraNo`, `KoltukNo`, `SatisTarihi`, `Durum`).
7. **BiletSatisLoglari:** Bilet satış ve silme hareketlerinin trigger'lar tarafından loglandığı tablodur (`LogID`, `BiletID`, `EtkinlikID`, `SeyirciID`, `SatisTarihi`, `Durum`, `KayitTarihi`, `IslemTuru`).
8. **Yoneticiler:** Giriş ekranı için yönetici hesaplarını tutar (`YoneticiID`, `KullaniciAdi`, `SifreHash`, `Aktif`).

### 🔗 İlişkiler (Foreign Key)
- `Oyuncular.OyunID` → `Oyunlar.OyunID`
- `Etkinlikler.OyunID` → `Oyunlar.OyunID`
- `Etkinlikler.SalonID` → `Salonlar.SalonID`
- `Biletler.EtkinlikID` → `Etkinlikler.EtkinlikID`
- `Biletler.SeyirciID` → `Seyirciler.SeyirciID`

## 🗺️ Veritabanı Diyagramı

![PerdeArkası Veritabanı Diyagramı](Veritabani_Diyagrami.png)

Diyagramın SSMS üzerindeki kayıtlı kopyası `perdearkasi_diyagram` adıyla veritabanında da bulunmaktadır.

## ⚙️ Stored Procedure Listesi

Her tablo için 4 CRUD işlemi (Ekle, Listele, Güncelle, Sil) olmak üzere toplam **24 stored procedure**, ayrıca giriş için **1** ve bilet loglarını listelemek için **1** stored procedure tanımlanmıştır (toplam **26**).

| Tablo | Ekle | Listele | Güncelle | Sil |
|---|---|---|---|---|
| Oyunlar | `sp_OyunEkle` | `sp_OyunlariListele` | `sp_OyunGuncelle` | `sp_OyunSil` |
| Salonlar | `sp_SalonEkle` | `sp_SalonlariListele` | `sp_SalonGuncelle` | `sp_SalonSil` |
| Oyuncular | `sp_OyuncuEkle` | `sp_OyunculariListele` | `sp_OyuncuGuncelle` | `sp_OyuncuSil` |
| Etkinlikler | `sp_EtkinlikEkle` | `sp_EtkinlikleriListele` | `sp_EtkinlikGuncelle` | `sp_EtkinlikSil` |
| Seyirciler | `sp_SeyirciEkle` | `sp_SeyircileriListele` | `sp_SeyirciGuncelle` | `sp_SeyirciSil` |
| Biletler | `sp_BiletEkle` | `sp_BiletleriListele` | `sp_BiletGuncelle` | `sp_BiletSil` |

| Amaç | Stored Procedure |
|---|---|
| Yönetici girişi | `sp_YoneticiGiris` |
| Bilet satış/silme loglarını listeleme | `sp_BiletSatisLoglariniListele` (`SQL proje kodları/Biletler/05_BiletSatisLoglariniListele.sql`) |

## 🧩 View'lar

| View | Açıklama |
|---|---|
| `vw_OyunOyuncuListesi` | Oyunları, o oyunda görev alan oyuncularla birlikte listeler |
| `vw_EtkinlikSalonListesi` | Etkinlikleri salon bilgileriyle birlikte listeler |
| `vw_BiletSeyirciListesi` | Biletleri seyirci bilgileriyle birlikte listeler |

## ⚡ Trigger'lar

| Trigger | Tablo | Olay | Görev |
|---|---|---|---|
| `trg_BiletSatisLogu` | `Biletler` | `AFTER INSERT` | Satılan her bileti `BiletSatisLoglari` tablosuna loglar |
| `trg_BiletSilmeLogu` | `Biletler` | `AFTER DELETE` | Silinen her bileti `IslemTuru = 'Silme'` bilgisiyle loglar |

## 📑 Index'ler

| Index | Tablo | Kolon |
|---|---|---|
| `IX_Biletler_EtkinlikID` | `Biletler` | `EtkinlikID` |
| `IX_Biletler_SeyirciID` | `Biletler` | `SeyirciID` |
| `IX_Etkinlikler_Tarih` | `Etkinlikler` | `Tarih` |
| `IX_Etkinlikler_OyunID` | `Etkinlikler` | `OyunID` |
| `IX_Etkinlikler_SalonID` | `Etkinlikler` | `SalonID` |
| `IX_Oyuncular_OyunID` | `Oyuncular` | `OyunID` |

## 🔎 Özel Sorgular

`Özel Sorgular` klasöründe 6 adet raporlama sorgusu bulunur:

| Dosya | Amaç |
|---|---|
| `01_EnCokBiletSatilanOyunlar.sql` | En çok bilet satılan oyunlar |
| `02_EtkinlikBazindaGelir.sql` | Etkinlik bazında toplam gelir |
| `03_OyunOyuncuKadroListesi.sql` | Oyun bazında oyuncu kadrosu |
| `04_SalonDolulukOrani.sql` | Salonların doluluk oranları |
| `05_TarihAraligindakiEtkinlikler.sql` | Belirli tarih aralığındaki etkinlikler |
| `06_SeyirciBiletGecmisi.sql` | Seyircilerin bilet geçmişi |

## 🚀 Kurulum Adımları

1. `SQL proje kodları/00_VeritabaniKurulum.sql` dosyasını SSMS'te çalıştırın. Bu script `PERDEARKASI` veritabanını, 8 tabloyu, Primary Key ve Foreign Key yapılarını ve varsayılan yönetici hesabını oluşturur.
2. `Biletler`, `Etkinlikler`, `Oyuncular`, `Oyunlar`, `Salonlar`, `Seyirciler` ve `Yonetici` klasörlerindeki stored procedure script'lerini çalıştırın. Script'ler `USE PERDEARKASI` ve `CREATE OR ALTER PROCEDURE` yapısında olduğu için mevcut veritabanında güvenle tekrar çalıştırılabilir.
3. `Trigger`, `Views` ve `Index` klasörlerindeki script'leri sırasıyla çalıştırın. (Trigger script'lerinden `01_BiletSatisLoglari.sql` yalnızca log tablosu yoksa çalıştırılmalıdır; tablo kurulum script'inde zaten oluşturulmaktadır.)
4. (İsteğe bağlı) `SQL proje kodları/PERDEARKASI_DEMO_VERILER.sql` dosyasını çalıştırarak demo verileri ekleyin (oyunlar, salonlar, oyuncular, seyirciler, etkinlikler ve biletler). Script tekrar çalıştırılabilir; mevcut kayıtları silmez, yalnızca eksik demo kayıtlarını ekler. Yalnızca örnek oyun kayıtları için `PERDEARKASI_OYUNLAR.sql` dosyası da kullanılabilir.
5. `PerdeArkasi/App.config` içindeki `PerdeArkasiDB` bağlantı cümlesindeki sunucu adını kendi SQL Server örneğinize göre düzenleyin:
   ```xml
   Data Source=localhost\MSSQLSERVER02;Initial Catalog=PERDEARKASI;Integrated Security=True;TrustServerCertificate=True
   ```
6. `PerdeArkasi.slnx` (veya `PerdeArkasi/PerdeArkasi.csproj`) dosyasını Visual Studio ile açıp derleyin ve çalıştırın.
7. Giriş ekranında varsayılan yönetici hesabıyla giriş yapın:
   - Kullanıcı adı: `zehranuryanmaz`
   - Şifre: `150825`
8. Veritabanı diyagramını SSMS'te `Veritabanı Diyagramları` altından görüntüleyebilir veya bu repodaki `Veritabani_Diyagrami.png` görseline bakabilirsiniz.

## 🧪 Demo Veriler

`SQL proje kodları/PERDEARKASI_DEMO_VERILER.sql` dosyası, ekranların dolu görünmesi için örnek kayıtlar ekler. Script **tekrar çalıştırılabilir (idempotent)** ve **mevcut kayıtları silmez**; yalnızca eksik olan demo kayıtlarını ekler. Biletler doğrudan `Biletler` tablosuna eklendiği için `trg_BiletSatisLogu` trigger'ı her bilet için otomatik olarak `Satış` logu oluşturur.

| Tablo | Eklenen demo kayıtları |
|---|---|
| Oyunlar | 6 oyun: Romeo ve Juliet (Trajedi, 130 dk), Hastalık Hastası (Komedi, 105 dk), Ah Şu Gençler (Gençlik Komedisi, 85 dk), Küçük Prens (Çocuk Müzikal, 70 dk), Macbeth (Trajedi, 140 dk), Vatan Kurtaran Şaban (Komedi, 100 dk) |
| Salonlar | 4 salon: Büyük Sahne (600), Stüdyo Sahne (180), Kara Kutu Sahne (120), Açık Hava Sahnesi (400) |
| Oyuncular | 12 oyuncu: **Ozan Can Atacan, Elif Karakuş, Zilan Taşcı, Emir Bulutbeyaz, Emirhan Şimşek, Ezgi Kurt, Tuğsem Ercan** ile Deniz Aksoy, Selin Yıldız, Burak Demir, Melis Kaya, Caner Öztürk |
| Seyirciler | 10 seyirci (telefon ve e-posta bilgileriyle) |
| Etkinlikler | 13 etkinlik (Aralık 2026 – Mayıs 2027 tarihleri arasında, farklı oyun ve salonlarda) |
| Biletler | 33 bilet (29 Satıldı, 4 Rezerve, 2 İptal) — 33 `Satış` logu |

Script uygulandıktan sonra veritabanının genel durumu: **13 oyun, 6 salon, 19 oyuncu, 11 seyirci, 15 etkinlik, 35 bilet, 37 log** (bu sayılara daha önce eklenen kayıtlar da dahildir).

## 📂 Proje Yapısı

```text
PerdeArkasi/
├── README.md
├── Veritabani_Diyagrami.png
├── PerdeArkasi.slnx
├── .gitignore
├── Ekran_Goruntuleri/
│   ├── 01_giris_ekrani.png
│   ├── 02_hatali_sifre.png
│   ├── 03_ana_sayfa.png
│   ├── 04_cikis_onayi.png
│   ├── 05_oyunlar.png
│   ├── 06_salonlar.png
│   ├── 07_oyuncular.png
│   ├── 08_etkinlikler.png
│   ├── 09_seyirciler.png
│   └── 10_biletler.png
├── PerdeArkasi/                          (C# Windows Forms uygulaması)
│   ├── PerdeArkasi.csproj
│   ├── App.config                        (veritabanı bağlantı cümlesi)
│   ├── Program.cs                        (giriş -> ana sayfa -> çıkış döngüsü)
│   ├── frmGiris.cs / frmGiris.Designer.cs        (yönetici giriş ekranı)
│   ├── Form1.cs / Form1.Designer.cs              (frmAnaSayfa - yönetim paneli)
│   ├── frmOyunlar.cs / frmOyunlar.Designer.cs    (oyun yönetim ekranı)
│   ├── frmSalonlar.cs / frmSalonlar.Designer.cs  (salon yönetim ekranı)
│   ├── frmOyuncular.cs / frmOyuncular.Designer.cs        (oyuncu yönetim ekranı)
│   ├── frmEtkinlikler.cs / frmEtkinlikler.Designer.cs    (etkinlik yönetim ekranı)
│   ├── frmSeyirciler.cs / frmSeyirciler.Designer.cs      (seyirci yönetim ekranı)
│   ├── frmBiletler.cs / frmBiletler.Designer.cs          (bilet + log ekranı)
│   ├── VeriErisim.cs                     (stored procedure çağrıları, parametreler, SQL hata mesajları)
│   ├── Secenekler.cs                     (birleşik kutular için ID / metin yardımcısı)
│   ├── Tasarim.cs                        (yuvarlatılmış köşe / kenarlık / grid biçimlendirme)
│   └── Properties/
└── SQL proje kodları/
    ├── 00_VeritabaniKurulum.sql
    ├── PERDEARKASI_DEMO_VERILER.sql
    ├── PERDEARKASI_OYUNLAR.sql
    ├── PERDEARKASI_DÜZENLEME.sql
    ├── Biletler/        (01_BiletEkle, 02_BiletleriListele, 03_BiletGuncelle, 04_BiletSil, 05_BiletSatisLoglariniListele)
    ├── Etkinlikler/     (01_EtkinlikEkle, 02_EtkinlikleriListele, 03_EtkinlikGuncelle, 04_EtkinlikSil)
    ├── Index/           (6 index script'i)
    ├── Oyuncular/       (01_OyuncuEkle, 02_OyunculariListele, 03_OyuncuGuncelle, 04_OyuncuSil)
    ├── Oyunlar/         (01_OyunEkle, 02_OyunGuncelle, 03_OyunlariListele, 04_OyunSil)
    ├── Salonlar/        (01_SalonEkle, 02_SalonlariListele, 03_SalonGuncelle, 04_SalonSil)
    ├── Seyirciler/      (01_SeyirciEkle, 02_SeyircileriListele, 03_SeyirciGuncelle, 04_SeyirciSil)
    ├── Trigger/         (01_BiletSatisLoglari, 02_BiletSatisTrigger, 03_LogTablosuIslemTuru, 04_BiletSilmeTrigger)
    ├── Views/           (01_OyunOyuncuListesi, 02_EtkinlikSalonListesi, 03_BiletSeyirciListesi)
    ├── Yonetici/        (01_YoneticiTablosu, 02_YoneticiGiris)
    └── Özel Sorgular/   (6 raporlama sorgusu)
```

## ✅ Gerçekleştirilen İşlemler
- 8 tablo ve Primary Key / Foreign Key ilişkileri (5 Foreign Key)
- Veritabanı diyagramı (`perdearkasi_diyagram`)
- Her tablo için 4'er adet CRUD stored procedure'ü (toplam 24)
- Yönetici girişi için `Yoneticiler` tablosu, SHA2_256 hash ile şifreleme ve `sp_YoneticiGiris` prosedürü
- Bilet loglarını listelemek için `sp_BiletSatisLoglariniListele` prosedürü (toplam 26 prosedür)
- Tüm CRUD prosedürlerinin ekleme, listeleme, güncelleme ve silme adımlarıyla test edilmesi
- Bilet satış ve silme hareketlerini loglayan 2 trigger ve `BiletSatisLoglari` tablosu
- 3 view, 6 index ve 6 özel sorgu
- C# Windows Forms arayüzü:
  - Tasarıma uygun yönetici giriş ekranı (bordo/krem tema, yuvarlatılmış köşeler, örnek yazılar)
  - SQL Server üzerinden doğrulama, hatalı girişte uyarı
  - Ana sayfa: oyun, etkinlik, oyuncu ve bilet sayaçları ile yaklaşan etkinlikler tablosu
  - "Çıkış Yap" ile onaylı çıkış ve giriş ekranına dönüş
  - Veritabanına bağlanılamazsa yalnızca hata durumunda mesaj gösterme
  - Menüden açılan 6 yönetim ekranı: **Oyunlar, Salonlar, Oyuncular, Etkinlikler, Seyirciler, Biletler**
    - Her ekranda ayrı **Ekle, Güncelle, Sil, Temizle, Yenile** butonları ve alanlar için etiket + metin kutusu / birleşik kutu / sayı kutusu / tarih seçici
    - Listeleme ve tüm CRUD işlemleri yalnızca stored procedure'ler üzerinden (`VeriErisim` sınıfı); arayüzde satır içi SQL yok
    - Grid'de satır seçilince alanların otomatik dolması (`CurrentCellChanged`), silme öncesi onay penceresi
    - Zorunlu alan, geçersiz değer, yabancı anahtar (547), tekrar eden kayıt (2601/2627) gibi SQL hatalarının Türkçe mesajlarla gösterilmesi
    - **Biletler** ekranında `BiletSatisLoglari` için ayrı tablo, **"Logları Yenile"** butonu ve ekleme/güncelleme/silme sonrası logların otomatik yenilenmesi; silme onayında `trg_BiletSilmeLogu` bilgisi
    - Yönetim ekranı kapatılınca ana sayfa sayaçlarının ve yaklaşan etkinliklerin yenilenmesi
  - Ekranlardaki tüm Ekle / Güncelle / Sil / Listele akışlarının otomatik test programıyla uçtan uca doğrulanması (26/26 adım başarılı)
- Demo verileri (`PERDEARKASI_DEMO_VERILER.sql`): 6 oyun, 4 salon, 12 oyuncu, 10 seyirci, 13 etkinlik ve 33 bilet; tekrar çalıştırılabilir, mevcut kayıtları silmez
- Ekran görüntüleri ve ayrıntılı README

## 🚧 Geliştirme Aşaması
Proje geliştirme süreci devam etmektedir. Sonraki aşamalarda planlananlar:

- Ana sayfa sayımlarının ve listelerin stored procedure / view'lar üzerinden alınması
- Özel sorguların raporlar ekranında gösterilmesi
- Bilet güncellemelerinin de loglanması için UPDATE trigger eklenmesi (şu an yalnızca ekleme ve silme loglanır)

## 👩‍💻 Geliştirici
Zehra Nur Yanmaz
