-- Creates missing tables in the selected SQL Server database. Existing tables are preserved.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
CREATE TABLE dbo.Customers (
    CustomerId int IDENTITY PRIMARY KEY,
    FullName nvarchar(120) NOT NULL,
    Username nvarchar(254) NOT NULL UNIQUE,
    PasswordHash varbinary(256) NOT NULL,
    IsActive bit NOT NULL DEFAULT 1,
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.CustomerAddresses', N'U') IS NULL
CREATE TABLE dbo.CustomerAddresses (
    AddressId int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    House nvarchar(80) NOT NULL,
    PhoneNumber nvarchar(25) NOT NULL,
    Road nvarchar(120) NOT NULL,
    District nvarchar(80) NOT NULL,
    UpazilaPourashava nvarchar(100) NOT NULL,
    LocationDetails nvarchar(200) NOT NULL,
    IsDefault bit NOT NULL DEFAULT (0),
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Pharmacists', N'U') IS NULL
CREATE TABLE dbo.Pharmacists (
    PharmacistId int IDENTITY PRIMARY KEY,
    FullName nvarchar(120) NOT NULL,
    Username nvarchar(254) NOT NULL UNIQUE,
    PasswordHash varbinary(256) NOT NULL,
    IsActive bit NOT NULL DEFAULT 1,
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Admin', N'U') IS NULL
CREATE TABLE dbo.Admin (
    AdminId tinyint PRIMARY KEY CHECK (AdminId = 1),
    FullName nvarchar(120) NOT NULL,
    Username nvarchar(254) NOT NULL UNIQUE,
    PasswordHash varbinary(256) NOT NULL,
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.Medicines', N'U') IS NULL
CREATE TABLE dbo.Medicines (
    MedicineId int IDENTITY PRIMARY KEY,
    Name nvarchar(160) NOT NULL,
    Strength nvarchar(60) NULL,
    DosageForm nvarchar(60) NULL,
    Description nvarchar(500) NULL,
    SellingPrice decimal(10,2) NOT NULL CHECK (SellingPrice >= 0),
    IsAntibiotic bit NOT NULL DEFAULT 0,
    IsPrescriptionRequired bit NOT NULL DEFAULT 0,
    IsActive bit NOT NULL DEFAULT 1,
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.MedicineBatches', N'U') IS NULL
CREATE TABLE dbo.MedicineBatches (
    BatchId int IDENTITY PRIMARY KEY,
    MedicineId int NOT NULL REFERENCES dbo.Medicines(MedicineId),
    BatchNumber nvarchar(80) NOT NULL,
    QuantityReceived int NOT NULL CHECK (QuantityReceived > 0),
    QuantityOnHand int NOT NULL DEFAULT 0,
    ExpiryDate date NOT NULL,
    ReceivedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    UNIQUE (MedicineId, BatchNumber),
    CHECK (QuantityOnHand BETWEEN 0 AND QuantityReceived)
);
IF OBJECT_ID(N'dbo.Prescriptions', N'U') IS NULL
CREATE TABLE dbo.Prescriptions (
    PrescriptionId int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL REFERENCES dbo.Customers(CustomerId),
    ReviewingPharmacistId int NULL REFERENCES dbo.Pharmacists(PharmacistId),
    TrackingNumber nvarchar(30) NOT NULL UNIQUE,
    ImagePath nvarchar(500) NOT NULL,
    Status nvarchar(20) NOT NULL DEFAULT 'Submitted'
        CHECK (Status IN ('Submitted','InReview','Reviewed','Rejected')),
    SubmittedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    ReviewedAt datetime2(0) NULL
);
IF OBJECT_ID(N'dbo.PrescriptionItems', N'U') IS NULL
CREATE TABLE dbo.PrescriptionItems (
    PrescriptionItemId int IDENTITY PRIMARY KEY,
    PrescriptionId int NOT NULL REFERENCES dbo.Prescriptions(PrescriptionId),
    MedicineId int NULL REFERENCES dbo.Medicines(MedicineId),
    RequestedName nvarchar(160) NOT NULL,
    RequestedQuantity int NOT NULL CHECK (RequestedQuantity > 0),
    DispensedQuantity int NOT NULL DEFAULT 0 CHECK (DispensedQuantity >= 0),
    QuotedUnitPrice decimal(10,2) NULL CHECK (QuotedUnitPrice >= 0),
    PharmacistNote nvarchar(500) NULL,
    Decision nvarchar(20) NOT NULL DEFAULT 'Pending'
        CHECK (Decision IN ('Pending','Approved','Unavailable','Declined'))
);
IF OBJECT_ID(N'dbo.Carts', N'U') IS NULL
CREATE TABLE dbo.Carts (
    CartId int IDENTITY PRIMARY KEY,
    CustomerId int NOT NULL UNIQUE REFERENCES dbo.Customers(CustomerId),
    UpdatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
IF OBJECT_ID(N'dbo.CartItems', N'U') IS NULL
CREATE TABLE dbo.CartItems (
    CartItemId int IDENTITY PRIMARY KEY,
    CartId int NOT NULL REFERENCES dbo.Carts(CartId),
    MedicineId int NOT NULL REFERENCES dbo.Medicines(MedicineId),
    PrescriptionItemId int NULL REFERENCES dbo.PrescriptionItems(PrescriptionItemId),
    Quantity int NOT NULL CHECK (Quantity > 0)
);
IF OBJECT_ID(N'dbo.Sales', N'U') IS NULL
CREATE TABLE dbo.Sales (
    SaleId int IDENTITY PRIMARY KEY,
    CustomerId int NULL REFERENCES dbo.Customers(CustomerId),
    AddressId int NULL REFERENCES dbo.CustomerAddresses(AddressId),
    CreatedAt datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    TotalAmount decimal(12,2) NOT NULL CHECK (TotalAmount >= 0),
    DeliveryCharge decimal(10,2) NOT NULL DEFAULT 0,
    PaymentMethod nvarchar(30) NULL,
    Status nvarchar(20) NOT NULL DEFAULT 'PendingPayment'
        CHECK (Status IN ('Pending','PendingPayment','Paid','Fulfilled','Rejected','Cancelled')),
    TrackingNumber nvarchar(30) NULL,
    RejectReason nvarchar(500) NULL,
    ProcessedAt datetime2(0) NULL
);
IF OBJECT_ID(N'dbo.SaleItems', N'U') IS NULL
CREATE TABLE dbo.SaleItems (
    SaleItemId int IDENTITY PRIMARY KEY,
    SaleId int NOT NULL REFERENCES dbo.Sales(SaleId),
    MedicineId int NOT NULL REFERENCES dbo.Medicines(MedicineId),
    BatchId int NOT NULL REFERENCES dbo.MedicineBatches(BatchId),
    PrescriptionItemId int NULL REFERENCES dbo.PrescriptionItems(PrescriptionItemId),
    Quantity int NOT NULL CHECK (Quantity > 0),
    UnitPriceAtSale decimal(10,2) NOT NULL CHECK (UnitPriceAtSale >= 0)
);
IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
CREATE TABLE dbo.Payments (
    PaymentId int IDENTITY PRIMARY KEY,
    SaleId int NOT NULL UNIQUE REFERENCES dbo.Sales(SaleId),
    Method nvarchar(30) NOT NULL,
    Amount decimal(12,2) NOT NULL CHECK (Amount >= 0),
    Status nvarchar(20) NOT NULL DEFAULT 'Pending'
        CHECK (Status IN ('Pending','Successful','Failed')),
    ProcessedAt datetime2(0) NULL
);

COMMIT TRANSACTION;
