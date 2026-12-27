-- Run once after 001_create_schema.sql.
-- Supply the account details and prepared password-hash bytes before running.
DECLARE @FullName nvarchar(120) = N'Administrator';
DECLARE @Email nvarchar(254) = NULL;
DECLARE @PasswordHash varbinary(256) = NULL;

IF @Email IS NULL OR @PasswordHash IS NULL OR DATALENGTH(@PasswordHash) = 0
    THROW 50001, 'Provide the admin email and prepared password hash first.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.Admin WHERE AdminId = 1)
    INSERT INTO dbo.Admin (AdminId, FullName, Email, PasswordHash)
    VALUES (1, @FullName, @Email, @PasswordHash);
