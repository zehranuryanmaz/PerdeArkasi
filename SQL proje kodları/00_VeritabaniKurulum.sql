-- ============================================================
-- PerdeArkası Veritabanı Kurulum Scripti
-- Veritabanını, 6 ana tabloyu, bilet satış log tablosunu ve yönetici tablosunu,
-- Primary Key ve Foreign Key yapılarıyla birlikte oluşturur.
-- ============================================================

IF DB_ID(N'PERDEARKASI') IS NULL
BEGIN
    CREATE DATABASE PERDEARKASI;
END;
GO

USE PERDEARKASI;
GO

-- 1) Oyunlar
IF OBJECT_ID(N'dbo.Oyunlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Oyunlar
    (
        OyunID      INT IDENTITY(1,1) NOT NULL,
        OyunAdi     NVARCHAR(100)     NOT NULL,
        OyunTuru    NVARCHAR(50)      NULL,
        Sure        INT               NULL,
        Aciklama    NVARCHAR(300)     NULL,
        CONSTRAINT PK_Oyunlar PRIMARY KEY (OyunID)
    );
END;
GO

-- 2) Salonlar
IF OBJECT_ID(N'dbo.Salonlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Salonlar
    (
        SalonID     INT IDENTITY(1,1) NOT NULL,
        SalonAdi    NVARCHAR(100)     NOT NULL,
        Kapasite    INT               NOT NULL,
        CONSTRAINT PK_Salonlar PRIMARY KEY (SalonID)
    );
END;
GO

-- 3) Oyuncular
IF OBJECT_ID(N'dbo.Oyuncular', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Oyuncular
    (
        OyuncuID    INT IDENTITY(1,1) NOT NULL,
        OyunID      INT               NOT NULL,
        Ad          NVARCHAR(50)      NOT NULL,
        Soyad       NVARCHAR(50)      NOT NULL,
        Telefon     NVARCHAR(20)      NULL,
        CONSTRAINT PK_Oyuncular PRIMARY KEY (OyuncuID),
        CONSTRAINT FK_Oyuncular_Oyunlar FOREIGN KEY (OyunID) REFERENCES dbo.Oyunlar (OyunID)
    );
END;
GO

-- 4) Etkinlikler
IF OBJECT_ID(N'dbo.Etkinlikler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Etkinlikler
    (
        EtkinlikID  INT IDENTITY(1,1) NOT NULL,
        OyunID      INT               NOT NULL,
        SalonID     INT               NOT NULL,
        Tarih       DATETIME2         NOT NULL,
        [BiletFiyatı] DECIMAL(10,2)   NOT NULL,
        CONSTRAINT PK_Etkinlikler PRIMARY KEY (EtkinlikID),
        CONSTRAINT FK_Etkinlikler_Oyunlar FOREIGN KEY (OyunID) REFERENCES dbo.Oyunlar (OyunID),
        CONSTRAINT FK_Etkinlikler_Salonlar FOREIGN KEY (SalonID) REFERENCES dbo.Salonlar (SalonID)
    );
END;
GO

-- 5) Seyirciler
IF OBJECT_ID(N'dbo.Seyirciler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Seyirciler
    (
        SeyirciID   INT IDENTITY(1,1) NOT NULL,
        Ad          NVARCHAR(50)      NOT NULL,
        Soyad       NVARCHAR(50)      NOT NULL,
        Telefon     NVARCHAR(20)      NULL,
        Eposta      NVARCHAR(100)     NULL,
        CONSTRAINT PK_Seyirciler PRIMARY KEY (SeyirciID)
    );
END;
GO

-- 6) Biletler
IF OBJECT_ID(N'dbo.Biletler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Biletler
    (
        BiletID     INT IDENTITY(1,1) NOT NULL,
        EtkinlikID  INT               NOT NULL,
        SeyirciID   INT               NOT NULL,
        SiraNo      INT               NOT NULL,
        KoltukNo    INT               NOT NULL,
        SatisTarihi DATETIME2         NOT NULL,
        Durum       NVARCHAR(20)      NOT NULL,
        CONSTRAINT PK_Biletler PRIMARY KEY (BiletID),
        CONSTRAINT FK_Biletler_Etkinlikler FOREIGN KEY (EtkinlikID) REFERENCES dbo.Etkinlikler (EtkinlikID),
        CONSTRAINT FK_Biletler_Seyirciler FOREIGN KEY (SeyirciID) REFERENCES dbo.Seyirciler (SeyirciID)
    );
END;
GO

-- 7) BiletSatisLoglari
-- Trigger'larin (trg_BiletSatisLogu, trg_BiletSilmeLogu) kayit yazdigi log tablosu.
IF OBJECT_ID(N'dbo.BiletSatisLoglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BiletSatisLoglari
    (
        LogID       INT IDENTITY(1,1) NOT NULL,
        BiletID     INT               NOT NULL,
        EtkinlikID  INT               NOT NULL,
        SeyirciID   INT               NOT NULL,
        SatisTarihi DATETIME2         NOT NULL,
        Durum       NVARCHAR(20)      NOT NULL,
        KayitTarihi DATETIME2         NULL
            CONSTRAINT DF_BiletSatisLoglari_KayitTarihi DEFAULT SYSDATETIME(),
        IslemTuru   NVARCHAR(20)      NOT NULL
            CONSTRAINT DF_BiletSatisLoglari_IslemTuru DEFAULT N'Satış',
        CONSTRAINT PK_BiletSatisLoglari PRIMARY KEY (LogID)
    );
END;
GO

-- 8) Yoneticiler (giris ekrani icin admin hesaplari)
IF OBJECT_ID(N'dbo.Yoneticiler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Yoneticiler
    (
        YoneticiID   INT IDENTITY(1,1) NOT NULL,
        KullaniciAdi NVARCHAR(50)     NOT NULL,
        SifreHash    VARBINARY(32)    NOT NULL,
        Aktif        BIT              NOT NULL
            CONSTRAINT DF_Yoneticiler_Aktif DEFAULT 1,
        CONSTRAINT PK_Yoneticiler PRIMARY KEY (YoneticiID),
        CONSTRAINT UQ_Yoneticiler_KullaniciAdi UNIQUE (KullaniciAdi)
    );
END;
GO

-- Varsayilan yonetici hesabi: zehranuryanmaz / 150825
IF NOT EXISTS (SELECT 1 FROM dbo.Yoneticiler WHERE KullaniciAdi = N'zehranuryanmaz')
BEGIN
    INSERT INTO dbo.Yoneticiler (KullaniciAdi, SifreHash)
    VALUES (N'zehranuryanmaz', HASHBYTES('SHA2_256', N'150825'));
END;
GO
