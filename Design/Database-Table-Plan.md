# Pharmacy Management System — Database Table Plan

This is the proposed SQL Server design for the first version. It is a review document, not a migration script. Names and rules can be revised before implementation.

## 1. Users

| Column | SQL Server type | Rules |
|---|---|---|
| UserId | int IDENTITY | Primary key |
| FullName | nvarchar(120) | Required |
| Email | nvarchar(254) | Required; unique; trim and normalize before saving |
| PasswordHash | varbinary(32) | Required; salted PBKDF2 hash |
| PasswordSalt | varbinary(16) | Required; generated randomly |
| Role | nvarchar(20) | Required; `Admin`, `Pharmacist`, or `User` |
| IsActive | bit | Required; default 1; use for deactivation |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

Constraints: check allowed roles; unique email; filtered unique index on `Role` where `Role = 'Admin'` to permit at most one admin. Public registration always writes `User`; only the admin workflow writes `Pharmacist`. Bootstrap is an initial setup operation when the admin row does not yet exist. Admin account management lists accounts, creates standard User accounts, and deactivates non-admin accounts by setting `IsActive = 0`; the single Admin cannot be deactivated through the app.

## 2. Medicines

| Column | SQL Server type | Rules |
|---|---|---|
| MedicineId | int IDENTITY | Primary key |
| Name | nvarchar(160) | Required |
| Strength | nvarchar(60) | Optional, e.g. 500 mg |
| DosageForm | nvarchar(60) | Optional, e.g. tablet or syrup |
| Description | nvarchar(500) | Optional |
| SellingPrice | decimal(10,2) | Required; nonnegative; one catalog price per medicine |
| IsActive | bit | Required; default 1; inactive medicines are hidden from new purchases |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

## 3. MedicineBatches

| Column | SQL Server type | Rules |
|---|---|---|
| BatchId | int IDENTITY | Primary key |
| MedicineId | int | Required; FK to Medicines |
| BatchNumber | nvarchar(80) | Required; unique per medicine |
| QuantityReceived | int | Required; greater than 0 |
| QuantityOnHand | int | Required; default 0; between 0 and QuantityReceived for a batch |
| ExpiryDate | date | Required |
| ReceivedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

Use earliest-expiry-first (FEFO) for stock allocation and exclude expired or depleted batches at checkout. Avoid hard-deleting batches referenced by sales. Selling price is stored on the medicine so different lots do not create different cart prices.

## 4. Prescriptions

| Column | SQL Server type | Rules |
|---|---|---|
| PrescriptionId | int IDENTITY | Primary key |
| UserId | int | Required; FK to Users (submitter) |
| ReviewingPharmacistId | int | Nullable FK to Users |
| ImagePath | nvarchar(500) | Required; stored file path, not image bytes in the row |
| Status | nvarchar(20) | Required; `Submitted`, `InReview`, `Reviewed`, or `Rejected` |
| SubmittedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |
| ReviewedAt | datetime2(0) | Nullable until review finishes |

The application must verify the reviewing account has the Pharmacist role. The user can view only their own prescriptions; pharmacists can view prescriptions assigned or made available for review.

## 5. PrescriptionItems

| Column | SQL Server type | Rules |
|---|---|---|
| PrescriptionItemId | int IDENTITY | Primary key |
| PrescriptionId | int | Required; FK to Prescriptions |
| MedicineId | int | Nullable FK to Medicines when the request is matched to the catalog |
| RequestedName | nvarchar(160) | Required; medicine text as read from prescription |
| RequestedQuantity | int | Required; greater than 0 |
| QuotedUnitPrice | decimal(10,2) | Nullable until approved; nonnegative when set |
| PharmacistNote | nvarchar(500) | Optional |
| Decision | nvarchar(20) | Required; defaults to `Pending`; `Approved`, `Unavailable`, or `Declined` after review |

