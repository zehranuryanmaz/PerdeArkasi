USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporEtkinlikBazindaGelir
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        E.EtkinlikID,
        O.OyunAdi,
        COUNT(B.BiletID) AS SatilanBiletSayisi,
        E.BiletFiyatı,
        SUM(E.BiletFiyatı) AS ToplamGelir
    FROM dbo.Etkinlikler E
    INNER JOIN dbo.Oyunlar O
        ON E.OyunID = O.OyunID
    INNER JOIN dbo.Biletler B
        ON E.EtkinlikID = B.EtkinlikID
    GROUP BY
        E.EtkinlikID,
        O.OyunAdi,
        E.BiletFiyatı
    ORDER BY ToplamGelir DESC;
END;
GO
