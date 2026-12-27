-- Prescription requirement for checkout is determined by IsAntibiotic.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.Medicines', N'IsAntibiotic') IS NULL
    ALTER TABLE dbo.Medicines ADD IsAntibiotic bit NOT NULL
        CONSTRAINT DF_Medicines_IsAntibiotic DEFAULT (0) WITH VALUES;
GO

-- Mark known antibiotics in the current sample catalogue.
UPDATE dbo.Medicines
SET IsAntibiotic = CASE WHEN Name IN
    (N'Amoxicillin', N'Azithromycin', N'Metronidazole', N'Doxycycline') THEN 1 ELSE 0 END;

-- Keep the previous field synchronized for compatibility with older scripts.
IF COL_LENGTH(N'dbo.Medicines', N'IsPrescriptionRequired') IS NOT NULL
    UPDATE dbo.Medicines SET IsPrescriptionRequired = IsAntibiotic;

COMMIT TRANSACTION;

SELECT MedicineId, Name, Strength, DosageForm, IsAntibiotic
FROM dbo.Medicines
WHERE IsAntibiotic = 1
ORDER BY Name;
