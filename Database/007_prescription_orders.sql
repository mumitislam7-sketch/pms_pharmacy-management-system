-- Adds the fields required for customer prescription requests and pharmacist decisions.
IF COL_LENGTH('dbo.Sales','TrackingNumber') IS NULL
    ALTER TABLE dbo.Sales ADD TrackingNumber nvarchar(30) NULL;
IF COL_LENGTH('dbo.Sales','RejectReason') IS NULL
    ALTER TABLE dbo.Sales ADD RejectReason nvarchar(500) NULL;
IF COL_LENGTH('dbo.Sales','ProcessedAt') IS NULL
    ALTER TABLE dbo.Sales ADD ProcessedAt datetime2(0) NULL;
