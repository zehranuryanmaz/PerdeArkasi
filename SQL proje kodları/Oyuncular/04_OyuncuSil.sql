
CREATE PROCEDURE sp_OyuncuSil
    @OyuncuID INT
AS
BEGIN
    DELETE FROM Oyuncular
    WHERE OyuncuID = @OyuncuID;
END;
