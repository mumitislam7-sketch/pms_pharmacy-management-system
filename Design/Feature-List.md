# Pharmacy Management System — First-Version Features

## Roles and access

- **Admin:** one administrator account; creates pharmacist accounts and manages account access, the medicine catalog, inventory oversight, and system summaries.
- **Pharmacist:** reviews user prescriptions, records item decisions, quoted prices and notes, and adjusts medicine stock batches.
- **User:** registers, browses medicines, manages a cart, submits prescriptions, sees pharmacist decisions, and places orders with simulated payment.

## Admin features

1. View the user-account list, including account ID, name, email, role, active status, and creation date.
2. Create a standard User account in addition to public self-registration.
3. Deactivate a non-admin account after confirmation. The single Admin account cannot be deactivated through this feature.
4. View active user and pharmacist counts, inventory, and sales summaries.
5. Create pharmacist accounts and manage the medicine catalog.
6. Review inventory batches and expiry information.

The linked login/user-management manual demonstrates a Users page with a live account list plus Add User and Delete Selected User actions. In this pharmacy system, those actions are Admin-only. Deactivation is used in place of hard deletion so historical prescription and sale records remain connected to their account. Passwords are never displayed; the system stores salted password hashes, not readable passwords.

## Pharmacist features

- View submitted prescriptions available for review.
- Set a prescription to InReview, then record per-item Approved, Unavailable, or Declined decisions.
- Enter a quoted price and note for each approved prescription item.
- Receive or adjust medicine stock batches and view expiry dates.

## User features

- Register and sign in.
- Browse active medicines and their current prices.
- Add/remove medicines and adjust quantities in a cart.
- Upload a prescription and track its review outcome.
- Add approved prescription items to the cart.
- Place an order and complete a simulated payment.

## Shared workflow rules

- Public sign-up creates only User accounts.
- The database allows at most one Admin account.
- Checkout checks available, unexpired stock; a successful simulated payment reduces the selected batches.
- Account and medicine records referenced by transactions are deactivated rather than hard-deleted.

## Source interpretation

The linked manual describes login and user-list management, but it does not define Admin, Pharmacist, and User roles. The pharmacy system maps the manual's account-list/add/delete behavior to Admin-only access while retaining the pharmacy role model and secure password handling.
