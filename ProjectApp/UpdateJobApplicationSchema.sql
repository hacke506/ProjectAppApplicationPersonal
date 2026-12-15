USE [DatabaseApplicationPersonal];
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Applications', N'FirstName') IS NULL
    ALTER TABLE dbo.Applications ADD FirstName nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.Applications', N'LastName') IS NULL
    ALTER TABLE dbo.Applications ADD LastName nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.Applications', N'MiddleName') IS NULL
    ALTER TABLE dbo.Applications ADD MiddleName nvarchar(50) NULL;
IF COL_LENGTH(N'dbo.Applications', N'Phone') IS NULL
    ALTER TABLE dbo.Applications ADD Phone nvarchar(20) NULL;
IF COL_LENGTH(N'dbo.Applications', N'City') IS NULL
    ALTER TABLE dbo.Applications ADD City nvarchar(100) NULL;
IF COL_LENGTH(N'dbo.Applications', N'PostalCode') IS NULL
    ALTER TABLE dbo.Applications ADD PostalCode nvarchar(12) NULL;
IF COL_LENGTH(N'dbo.Candidates', N'MiddleName') IS NULL
    ALTER TABLE dbo.Candidates ADD MiddleName nvarchar(50) NULL;
COMMIT TRANSACTION;
