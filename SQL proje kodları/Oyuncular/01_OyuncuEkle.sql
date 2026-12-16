USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_OyuncuEkle
    @OyunID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(20)
AS
BEGIN
    INSERT INTO dbo.Oyuncular
        (OyunID, Ad, Soyad, Telefon)
    VALUES
        (@OyunID, @Ad, @Soyad, @Telefon);
END;
GO
