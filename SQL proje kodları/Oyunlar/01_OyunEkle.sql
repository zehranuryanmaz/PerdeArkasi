USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_OyunEkle
    @OyunAdi NVARCHAR(100),
    @OyunTuru NVARCHAR(50),
    @Sure INT,
    @Aciklama NVARCHAR(300)
AS
BEGIN
    INSERT INTO Oyunlar (OyunAdi, OyunTuru, Sure, Aciklama)
    VALUES (@OyunAdi, @OyunTuru, @Sure, @Aciklama);
END;
GO
