-- ============================================================
-- PerdeArkası - Demo Veriler
-- Oyunlar, salonlar, oyuncular, seyirciler, etkinlikler ve biletler
-- için örnek (demo) kayıtlar ekler.
--
-- Özellikler:
--   * Tekrar çalıştırılabilir (idempotent): aynı kaydı ikinci kez eklemez.
--   * Mevcut kayıtları silmez; yalnızca eksik demo kayıtlarını ekler.
--   * Biletler trigger (trg_BiletSatisLogu) üzerinden otomatik loglanır.
-- ============================================================

USE PERDEARKASI;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- --------------------------------------------------------
    -- 1) OYUNLAR
    -- --------------------------------------------------------
    DECLARE @Oyunlar TABLE
    (
        OyunAdi   NVARCHAR(200) NOT NULL PRIMARY KEY,
        OyunTuru  NVARCHAR(100) NULL,
        Sure      INT           NULL,
        Aciklama  NVARCHAR(600) NULL
    );

    INSERT INTO @Oyunlar (OyunAdi, OyunTuru, Sure, Aciklama) VALUES
        (N'Romeo ve Juliet',        N'Trajedi',          130, N'Shakespeare''in Verona''da geçen ölümsüz aşk trajedisi.'),
        (N'Hastalık Hastası',       N'Komedi',           105, N'Molière''in evhamlı Argan karakteri üzerinden sağlık takıntısını anlatan komedi.'),
        (N'Ah Şu Gençler',          N'Gençlik Komedisi',  85, N'Turgut Özakman''ın gençlerin dünyasını mizahla anlatan oyunu.'),
        (N'Küçük Prens',            N'Çocuk Müzikal',     70, N'Saint-Exupéry''nin eserinden çocuklar ve yetişkinler için sahneye uyarlanan müzikal.'),
        (N'Macbeth',                N'Trajedi',          140, N'Shakespeare''in hırs, iktidar ve vicdan üzerine trajedisi.'),
        (N'Vatan Kurtaran Şaban',   N'Komedi',           100, N'Haldun Taner''in bürokrasi ve gösteriş üzerine taşlamalı komedisi.');

    INSERT INTO dbo.Oyunlar (OyunAdi, OyunTuru, Sure, Aciklama)
    SELECT o.OyunAdi, o.OyunTuru, o.Sure, o.Aciklama
    FROM @Oyunlar o
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Oyunlar x WHERE x.OyunAdi = o.OyunAdi
    );

    -- --------------------------------------------------------
    -- 2) SALONLAR
    -- --------------------------------------------------------
    DECLARE @Salonlar TABLE
    (
        SalonAdi  NVARCHAR(200) NOT NULL PRIMARY KEY,
        Kapasite  INT           NOT NULL
    );

    INSERT INTO @Salonlar (SalonAdi, Kapasite) VALUES
        (N'Büyük Sahne',         600),
        (N'Stüdyo Sahne',        180),
        (N'Kara Kutu Sahne',     120),
        (N'Açık Hava Sahnesi',   400);

    INSERT INTO dbo.Salonlar (SalonAdi, Kapasite)
    SELECT s.SalonAdi, s.Kapasite
    FROM @Salonlar s
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Salonlar x WHERE x.SalonAdi = s.SalonAdi
    );

    -- --------------------------------------------------------
    -- 3) OYUNCULAR
    -- --------------------------------------------------------
    DECLARE @Oyuncular TABLE
    (
        OyunAdi   NVARCHAR(200) NOT NULL,
        Ad        NVARCHAR(100) NOT NULL,
        Soyad     NVARCHAR(100) NOT NULL,
        Telefon   NVARCHAR(40)  NULL
    );

    INSERT INTO @Oyuncular (OyunAdi, Ad, Soyad, Telefon) VALUES
        (N'Romeo ve Juliet',      N'Ozan Can',  N'Atacan',      N'0532 111 22 33'),
        (N'Romeo ve Juliet',      N'Elif',      N'Karakuş',     N'0533 222 33 44'),
        (N'Ah Şu Gençler',        N'Zilan',     N'Taşcı',       N'0534 333 44 55'),
        (N'Hastalık Hastası',     N'Emir',      N'Bulutbeyaz',  N'0535 444 55 66'),
        (N'Macbeth',              N'Emirhan',   N'Şimşek',      N'0536 555 66 77'),
        (N'Küçük Prens',          N'Ezgi',      N'Kurt',        N'0537 666 77 88'),
        (N'Küçük Prens',          N'Tuğsem',    N'Ercan',       N'0538 777 88 99'),
        (N'Ah Şu Gençler',        N'Deniz',     N'Aksoy',       N'0539 888 99 00'),
        (N'Macbeth',              N'Selin',     N'Yıldız',      N'0541 123 45 67'),
        (N'Vatan Kurtaran Şaban', N'Burak',     N'Demir',       N'0542 234 56 78'),
        (N'Hastalık Hastası',     N'Melis',     N'Kaya',        N'0543 345 67 89'),
        (N'Vatan Kurtaran Şaban', N'Caner',     N'Öztürk',      N'0544 456 78 90');

    INSERT INTO dbo.Oyuncular (OyunID, Ad, Soyad, Telefon)
    SELECT o.OyunID, y.Ad, y.Soyad, y.Telefon
    FROM @Oyuncular y
    INNER JOIN dbo.Oyunlar o ON o.OyunAdi = y.OyunAdi
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Oyuncular x
        WHERE x.OyunID = o.OyunID
          AND x.Ad = y.Ad
          AND x.Soyad = y.Soyad
    );

    -- --------------------------------------------------------
    -- 4) SEYİRCİLER
    -- --------------------------------------------------------
    DECLARE @Seyirciler TABLE
    (
        Ad       NVARCHAR(100) NOT NULL,
        Soyad    NVARCHAR(100) NOT NULL,
        Telefon  NVARCHAR(40)  NULL,
        Eposta   NVARCHAR(200) NULL
    );

    INSERT INTO @Seyirciler (Ad, Soyad, Telefon, Eposta) VALUES
        (N'Ayşe',    N'Yılmaz',  N'0530 101 20 30', N'ayse.yilmaz@ornek.com'),
        (N'Mehmet',  N'Kaya',    N'0531 202 30 40', N'mehmet.kaya@ornek.com'),
        (N'Fatma',   N'Demir',   N'0532 303 40 50', N'fatma.demir@ornek.com'),
        (N'Ahmet',   N'Çelik',   N'0533 404 50 60', N'ahmet.celik@ornek.com'),
        (N'Zeynep',  N'Şahin',   N'0534 505 60 70', N'zeynep.sahin@ornek.com'),
        (N'Mustafa', N'Yıldız',  N'0535 606 70 80', N'mustafa.yildiz@ornek.com'),
        (N'Elif',    N'Özdemir', N'0536 707 80 90', N'elif.ozdemir@ornek.com'),
        (N'Can',     N'Arslan',  N'0537 808 90 00', N'can.arslan@ornek.com'),
        (N'Merve',   N'Doğan',   N'0538 909 00 10', N'merve.dogan@ornek.com'),
        (N'Emre',    N'Koç',     N'0539 111 22 33', N'emre.koc@ornek.com');

    INSERT INTO dbo.Seyirciler (Ad, Soyad, Telefon, Eposta)
    SELECT s.Ad, s.Soyad, s.Telefon, s.Eposta
    FROM @Seyirciler s
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Seyirciler x
        WHERE x.Ad = s.Ad
          AND x.Soyad = s.Soyad
          AND ISNULL(x.Eposta, N'') = ISNULL(s.Eposta, N'')
    );

    -- --------------------------------------------------------
    -- 5) ETKİNLİKLER
    -- --------------------------------------------------------
    DECLARE @Etkinlikler TABLE
    (
        OyunAdi      NVARCHAR(200)  NOT NULL,
        SalonAdi     NVARCHAR(200)  NOT NULL,
        Tarih        DATETIME2(0)   NOT NULL,
        BiletFiyati  DECIMAL(10, 2) NOT NULL
    );

    INSERT INTO @Etkinlikler (OyunAdi, SalonAdi, Tarih, BiletFiyati) VALUES
        (N'Romeo ve Juliet',        N'Büyük Sahne',        '2027-01-08 20:00:00', 220.00),
        (N'Romeo ve Juliet',        N'Büyük Sahne',        '2027-01-09 20:00:00', 220.00),
        (N'Hastalık Hastası',       N'Stüdyo Sahne',       '2027-01-15 19:30:00', 180.00),
        (N'Ah Şu Gençler',          N'Stüdyo Sahne',       '2027-01-22 19:00:00', 150.00),
        (N'Küçük Prens',            N'Kara Kutu Sahne',    '2027-01-24 13:00:00', 120.00),
        (N'Küçük Prens',            N'Kara Kutu Sahne',    '2027-01-31 13:00:00', 120.00),
        (N'Macbeth',                N'Büyük Sahne',        '2027-02-05 20:00:00', 250.00),
        (N'Lüküs Hayat',            N'Büyük Sahne',        '2027-02-12 20:00:00', 200.00),
        (N'Cimri',                  N'Stüdyo Sahne',       '2027-02-20 19:30:00', 170.00),
        (N'Bir Taht Meselesi',      N'Kara Kutu Sahne',    '2027-03-05 19:00:00', 140.00),
        (N'Tirat Gecesi',           N'Stüdyo Sahne',       '2027-03-12 20:00:00', 160.00),
        (N'Keşanlı Ali Destanı',    N'Büyük Sahne',        '2027-03-19 20:00:00', 210.00),
        (N'Vatan Kurtaran Şaban',   N'Açık Hava Sahnesi',  '2027-05-14 20:30:00', 200.00);

    INSERT INTO dbo.Etkinlikler (OyunID, SalonID, Tarih, [BiletFiyatı])
    SELECT o.OyunID, s.SalonID, e.Tarih, e.BiletFiyati
    FROM @Etkinlikler e
    INNER JOIN dbo.Oyunlar  o ON o.OyunAdi  = e.OyunAdi
    INNER JOIN dbo.Salonlar s ON s.SalonAdi = e.SalonAdi
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Etkinlikler x
        WHERE x.OyunID  = o.OyunID
          AND x.SalonID = s.SalonID
          AND x.Tarih   = e.Tarih
    );

    -- --------------------------------------------------------
    -- 6) BİLETLER
    -- (Her bilet eklendiğinde trg_BiletSatisLogu otomatik log yazar.)
    -- --------------------------------------------------------
    DECLARE @Biletler TABLE
    (
        OyunAdi         NVARCHAR(200) NOT NULL,
        SalonAdi        NVARCHAR(200) NOT NULL,
        EtkinlikTarihi  DATETIME2(0)  NOT NULL,
        SeyirciAd       NVARCHAR(100) NOT NULL,
        SeyirciSoyad    NVARCHAR(100) NOT NULL,
        SiraNo          INT           NOT NULL,
        KoltukNo        INT           NOT NULL,
        SatisTarihi     DATETIME2(0)  NOT NULL,
        Durum           NVARCHAR(40)  NOT NULL
    );

    INSERT INTO @Biletler (OyunAdi, SalonAdi, EtkinlikTarihi, SeyirciAd, SeyirciSoyad, SiraNo, KoltukNo, SatisTarihi, Durum) VALUES
        (N'Romeo ve Juliet',      N'Büyük Sahne',       '2027-01-08 20:00:00', N'Ayşe',    N'Yılmaz',  1,  1, '2026-12-19 10:30:00', N'Satıldı'),
        (N'Romeo ve Juliet',      N'Büyük Sahne',       '2027-01-08 20:00:00', N'Mehmet',  N'Kaya',    1,  2, '2026-12-19 11:05:00', N'Satıldı'),
        (N'Romeo ve Juliet',      N'Büyük Sahne',       '2027-01-08 20:00:00', N'Fatma',   N'Demir',   2,  5, '2026-12-20 14:20:00', N'Rezerve'),
        (N'Romeo ve Juliet',      N'Büyük Sahne',       '2027-01-09 20:00:00', N'Ahmet',   N'Çelik',   3,  4, '2026-12-20 09:40:00', N'Satıldı'),
        (N'Romeo ve Juliet',      N'Büyük Sahne',       '2027-01-09 20:00:00', N'Zeynep',  N'Şahin',   3,  5, '2026-12-20 16:10:00', N'Satıldı'),
        (N'Hastalık Hastası',     N'Stüdyo Sahne',      '2027-01-15 19:30:00', N'Mustafa', N'Yıldız',  1, 10, '2026-12-18 13:25:00', N'Satıldı'),
        (N'Hastalık Hastası',     N'Stüdyo Sahne',      '2027-01-15 19:30:00', N'Elif',    N'Özdemir', 1, 11, '2026-12-19 15:45:00', N'Satıldı'),
        (N'Hastalık Hastası',     N'Stüdyo Sahne',      '2027-01-15 19:30:00', N'Can',     N'Arslan',  2,  1, '2026-12-20 10:05:00', N'İptal'),
        (N'Ah Şu Gençler',        N'Stüdyo Sahne',      '2027-01-22 19:00:00', N'Merve',   N'Doğan',   4,  6, '2026-12-21 12:30:00', N'Satıldı'),
        (N'Ah Şu Gençler',        N'Stüdyo Sahne',      '2027-01-22 19:00:00', N'Emre',    N'Koç',     4,  7, '2026-12-21 12:35:00', N'Satıldı'),
        (N'Küçük Prens',          N'Kara Kutu Sahne',   '2027-01-24 13:00:00', N'Zeynep',  N'Şahin',   1,  3, '2026-12-20 18:00:00', N'Satıldı'),
        (N'Küçük Prens',          N'Kara Kutu Sahne',   '2027-01-24 13:00:00', N'Fatma',   N'Demir',   1,  4, '2026-12-20 18:05:00', N'Satıldı'),
        (N'Küçük Prens',          N'Kara Kutu Sahne',   '2027-01-31 13:00:00', N'Mehmet',  N'Kaya',    2,  2, '2026-12-21 09:15:00', N'Satıldı'),
        (N'Küçük Prens',          N'Kara Kutu Sahne',   '2027-01-31 13:00:00', N'Merve',   N'Doğan',   2,  3, '2026-12-21 09:20:00', N'Rezerve'),
        (N'Macbeth',              N'Büyük Sahne',       '2027-02-05 20:00:00', N'Ahmet',   N'Çelik',   5,  1, '2026-12-19 20:10:00', N'Satıldı'),
        (N'Macbeth',              N'Büyük Sahne',       '2027-02-05 20:00:00', N'Elif',    N'Özdemir', 5,  2, '2026-12-19 20:15:00', N'Satıldı'),
        (N'Macbeth',              N'Büyük Sahne',       '2027-02-05 20:00:00', N'Emre',    N'Koç',     5,  3, '2026-12-19 20:20:00', N'Satıldı'),
        (N'Macbeth',              N'Büyük Sahne',       '2027-02-05 20:00:00', N'Can',     N'Arslan',  6,  8, '2026-12-21 17:40:00', N'Rezerve'),
        (N'Lüküs Hayat',          N'Büyük Sahne',       '2027-02-12 20:00:00', N'Ayşe',    N'Yılmaz',  7,  7, '2026-12-18 19:00:00', N'Satıldı'),
        (N'Lüküs Hayat',          N'Büyük Sahne',       '2027-02-12 20:00:00', N'Mustafa', N'Yıldız',  7,  8, '2026-12-18 19:05:00', N'Satıldı'),
        (N'Cimri',                N'Stüdyo Sahne',      '2027-02-20 19:30:00', N'Zeynep',  N'Şahin',   2,  9, '2026-12-21 14:00:00', N'Satıldı'),
        (N'Cimri',                N'Stüdyo Sahne',      '2027-02-20 19:30:00', N'Fatma',   N'Demir',   2, 10, '2026-12-21 14:05:00', N'Satıldı'),
        (N'Cimri',                N'Stüdyo Sahne',      '2027-02-20 19:30:00', N'Mehmet',  N'Kaya',    3,  1, '2026-12-21 14:10:00', N'İptal'),
        (N'Bir Taht Meselesi',    N'Kara Kutu Sahne',   '2027-03-05 19:00:00', N'Elif',    N'Özdemir', 3,  3, '2026-12-21 10:50:00', N'Satıldı'),
        (N'Bir Taht Meselesi',    N'Kara Kutu Sahne',   '2027-03-05 19:00:00', N'Ayşe',    N'Yılmaz',  3,  4, '2026-12-21 10:55:00', N'Rezerve'),
        (N'Tirat Gecesi',         N'Stüdyo Sahne',      '2027-03-12 20:00:00', N'Mustafa', N'Yıldız',  4, 12, '2026-12-18 21:10:00', N'Satıldı'),
        (N'Tirat Gecesi',         N'Stüdyo Sahne',      '2027-03-12 20:00:00', N'Ahmet',   N'Çelik',   4, 13, '2026-12-18 21:15:00', N'Satıldı'),
        (N'Keşanlı Ali Destanı',  N'Büyük Sahne',       '2027-03-19 20:00:00', N'Zeynep',  N'Şahin',   6,  6, '2026-12-19 12:00:00', N'Satıldı'),
        (N'Keşanlı Ali Destanı',  N'Büyük Sahne',       '2027-03-19 20:00:00', N'Fatma',   N'Demir',   6,  7, '2026-12-19 12:05:00', N'Satıldı'),
        (N'Keşanlı Ali Destanı',  N'Büyük Sahne',       '2027-03-19 20:00:00', N'Emre',    N'Koç',     6,  8, '2026-12-19 12:10:00', N'Satıldı'),
        (N'Vatan Kurtaran Şaban', N'Açık Hava Sahnesi', '2027-05-14 20:30:00', N'Can',     N'Arslan',  1, 15, '2026-12-20 11:30:00', N'Satıldı'),
        (N'Vatan Kurtaran Şaban', N'Açık Hava Sahnesi', '2027-05-14 20:30:00', N'Merve',   N'Doğan',   1, 16, '2026-12-20 11:35:00', N'Satıldı'),
        (N'Vatan Kurtaran Şaban', N'Açık Hava Sahnesi', '2027-05-14 20:30:00', N'Emre',    N'Koç',     2, 14, '2026-12-20 11:40:00', N'Satıldı');

    INSERT INTO dbo.Biletler (EtkinlikID, SeyirciID, SiraNo, KoltukNo, SatisTarihi, Durum)
    SELECT et.EtkinlikID, se.SeyirciID, b.SiraNo, b.KoltukNo, b.SatisTarihi, b.Durum
    FROM @Biletler b
    INNER JOIN dbo.Oyunlar     o  ON o.OyunAdi  = b.OyunAdi
    INNER JOIN dbo.Salonlar    s  ON s.SalonAdi = b.SalonAdi
    INNER JOIN dbo.Etkinlikler et ON et.OyunID  = o.OyunID
                                 AND et.SalonID = s.SalonID
                                 AND et.Tarih   = b.EtkinlikTarihi
    INNER JOIN dbo.Seyirciler  se ON se.Ad     = b.SeyirciAd
                                 AND se.Soyad  = b.SeyirciSoyad
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Biletler x
        WHERE x.EtkinlikID = et.EtkinlikID
          AND x.SiraNo     = b.SiraNo
          AND x.KoltukNo   = b.KoltukNo
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
GO

-- ============================================================
-- Özet
-- ============================================================
SELECT
    (SELECT COUNT(*) FROM dbo.Oyunlar)           AS OyunSayisi,
    (SELECT COUNT(*) FROM dbo.Salonlar)          AS SalonSayisi,
    (SELECT COUNT(*) FROM dbo.Oyuncular)         AS OyuncuSayisi,
    (SELECT COUNT(*) FROM dbo.Seyirciler)        AS SeyirciSayisi,
    (SELECT COUNT(*) FROM dbo.Etkinlikler)       AS EtkinlikSayisi,
    (SELECT COUNT(*) FROM dbo.Biletler)          AS BiletSayisi,
    (SELECT COUNT(*) FROM dbo.BiletSatisLoglari) AS LogSayisi;
GO
