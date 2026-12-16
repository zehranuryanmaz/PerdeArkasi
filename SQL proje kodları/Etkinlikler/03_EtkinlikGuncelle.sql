USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EtkinlikGuncelle
    @EtkinlikID INT,
    @OyunID INT,
    @SalonID INT,
    @Tarih DATETIME2,
    @BiletFiyatı DECIMAL(10,2)
AS
BEGIN
    UPDATE dbo.Etkinlikler
    SET
        [OyunID] = @OyunID,
        [SalonID] = @SalonID,
        [Tarih] = @Tarih,
        [BiletFiyatı] = @BiletFiyatı
    WHERE [EtkinlikID] = @EtkinlikID;
END;
GO
