-- Read-only queries for dashboard and inventory screens.
SELECT
    (SELECT COUNT(*) FROM dbo.Customers WHERE IsActive = 1) AS ActiveCustomers,
    (SELECT COUNT(*) FROM dbo.Pharmacists WHERE IsActive = 1) AS ActivePharmacists,
    (SELECT COUNT(*) FROM dbo.Medicines WHERE IsActive = 1) AS ActiveMedicines,
    (SELECT COUNT(*) FROM dbo.Prescriptions WHERE Status = 'Submitted') AS PendingPrescriptions,
    (SELECT COUNT(*) FROM dbo.Sales WHERE Status IN ('Paid', 'Fulfilled')) AS PaidSales,
    (SELECT COALESCE(SUM(TotalAmount), 0) FROM dbo.Sales
     WHERE Status IN ('Paid', 'Fulfilled')) AS PaidSalesTotal;

SELECT m.MedicineId, m.Name, m.Strength, m.DosageForm, m.SellingPrice,
       COALESCE(SUM(CASE WHEN b.ExpiryDate >= CAST(GETDATE() AS date)
                         THEN b.QuantityOnHand ELSE 0 END), 0) AS AvailableQuantity
FROM dbo.Medicines m
LEFT JOIN dbo.MedicineBatches b ON b.MedicineId = m.MedicineId
WHERE m.IsActive = 1
GROUP BY m.MedicineId, m.Name, m.Strength, m.DosageForm, m.SellingPrice
ORDER BY m.Name;

SELECT b.BatchId, m.Name, b.BatchNumber, b.QuantityOnHand, b.ExpiryDate
FROM dbo.MedicineBatches b
JOIN dbo.Medicines m ON m.MedicineId = b.MedicineId
WHERE b.ExpiryDate < CAST(GETDATE() AS date)
   OR b.ExpiryDate <= DATEADD(day, 30, CAST(GETDATE() AS date))
ORDER BY b.ExpiryDate, m.Name;

SELECT p.PrescriptionId, c.FullName AS CustomerName, p.Status,
       p.SubmittedAt, ph.FullName AS ReviewingPharmacist
FROM dbo.Prescriptions p
JOIN dbo.Customers c ON c.CustomerId = p.CustomerId
LEFT JOIN dbo.Pharmacists ph ON ph.PharmacistId = p.ReviewingPharmacistId
WHERE p.Status IN ('Submitted', 'InReview')
ORDER BY p.SubmittedAt;

SELECT s.SaleId, c.FullName AS CustomerName, s.CreatedAt,
       s.TotalAmount, s.Status, p.Method, p.Status AS PaymentStatus
FROM dbo.Sales s
JOIN dbo.Customers c ON c.CustomerId = s.CustomerId
LEFT JOIN dbo.Payments p ON p.SaleId = s.SaleId
ORDER BY s.CreatedAt DESC;
