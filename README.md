# Pharmacy Management System

A Windows Forms course project using C#/.NET Framework 4.8 and Microsoft SQL Server through `Microsoft.Data.SqlClient`.

## Current status

The solution currently contains UI prototypes and project diagrams. The `Data` and `Models` source files and SQL schema scripts were intentionally removed, so sign-in, account saving, and database-backed catalog operations are not active yet. The backend and database layers will be restored as team tasks.

## Open the project

1. Install Visual Studio with the .NET Framework 4.8 development tools.
2. Open `PharmacyManagement.sln`.
3. Restore NuGet packages, then build and run the `PharmacyManagement` project.

## Project layout

- `PharmacyManagement/UI/` — Windows Forms and Designer files.
- `PharmacyManagement/Models/` — domain models, when recreated.
- `PharmacyManagement/Data/` — SQL connection and repository code, when recreated.
- `Database/` — versioned SQL schema and migration scripts, when recreated.
- `Design/` — requirements, workflows, theme, and diagrams.

See [CONTRIBUTING.md](CONTRIBUTING.md) for team ownership and Git workflow.
