
CREATE PROCEDURE sp_BiletSil
    @BiletID INT
AS
BEGIN
    DELETE FROM Biletler
    WHERE BiletID = @BiletID;
END;
