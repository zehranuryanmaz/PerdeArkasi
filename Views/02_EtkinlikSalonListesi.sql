USE PERDEARKASI;
GO

CREATE VIEW dbo.vw_EtkinlikSalonListesi
AS
SELECT
    E.EtkinlikID,
    E.OyunID,
    S.SalonID,
    S.SalonAdi,
    E.Tarih,
    E.[BiletFiyatı]
FROM dbo.Etkinlikler E
INNER JOIN dbo.Salonlar S
    ON E.SalonID = S.SalonID;
GO

