-- Renames the old Email login columns to Username without changing stored values.
-- Existing unique constraints remain in place.
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Customers', N'Username') IS NULL
   AND COL_LENGTH(N'dbo.Customers', N'Email') IS NOT NULL
    EXEC sys.sp_rename N'dbo.Customers.Email', N'Username', N'COLUMN';
GO

IF OBJECT_ID(N'dbo.Pharmacists', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Pharmacists', N'Username') IS NULL
   AND COL_LENGTH(N'dbo.Pharmacists', N'Email') IS NOT NULL
    EXEC sys.sp_rename N'dbo.Pharmacists.Email', N'Username', N'COLUMN';
GO

IF OBJECT_ID(N'dbo.Admin', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.Admin', N'Username') IS NULL
   AND COL_LENGTH(N'dbo.Admin', N'Email') IS NOT NULL
    EXEC sys.sp_rename N'dbo.Admin.Email', N'Username', N'COLUMN';
GO

SELECT t.name AS AccountTable, c.name AS LoginColumn
FROM sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id
WHERE t.name IN (N'Customers', N'Pharmacists', N'Admin')
  AND c.name IN (N'Username', N'Email')
ORDER BY t.name;
