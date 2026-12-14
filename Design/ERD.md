# Pharmacy Management System — ER Diagram

## Agreed first-version entities

- **Users** — account details, password hash, role, and active status. Public registration creates only User accounts; the administrator creates Pharmacist accounts. The database enforces at most one Admin.
- **Medicines** — catalog details such as name, strength, dosage form, and description.
- **MedicineBatches** — stock quantity, selling price, and expiry date for each batch of a medicine.
- **Prescriptions** — submitting user, uploaded image path, review status, reviewing pharmacist, and relevant dates.
- **PrescriptionItems** — requested medicine, optional matched catalog medicine, requested quantity, pharmacist note, quoted price, and decision.
- **Carts** and **CartItems** — a user's active basket and its selected medicines; a cart item may refer to an approved prescription item.
- **Sales** and **SaleItems** — placed orders and their line items, with the purchase price retained at checkout.
- **Payments** — simulated payment method, amount, and status associated with a sale.

## Relationships

- A user submits many prescriptions and places many sales; a user may own one active cart.
- A pharmacist may review many prescriptions; each prescription has zero or one reviewing pharmacist.
- A prescription contains one or more prescription items. Each item may optionally match a catalog medicine.
- A medicine can have many inventory batches, prescription items, cart items, and sale items.
- A cart contains cart items. A cart item may optionally originate from an approved prescription item.
- A sale contains one or more sale items and may have one payment record.

```mermaid
erDiagram
    USERS ||--o{ PRESCRIPTIONS : submits
    USERS ||--o| CARTS : owns
    USERS ||--o{ SALES : places
    USERS o|--o{ PRESCRIPTIONS : reviews

    MEDICINES ||--o{ MEDICINE_BATCHES : stocked_in
    PRESCRIPTIONS ||--|{ PRESCRIPTION_ITEMS : contains
    MEDICINES o|--o{ PRESCRIPTION_ITEMS : matches

    CARTS ||--o{ CART_ITEMS : contains
    MEDICINES ||--o{ CART_ITEMS : selected
    PRESCRIPTION_ITEMS o|--o| CART_ITEMS : may_be_added_from

    SALES ||--|{ SALE_ITEMS : contains
    MEDICINES ||--o{ SALE_ITEMS : sold_as
    SALES ||--o| PAYMENTS : paid_by
```

## Design notes

- Passwords are stored as salted hashes, never as plain text.
- Inventory batches are separate so different expiry dates can be tracked for the same medicine.
- Admin dashboard totals can be calculated from the transaction and inventory tables; separate summary tables are unnecessary for the first version.
- Payment is simulated for the university project unless the scope is later changed.
