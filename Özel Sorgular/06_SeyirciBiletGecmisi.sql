USE PERDEARKASI;
GO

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
WHERE S.SeyirciID = 2
ORDER BY B.SatisTarihi DESC;
GO