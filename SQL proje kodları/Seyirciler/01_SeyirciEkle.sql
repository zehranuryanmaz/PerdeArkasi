USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_SeyirciEkle
    @Ad NVARCHAR(50),
    @Soyad NVARCHAR(50),
    @Telefon NVARCHAR(20),
    @Eposta NVARCHAR(100)
AS
BEGIN
    INSERT INTO Seyirciler
    (Ad, Soyad, Telefon, Eposta)
    VALUES
    (@Ad, @Soyad, @Telefon, @Eposta);
END;
GO
