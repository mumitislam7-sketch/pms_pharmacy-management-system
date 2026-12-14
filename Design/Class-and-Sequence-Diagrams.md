# Pharmacy Management System — Class and Sequence Diagrams

These diagrams use the current ERD and agreed workflows. They describe the planned system; they do not imply that implementation has started.

## Class diagram

```plantuml
@startuml
skinparam classAttributeIconSize 0

enum UserRole {
  Admin
  Pharmacist
  User
}
enum PrescriptionStatus {
  Submitted
  InReview
  Reviewed
  Rejected
}
enum PrescriptionItemDecision {
  Pending
  Approved
  Unavailable
  Declined
}
enum SaleStatus {
  PendingPayment
  Paid
  Fulfilled
  Cancelled
}
enum PaymentStatus {
  Pending
  Successful
  Failed
}

class User {
  +UserId: int
  +FullName: string
  +Email: string
  -PasswordHash: byte[]
  -PasswordSalt: byte[]
  +Role: UserRole
  +IsActive: bool
}
class Medicine {
  +MedicineId: int
  +Name: string
  +Strength: string
  +DosageForm: string
  +Description: string
  +SellingPrice: decimal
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
  +UserId: int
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
  +Decision: PrescriptionItemDecision
}
class Cart {
  +CartId: int
  +UserId: int
  +UpdatedAt: datetime
}
class CartItem {
  +CartItemId: int
  +CartId: int
  +MedicineId: int
  +PrescriptionItemId: int?
  +Quantity: int
}
class Sale {
  +SaleId: int
  +UserId: int
  +CreatedAt: datetime
  +TotalAmount: decimal
  +Status: SaleStatus
}
class SaleItem {
  +SaleItemId: int
  +SaleId: int
  +MedicineId: int
  +Quantity: int
  +UnitPriceAtSale: decimal
}
class Payment {
  +PaymentId: int
  +SaleId: int
  +Method: string
  +Amount: decimal
  +Status: PaymentStatus
  +ProcessedAt: datetime?
}

class AuthenticationService {
  +SignIn(email, password): User?
  +RegisterUser(details): User
}
class UserManagementService {
  +ListAccounts(): User[]
  +CreateUser(details): User
  +DeactivateAccount(admin, userId): void
}
class PrescriptionService {
  +Submit(user, image, items): Prescription
  +StartReview(pharmacist, prescription): void
  +RecordReview(pharmacist, prescription, itemDecisions): void
}
class CheckoutService {
  +CreatePendingSale(user, cart): Sale
  +ProcessSimulatedPayment(sale): Payment
  +FulfillSale(sale): void
}

User "1" -- "0..1" Cart : owns
User "1" -- "0..*" Prescription : submits
User "0..1" -- "0..*" Prescription : reviews as pharmacist
Prescription "1" *-- "1..*" PrescriptionItem
Medicine "0..1" -- "0..*" PrescriptionItem : matched catalog item
Medicine "1" -- "0..*" MedicineBatch
Cart "1" *-- "0..*" CartItem
Medicine "1" -- "0..*" CartItem
PrescriptionItem "0..1" -- "0..1" CartItem : source
User "1" -- "0..*" Sale : places
Sale "1" *-- "1..*" SaleItem
Medicine "1" -- "0..*" SaleItem
Sale "1" -- "0..1" Payment

AuthenticationService ..> User
UserManagementService ..> User
PrescriptionService ..> Prescription
CheckoutService ..> Cart
CheckoutService ..> Sale
CheckoutService ..> Payment
@enduml
```

## Sequence diagram — sign in

