-- Run once after 001_create_schema.sql.
-- Supply the account details and prepared password-hash bytes before running.
DECLARE @FullName nvarchar(120) = N'Administrator';
DECLARE @Username nvarchar(254) = N'admin';
DECLARE @PasswordHash varbinary(256) = HASHBYTES('SHA2_256', CONVERT(varbinary(4000), '1234'));

IF @Username IS NULL OR @PasswordHash IS NULL OR DATALENGTH(@PasswordHash) = 0
    THROW 50001, 'Provide the admin username and prepared password hash first.', 1;

IF EXISTS (SELECT 1 FROM dbo.Admin WHERE AdminId = 1)
    UPDATE dbo.Admin
    SET FullName = @FullName, Username = @Username, PasswordHash = @PasswordHash
    WHERE AdminId = 1;
ELSE
    INSERT INTO dbo.Admin (AdminId, FullName, Username, PasswordHash)
    VALUES (1, @FullName, @Username, @PasswordHash);


