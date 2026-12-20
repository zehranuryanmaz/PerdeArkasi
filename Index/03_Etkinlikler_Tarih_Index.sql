USE PERDEARKASI;
GO

CREATE NONCLUSTERED INDEX IX_Etkinlikler_Tarih
ON dbo.Etkinlikler (Tarih);
GO