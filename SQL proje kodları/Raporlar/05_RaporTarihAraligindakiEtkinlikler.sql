USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporTarihAraligindakiEtkinlikler
    @BaslangicTarihi DATETIME = '2027-01-01',
    @BitisTarihi DATETIME = '2027-02-01'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        E.EtkinlikID,
        O.OyunAdi,
        S.SalonAdi,
        E.Tarih,
        E.BiletFiyatı
    FROM dbo.Etkinlikler E
    INNER JOIN dbo.Oyunlar O
        ON E.OyunID = O.OyunID
    INNER JOIN dbo.Salonlar S
        ON E.SalonID = S.SalonID
    WHERE E.Tarih >= @BaslangicTarihi
      AND E.Tarih < @BitisTarihi;
END;
GO
