# 🎭 PerdeArkası – Tiyatro Otomasyon Sistemi

## 📌 Proje Hakkında
PerdeArkası, tiyatro organizasyonlarının yönetimini kolaylaştırmak amacıyla geliştirilen bir tiyatro otomasyon sistemidir. Sistem; tiyatro oyunları, oyuncular, salonlar, etkinlikler, seyirciler ve bilet işlemlerinin veritabanı üzerinden yönetilmesini hedefler.

## 🎯 Projenin Amacı
Tiyatro organizasyonlarında kullanılan bilgilerin düzenli, güvenilir ve ilişkisel bir veritabanı yapısında tutulmasını sağlamak ve temel yönetim işlemlerini kolaylaştırmaktır.

## 🛠️ Kullanılan Teknolojiler
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- T-SQL
- Git ve GitHub

## 🗄️ Veritabanı Yapısı

Veritabanında 6 temel tablo bulunmaktadır:

1. **Oyunlar:** Tiyatro oyunlarının bilgilerini tutar (`OyunID`, `OyunAdi`, `OyunTuru`, `Sure`, `Aciklama`).
2. **Salonlar:** Tiyatro salonlarının bilgilerini tutar (`SalonID`, `SalonAdi`, `Kapasite`).
3. **Oyuncular:** Oyunlarda görev alan oyuncuların bilgilerini tutar (`OyuncuID`, `OyunID`, `Ad`, `Soyad`, `Telefon`).
4. **Etkinlikler:** Oyunların sahneleneceği etkinlikleri tutar (`EtkinlikID`, `OyunID`, `SalonID`, `Tarih`, `BiletFiyatı`).
5. **Seyirciler:** Seyirci bilgilerini tutar (`SeyirciID`, `Ad`, `Soyad`, `Telefon`, `Eposta`).
6. **Biletler:** Satılan biletlerin bilgilerini tutar (`BiletID`, `EtkinlikID`, `SeyirciID`, `SiraNo`, `KoltukNo`, `SatisTarihi`, `Durum`).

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

Her tablo için 4 CRUD işlemi (Ekle, Listele, Güncelle, Sil) olmak üzere toplam **24 stored procedure** tanımlanmıştır.

| Tablo | Ekle | Listele | Güncelle | Sil |
|---|---|---|---|---|
| Oyunlar | `sp_OyunEkle` | `sp_OyunlariListele` | `sp_OyunGuncelle` | `sp_OyunSil` |
| Salonlar | `sp_SalonEkle` | `sp_SalonlariListele` | `sp_SalonGuncelle` | `sp_SalonSil` |
| Oyuncular | `sp_OyuncuEkle` | `sp_OyunculariListele` | `sp_OyuncuGuncelle` | `sp_OyuncuSil` |
| Etkinlikler | `sp_EtkinlikEkle` | `sp_EtkinlikleriListele` | `sp_EtkinlikGuncelle` | `sp_EtkinlikSil` |
| Seyirciler | `sp_SeyirciEkle` | `sp_SeyircileriListele` | `sp_SeyirciGuncelle` | `sp_SeyirciSil` |
| Biletler | `sp_BiletEkle` | `sp_BiletleriListele` | `sp_BiletGuncelle` | `sp_BiletSil` |

## 🚀 Kurulum Adımları

1. `SQL proje kodları/00_VeritabaniKurulum.sql` dosyasını SSMS'te çalıştırın. Bu script `PERDEARKASI` veritabanını, 6 tabloyu, Primary Key ve Foreign Key yapılarını oluşturur.
2. (İsteğe bağlı) `SQL proje kodları/PERDEARKASI_OYUNLAR.sql` dosyasını çalıştırarak örnek oyun kayıtlarını ekleyin.
3. `Biletler`, `Etkinlikler`, `Oyuncular`, `Oyunlar`, `Salonlar` ve `Seyirciler` klasörlerindeki stored procedure script'lerini çalıştırın. Script'ler `USE PERDEARKASI` ve `CREATE OR ALTER PROCEDURE` yapısında olduğu için mevcut veritabanında güvenle tekrar çalıştırılabilir.
4. Veritabanı diyagramını SSMS'te `Veritabanı Diyagramları` altından görüntüleyebilir veya bu repodaki `Veritabani_Diyagrami.png` görseline bakabilirsiniz.

## 📂 Proje Yapısı

```text
PerdeArkasi/
├── README.md
├── Veritabani_Diyagrami.png
└── SQL proje kodları/
    ├── 00_VeritabaniKurulum.sql
    ├── PERDEARKASI_OYUNLAR.sql
    ├── PERDEARKASI_DÜZENLEME.sql
    ├── Biletler/        (01_BiletEkle, 02_BiletleriListele, 03_BiletGuncelle, 04_BiletSil)
    ├── Etkinlikler/     (01_EtkinlikEkle, 02_EtkinlikleriListele, 03_EtkinlikGuncelle, 04_EtkinlikSil)
    ├── Oyuncular/       (01_OyuncuEkle, 02_OyunculariListele, 03_OyuncuGuncelle, 04_OyuncuSil)
    ├── Oyunlar/         (01_OyunEkle, 02_OyunGuncelle, 03_OyunlariListele, 04_OyunSil)
    ├── Salonlar/        (01_SalonEkle, 02_SalonlariListele, 03_SalonGuncelle, 04_SalonSil)
    └── Seyirciler/      (01_SeyirciEkle, 02_SeyircileriListele, 03_SeyirciGuncelle, 04_SeyirciSil)
```

## ✅ Gerçekleştirilen İşlemler
- Altı tablo ve Primary Key / Foreign Key ilişkileri
- Veritabanı diyagramı
- Her tablo için 4'er adet CRUD stored procedure'ü (toplam 24)
- Tüm CRUD prosedürlerinin ekleme, listeleme, güncelleme ve silme adımlarıyla test edilmesi
- Veritabanı kurulum script'i ve diyagram görseli

## 🚧 Geliştirme Aşaması
Proje geliştirme süreci devam etmektedir. Trigger, View, Index, özel SQL sorguları ve C# Windows Forms arayüzü sonraki geliştirme aşamalarında projeye eklenecektir.

## 👩‍💻 Geliştirici
Zehra Nur Yanmaz
