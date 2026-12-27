# Pharmacy Management System — First-Version Features

## Roles and access

- **Admin:** one administrator account, initialized through SQL; creates pharmacist accounts and manages account access, the medicine catalog, inventory oversight, and system summaries.
- **Pharmacist:** reviews Customer prescriptions, records item decisions, quoted prices and notes, and adjusts medicine stock batches.
- **Customer:** self-registers, browses medicines, manages a cart, submits prescriptions, sees pharmacist decisions, and places orders with simulated payment.

## Admin features

1. View Customer and Pharmacist accounts, including account ID, name, email, account type, active status, and creation date.
2. Add a Customer account manually when needed.
3. Delete a Customer account from active use after confirmation by setting `IsActive = 0`.
4. Delete a Pharmacist account from active use after confirmation by setting `IsActive = 0`. The single Admin account cannot be deactivated through these features.
5. View dashboard totals for Customers, Pharmacists, medicines, inventory, completed sales, and total sales revenue.
6. Create pharmacist accounts and manage the medicine catalog.
7. Review inventory batches and expiry information.

The linked login/user-management manual demonstrates a Users page with a live account list plus add and delete actions. In this pharmacy system, account management is Admin-only. Deactivation is used in place of hard deletion so historical prescription and sale records remain connected to their account. Passwords are never displayed; the system stores salted password hashes, not readable passwords.

## Pharmacist features

- View submitted prescriptions available for review.
- Set a prescription to InReview, then record per-item Approved, Unavailable, or Declined decisions.
- Enter a quoted price and note for each approved prescription item.
- Receive or adjust medicine stock batches and view expiry dates.

## Customer features

- Register and sign in.
- Browse active medicines and their current prices.
- Add/remove medicines and adjust quantities in a cart.
- Upload a prescription and track its review outcome.
- Add approved prescription items to the cart.
- Place an order and complete a simulated payment.

## Shared workflow rules

- Public sign-up creates only Customer accounts. Admin and Pharmacist accounts are stored separately.
- The database allows at most one Admin account, initialized by SQL with a password hash.
- Checkout checks available, unexpired stock; a successful simulated payment reduces the selected batches.
- Account and medicine records referenced by transactions are deactivated rather than hard-deleted.

## Source interpretation

The linked manual describes login and account-list management, but it does not define Admin, Pharmacist, and Customer roles. The pharmacy system maps account-list/deactivation behavior to Admin-only access while retaining the separate account tables and secure password handling.
