-- Adds 20 sample medicines and opening stock batches to the pharmacy database.
-- Safe to run again: existing medicine and batch rows are preserved.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Seed TABLE (
    Name nvarchar(160) NOT NULL,
    Strength nvarchar(60) NULL,
    DosageForm nvarchar(60) NULL,
    Description nvarchar(500) NULL,
    SellingPrice decimal(10,2) NOT NULL,
    IsAntibiotic bit NOT NULL,
    Quantity int NOT NULL
);

INSERT @Seed (Name, Strength, DosageForm, Description, SellingPrice, IsAntibiotic, Quantity)
VALUES
(N'Metformin', N'500 mg', N'Tablet', N'Sample inventory record', 5.00, 0, 100),
(N'Losartan', N'50 mg', N'Tablet', N'Sample inventory record', 8.00, 0, 100),
(N'Amlodipine', N'5 mg', N'Tablet', N'Sample inventory record', 4.00, 0, 100),
(N'Atorvastatin', N'10 mg', N'Tablet', N'Sample inventory record', 7.00, 0, 100),
(N'Metronidazole', N'400 mg', N'Tablet', N'Sample inventory record', 6.00, 1, 100),
(N'Doxycycline', N'100 mg', N'Capsule', N'Sample inventory record', 9.00, 1, 100),
(N'Fluconazole', N'150 mg', N'Tablet', N'Sample inventory record', 15.00, 0, 100),
(N'Salbutamol', N'100 mcg per dose', N'Inhaler', N'Sample inventory record', 180.00, 1, 30),
(N'Diclofenac', N'50 mg', N'Tablet', N'Sample inventory record', 5.00, 0, 100),
(N'Pantoprazole', N'40 mg', N'Tablet', N'Sample inventory record', 8.00, 0, 100),
(N'Folic Acid', N'5 mg', N'Tablet', N'Sample inventory record', 2.00, 0, 100),
(N'Ferrous Sulfate', N'200 mg', N'Tablet', N'Sample inventory record', 3.00, 0, 100),
(N'Zinc Sulfate', N'20 mg', N'Tablet', N'Sample inventory record', 4.00, 0, 100),
(N'Calcium Carbonate', N'500 mg', N'Tablet', N'Sample inventory record', 5.00, 0, 100),
(N'Loratadine', N'10 mg', N'Tablet', N'Sample inventory record', 4.00, 0, 100),
(N'Guaifenesin', N'100 mg/5 mL', N'Syrup', N'Sample inventory record', 55.00, 0, 40),
(N'Clotrimazole', N'1%', N'Cream', N'Sample inventory record', 45.00, 0, 40),
(N'Hydrocortisone', N'1%', N'Cream', N'Sample inventory record', 50.00, 0, 40),
(N'Povidone Iodine', N'10%', N'Solution', N'Sample inventory record', 65.00, 0, 40),
(N'Glucose Test Strips', N'50 strips', N'Test strips', N'Sample inventory record', 350.00, 0, 20);

INSERT dbo.Medicines (Name, Strength, DosageForm, Description, SellingPrice, IsAntibiotic, IsPrescriptionRequired, IsActive)
SELECT s.Name, s.Strength, s.DosageForm, s.Description, s.SellingPrice, s.IsAntibiotic, s.IsAntibiotic, 1
FROM @Seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Medicines m
    WHERE m.Name = s.Name AND ISNULL(m.Strength, N'') = ISNULL(s.Strength, N'')
      AND ISNULL(m.DosageForm, N'') = ISNULL(s.DosageForm, N'')
);

INSERT dbo.MedicineBatches (MedicineId, BatchNumber, QuantityReceived, QuantityOnHand, ExpiryDate)
SELECT m.MedicineId, N'DEMO-2026-12', s.Quantity, s.Quantity, DATEADD(year, 2, CAST(GETDATE() AS date))
FROM @Seed s
JOIN dbo.Medicines m ON m.Name = s.Name
    AND ISNULL(m.Strength, N'') = ISNULL(s.Strength, N'')
    AND ISNULL(m.DosageForm, N'') = ISNULL(s.DosageForm, N'')
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.MedicineBatches b
    WHERE b.MedicineId = m.MedicineId AND b.BatchNumber = N'DEMO-2026-12'
);

COMMIT TRANSACTION;

SELECT COUNT(*) AS ActiveMedicineCount
FROM dbo.Medicines
WHERE IsActive = 1;

SELECT m.MedicineId, m.Name, m.Strength, m.DosageForm,
       COALESCE(SUM(b.QuantityOnHand), 0) AS StockQuantity
FROM dbo.Medicines m
LEFT JOIN dbo.MedicineBatches b ON b.MedicineId = m.MedicineId
WHERE m.Name IN (SELECT Name FROM @Seed)
GROUP BY m.MedicineId, m.Name, m.Strength, m.DosageForm
ORDER BY m.Name;
