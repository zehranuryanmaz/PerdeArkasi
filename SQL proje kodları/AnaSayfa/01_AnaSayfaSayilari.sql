USE PERDEARKASI;
GO

-- Ana sayfadaki sayaçlar için çağrılır:
-- oyun, oyuncu, etkinlik ve bilet sayılarını tek satırda döndürür.
CREATE OR ALTER PROCEDURE dbo.sp_AnaSayfaSayilari
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Oyunlar)     AS OyunSayisi,
        (SELECT COUNT(*) FROM dbo.Oyuncular)   AS OyuncuSayisi,
        (SELECT COUNT(*) FROM dbo.Etkinlikler) AS EtkinlikSayisi,
        (SELECT COUNT(*) FROM dbo.Biletler)    AS BiletSayisi;
END;
GO
