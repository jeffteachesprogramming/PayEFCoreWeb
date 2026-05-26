# PayEFCoreWeb — ASP.NET Core MVC Payroll Application

Converted from WinForms (PayEFCore03b) to ASP.NET Core MVC with EF Core.

## Prerequisites
- .NET 8 SDK
- SQL Server LocalDB (included with Visual Studio)

## Setup & Run

### 1. Restore NuGet packages
```bash
dotnet restore
```

### 2. Verify the connection string
Open `appsettings.json` and confirm the connection string matches your LocalDB instance:
```json
"Server=(localdb)\\MSSQLLocalDB;Database=PayrollDatabaseASP03b;..."
```

### 3. Run the application
```bash
dotnet run
```
The database and all tables are created automatically on first launch via
`db.Database.EnsureCreated()` in `Program.cs`.

### 4. Open in browser
Navigate to `https://localhost:5001` (or the port shown in the console).

---

## Optional: Use EF Migrations instead of EnsureCreated

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Project Structure

```
PayEFCoreWeb/
├── Controllers/
│   ├── HomeController.cs          # Replaces frmNewStartup
│   └── EmployeesController.cs     # Replaces frmEmployeeManager
├── Data/
│   ├── PayrollDbContext.cs         # Unchanged from WinForms version
│   └── PayrollDbContextFactory.cs  # For EF CLI tooling
├── Models/
│   ├── Employee.cs                 # Abstract base (unchanged)
│   ├── HourlyEmployee.cs           # (unchanged)
│   ├── PieceWorkerEmployee.cs      # (unchanged)
│   ├── CommissionEmployee.cs       # (unchanged)
│   └── SalariedEmployee.cs         # (unchanged)
├── Services/
│   └── EmployeeService.cs          # Unchanged — pure EF Core
├── Validation/
│   └── ValidationHelper.cs         # Replaces WinForms ValidationBoth.cs
├── ViewModels/
│   └── EmployeeViewModels.cs       # New — carries form data + Data Annotations
├── Views/
│   ├── Home/Index.cshtml           # Replaces frmNewStartup UI
│   ├── Employees/
│   │   ├── Index.cshtml            # Replaces DataGridView
│   │   ├── CreateHourly.cshtml
│   │   ├── CreatePieceWorker.cshtml
│   │   ├── CreateCommission.cshtml
│   │   ├── CreateSalaried.cshtml
│   │   ├── EditHourly.cshtml
│   │   ├── EditPieceWorker.cshtml
│   │   ├── EditCommission.cshtml
│   │   └── EditSalaried.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── appsettings.json                # Replaces App.config
├── Program.cs                      # Replaces PayrollProgram.cs + startup wiring
└── PayEFCoreWeb.csproj
```

## WinForms → ASP.NET Core Mapping

| WinForms | ASP.NET Core Equivalent |
|---|---|
| `App.config` connection string | `appsettings.json` |
| `PayrollProgram.cs` | `Program.cs` (DI + EnsureCreated) |
| `frmNewStartup` | `HomeController` + `Views/Home/Index.cshtml` |
| `frmEmployeeManager` grid | `EmployeesController.Index` + `Views/Employees/Index.cshtml` |
| `btnAdd` + `InputBox` loops | `Create` GET/POST actions + Create views |
| `btnUpdate` + `InputBox` loops | `Edit` GET/POST actions + Edit views |
| `btnDelete` + `MessageBox.Confirm` | `Delete` POST action + JS `confirm()` |
| `MessageBox.Show` validation | `ModelState` + `asp-validation-for` tag helpers |
| `ValidationBoth.cs` | `ValidationHelper.cs` + Data Annotations on ViewModels |
| `Microsoft.VisualBasic.Interaction` | Removed — no longer needed |
