# Database work area

Run these scripts in the intended SQL Server database in order.

| File | Purpose |
|---|---|
| `001_create_schema.sql` | Creates the 12 tables and relationships in an empty database. Run once. |
| `002_seed_demo_inventory.sql` | Optional sample medicines and batches for the university demo. |
| `003_initialize_admin.sql` | Initializes the single admin. Supply the email and prepared password-hash bytes before running. |
| `004_dashboard_reports.sql` | Read-only dashboard, inventory, prescription and sales reports. Run whenever needed. |

These scripts do not connect the C# application to SQL Server. The backend still needs database operations for the screens. Coordinate changes with the backend owner and use numbered migrations for future schema changes.
