USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporOyunOyuncuKadrosu
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        O.OyunAdi,
        Y.OyuncuID,
        Y.Ad,
        Y.Soyad,
        Y.Telefon
    FROM dbo.Oyunlar O
    INNER JOIN dbo.Oyuncular Y
        ON O.OyunID = Y.OyunID
    ORDER BY O.OyunAdi, Y.Soyad;
END;
GO
