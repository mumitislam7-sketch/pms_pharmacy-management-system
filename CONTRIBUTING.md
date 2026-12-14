# Team collaboration

## Suggested ownership

- **Frontend member 1:** Login, sign-up, and account-related form layouts.
- **Frontend member 2:** User home, admin dashboard, and medicine-management layouts.
- **Backend owner:** C# domain models and repositories under `PharmacyManagement/Models/` and `PharmacyManagement/Data/`.
- **Database owner:** SQL schema and migration scripts under `Database/`.

Coordinate the table and model names before building features that cross these areas. The database owner should publish the agreed column names and constraints; the backend owner should expose repository methods; UI forms should call those methods rather than run SQL directly.

## Git workflow

1. Keep `main` buildable; do not commit unfinished work directly to it.
2. Create a branch for each task, for example `feat/login-layout`, `feat/medicine-repository`, or `feat/database-schema`.
3. Commit focused changes with a short message describing the work.
4. Push the branch and open a pull request to `main`.
5. Review changes before merging, especially `.Designer.cs`, `.resx`, schema scripts, and shared model contracts.

Avoid having two people edit the same WinForms form and its `.Designer.cs` file at the same time. Agree on shared interfaces before parallel work begins.

## Files to keep out of Git

The root `.gitignore` excludes Visual Studio user state, local build output, and local secrets. Do not commit passwords, API keys, or personal connection strings.
