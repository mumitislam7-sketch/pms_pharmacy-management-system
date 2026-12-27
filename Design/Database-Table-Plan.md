# Pharmacy Management System — Database Table Plan

This is the proposed SQL Server design for the first version. It is a design document, not an executable schema or migration. Account types use separate tables as agreed: `Customer`, `Pharmacist`, and `Admin`. The login form's account-type dropdown determines which table is checked during sign-in.

## Account tables

### Customers

| Column | SQL Server type | Rules |
|---|---|---|
| CustomerId | int IDENTITY | Primary key |
| FullName | nvarchar(120) | Required |
| Email | nvarchar(254) | Required; unique; normalize before saving |
| PasswordHash | varbinary(256) | Required; salted password hash produced by the application |
| IsActive | bit | Required; default 1 |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

Customers create their own accounts through public sign-up. Sign-up must never insert into the Pharmacists or Admin table.

### Pharmacists

| Column | SQL Server type | Rules |
|---|---|---|
| PharmacistId | int IDENTITY | Primary key |
| FullName | nvarchar(120) | Required |
| Email | nvarchar(254) | Required; unique |
| PasswordHash | varbinary(256) | Required; salted password hash produced by the application |
| IsActive | bit | Required; default 1 |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

Only the Admin creates pharmacist accounts. Deactivate accounts with `IsActive = 0` instead of deleting pharmacists with review history.

### Admin

| Column | SQL Server type | Rules |
|---|---|---|
| AdminId | tinyint | Primary key; constrained to the single value `1` |
| FullName | nvarchar(120) | Required |
| Email | nvarchar(254) | Required; unique |
| PasswordHash | varbinary(256) | Required; salted password hash produced by the application |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

There is one Admin account, with no public Admin sign-up or in-app creation flow. Initialize the row in the database setup SQL. Generate the password hash using the application's password-hashing implementation; never put a plain-text password in a script or database. The fixed `AdminId = 1` check allows at most one row.

## Medicines and inventory

### Medicines

| Column | SQL Server type | Rules |
|---|---|---|
| MedicineId | int IDENTITY | Primary key |
| Name | nvarchar(160) | Required |
| Strength | nvarchar(60) | Optional, e.g. 500 mg |
| DosageForm | nvarchar(60) | Optional, e.g. tablet or syrup |
| Description | nvarchar(500) | Optional |
| SellingPrice | decimal(10,2) | Required; nonnegative |
| IsPrescriptionRequired | bit | Required; default 0 |
| IsActive | bit | Required; default 1; inactive medicines are excluded from new purchases |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

### MedicineBatches

| Column | SQL Server type | Rules |
|---|---|---|
| BatchId | int IDENTITY | Primary key |
| MedicineId | int | Required; FK to Medicines |
| BatchNumber | nvarchar(80) | Required; unique per medicine |
| QuantityReceived | int | Required; greater than 0 |
| QuantityOnHand | int | Required; default 0; between 0 and QuantityReceived |
| ExpiryDate | date | Required |
| ReceivedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |

Use earliest-expiry-first (FEFO) when allocating stock. Exclude expired or depleted batches at checkout. The Admin manages medicine catalog entries; pharmacist stock-adjustment permissions remain a decision to confirm.

## Prescriptions

### Prescriptions

| Column | SQL Server type | Rules |
|---|---|---|
| PrescriptionId | int IDENTITY | Primary key |
| CustomerId | int | Required; FK to Customers; identifies the prescription owner |
| ReviewingPharmacistId | int | Nullable FK to Pharmacists while awaiting review |
| ImagePath | nvarchar(500) | Required; application-managed relative file path |
| Status | nvarchar(20) | Required; `Submitted`, `InReview`, `Reviewed`, or `Rejected` |
| SubmittedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |
| ReviewedAt | datetime2(0) | Nullable until review finishes |

Customers can access only their own prescriptions. Pharmacists can review submitted prescriptions. The nullable reviewer supports the not-yet-reviewed state.

### PrescriptionItems

| Column | SQL Server type | Rules |
|---|---|---|
| PrescriptionItemId | int IDENTITY | Primary key |
| PrescriptionId | int | Required; FK to Prescriptions |
| MedicineId | int | Nullable FK to Medicines when matched to the catalog |
| RequestedName | nvarchar(160) | Required; medicine text read from the prescription |
| RequestedQuantity | int | Required; greater than 0 |
| QuotedUnitPrice | decimal(10,2) | Nullable until approved; nonnegative when set |
| PharmacistNote | nvarchar(500) | Optional |
| Decision | nvarchar(20) | Required; `Pending`, `Approved`, `Unavailable`, or `Declined` |

A prescription contains one or more requested items. The pharmacist can enter a cost/quote or leave a note for an item. Item-level decisions allow partial approval.

## Shopping and sales

### Carts

| Column | SQL Server type | Rules |
|---|---|---|
| CartId | int IDENTITY | Primary key |
| CustomerId | int | Required; unique FK to Customers (one current cart per customer) |
| UpdatedAt | datetime2(0) | Required; update when cart changes |

### CartItems

