-- Customer delivery addresses and checkout fields.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.CustomerAddresses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerAddresses (
        AddressId int IDENTITY PRIMARY KEY,
        CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
        House nvarchar(80) NOT NULL,
        PhoneNumber nvarchar(25) NOT NULL,
        Road nvarchar(120) NOT NULL,
        District nvarchar(80) NOT NULL,
        UpazilaPourashava nvarchar(100) NOT NULL,
        LocationDetails nvarchar(200) NOT NULL,
        IsDefault bit NOT NULL CONSTRAINT DF_CustomerAddresses_IsDefault DEFAULT (0),
        CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_CustomerAddresses_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END;

IF COL_LENGTH(N'dbo.CustomerAddresses', N'PhoneNumber') IS NULL
    ALTER TABLE dbo.CustomerAddresses ADD PhoneNumber nvarchar(25) NOT NULL
        CONSTRAINT DF_CustomerAddresses_PhoneNumber DEFAULT (N'') WITH VALUES;

IF COL_LENGTH(N'dbo.Sales', N'AddressId') IS NULL
    ALTER TABLE dbo.Sales ADD AddressId int NULL;
IF COL_LENGTH(N'dbo.Sales', N'DeliveryCharge') IS NULL
    ALTER TABLE dbo.Sales ADD DeliveryCharge decimal(10,2) NOT NULL
        CONSTRAINT DF_Sales_DeliveryCharge DEFAULT (0) WITH VALUES;
IF COL_LENGTH(N'dbo.Sales', N'PaymentMethod') IS NULL
    ALTER TABLE dbo.Sales ADD PaymentMethod nvarchar(30) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_Sales_CustomerAddresses')
    ALTER TABLE dbo.Sales ADD CONSTRAINT FK_Sales_CustomerAddresses
        FOREIGN KEY (AddressId) REFERENCES dbo.CustomerAddresses(AddressId);

COMMIT TRANSACTION;
