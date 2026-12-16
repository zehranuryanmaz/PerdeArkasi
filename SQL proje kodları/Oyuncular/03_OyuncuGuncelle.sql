USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_OyuncuGuncelle
    @OyuncuID INT,
    @OyunID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(20)
AS
BEGIN
    UPDATE Oyuncular
    SET
        OyunID = @OyunID,
        Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon
    WHERE OyuncuID = @OyuncuID;
END;
GO
