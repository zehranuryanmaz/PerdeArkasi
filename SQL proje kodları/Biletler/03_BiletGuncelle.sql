USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_BiletGuncelle
    @BiletID INT,
    @EtkinlikID INT,
    @SeyirciID INT,
    @SiraNo INT,
    @KoltukNo INT,
    @SatisTarihi DATETIME2,
    @Durum NVARCHAR(20)
AS
BEGIN
    UPDATE Biletler
    SET
        EtkinlikID = @EtkinlikID,
        SeyirciID = @SeyirciID,
        SiraNo = @SiraNo,
        KoltukNo = @KoltukNo,
        SatisTarihi = @SatisTarihi,
        Durum = @Durum
    WHERE BiletID = @BiletID;
END;
GO
