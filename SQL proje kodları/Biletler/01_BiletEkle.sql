USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_BiletEkle
    @EtkinlikID INT,
    @SeyirciID INT,
    @SiraNo INT,
    @KoltukNo INT,
    @SatisTarihi DATETIME2,
    @Durum NVARCHAR(20)
AS
BEGIN
    INSERT INTO Biletler
    (EtkinlikID, SeyirciID, SiraNo, KoltukNo, SatisTarihi, Durum)
    VALUES
    (@EtkinlikID, @SeyirciID, @SiraNo, @KoltukNo, @SatisTarihi, @Durum);
END;
GO
