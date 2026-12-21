USE PERDEARKASI;
GO

-- Bugün ve sonrasındaki etkinlikler; oyun ve salon adlarıyla birlikte.
CREATE OR ALTER VIEW dbo.vw_YaklasanEtkinlikler
AS
SELECT
    E.EtkinlikID,
    O.OyunAdi,
    S.SalonAdi,
    E.Tarih,
    E.[BiletFiyatı]
FROM dbo.Etkinlikler E
INNER JOIN dbo.Oyunlar O
    ON E.OyunID = O.OyunID
INNER JOIN dbo.Salonlar S
    ON E.SalonID = S.SalonID
WHERE E.Tarih >= CAST(GETDATE() AS DATE);
GO
