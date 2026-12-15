USE [DatabaseApplicationPersonal];
GO
IF COL_LENGTH(N'dbo.Applications', N'Experience') IS NULL
    ALTER TABLE dbo.Applications ADD Experience int NULL;
GO
