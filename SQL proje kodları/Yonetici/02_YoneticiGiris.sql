USE PERDEARKASI;
GO

-- Giris ekranindan cagrilir.
-- Kullanici adi + sifre dogruysa yonetici bilgisini dondurur, degilse bos sonuc.
CREATE OR ALTER PROCEDURE dbo.sp_YoneticiGiris
    @KullaniciAdi NVARCHAR(50),
    @Sifre        NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT YoneticiID,
           KullaniciAdi
    FROM dbo.Yoneticiler
    WHERE KullaniciAdi = @KullaniciAdi
      AND SifreHash = HASHBYTES('SHA2_256', @Sifre)
      AND Aktif = 1;
END;
GO
