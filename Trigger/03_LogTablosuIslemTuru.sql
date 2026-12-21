USE PERDEARKASI;
GO

ALTER TABLE dbo.BiletSatisLoglari
ADD IslemTuru NVARCHAR(20) NOT NULL
    CONSTRAINT DF_BiletSatisLoglari_IslemTuru
    DEFAULT N'Satış';
GO