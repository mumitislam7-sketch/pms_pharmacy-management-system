# Pharmacy Management System — Class and Sequence Diagrams

These diagrams describe the planned system. Account types are stored in separate `Customer`, `Pharmacist`, and single-row `AdminAccount` tables.

## Class diagram

```plantuml
@startuml
skinparam classAttributeIconSize 0

enum PrescriptionStatus { Submitted; InReview; Reviewed; Rejected }
enum ItemDecision { Pending; Approved; Unavailable; Declined }
enum SaleStatus { PendingPayment; Paid; Fulfilled; Cancelled }
enum PaymentStatus { Pending; Successful; Failed }

class Customer {
  +CustomerId: int
  +FullName: string
  +Email: string
  -PasswordHash: byte[]
  -PasswordSalt: byte[]
  +IsActive: bool
}
class Pharmacist {
  +PharmacistId: int
  +FullName: string
  +Email: string
  -PasswordHash: byte[]
  -PasswordSalt: byte[]
  +IsActive: bool
}
class AdminAccount {
  +AdminId: byte = 1
  +FullName: string
  +Email: string
  -PasswordHash: byte[]
  -PasswordSalt: byte[]
}
class Medicine {
  +MedicineId: int
  +Name: string
  +Strength: string
  +DosageForm: string
  +SellingPrice: decimal
  +IsPrescriptionRequired: bool
  +IsActive: bool
}
class MedicineBatch {
  +BatchId: int
  +MedicineId: int
  +QuantityOnHand: int
  +ExpiryDate: date
}
class Prescription {
  +PrescriptionId: int
  +CustomerId: int
  +ReviewingPharmacistId: int?
  +ImagePath: string
  +Status: PrescriptionStatus
  +SubmittedAt: datetime
  +ReviewedAt: datetime?
}
class PrescriptionItem {
  +PrescriptionItemId: int
  +PrescriptionId: int
  +MedicineId: int?
  +RequestedName: string
  +RequestedQuantity: int
  +QuotedUnitPrice: decimal?
  +PharmacistNote: string?
  +Decision: ItemDecision
}
class Cart { +CartId: int; +CustomerId: int }
class CartItem { +CartItemId: int; +MedicineId: int; +Quantity: int }
class Sale { +SaleId: int; +CustomerId: int; +TotalAmount: decimal; +Status: SaleStatus }
class SaleItem { +SaleItemId: int; +BatchId: int; +Quantity: int; +UnitPriceAtSale: decimal }
class Payment { +PaymentId: int; +Amount: decimal; +Status: PaymentStatus }

class AuthenticationService {
  +SignIn(email, password, accountType): AccountSession?
  +RegisterCustomer(details): Customer
}
class PrescriptionService {
  +Submit(customer, image, items): Prescription
  +StartReview(pharmacist, prescriptionId): void
  +RecordReview(pharmacist, review): void
  +GetCustomerReview(customerId, prescriptionId): Prescription
}
class AdminManagementService {
  +CreatePharmacist(details): Pharmacist
  +ManageMedicineCatalog(): void
  +ViewDashboardSummary(): DashboardSummary
}
class CheckoutService {
  +CreateSale(customer, cart): Sale
  +ProcessSimulatedPayment(sale): Payment
  +FulfillSale(sale): void
}

Customer "1" -- "0..*" Prescription : submits
Pharmacist "0..1" -- "0..*" Prescription : reviews
Prescription "1" *-- "1..*" PrescriptionItem
Medicine "0..1" -- "0..*" PrescriptionItem : catalog match
Medicine "1" -- "0..*" MedicineBatch
Customer "1" -- "0..1" Cart : owns
Cart "1" *-- "0..*" CartItem
Medicine "1" -- "0..*" CartItem
Customer "1" -- "0..*" Sale : places
Sale "1" *-- "1..*" SaleItem
Sale "1" -- "0..1" Payment
AdminAccount ..> AdminManagementService : authorizes
AdminManagementService ..> Pharmacist : creates
AuthenticationService ..> Customer
AuthenticationService ..> Pharmacist
AuthenticationService ..> AdminAccount
PrescriptionService ..> Prescription
CheckoutService ..> Cart
CheckoutService ..> Sale
@enduml
```

