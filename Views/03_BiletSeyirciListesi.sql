USE PERDEARKASI;
GO

CREATE VIEW dbo.vw_BiletSeyirciListesi
AS
SELECT
    B.BiletID,
    B.EtkinlikID,
    B.SeyirciID,
    S.Ad,
    S.Soyad,
    B.SiraNo,
    B.KoltukNo,
    B.SatisTarihi,
    B.Durum
FROM dbo.Biletler B
INNER JOIN dbo.Seyirciler S
    ON B.SeyirciID = S.SeyirciID;
GO
