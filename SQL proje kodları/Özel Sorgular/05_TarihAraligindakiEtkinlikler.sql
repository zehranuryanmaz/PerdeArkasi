USE PERDEARKASI;
GO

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
WHERE E.Tarih >= '2027-01-01'
  AND E.Tarih < '2027-02-01';
GO