-- Optional university-project sample data. Run after 001_create_schema.sql.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Medicines
    (Name, Strength, DosageForm, SellingPrice, IsAntibiotic, IsPrescriptionRequired)
SELECT v.Name, v.Strength, v.DosageForm, v.Price, v.IsAntibiotic, v.IsAntibiotic
FROM (VALUES
    (N'Paracetamol', N'500 mg', N'Tablet', 2.00, 0),
    (N'Cetirizine', N'10 mg', N'Tablet', 4.00, 0),
    (N'Amoxicillin', N'250 mg', N'Capsule', 8.00, 1),
    (N'Vitamin C', N'100 mg/5 mL', N'Syrup', 45.00, 0),
    (N'Ibuprofen', N'200 mg', N'Tablet', 5.00, 0),
    (N'Omeprazole', N'20 mg', N'Capsule', 7.00, 0),
    (N'Azithromycin', N'250 mg', N'Tablet', 12.00, 1),
    (N'Cough Relief', N'100 mL', N'Syrup', 60.00, 0),
    (N'Oral Rehydration Salts', N'20.5 g', N'Sachet', 8.00, 0),
    (N'Antiseptic Solution', N'100 mL', N'Solution', 75.00, 0)
) AS v(Name, Strength, DosageForm, Price, IsAntibiotic)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Medicines m
    WHERE m.Name = v.Name AND m.Strength = v.Strength AND m.DosageForm = v.DosageForm
);

INSERT INTO dbo.MedicineBatches
    (MedicineId, BatchNumber, QuantityReceived, QuantityOnHand, ExpiryDate)
SELECT m.MedicineId, N'DEMO-001', 100, 100, DATEADD(year, 2, CAST(GETDATE() AS date))
FROM dbo.Medicines m
WHERE ((m.Name = N'Paracetamol' AND m.Strength = N'500 mg' AND m.DosageForm = N'Tablet')
    OR (m.Name = N'Cetirizine' AND m.Strength = N'10 mg' AND m.DosageForm = N'Tablet')
    OR (m.Name = N'Amoxicillin' AND m.Strength = N'250 mg' AND m.DosageForm = N'Capsule')
    OR (m.Name = N'Vitamin C' AND m.Strength = N'100 mg/5 mL' AND m.DosageForm = N'Syrup')
    OR (m.Name = N'Ibuprofen' AND m.Strength = N'200 mg' AND m.DosageForm = N'Tablet')
    OR (m.Name = N'Omeprazole' AND m.Strength = N'20 mg' AND m.DosageForm = N'Capsule')
    OR (m.Name = N'Azithromycin' AND m.Strength = N'250 mg' AND m.DosageForm = N'Tablet')
    OR (m.Name = N'Cough Relief' AND m.Strength = N'100 mL' AND m.DosageForm = N'Syrup')
    OR (m.Name = N'Oral Rehydration Salts' AND m.Strength = N'20.5 g' AND m.DosageForm = N'Sachet')
    OR (m.Name = N'Antiseptic Solution' AND m.Strength = N'100 mL' AND m.DosageForm = N'Solution'))
AND NOT EXISTS (
    SELECT 1 FROM dbo.MedicineBatches b
    WHERE b.MedicineId = m.MedicineId AND b.BatchNumber = N'DEMO-001'
);
COMMIT TRANSACTION;
