-- Adds fields required by the existing prescription tracker UI.
IF COL_LENGTH('dbo.Prescriptions', 'TrackingNumber') IS NULL
    ALTER TABLE dbo.Prescriptions ADD TrackingNumber nvarchar(30) NULL;
IF COL_LENGTH('dbo.Prescriptions', 'ExpiresAt') IS NULL
    ALTER TABLE dbo.Prescriptions ADD ExpiresAt date NULL;
IF COL_LENGTH('dbo.PrescriptionItems', 'DispensedQuantity') IS NULL
    ALTER TABLE dbo.PrescriptionItems ADD DispensedQuantity int NOT NULL
        CONSTRAINT DF_PrescriptionItems_DispensedQuantity DEFAULT 0;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Prescriptions') AND name='UX_Prescriptions_TrackingNumber')
    CREATE UNIQUE INDEX UX_Prescriptions_TrackingNumber
        ON dbo.Prescriptions(TrackingNumber);
