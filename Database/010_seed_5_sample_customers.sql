-- Adds five repeatable demo customer accounts for local project testing.
-- Demo password for all accounts: Customer@123
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @PasswordHash varbinary(256) = HASHBYTES('SHA2_256', CONVERT(varchar(128), 'Customer@123'));
DECLARE @Customers TABLE (FullName nvarchar(120), Username nvarchar(254));

INSERT @Customers (FullName, Username)
VALUES
(N'Amina Rahman', N'customer1'),
(N'Hasan Ahmed', N'customer2'),
(N'Nusrat Jahan', N'customer3'),
(N'Tanvir Hossain', N'customer4'),
(N'Sadia Islam', N'customer5');

INSERT dbo.Customers (FullName, Username, PasswordHash, IsActive)
SELECT c.FullName, c.Username, @PasswordHash, 1
FROM @Customers c
WHERE NOT EXISTS (SELECT 1 FROM dbo.Customers existing WHERE existing.Username = c.Username);

COMMIT TRANSACTION;

SELECT CustomerId, FullName, Username, IsActive
FROM dbo.Customers
WHERE Username IN (SELECT Username FROM @Customers)
ORDER BY Username;
