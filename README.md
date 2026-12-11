# Kenya Transport SACCO Management System (KTSMS)

Academic prototype for the Edulink College C# / SQL Server assignment.

| | |
|---|---|
| Student name | _[Your Name]_ |
| Student number | _[Your Student Number]_ |
| Module | _[Module code and name]_ |

## 1. Purpose
KTSMS is a WPF desktop application that keeps a registry of transport SACCOs, the vehicles they operate (matatus and motorcycles) and their crew members (drivers, conductors and riders), and assigns crew to vehicles according to the rules in the brief. All data in the system is fictitious.

## 2. Prerequisites
- Windows 10/11
- Visual Studio 2026 with the **.NET desktop development** workload (or the .NET 10 SDK)
- SQL Server 2022 Express or SQL Server LocalDB, plus SQL Server Management Studio (SSMS)

## 3. Database setup
1. Open SSMS and connect to your server (for example `(localdb)\MSSQLLocalDB` or `.\SQLEXPRESS`).
2. Open and run `02_Database/01_CreateDatabase.sql`. It creates the database `KtsmsDb`, its tables, constraints and indexes.
3. Open and run `02_Database/02_SampleData.sql`. It loads 10 SACCOs, 50 vehicles and 50 crew members into the new, empty tables.

## 4. Connection string
The connection string is in `01_Solution/KTSMS.App/appsettings.json`:

```json
"KtsmsDb": "Server=(localdb)\MSSQLLocalDB;Database=KtsmsDb;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10"
```

Change the `Server=` value to match your SQL Server instance, for example `Server=.\SQLEXPRESS`. In JSON every backslash must be written twice.

## 5. Build and run
1. Open `01_Solution/KTSMS.sln` in Visual Studio.
2. Build the solution (**Ctrl+Shift+B**). NuGet restores `Microsoft.Data.SqlClient` automatically.
3. Run the app (**F5**).

If the database cannot be reached, the application shows a friendly message instead of crashing.

## 6. Folder structure
```
StudentNumber_Surname_KTSMS/
├── 01_Solution/            Visual Studio solution
│   └── KTSMS.App/
│       ├── Enums/          OperationalStatus, SaccoType, VehicleCategory, CrewRole
│       ├── Interfaces/     IDeactivatable, IValidatable, IStatusReporter, repository interfaces
│       ├── Exceptions/     BusinessRuleException, ValidationException, DataAccessException, DuplicateRecordException
│       ├── Helpers/        InputValidator, KenyanCounties, DisplayNames
│       ├── Models/         RegistryEntity → Sacco / Vehicle / CrewMember hierarchies
│       │   ├── Factories/  build the correct subclass from a database row
│       │   ├── Inputs/     raw form values passed to the services
│       │   └── Criteria/   search and filter criteria
│       ├── Data/           connection factory, SQL error translation, SqlServer*Repository classes
│       ├── Services/       business rules (SACCO, vehicle, crew/assignment, dashboard)
│       ├── ViewModels/     one view model per screen (data binding, INotifyPropertyChanged)
│       ├── Views/          MainWindow plus Dashboard, SACCO, Vehicle and Crew screens (XAML + short code-behind)
│       ├── App.xaml        styles and the composition root
│       └── appsettings.json
├── 02_Database/            01_CreateDatabase.sql, 02_SampleData.sql
├── 03_Documentation/       Technical report and testing report
└── 04_Screenshots/         Screenshots for the testing report
```

## 7. Assumptions
- Plate numbers are stored with one space between the letters and the digits (`KXA 101A`). Input is accepted with or without the space and in any case. Plate search ignores spaces.
- The SACCO type, a vehicle's category and a vehicle's SACCO cannot be changed after registration.
- A crew member's role can only be changed while they are unassigned, and only to a role their SACCO permits.
- Reactivating a vehicle or a crew member requires their SACCO to be Active. A reactivated crew member returns as Unassigned.
- Assignment checks run in this order: crew member active, vehicle active, role compatible with the vehicle category, crew member not already assigned, same SACCO, role not already filled. Role compatibility is checked before the SACCO, so that a Rider offered a Matatu is told about the role.
- The dashboard's "incomplete crew" figure counts Active vehicles only.
- In Edit mode, **Clear** discards unsaved changes and reloads the saved values.
- On a new record, date fields start blank so that the user must choose a date.

## 8. Known limitations
- Single user, with no login or roles (as stated in the brief's scope).
- No editing history or audit trail. Deactivated records are kept, but changes made to them are not logged.
- Lists are reloaded from the database after each action. This is fine for the sample size but has not been tested with large volumes.
