USE PERDEARKASI;
GO

-- Ana sayfadaki "Yaklaşan Etkinlikler" listesi için çağrılır.
-- Veriler vw_YaklasanEtkinlikler görünümünden tarihe göre sıralı gelir.
CREATE OR ALTER PROCEDURE dbo.sp_YaklasanEtkinlikleriGetir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EtkinlikID,
        OyunAdi,
        SalonAdi,
        Tarih,
        [BiletFiyatı]
    FROM dbo.vw_YaklasanEtkinlikler
    ORDER BY Tarih ASC;
END;
GO