## Sequence diagram — sign in

```plantuml
@startuml
actor "Customer / Pharmacist / Admin" as AccountHolder
boundary LoginForm
control AuthenticationService
database "Customer, Pharmacist, Admin tables" as AccountTables

AccountHolder -> LoginForm : select account type and enter email/password
AccountHolder -> LoginForm : select Sign in
LoginForm -> AuthenticationService : SignIn(email, password, accountType)
AuthenticationService -> AccountTables : find active account in selected table
AccountTables --> AuthenticationService : account id, password hash, salt
AuthenticationService -> AuthenticationService : hash supplied password and compare
alt credentials valid
  AuthenticationService --> LoginForm : authenticated account type
  LoginForm -> LoginForm : open matching landing page
else credentials invalid
  AuthenticationService --> LoginForm : authentication failed
  LoginForm --> AccountHolder : show sign-in error
end
@enduml
```

## Sequence diagram — prescription review

```plantuml
@startuml
actor Customer
actor Pharmacist
boundary CustomerPage
boundary PharmacistPage
control PrescriptionService
database "Customer, Pharmacist, Prescription tables" as Database

Customer -> CustomerPage : submit prescription image and requested items
CustomerPage -> PrescriptionService : Submit(customerId, image, items)
PrescriptionService -> Database : save Prescription as Submitted and its items
Database --> PrescriptionService : saved prescriptionId
PrescriptionService --> CustomerPage : submission confirmation

Pharmacist -> PharmacistPage : open a submitted prescription
PharmacistPage -> PrescriptionService : StartReview(pharmacistId, prescriptionId)
PrescriptionService -> Database : load prescription and items; set InReview
Database --> PrescriptionService : prescription with requested items
PrescriptionService --> PharmacistPage : show prescription and items
Pharmacist -> PharmacistPage : enter item decision, optional price and note
PharmacistPage -> PrescriptionService : RecordReview(review)
PrescriptionService -> Database : save reviewer, item decisions, prices and notes
PrescriptionService -> PrescriptionService : derive final status
alt at least one item approved
  PrescriptionService -> Database : set prescription Reviewed
else no items approved
  PrescriptionService -> Database : set prescription Rejected
end
PrescriptionService --> PharmacistPage : review saved
Customer -> CustomerPage : view prescription result
CustomerPage -> PrescriptionService : GetCustomerReview(customerId, prescriptionId)
PrescriptionService -> Database : verify ownership and load outcome
Database --> PrescriptionService : item decisions, prices and notes
PrescriptionService --> CustomerPage : return review result
CustomerPage --> Customer : display review result
@enduml
```

## Sequence diagram — checkout

```plantuml
@startuml
actor Customer
boundary CartPage
control CheckoutService
database "Inventory and Sales tables" as Database
participant SimulatedPayment

Customer -> CartPage : select checkout
CartPage -> CheckoutService : CreateSale(customerId, cartId)
CheckoutService -> Database : recheck eligible stock and prices
Database --> CheckoutService : available batches and price sources
alt all quantities available
  CheckoutService -> Database : create PendingPayment sale and sale items
  CheckoutService --> CartPage : show total and payment option
  Customer -> CartPage : confirm simulated payment
  CartPage -> CheckoutService : ProcessSimulatedPayment(saleId)
  CheckoutService -> SimulatedPayment : process test payment
  SimulatedPayment --> CheckoutService : success or failure
  alt payment succeeds
    CheckoutService -> Database : record payment, decrement batches, fulfill sale
    CheckoutService --> CartPage : show order confirmation
  else payment fails
    CheckoutService -> Database : record failed attempt; keep sale PendingPayment
    CheckoutService --> CartPage : offer retry or cancel
  end
else stock unavailable
  CheckoutService --> CartPage : show unavailable quantities
end
@enduml
```
