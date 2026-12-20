USE PERDEARKASI;
GO

CREATE TRIGGER dbo.trg_BiletSatisLogu
ON dbo.Biletler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.BiletSatisLoglari
    (
        BiletID,
        EtkinlikID,
        SeyirciID,
        SatisTarihi,
        Durum
    )
    SELECT
        BiletID,
        EtkinlikID,
        SeyirciID,
        SatisTarihi,
        Durum
    FROM inserted;
END;
GO