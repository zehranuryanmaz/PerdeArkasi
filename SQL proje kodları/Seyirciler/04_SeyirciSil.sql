
CREATE PROCEDURE sp_SeyirciSil
    @SeyirciID INT
AS
BEGIN
    DELETE FROM Seyirciler
    WHERE SeyirciID = @SeyirciID;
END;
