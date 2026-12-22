USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporSalonDolulukOrani
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        S.SalonAdi,
        S.Kapasite,
        COUNT(B.BiletID) AS SatilanBiletSayisi,
        CAST(
            COUNT(B.BiletID) * 100.0 / NULLIF(S.Kapasite, 0)
            AS DECIMAL(5,2)
        ) AS DolulukOrani
    FROM dbo.Salonlar S
    INNER JOIN dbo.Etkinlikler E
        ON S.SalonID = E.SalonID
    INNER JOIN dbo.Biletler B
        ON E.EtkinlikID = B.EtkinlikID
    GROUP BY
        S.SalonID,
        S.SalonAdi,
        S.Kapasite;
END;
GO
