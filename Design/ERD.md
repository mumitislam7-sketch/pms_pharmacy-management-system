# Pharmacy Management System — ER Diagram

This diagram reflects the agreed account design: separate `Customers`, `Pharmacists`, and a single `Admin` account. It is a design reference; no SQL schema was created.

## Entities and relationships

- A Customer submits prescriptions, owns a current cart, and places sales.
- A Pharmacist can review prescriptions. The pharmacist reference is optional until review.
- The Admin account is stored separately and initialized by the database setup SQL. Admin account creation of pharmacists is an application permission, so there is no Admin foreign key in the basic schema.
- A Prescription contains PrescriptionItems; each item can optionally match a catalog Medicine.
- Medicines have inventory batches. Carts contain cart items; sales contain sale items linked to the stock batch sold.
- A sale may have one simulated payment record.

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

`AdminId` should be constrained to `1`, which allows no more than one Admin row. The initial Admin is inserted by SQL using an application-generated password hash; never store a plain-text password. Customers self-register, and Admin creates Pharmacist accounts.

See [Database-Table-Plan.md](Database-Table-Plan.md) for proposed columns, rules, and open decisions.
