USE PERDEARKASI;
GO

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
GO