At least one item must be approved for the prescription status to become `Reviewed`; if no items are approved, it becomes `Rejected`. A partially approved prescription is still `Reviewed`, with the outcome represented per item.

## 6. Carts

| Column | SQL Server type | Rules |
|---|---|---|
| CartId | int IDENTITY | Primary key |
| UserId | int | Required; FK to Users; unique so each user has one current cart |
| UpdatedAt | datetime2(0) | Required; updated when cart changes |

## 7. CartItems

| Column | SQL Server type | Rules |
|---|---|---|
| CartItemId | int IDENTITY | Primary key |
| CartId | int | Required; FK to Carts |
| MedicineId | int | Required; FK to Medicines |
| PrescriptionItemId | int | Nullable FK to an approved PrescriptionItems row |
| Quantity | int | Required; greater than 0 |

For the first version, combine identical medicine selections into one cart line. Standard cart lines use the medicine's catalog price; prescription cart lines use the pharmacist's approved quote. The optional prescription reference retains that price source; an approved prescription item may appear in at most one cart line.

## 8. Sales

| Column | SQL Server type | Rules |
|---|---|---|
| SaleId | int IDENTITY | Primary key |
| UserId | int | Required; FK to Users |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |
| TotalAmount | decimal(12,2) | Required; nonnegative; calculated from sale items by the application/database transaction |
| Status | nvarchar(20) | Required; `PendingPayment`, `Paid`, `Fulfilled`, or `Cancelled` |

## 9. SaleItems

| Column | SQL Server type | Rules |
|---|---|---|
| SaleItemId | int IDENTITY | Primary key |
| SaleId | int | Required; FK to Sales |
| MedicineId | int | Required; FK to Medicines |
| BatchId | int | Required; FK to MedicineBatches; tracks which stock was sold |
| PrescriptionItemId | int | Nullable FK when the sale line came from an approved prescription item |
| Quantity | int | Required; greater than 0 |
| UnitPriceAtSale | decimal(10,2) | Required; nonnegative snapshot of the price charged |

If one cart line draws from multiple batches, create multiple sale-item rows. This preserves traceability and allows stock to be decremented from the exact batches. The checkout transaction must recheck quantities before payment/fulfillment to prevent overselling.

## 10. Payments

| Column | SQL Server type | Rules |
|---|---|---|
| PaymentId | int IDENTITY | Primary key |
| SaleId | int | Required; unique FK to Sales (one simulated payment record per sale) |
| Method | nvarchar(30) | Required; e.g. `SimulatedCard` or `Cash` |
| Amount | decimal(12,2) | Required; nonnegative |
| Status | nvarchar(20) | Required; `Pending`, `Successful`, or `Failed` |
| ProcessedAt | datetime2(0) | Nullable until an attempt completes |

For this course-project scope, retries update the same payment record. A separate payment-attempt table is unnecessary unless we later need a full payment history.

## Cross-table rules

- Use foreign keys and `ON DELETE NO ACTION` for operational records. Deactivate users/medicines instead of deleting records that have history.
- Use `CHECK` constraints for allowed role/status values, positive quantities, nonnegative prices, and valid stock counts.
- Use a SQL transaction for checkout: recheck stock, create the sale and sale items, record simulated payment, decrement the selected batches after success, update sale status, and clear purchased cart items.
- Store order prices in `SaleItems.UnitPriceAtSale`; later catalog or batch price changes must not alter completed sales.
- Save prescription files in an application-managed folder and store a relative path in `Prescriptions.ImagePath`. Restrict file type and size in the application.
- Index foreign-key columns and common lookups such as user email, prescription status/submission date, medicine name, and sale date/status.

## Decisions to confirm before implementation

1. **Pharmacist assignment:** for the first version, all active pharmacists may see all submitted prescriptions; later we can add explicit assignment if needed.
2. **Stock adjustment permission:** pharmacist and admin can receive/adjust batches; admin alone manages medicine catalog entries and creates pharmacist accounts.
