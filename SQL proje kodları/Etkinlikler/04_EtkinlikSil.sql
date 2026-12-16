
CREATE PROCEDURE sp_EtkinlikSil
    @EtkinlikID INT
AS
BEGIN
    DELETE FROM Etkinlikler
    WHERE EtkinlikID = @EtkinlikID;
END;
