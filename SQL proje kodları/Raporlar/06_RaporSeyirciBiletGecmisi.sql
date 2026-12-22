USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RaporSeyirciBiletGecmisi
    @SeyirciID INT = 2
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        S.SeyirciID,
        S.Ad,
        S.Soyad,
        B.BiletID,
        B.EtkinlikID,
        B.SiraNo,
        B.KoltukNo,
        B.SatisTarihi,
        B.Durum
    FROM dbo.Seyirciler S
    INNER JOIN dbo.Biletler B
        ON S.SeyirciID = B.SeyirciID
    WHERE S.SeyirciID = @SeyirciID
    ORDER BY B.SatisTarihi DESC;
END;
GO
