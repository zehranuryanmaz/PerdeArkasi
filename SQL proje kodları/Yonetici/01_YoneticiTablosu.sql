USE PERDEARKASI;
GO

-- Yonetici (admin) hesaplarinin tutuldugu tablo.
-- Sifreler duz metin degil, SHA2_256 hash olarak saklanir.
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

-- Varsayilan yonetici hesabi:  kullanici adi = zehranuryanmaz   /   sifre = 150825
IF NOT EXISTS (SELECT 1 FROM dbo.Yoneticiler WHERE KullaniciAdi = N'zehranuryanmaz')
BEGIN
    INSERT INTO dbo.Yoneticiler (KullaniciAdi, SifreHash)
    VALUES (N'zehranuryanmaz', HASHBYTES('SHA2_256', N'150825'));
END;
GO
