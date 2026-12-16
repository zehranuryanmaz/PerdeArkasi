USE PERDEARKASI;
GO

CREATE OR ALTER PROCEDURE sp_EtkinlikSil
    @EtkinlikID INT
AS
BEGIN
    DELETE FROM Etkinlikler
    WHERE EtkinlikID = @EtkinlikID;
END;
GO