| Column | SQL Server type | Rules |
|---|---|---|
| CartItemId | int IDENTITY | Primary key |
| CartId | int | Required; FK to Carts |
| MedicineId | int | Required; FK to Medicines |
| PrescriptionItemId | int | Nullable FK to an approved PrescriptionItems row |
| Quantity | int | Required; greater than 0 |

### Sales

| Column | SQL Server type | Rules |
|---|---|---|
| SaleId | int IDENTITY | Primary key |
| CustomerId | int | Required; FK to Customers |
| CreatedAt | datetime2(0) | Required; default `SYSUTCDATETIME()` |
| TotalAmount | decimal(12,2) | Required; nonnegative; calculated from sale items in checkout transaction |
| Status | nvarchar(20) | Required; `PendingPayment`, `Paid`, `Fulfilled`, or `Cancelled` |

### SaleItems

| Column | SQL Server type | Rules |
|---|---|---|
| SaleItemId | int IDENTITY | Primary key |
| SaleId | int | Required; FK to Sales |
| MedicineId | int | Required; FK to Medicines |
| BatchId | int | Required; FK to MedicineBatches |
| PrescriptionItemId | int | Nullable FK when sale line came from an approved prescription item |
| Quantity | int | Required; greater than 0 |
| UnitPriceAtSale | decimal(10,2) | Required; nonnegative price snapshot |

If a cart line draws from multiple batches, create multiple sale-item rows to preserve stock traceability.

### Payments

| Column | SQL Server type | Rules |
|---|---|---|
| PaymentId | int IDENTITY | Primary key |
| SaleId | int | Required; unique FK to Sales (one simulated payment record per sale) |
| Method | nvarchar(30) | Required; e.g. `SimulatedCard` or `Cash` |
| Amount | decimal(12,2) | Required; nonnegative |
| Status | nvarchar(20) | Required; `Pending`, `Successful`, or `Failed` |
| ProcessedAt | datetime2(0) | Nullable until an attempt completes |

## Relationship summary

- One Customer can submit many Prescriptions, own one current Cart, and place many Sales.
- One Pharmacist can review many Prescriptions; a Prescription has zero or one reviewing Pharmacist.
- Admin is a separate, single-row account table. In this first version it does not need foreign-key links to operational records; audit tracking can be added later if needed.
- One Prescription contains one or more PrescriptionItems; each item may match one Medicine.
- One Medicine can have many MedicineBatches, PrescriptionItems, CartItems, and SaleItems.
- One Cart contains many CartItems.
- One Sale contains one or more SaleItems and may have one Payment.

```mermaid
erDiagram
    CUSTOMERS ||--o{ PRESCRIPTIONS : submits
    PHARMACISTS o|--o{ PRESCRIPTIONS : reviews
    CUSTOMERS ||--o| CARTS : owns
    CUSTOMERS ||--o{ SALES : places

    MEDICINES ||--o{ MEDICINE_BATCHES : stocked_in
    PRESCRIPTIONS ||--|{ PRESCRIPTION_ITEMS : contains
    MEDICINES o|--o{ PRESCRIPTION_ITEMS : matches

    CARTS ||--o{ CART_ITEMS : contains
    MEDICINES ||--o{ CART_ITEMS : selected
    PRESCRIPTION_ITEMS o|--o| CART_ITEMS : may_be_added_from

    SALES ||--|{ SALE_ITEMS : contains
    MEDICINES ||--o{ SALE_ITEMS : sold_as
    MEDICINE_BATCHES ||--o{ SALE_ITEMS : drawn_from
    PRESCRIPTION_ITEMS o|--o{ SALE_ITEMS : authorizes
    SALES ||--o| PAYMENTS : paid_by

    ADMIN {
        tinyint AdminId PK
        string FullName
        string Email UK
        binary PasswordHash
        datetime CreatedAt
    }
```

Admin account creation of pharmacists is an application permission, not a foreign-key relationship in this basic schema. Add `CreatedByAdminId` to Pharmacists only if account-creation audit history is required.

## Cross-table rules

- Use foreign keys and `ON DELETE NO ACTION` for operational records. Deactivate accounts and medicines rather than deleting records with history.
- Use `CHECK` constraints for positive quantities, nonnegative prices, allowed statuses, and valid stock counts.
- Keep each account table's email unique. If email must be globally unique across all three tables, enforce it in the application or use a shared login table; separate SQL unique constraints alone do not prevent the same email appearing in different tables.
- Use a SQL transaction for checkout: recheck stock, create sale and sale items, record simulated payment, decrement the exact batches after success, update sale status, and clear purchased cart items.
- Store the charged price in `SaleItems.UnitPriceAtSale`; later catalog changes must not alter completed sales.
- Store prescription images in an application-managed folder and save a relative path. Restrict file type and size in the application.
- Index foreign-key columns and common lookups such as email, prescription status/submission date, medicine name, and sale date/status.

## Decisions to confirm before implementation

1. Are all active pharmacists allowed to review all submitted prescriptions, or should Admin assign them?
2. Can pharmacists receive/adjust stock, or is inventory control Admin-only?
3. Should the first version support only simulated payment?
