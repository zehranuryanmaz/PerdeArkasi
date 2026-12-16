USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_SalonEkle
    @SalonAdi NVARCHAR(100),
    @Kapasite INT
AS
BEGIN
    INSERT INTO Salonlar (SalonAdi, Kapasite)
    VALUES (@SalonAdi, @Kapasite);
END;
GO
