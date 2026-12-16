USE PERDEARKASI;
GO

CREATE PROCEDURE dbo.sp_SalonlariListele
AS
BEGIN
    SELECT *
    FROM dbo.Salonlar;
END;
GO