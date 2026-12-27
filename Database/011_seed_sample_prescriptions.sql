-- Adds sample prescription records linked to the five demo customers.
-- These are test records only; they do not represent real medical prescriptions.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Sample TABLE (
    Username nvarchar(254) NOT NULL,
    TrackingNumber nvarchar(30) NOT NULL,
    MedicineName nvarchar(160) NOT NULL,
    RequestedQuantity int NOT NULL
);

INSERT @Sample (Username, TrackingNumber, MedicineName, RequestedQuantity)
VALUES
(N'customer1', N'RX-DEMO-2026-001', N'Amoxicillin', 10),
(N'customer2', N'RX-DEMO-2026-002', N'Azithromycin', 6),
(N'customer3', N'RX-DEMO-2026-003', N'Metronidazole', 12),
(N'customer4', N'RX-DEMO-2026-004', N'Doxycycline', 10),
(N'customer5', N'RX-DEMO-2026-005', N'Cefixime', 8);

INSERT dbo.Prescriptions (CustomerId, TrackingNumber, ImagePath, Status, ExpiresAt)
SELECT c.CustomerId, s.TrackingNumber, N'DEMO-SAMPLE-NOT-A-REAL-PRESCRIPTION', N'Submitted',
       DATEADD(year, 1, CAST(GETDATE() AS date))
FROM @Sample s
JOIN dbo.Customers c ON c.Username = s.Username
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Prescriptions p WHERE p.TrackingNumber = s.TrackingNumber
);

INSERT dbo.PrescriptionItems (PrescriptionId, MedicineId, RequestedName, RequestedQuantity)
SELECT p.PrescriptionId, m.MedicineId, s.MedicineName, s.RequestedQuantity
FROM @Sample s
JOIN dbo.Customers c ON c.Username = s.Username
JOIN dbo.Prescriptions p ON p.CustomerId = c.CustomerId AND p.TrackingNumber = s.TrackingNumber
JOIN dbo.Medicines m ON m.Name = s.MedicineName AND m.IsAntibiotic = 1
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.PrescriptionItems pi
    WHERE pi.PrescriptionId = p.PrescriptionId AND pi.MedicineId = m.MedicineId
);

COMMIT TRANSACTION;

SELECT p.PrescriptionId, c.FullName, c.Username, p.TrackingNumber, p.Status,
       pi.RequestedName, pi.RequestedQuantity
FROM dbo.Prescriptions p
JOIN dbo.Customers c ON c.CustomerId = p.CustomerId
JOIN dbo.PrescriptionItems pi ON pi.PrescriptionId = p.PrescriptionId
WHERE p.TrackingNumber LIKE N'RX-DEMO-2026-%'
ORDER BY p.TrackingNumber;
