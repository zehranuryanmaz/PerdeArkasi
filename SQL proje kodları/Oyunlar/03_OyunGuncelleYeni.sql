
USE PERDEARKASI;
GO

ALTER PROCEDURE dbo.sp_OyunGuncelle
    @OyunID INT,
    @OyunAdi NVARCHAR(100),
    @OyunTuru NVARCHAR(50),
    @Sure INT,
    @Aciklama NVARCHAR(300)
AS
BEGIN
    UPDATE Oyunlar
    SET
        OyunAdi = @OyunAdi,
        OyunTuru = @OyunTuru,
        Sure = @Sure,
        Aciklama = @Aciklama
    WHERE OyunID = @OyunID;
END;
GO
