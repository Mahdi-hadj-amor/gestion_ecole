# GestionEcoleLes4Colombes

A small WinForms application for managing a primary school (Les 4 Colombes). Built with .NET 9.0 (Windows) and Microsoft.Data.SqlClient.

## Project structure

- Root: solution and project files

  - `GestionEcoleLes4Colombes.sln` - Visual Studio solution
  - `GestionEcoleLes4Colombes.csproj` - project file targeting `net9.0-windows`, WinForms
  - `Program.cs` - application entrypoint (starts `Menu` form)

- Forms (UI) - main screens are implemented as partial WinForms classes:

  - `Menu.cs` - main menu / navigation
  - `Login.cs` - login screen (auth done against local DB)
  - `Dashbord.cs` - dashboard with charts (uses `WinForms.DataVisualization`)
  - `Gestion*` and `Inscription*` forms - CRUD screens for Users, Classes, Notes, Absences, Matières, Niveaux, Paiements, etc.

- Data access helper:

  - `Outil.cs` (namespace `GestionEcolePrimaire`) - central DB helper with hard-coded connection string and convenience methods: `GetDataTable`, `RequtteMiseAjour`, `RequttedeRecherche`, `ChargementCBM`, `ChargementListBox`.

- Custom input controls (under `Control/`): specialized TextBox controls (numeric, email, phone, alphanumeric, etc.).

## Big-picture architecture

- Desktop WinForms UI (single-process) with multiple forms for features.
- Direct ADO.NET access to a SQL Server database via `Microsoft.Data.SqlClient`.
- `Outil` is the single point for DB connection and queries; forms call it directly for SELECT/INSERT/UPDATE/DELETE operations.
- No ORM or repository abstractions; business logic is implemented directly inside forms.

## Notable project-specific details

- Target: Windows only (`<UseWindowsForms>true</UseWindowsForms>`), .NET 9.0 (`net9.0-windows`).
- The project depends on `Microsoft.Data.SqlClient` and `WinForms.DataVisualization` (charts).
- The DB connection string is hard-coded in `Outil.cs`:

  Data Source=LAPTOP-ODCPSS87;Initial Catalog=DB_EcoleLes4Colombes;Integrated Security=True;Trust Server Certificate=True

  Update this to point to your SQL Server instance (or use Windows authentication) before running.

- Entry point: `Program.Main` launches `Menu` form with empty user info; the UI handles navigation and opens other forms.

## Build & run (Windows)

1. Requirements

   - .NET 9.0 SDK installed
   - Visual Studio 2022/2023 (recommended) or `dotnet` CLI on Windows
   - A reachable SQL Server instance with the expected schema and data (see `Outil.cs` connection string)

2. From Visual Studio

   - Open `GestionEcoleLes4Colombes.sln` and run (Debug/Release as needed).

3. From command line (PowerShell)

```powershell
cd "c:\Learn Programming\gestion_ecole"
dotnet build -c Debug
# Run the app (GUI) from build output:
& "bin\Debug\net9.0-windows\GestionEcoleLes4Colombes.exe"
```

Note: the built exe will try to connect to the SQL Server specified in `Outil.cs` at startup when forms load data.

## Common tasks for contributors

- Local DB setup: there's no schema script in the repo. To run the app you must:

  - Create a database named `DB_EcoleLes4Colombes` (or change the connection string in `Outil.cs`).
  - Create expected tables and sample data. Many forms expect specific column names (e.g. `IDAnneeScolaire`, `NomAnneeScolaire`, `Matiere`, `Utilisateur` columns). Inspect forms to see SQL queries used.

- Changing the connection string:

  - Temporary: edit `Outil.cs` and replace the `connectionString` value.
  - Recommended: extract to a config file or environment variable (future improvement).

- UI changes:
  - WinForms Designers generate `.Designer.cs` partial classes. Open with Visual Studio Designer to safely edit controls.
  - Avoid manual edits to `.Designer.cs` unless necessary.

## Patterns & conventions discovered

- Forms contain both UI code and business/data logic; expect data queries inline in forms (e.g., `GestionMatieres.LoadMatieres` uses direct SQL strings).
- Data binding is often done by assigning `DataTable`/`DataSource` to controls.
- Custom controls under `Control/` are used to validate input at the UI level.

## Integration points & external dependencies

- SQL Server: primary dependency. `Outil.cs` uses `Microsoft.Data.SqlClient`.
- Charting: `WinForms.DataVisualization` and `System.Windows.Forms.DataVisualization.Charting` used in `Dashbord.cs`.

## Troubleshooting & tips

- If forms throw exceptions at load, likely causes:
  - DB connection failing (wrong Data Source or DB not present).
  - Missing tables/columns or unexpected null values returned by queries.
- To debug DB queries, add temporary logging in `Outil.cs` to print the executed SQL and exceptions.
- When editing UI, prefer Visual Studio designer to keep `.Designer.cs` consistent.

## Next steps (recommended)

- Move the connection string out of `Outil.cs` into `appsettings.json` or environment variables.
- Add SQL schema and seed scripts to the repo to make it runnable for new contributors.
- Extract data access into a separate data layer (repository/DAO) for testability and separation of concerns.

## License & author

Repository owner: Mahdi-hadj-amor

---

If you'd like, I can also create a `.github/copilot-instructions.md` tailored to AI agents with concrete patterns and examples from `Outil.cs`, `Menu.cs`, and the forms. Do you want me to proceed with that next?
