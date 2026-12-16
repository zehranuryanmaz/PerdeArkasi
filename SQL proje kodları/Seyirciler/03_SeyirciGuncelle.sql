USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_SeyirciGuncelle
    @SeyirciID INT,
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(20),
    @Eposta NVARCHAR(100)
AS
BEGIN
    UPDATE Seyirciler
    SET
        Ad = @Ad,
        Soyad = @Soyad,
        Telefon = @Telefon,
        Eposta = @Eposta
    WHERE SeyirciID = @SeyirciID;
END;
GO
