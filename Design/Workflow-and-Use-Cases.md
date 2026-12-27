# Pharmacy Management System — Workflows and Use Cases

These diagrams use the agreed Customer, Pharmacist, and single Admin account design. The Admin account is initialized in SQL; Customers self-register; Admin creates Pharmacist accounts.

## Use case diagram

```plantuml
@startuml
left to right direction
actor Customer
actor Pharmacist
actor Admin

rectangle "Pharmacy Management System" {
  usecase "Create Customer account" as Register
  usecase "Sign in" as Login
  usecase "Browse and search medicines" as Browse
  usecase "Manage cart" as Cart
  usecase "Submit prescription" as SubmitRx
  usecase "View prescription review" as ViewRx
  usecase "Checkout and simulated payment" as Checkout
  usecase "Review prescriptions" as ReviewRx
  usecase "Record item decision, price, and note" as RecordReview
  usecase "Update stock batches" as Stock
  usecase "Create Pharmacist account" as CreatePharmacist
  usecase "Manage medicine catalog" as Catalog
  usecase "View Customer accounts" as Accounts
  usecase "View dashboard totals" as Dashboard
}

Customer --> Register
Customer --> Login
Customer --> Browse
Customer --> Cart
Customer --> SubmitRx
Customer --> ViewRx
Customer --> Checkout
Pharmacist --> Login
Pharmacist --> ReviewRx
Pharmacist --> RecordReview
Pharmacist --> Stock
Admin --> Login
Admin --> CreatePharmacist
Admin --> Catalog
Admin --> Accounts
Admin --> Dashboard
ReviewRx .> RecordReview : <<include>>
@enduml
```

## Activity diagram — prescription review

```plantuml
@startuml
start
:Customer uploads prescription and submits requested items;
:Save Prescription as Submitted;
:Pharmacist opens a submitted prescription;
:Set status to InReview and record reviewing Pharmacist;
repeat
  :Review one requested medicine item;
  if (Can supply this item?) then (yes)
    :Match catalog Medicine;
    :Enter optional quoted price and note;
    :Set item decision to Approved;
  else (no)
    :Record note or reason;
    :Set item decision to Unavailable or Declined;
  endif
repeat while (More items to review?) is (yes)
if (At least one item approved?) then (yes)
  :Set Prescription status to Reviewed;
else (no)
  :Set Prescription status to Rejected;
endif
:Customer views review result and item decisions;
stop
@enduml
```

## Activity diagram — checkout

```plantuml
@startuml
start
:Customer reviews cart;
if (Cart has items?) then (yes)
  :Check active medicines and unexpired batch stock;
  if (All quantities available?) then (yes)
    :Calculate total and create Sale as PendingPayment;
    :Customer confirms simulated payment;
    if (Payment succeeds?) then (yes)
      :Record payment as Successful;
      :Reduce selected batch quantities;
      :Mark sale Paid, then Fulfilled;
      :Clear purchased cart items;
    else (no)
      :Record payment failure;
      :Keep sale PendingPayment;
      :Offer retry or cancel;
    endif
  else (no)
    :Show unavailable quantities;
    :Customer updates cart;
  endif
else (no)
  :Ask Customer to add medicines;
endif
stop
@enduml
```

## State diagram — prescription

```plantuml
@startuml
[*] --> Submitted : Customer submits
Submitted --> InReview : Pharmacist starts review
InReview --> Reviewed : at least one item approved
InReview --> Rejected : no items approved
Reviewed --> [*]
Rejected --> [*]
@enduml
```

The prescription state diagram is useful because it shows the review lifecycle. Each `PrescriptionItem` also has its own decision: `Pending`, `Approved`, `Unavailable`, or `Declined`. This allows a prescription to be reviewed while only some requested items are available.

## State diagram — sale and payment

```plantuml
@startuml
[*] --> PendingPayment : checkout creates sale
PendingPayment --> Paid : simulated payment succeeds
PendingPayment --> PendingPayment : payment fails; retry
PendingPayment --> Cancelled : Customer cancels before payment
Paid --> Fulfilled : order supplied
Fulfilled --> [*]
Cancelled --> [*]
@enduml
```

Payment uses its own status (`Pending`, `Successful`, or `Failed`). Payment is simulated for the course project; refunds after a paid sale are outside this first version.
