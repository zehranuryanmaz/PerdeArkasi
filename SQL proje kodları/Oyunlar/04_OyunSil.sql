
CREATE PROCEDURE sp_OyunSil
    @OyunID INT
AS
BEGIN
    DELETE FROM Oyunlar
    WHERE OyunID = @OyunID;
END;
