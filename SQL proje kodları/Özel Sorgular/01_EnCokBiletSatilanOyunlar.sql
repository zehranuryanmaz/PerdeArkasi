USE PERDEARKASI;
GO

SELECT
    O.OyunAdi,
    COUNT(B.BiletID) AS SatilanBiletSayisi
FROM dbo.Oyunlar O
INNER JOIN dbo.Etkinlikler E
    ON O.OyunID = E.OyunID
INNER JOIN dbo.Biletler B
    ON E.EtkinlikID = B.EtkinlikID
GROUP BY O.OyunID, O.OyunAdi
ORDER BY SatilanBiletSayisi DESC;
GO