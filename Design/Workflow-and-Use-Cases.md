# Pharmacy Management System — Workflows and Use Cases

These diagrams reflect the agreed first-version roles and status rules. They are source diagrams in PlantUML format, so they can be rendered later or edited as requirements change.

## Use case diagram

```plantuml
@startuml
left to right direction
actor User
actor Pharmacist
actor Admin

rectangle "Pharmacy Management System" {
  usecase "Register account" as UC_Register
  usecase "Sign in" as UC_Login
  usecase "Browse medicines" as UC_Browse
  usecase "Manage cart" as UC_Cart
  usecase "Submit prescription" as UC_Submit
  usecase "View prescription review" as UC_ViewReview
  usecase "Place order" as UC_Order
  usecase "Make simulated payment" as UC_Pay

  usecase "Review prescriptions" as UC_Review
  usecase "Set item price and note" as UC_Quote
  usecase "Update medicine stock" as UC_Stock

  usecase "Create pharmacist account" as UC_CreatePharmacist
  usecase "View user accounts" as UC_ViewUsers
  usecase "Add user account" as UC_AddUser
  usecase "Deactivate non-admin account" as UC_DeactivateUser
  usecase "Manage medicine catalog" as UC_Medicines
  usecase "View users, inventory, and sales" as UC_Reports
}

User --> UC_Register
User --> UC_Login
User --> UC_Browse
User --> UC_Cart
User --> UC_Submit
User --> UC_ViewReview
User --> UC_Order
User --> UC_Pay

Pharmacist --> UC_Login
Pharmacist --> UC_Review
Pharmacist --> UC_Quote
Pharmacist --> UC_Stock

Admin --> UC_Login
Admin --> UC_CreatePharmacist
Admin --> UC_ViewUsers
Admin --> UC_AddUser
Admin --> UC_DeactivateUser
Admin --> UC_Medicines
Admin --> UC_Reports
@enduml
```

## Activity diagram — prescription review

```plantuml
@startuml
start
:User uploads prescription and submits;
:System saves prescription as Submitted;
:Pharmacist opens a submitted prescription;
:System sets status to InReview;
:Pharmacist reviews each requested item;
if (Item can be supplied?) then (yes)
  :Pharmacist selects matching medicine;
  :Pharmacist enters quoted price and note;
  :Set item decision to Approved;
else (no)
  :Pharmacist records reason or note;
  :Set item decision to Unavailable or Declined;
endif
if (At least one item approved?) then (yes)
  :Set prescription status to Reviewed;
  :Notify user of review result;
  :User views notes and approved item prices;
  :User may add approved items to cart;
else (no)
  :Set prescription status to Rejected;
  :Notify user of rejection and notes;
endif
stop
@enduml
```

## Activity diagram — checkout

```plantuml
@startuml
start
:User reviews cart;
if (Cart has items?) then (yes)
  :System checks medicine availability;
  if (All requested quantities available?) then (yes)
    :System calculates total and creates Sale as PendingPayment;
    :User confirms simulated payment;
    if (Payment succeeds?) then (yes)
      :Record payment as Successful;
      :Set Sale status to Paid;
      :Reduce stock for purchased quantities;
      :Fulfill order;
      :Set Sale status to Fulfilled;
      :Clear purchased cart items;
    else (no)
      :Record payment as Failed;
      :Keep Sale as PendingPayment;
      :Show retry or cancel option;
    endif
  else (no)
    :Show unavailable quantities;
    :User updates cart;
  endif
else (no)
  :Ask user to add medicines;
endif
stop
@enduml
```

## State diagram — prescription

```plantuml
@startuml
[*] --> Submitted : user submits
Submitted --> InReview : pharmacist starts review
InReview --> Reviewed : review completed / at least one item approved
InReview --> Rejected : review completed / no items approved
Reviewed --> [*]
Rejected --> [*]
@enduml
```

Prescription item decisions are tracked separately: `Pending` can transition to `Approved`, `Unavailable`, or `Declined` during review. A reviewed prescription can therefore contain a mix of approved and unavailable/declined items.

## State diagram — sale and payment

```plantuml
@startuml
[*] --> PendingPayment : checkout creates sale
PendingPayment --> Paid : simulated payment succeeds
PendingPayment --> PendingPayment : simulated payment fails / retry
PendingPayment --> Cancelled : user cancels before payment
Paid --> Fulfilled : order supplied
Fulfilled --> [*]
Cancelled --> [*]
@enduml
```

Payment has its own status (`Pending`, `Successful`, `Failed`) associated with the sale. A failed attempt leaves the sale in `PendingPayment`, allowing a retry. In this first version, cancellation is only supported before payment and paid orders have no refund workflow.

## Rules captured by these workflows

- Only users submit prescriptions and place orders.
- Only pharmacists review prescriptions and enter item notes or quoted prices.
- A user can add approved prescription items to the cart after reviewing the pharmacist's response.
- Stock is checked at checkout and reduced only after successful payment.
- The admin creates pharmacist accounts and manages catalog access; admin reporting reads from the operational tables.
- Payment is simulated; no external payment service is part of this scope.

## Next design artifacts

The next diagrams are a class diagram for the main entities/services and sequence diagrams for sign-in, prescription review, and checkout. They will be based on the ERD and workflows in this folder.
