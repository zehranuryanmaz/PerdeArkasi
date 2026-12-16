
CREATE PROCEDURE sp_SalonSil
    @SalonID INT
AS
BEGIN
    DELETE FROM Salonlar
    WHERE SalonID = @SalonID;
END;
