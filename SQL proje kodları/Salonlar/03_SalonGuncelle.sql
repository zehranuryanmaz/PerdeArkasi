USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_SalonGuncelle
    @SalonID INT,
    @SalonAdi NVARCHAR(100),
    @Kapasite INT
AS
BEGIN
    UPDATE Salonlar
    SET
        SalonAdi = @SalonAdi,
        Kapasite = @Kapasite
    WHERE SalonID = @SalonID;
END;
GO
