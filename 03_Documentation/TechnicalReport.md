# KTSMS Technical Report (DRAFT)

> Draft. Rewrite it in your own words, add your diagrams and screenshots, then export it to PDF.

**Student:** _[Name]_  **Student number:** _[Number]_  **Date:** _[Date]_

## Declaration
_I declare that this work is my own, except where acknowledged (see Section 8)._ Signature: ________

## 1. Introduction
KTSMS keeps a registry of SACCOs, vehicles and crew, and assigns crew to vehicles according to the business rules in the brief. It is built with C# WPF (.NET 10) and SQL Server, using ADO.NET with parameterised queries.

## 2. Architecture
```
Views (XAML)  →  ViewModels  →  Services (business rules)  →  I*Repository  →  SqlServer*Repository  →  SQL Server
```
- **Views** are XAML whose controls are bound to a **view model** (`SaccoViewModel`, `VehicleViewModel`, `CrewViewModel`, `DashboardViewModel`). The code-behind only sets the `DataContext` and has one-line click handlers that call the view model, following the pattern taught in class (`StudentWindow` / `StudentViewModel`).
- **View models** inherit `ViewModelBase` (`INotifyPropertyChanged`). They hold the form values, lists and button states, call the services, and run every action through `ViewHelper.TryRun`, which shows a friendly message for each type of exception.
- **Services** enforce the SAC-, VEH-, CRW- and AS- rules and decide what may be saved.
- **Repositories** hold all SQL. They use parameters only, so there is no string concatenation of user input. `SqlErrorTranslator` turns `SqlException` codes into friendly messages: 2627/2601 for duplicates, 547 for constraint violations, and connection failures.
- `App.xaml.cs` is the composition root. It creates the repositories and services and passes them to the screens, which create their view models.

## 3. Database design
```mermaid
erDiagram
    Saccos ||--o{ Vehicles : operates
    Saccos ||--o{ CrewMembers : employs
    Vehicles |o--o{ CrewMembers : "assigned to"
    Saccos { int SaccoId PK
             nvarchar SaccoName
             nvarchar RegistrationNumber UK
             nvarchar SaccoType
             nvarchar County
             nvarchar PhysicalAddress
             nvarchar TelephoneNumber
             date RegistrationDate
             nvarchar OperationalStatus }
    Vehicles { int VehicleId PK
               int SaccoId FK
               nvarchar RegistrationNumber UK
               nvarchar VehicleCategory
               nvarchar Make
               nvarchar Model
               int YearOfManufacture
               int SeatingCapacity "NULL for motorcycles"
               nvarchar OperationalStatus }
    CrewMembers { int CrewId PK
                  int SaccoId FK
                  int VehicleId FK "NULL = unassigned"
                  nvarchar FullName
                  nvarchar NationalIdNumber UK
                  nvarchar TelephoneNumber
                  nvarchar CrewRole
                  date EmploymentDate
                  nvarchar OperationalStatus }
```
**Integrity in the database (a second line of defence behind the services):**
- Named PK, UQ, FK (NO ACTION) and CHECK constraints: status values, type and category values, dates not in the future, matatu seats 14–60 and NULL for motorcycles, national ID of 7–8 digits.
- The filtered unique index `UX_CrewMembers_ActiveRolePerVehicle` allows at most one active crew member per role per vehicle.

**Soft deletion.** Records are never deleted. They are set to `Inactive`. This keeps the history of crew and vehicles, avoids breaking foreign keys, and allows a record to be reactivated. Deactivation is blocked where it would leave dependants orphaned (SAC-08, VEH deactivation with crew assigned). Deactivating a crew member clears their assignment (CRW-08).

## 4. Object-oriented design
```mermaid
classDiagram
    class IDeactivatable { <<interface>> Deactivate() Reactivate() }
    class IValidatable { <<interface>> Validate() }
    class RegistryEntity { <<abstract>> Status; IsActive; DisplayName*; Validate()*; EnsureValid() }
    IDeactivatable <|.. RegistryEntity
    IValidatable <|.. RegistryEntity
    RegistryEntity <|-- Sacco
    RegistryEntity <|-- Vehicle
    RegistryEntity <|-- CrewMember
    Sacco <|-- MatatuSacco
    Sacco <|-- BodaBodaSacco
    Vehicle <|-- Matatu
    Vehicle <|-- Motorcycle
    CrewMember <|-- Driver
    CrewMember <|-- Conductor
    CrewMember <|-- Rider
    Sacco "1" o-- "*" Vehicle
    Vehicle "1" o-- "0..*" CrewMember
```
| Principle | Evidence |
|---|---|
| Encapsulation | Private setters that normalise input (for example `Vehicle.RegistrationNumber`). `_assignedCrew` is exposed only as `IReadOnlyDictionary`. Status changes only through `Deactivate`/`Reactivate`. |
| Inheritance | The three hierarchies above share `RegistryEntity` (status handling and the validation template). |
| Polymorphism | `Sacco.IsVehicleCategoryPermitted`, `Vehicle.GetRequiredCrewRoles` / `IsPlateFormatValid`, `CrewMember.CanBeAssignedTo`, and the `Deactivate` override in `CrewMember`. |
| Abstraction | Abstract base classes (including `ViewModelBase`), plus repository interfaces that let the services work without knowing SQL. |
| Factories | `SaccoFactory`, `VehicleFactory` and `CrewMemberFactory` create the correct subclass from a database row. |
| Exceptions | Custom hierarchy: `BusinessRuleException` → `ValidationException` (lists all errors at once), plus `DataAccessException` and `DuplicateRecordException`. |

## 5. Key process: assigning a crew member
1. The user selects a crew member in the grid and a vehicle from the list of all Active vehicles (CRW-09).
2. `CrewService.Assign` reloads both records from the database (never trusting the screen), then checks AS-1 to AS-6 in order and stops at the first failure with a specific message.
3. The repository saves `VehicleId`. The filtered unique index guards against a race between two saves.
4. The vehicle is reloaded and its crew status (Complete or Incomplete, with the missing roles) is shown.

## 6. Validation and error handling
Each field is validated in the model's `Validate()` method. The service adds selection checks and database checks (uniqueness, active SACCO). All errors are reported together in one message. Unexpected exceptions are caught by the global `DispatcherUnhandledException` handler.

## 7. Testing summary
_Summarise your results from TestingReport.md here: how many test cases passed, and any defects found and fixed._

## 8. Acknowledgement of AI assistance (required by brief §4.5)
_State honestly which parts were generated or assisted by an AI tool (name the tool), how you reviewed and changed them, and confirm you can explain all of the code._

## 9. Reflection and future improvements
_Your own reflection. Ideas: user login and roles, an audit trail, reports and exports, paging for large lists._
