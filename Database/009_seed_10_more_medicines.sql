-- Adds 10 more sample medicines and opening stock batches.
-- Safe to run again: existing medicine and batch rows are preserved.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Seed TABLE (
    Name nvarchar(160) NOT NULL,
    Strength nvarchar(60) NULL,
    DosageForm nvarchar(60) NULL,
    SellingPrice decimal(10,2) NOT NULL,
    IsAntibiotic bit NOT NULL,
    Quantity int NOT NULL
);

INSERT @Seed (Name, Strength, DosageForm, SellingPrice, IsAntibiotic, Quantity)
VALUES
(N'Cefixime', N'200 mg', N'Tablet', 18.00, 1, 80),
(N'Ciprofloxacin', N'500 mg', N'Tablet', 12.00, 1, 80),
(N'Cephalexin', N'500 mg', N'Capsule', 14.00, 1, 80),
(N'Clindamycin', N'300 mg', N'Capsule', 22.00, 1, 60),
(N'Diphenhydramine', N'25 mg', N'Tablet', 3.00, 0, 100),
(N'Mebendazole', N'100 mg', N'Tablet', 6.00, 0, 80),
(N'Budesonide', N'200 mcg per dose', N'Inhaler', 240.00, 0, 25),
(N'Dextromethorphan', N'15 mg/5 mL', N'Syrup', 70.00, 0, 40),
(N'Sodium Chloride', N'0.9%', N'Nasal Spray', 90.00, 0, 30),
(N'Mupirocin', N'2%', N'Ointment', 110.00, 1, 30);

INSERT dbo.Medicines
    (Name, Strength, DosageForm, Description, SellingPrice, IsAntibiotic, IsPrescriptionRequired, IsActive)
SELECT s.Name, s.Strength, s.DosageForm, N'Sample inventory record', s.SellingPrice,
       s.IsAntibiotic, s.IsAntibiotic, 1
FROM @Seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Medicines m
    WHERE m.Name = s.Name AND ISNULL(m.Strength, N'') = ISNULL(s.Strength, N'')
      AND ISNULL(m.DosageForm, N'') = ISNULL(s.DosageForm, N'')
);

INSERT dbo.MedicineBatches (MedicineId, BatchNumber, QuantityReceived, QuantityOnHand, ExpiryDate)
SELECT m.MedicineId, N'DEMO-2026-12-B', s.Quantity, s.Quantity,
       DATEADD(year, 2, CAST(GETDATE() AS date))
FROM @Seed s
JOIN dbo.Medicines m ON m.Name = s.Name
    AND ISNULL(m.Strength, N'') = ISNULL(s.Strength, N'')
    AND ISNULL(m.DosageForm, N'') = ISNULL(s.DosageForm, N'')
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.MedicineBatches b
    WHERE b.MedicineId = m.MedicineId AND b.BatchNumber = N'DEMO-2026-12-B'
);

COMMIT TRANSACTION;

SELECT COUNT(*) AS ActiveMedicineCount
FROM dbo.Medicines
WHERE IsActive = 1;

SELECT m.MedicineId, m.Name, m.Strength, m.DosageForm, m.IsAntibiotic,
       COALESCE(SUM(b.QuantityOnHand), 0) AS StockQuantity
FROM dbo.Medicines m
LEFT JOIN dbo.MedicineBatches b ON b.MedicineId = m.MedicineId
WHERE EXISTS (
    SELECT 1 FROM @Seed s
    WHERE s.Name = m.Name AND ISNULL(s.Strength, N'') = ISNULL(m.Strength, N'')
      AND ISNULL(s.DosageForm, N'') = ISNULL(m.DosageForm, N'')
)
GROUP BY m.MedicineId, m.Name, m.Strength, m.DosageForm, m.IsAntibiotic
ORDER BY m.Name;
