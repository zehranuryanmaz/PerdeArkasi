USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_EtkinlikEkle
    @OyunID INT,
    @SalonID INT,
    @Tarih DATETIME2,
    @BiletFiyati DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Etkinlikler
    (OyunID, SalonID, Tarih, BiletFiyatı)
    VALUES
    (@OyunID, @SalonID, @Tarih, @BiletFiyati);
END;
GO
