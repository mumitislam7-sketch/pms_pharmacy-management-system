# Database and data-access handoff

## Existing files

- `001_create_schema.sql` creates the agreed 12 tables. Run it once in a new, empty SQL Server database.
- `002_seed_demo_inventory.sql` adds optional medicine and batch examples.
- `003_initialize_admin.sql` has placeholders for the one admin account.
- `004_dashboard_reports.sql` contains read-only dashboard and report queries.
- `PharmacyManagement/App.config` contains the `PharmacyDb` connection setting.
- `PharmacyManagement/Data/SqlConnectionFactory.cs` creates a `Microsoft.Data.SqlClient.SqlConnection` from that setting.

## Local setup

The current example connection uses LocalDB and the database name `PharmacyManagement`:

```text
Server=(localdb)\MSSQLLocalDB;Database=PharmacyManagement;Trusted_Connection=True;TrustServerCertificate=True;
```

Change only the server and database names if the developer's SQL Server instance differs. Create the database first, then run the schema script, optional sample inventory script, and admin initialization after supplying its values.

## Data-access implementation

Keep the table design in `Database/001_create_schema.sql` as the shared contract. Create repositories in `PharmacyManagement/Data` for:

- Account login and account management
- Medicines and medicine batches
- Prescriptions and prescription items
- Carts and cart items
- Sales, sale items, and payments

Use parameters for SQL values. Use a SQL transaction for checkout, pharmacist approval, and counter sales because each operation changes multiple related rows. Keep the current service method names and return types while replacing temporary data operations, so the UI can stay connected.

## Schema summary

The schema has exactly these 12 tables:

`Admin`, `Customers`, `Pharmacists`, `Medicines`, `MedicineBatches`, `Prescriptions`, `PrescriptionItems`, `Carts`, `CartItems`, `Sales`, `SaleItems`, and `Payments`.

See `001_create_schema.sql` for columns and foreign keys. Update that file only through a coordinated, numbered migration once the schema has been used by teammates.
