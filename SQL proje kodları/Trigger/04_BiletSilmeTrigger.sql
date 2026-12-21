USE PERDEARKASI;
GO

CREATE TRIGGER dbo.trg_BiletSilmeLogu
ON dbo.Biletler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.BiletSatisLoglari
    (
        BiletID,
        EtkinlikID,
        SeyirciID,
        SatisTarihi,
        Durum,
        IslemTuru
    )
    SELECT
        BiletID,
        EtkinlikID,
        SeyirciID,
        SatisTarihi,
        Durum,
        N'Silme'
    FROM deleted;
END;
GO