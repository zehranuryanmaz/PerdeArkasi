USE PERDEARKASI;
GO

CREATE VIEW dbo.vw_OyunOyuncuListesi
AS
SELECT
    O.OyunID,
    O.OyunAdi,
    O.OyunTuru,
    Y.OyuncuID,
    Y.Ad,
    Y.Soyad,
    Y.Telefon
FROM dbo.Oyunlar O
INNER JOIN dbo.Oyuncular Y
    ON O.OyunID = Y.OyunID;
GO