```plantuml
@startuml
actor User
boundary LoginForm
control AuthenticationService
database UsersTable

User -> LoginForm : enter email and password
User -> LoginForm : select Sign in
LoginForm -> AuthenticationService : SignIn(email, password)
AuthenticationService -> UsersTable : find active account by email
UsersTable --> AuthenticationService : account, role, salt, hash
AuthenticationService -> AuthenticationService : hash supplied password and compare
alt credentials valid
  AuthenticationService --> LoginForm : authenticated user and role
  LoginForm -> LoginForm : open role-specific landing page
  LoginForm --> User : show dashboard
else credentials invalid
  AuthenticationService --> LoginForm : authentication failed
  LoginForm --> User : show sign-in error
end
@enduml
```

## Sequence diagram — prescription review

```plantuml
@startuml
actor Pharmacist
actor User
boundary PharmacistPage
boundary UserPage
control PrescriptionService
database PrescriptionTables

Pharmacist -> PharmacistPage : open submitted prescription
PharmacistPage -> PrescriptionService : StartReview(pharmacist, prescriptionId)
PrescriptionService -> PrescriptionTables : load prescription and items
PrescriptionTables --> PrescriptionService : prescription with Pending items
PrescriptionService -> PrescriptionTables : set status InReview and reviewing pharmacist
PrescriptionTables --> PrescriptionService : saved
PrescriptionService --> PharmacistPage : show prescription items
Pharmacist -> PharmacistPage : enter item decisions, prices, and notes
PharmacistPage -> PrescriptionService : RecordReview(review)
PrescriptionService -> PrescriptionTables : save item decisions, prices, notes
PrescriptionService -> PrescriptionService : derive final prescription status
alt at least one item approved
  PrescriptionService -> PrescriptionTables : set prescription Reviewed
else no items approved
  PrescriptionService -> PrescriptionTables : set prescription Rejected
end
PrescriptionTables --> PrescriptionService : saved
PrescriptionService --> PharmacistPage : review complete
User -> UserPage : open prescription result
UserPage -> PrescriptionService : GetReview(userId, prescriptionId)
PrescriptionService -> PrescriptionTables : load user's review and item outcomes
PrescriptionTables --> PrescriptionService : review details
PrescriptionService --> UserPage : notes, prices, and decisions
UserPage --> User : display review result
@enduml
```

## Sequence diagram — checkout

```plantuml
@startuml
actor User
boundary CartPage
control CheckoutService
database InventoryTables
database SalesTables
participant SimulatedPayment

User -> CartPage : select checkout
CartPage -> CheckoutService : CreatePendingSale(userId, cartId)
CheckoutService -> InventoryTables : check available quantities and prices
InventoryTables --> CheckoutService : available batches
CheckoutService -> CheckoutService : get catalog price or approved prescription quote
alt items available
  CheckoutService -> SalesTables : create Sale(PendingPayment) and SaleItems
  SalesTables --> CheckoutService : saleId and total amount
  CheckoutService --> CartPage : show total and simulated payment options
  User -> CartPage : confirm payment
  CartPage -> CheckoutService : ProcessSimulatedPayment(saleId)
  CheckoutService -> SimulatedPayment : process test payment
  SimulatedPayment --> CheckoutService : success or failure
  alt payment succeeds
    CheckoutService -> SalesTables : record Successful payment and set sale Paid
    CheckoutService -> InventoryTables : reduce quantities from eligible batches
    CheckoutService -> SalesTables : set sale Fulfilled
    CheckoutService --> CartPage : show order confirmation
  else payment fails
    CheckoutService -> SalesTables : record Failed payment; keep sale PendingPayment
    CheckoutService --> CartPage : offer retry or cancel
  end
else one or more items unavailable
  CheckoutService --> CartPage : show unavailable quantities; do not create sale
end
@enduml
```

## Design points to confirm during implementation planning

- Sale item prices are snapshots taken when the sale is created, so later catalog price changes do not rewrite past sales.
- Stock is reduced only after a successful simulated payment. The implementation should reserve/recheck stock during checkout to avoid overselling if multiple users check out at the same time.
- Pharmacist quotes are stored on prescription items; adding an approved item to a cart uses that quote, subject to stock validation.
