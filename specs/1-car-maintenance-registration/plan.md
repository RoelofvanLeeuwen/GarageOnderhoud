# Implementation Plan: Car Maintenance Registration

**Branch**: `1-car-maintenance-registration` | **Date**: 2026-01-25 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/1-car-maintenance-registration/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

Build a car maintenance registration system where users can search for vehicles by license plate with real-time autocomplete, view maintenance history for existing cars, and register new vehicles with owner information and maintenance records. The system follows Clean Architecture principles with Blazor Interactive Server for UI, SQLite for data persistence, and implements the repository pattern for all data access. Primary focus is on fast license plate search (<3 seconds), complete maintenance tracking, and user-friendly error handling with Dutch language messages.

## Technical Context

<!--
  ACTION REQUIRED: Replace the content in this section with the technical details
  for the specific feature. Default values below reflect the Auto Onderhoud Blazor
  constitution; adjust only if this feature deviates.
-->

**Language/Version**: .NET 8 (C# 12)  
**Primary Framework**: Blazor Web App (Interactive Server, Global render mode)  
**Database**: SQLite with Entity Framework Core 8  
**Dependency Injection**: Extension methods (`RegisterInfrastructure`, `RegisterApplication`)  
**Testing**: xUnit/NUnit/MSTest with Moq/NSubstitute for mocking  
**Project Architecture**: Clean Architecture (Domain, Application, Infrastructure, Presentation)  
**Performance Goals**: [Feature-specific, e.g., Page load <2s, Query response <500ms or N/A]  
**Constraints**: [Feature-specific, e.g., Offline support, Max 100MB database size or N/A]  
**Scale/Scope**: [Feature-specific, e.g., 10 concurrent users, 1000 maintenance records or N/A]

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Based on Auto Onderhoud Blazor Constitution v1.0.0:

- [x] **Clean Architecture**: Feature design follows Domain → Application → Infrastructure → Presentation structure
- [x] **Repository Pattern**: All data access goes through repository interfaces (no direct DbContext usage)
- [x] **Entity Base Standard**: All new entities include `Guid Id`, `CreatedDate`, `ModifyDate`, `DeletedDate`
- [x] **Async-First**: All I/O operations use async/await with `Async` method suffix
- [x] **Thin UI Layer**: No business logic in Blazor components; only service interface calls
- [x] **Test Coverage**: Unit tests planned for all services and repositories
- [x] **English Codebase**: All code, class names, methods in English; XML docs in English
- [x] **XML Documentation**: Public services, interfaces, repositories documented
- [x] **Naming Conventions**: Interfaces prefixed with `I`, DTOs suffixed with `Dto`, async methods with `Async`
- [x] **Error Handling**: Centralized error display planned in Presentation layer (ErrorBoundary)
- [x] **Nullability**: Enabled in all projects

**Complexity Violations**: None - All constitution principles apply and can be followed for this feature.

## Project Structure

### Documentation (this feature)

```text
specs/[###-feature]/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
# .NET 8 Blazor Clean Architecture - Auto Onderhoud
GarageOnderhoud.sln

GarageOnderhoud.Domain/
├── Entities/
│   ├── BaseEntity.cs               # Abstract base with Id, CreatedDate, ModifyDate, DeletedDate
│   ├── Vehicle.cs                  # LicensePlate (unique), Make, Model, Year, OwnerId (FK)
│   ├── Owner.cs                    # Name, City, PhoneNumber
│   └── MaintenanceRecord.cs        # VehicleId (FK), Headline, WorkDescription, MaterialsUsed
└── Interfaces/
    ├── IVehicleRepository.cs
    ├── IOwnerRepository.cs
    └── IMaintenanceRecordRepository.cs

GarageOnderhoud.Application/
├── DTOs/
│   ├── VehicleSearchResultDto.cs   # For autocomplete results
│   ├── VehicleDetailsDto.cs        # Full vehicle + owner info
│   ├── VehicleCreateDto.cs         # For new vehicle registration
│   ├── OwnerDto.cs                 # Owner information
│   ├── MaintenanceRecordDto.cs     # For display
│   └── MaintenanceRecordCreateDto.cs # For creation
├── Interfaces/
│   ├── IVehicleService.cs
│   └── IMaintenanceRecordService.cs
├── Services/
│   ├── VehicleService.cs           # Search, Create, GetDetails
│   └── MaintenanceRecordService.cs # Create, GetByVehicle
└── Extensions/
    └── RegisterApplication.cs       # DI registration for services

GarageOnderhoud.Infrastructure/
├── Data/
│   ├── AppDbContext.cs             # DbSets for Vehicle, Owner, MaintenanceRecord
│   │                               # Unique index on LicensePlate, soft delete query filter
│   └── Migrations/
│       └── [EF Core migrations]
├── Repositories/
│   ├── VehicleRepository.cs        # SearchByLicensePlateAsync, CreateAsync, GetByIdAsync
│   ├── OwnerRepository.cs          # CreateAsync, GetByIdAsync
│   └── MaintenanceRecordRepository.cs # CreateAsync, GetByVehicleIdAsync
└── Extensions/
    └── RegisterInfrastructure.cs   # DI registration for DbContext & repositories

GarageOnderhoud.Presentation/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   ├── Pages/
│   │   ├── Home.razor              # Landing page
│   │   ├── RegisterMaintenance.razor # Main feature page
│   │   └── Error.razor             # Error display page
│   ├── Shared/
│   │   └── ErrorBoundary.razor     # Centralized error handling
│   ├── App.razor
│   ├── Routes.razor
│   └── _Imports.razor
├── wwwroot/
│   └── css/
│       └── app.css                 # Custom styles for autocomplete
├── appsettings.json                # SQLite connection: "Data Source=garageonderhoud.db"
└── Program.cs                      # DI setup, EF Core initialization

GarageOnderhoud.Tests/
├── Application.Tests/
│   └── Services/
│       ├── VehicleServiceTests.cs
│       └── MaintenanceRecordServiceTests.cs
└── Infrastructure.Tests/
    └── Repositories/
        ├── VehicleRepositoryTests.cs
        └── MaintenanceRecordRepositoryTests.cs
```

**Structure Decision**: Clean Architecture with 4 core projects (Domain, Application, Infrastructure, Presentation) plus test project. This aligns with constitution requirement for layer separation and testability. BaseEntity abstract class provides common audit fields for all entities.

## Complexity Tracking

**No violations** - All constitution principles can be followed for this feature. No complexity justifications needed.

---

## Phase 0: Research & Technical Decisions ✅

**Status**: COMPLETE  
**Output**: [`research.md`](./research.md)

### Key Decisions Made

1. **Real-time Autocomplete**: Blazor `@oninput` + 300ms client-side debounce + LINQ `StartsWith` filtering
   - No external libraries needed
   - Efficient for MVP scale (~100 vehicles)

2. **Entity Relationships**: 
   - Vehicle 1:1 Owner (VehicleId FK in Owner)
   - Vehicle 1:N MaintenanceRecord (VehicleId FK in MaintenanceRecord)
   - All entities inherit from BaseEntity

3. **Error Handling**: Three-tier approach
   - Service layer throws English exceptions
   - Presentation layer translates to Dutch user messages
   - ILogger logs technical details

4. **Testing Strategy**: 
   - xUnit framework
   - Moq for service mocking
   - In-memory SQLite for repository tests
   - AAA pattern (Arrange-Act-Assert)

5. **DI Registration**: Extension methods with Scoped lifetime
   - `RegisterInfrastructure()` in Infrastructure layer
   - `RegisterApplication()` in Application layer

6. **License Plate Normalization**: Store uppercase with dashes, accept flexible input
   - No strict validation (future-proof)
   - Consistent search and display

**All NEEDS CLARIFICATION items resolved** - Ready for Phase 1.

---

## Phase 1: Design & Contracts ✅

**Status**: COMPLETE  
**Outputs**: 
- [`data-model.md`](./data-model.md)
- [`contracts/IVehicleService.md`](./contracts/IVehicleService.md)
- [`contracts/IMaintenanceRecordService.md`](./contracts/IMaintenanceRecordService.md)
- [`quickstart.md`](./quickstart.md)

### Data Model Summary

**Entities** (all inherit from BaseEntity):

1. **Vehicle**
   - LicensePlate (unique, indexed, max 20 chars)
   - Make, Model (max 100 chars each)
   - Year (int, range 1900-{CurrentYear+1})
   - Navigation: Owner (1:1), MaintenanceRecords (1:N)

2. **Owner**
   - VehicleId (FK, cascade delete)
   - Name (max 200 chars), City (max 100 chars), PhoneNumber (max 20 chars)

3. **MaintenanceRecord**
   - VehicleId (FK, cascade delete)
   - Headline (required, max 200 chars)
   - WorkDescription (optional, max 4000 chars)
   - MaterialsUsed (optional, max 2000 chars)

**All entities** include: `Guid Id`, `CreatedDate`, `ModifyDate`, `DeletedDate` (soft delete support)

### Service Contracts Summary

**IVehicleService**:
- `SearchByLicensePlateAsync()` - Autocomplete with 10 result limit
- `GetVehicleDetailsAsync()` - Full vehicle + owner + maintenance history
- `CreateVehicleAsync()` - Register new vehicle with owner
- `ExistsByLicensePlateAsync()` - Duplicate check

**IMaintenanceRecordService**:
- `CreateMaintenanceRecordAsync()` - Add maintenance to vehicle
- `GetMaintenanceRecordsByVehicleIdAsync()` - History retrieval
- `GetMaintenanceRecordByIdAsync()` - Single record lookup

**Custom Exceptions**:
- `VehicleNotFoundException`
- `DuplicateLicensePlateException`
- `MaintenanceRecordNotFoundException`

### API Design Patterns

- **DTOs**: Separate Create/Response DTOs (e.g., VehicleCreateDto, VehicleDetailsDto)
- **Validation**: Service layer validates, throws English exceptions
- **Translation**: Presentation layer maps exceptions to Dutch messages
- **Async**: All methods return `Task<T>` with `Async` suffix
- **Performance SLAs**: 
  - Search < 100ms
  - Details < 500ms
  - Create < 200ms

### Quickstart Guide

Provides step-by-step implementation:
- Phase 1: Project setup (30 min)
- Phase 2: Domain layer (45 min)
- Phase 3: Infrastructure layer (60 min)
- Phase 4: Application layer (90 min)
- Phase 5: Presentation layer (120 min)
- Phase 6: Testing (60 min)

**Total estimated effort**: ~6.5 hours for complete implementation

---

## Phase 2: Task Generation (NOT INCLUDED IN /speckit.plan)

**Status**: PENDING  
**Command**: Run `/speckit.tasks` separately to generate `tasks.md`

The `/speckit.plan` command ends after Phase 1 design. To proceed with implementation:

```powershell
# Next step: Generate actionable tasks
/speckit.tasks
```

This will create dependency-ordered tasks in `tasks.md` for implementation.

---

## Constitution Re-Check (Post-Design)

✅ **All requirements still met** after Phase 1 design:

- [x] Clean Architecture: 4-layer structure documented
- [x] Repository Pattern: All data access through repositories
- [x] Entity Base Standard: BaseEntity with all required fields
- [x] Async-First: All service/repo methods async
- [x] Thin UI Layer: Blazor components only call service interfaces
- [x] Test Coverage: Unit tests planned for services & repos
- [x] English Codebase: Code in English, UI messages in Dutch
- [x] XML Documentation: Contracts include full documentation
- [x] Naming Conventions: I-prefix, Dto-suffix, Async-suffix
- [x] Error Handling: Centralized with ErrorBoundary
- [x] Nullability: Enabled in all projects

**No new violations introduced during design phase.**

---

## Summary

### Artifacts Created

| Artifact | Status | Description |
|----------|--------|-------------|
| **plan.md** | ✅ Complete | This file - overall implementation plan |
| **research.md** | ✅ Complete | Technical decisions and patterns |
| **data-model.md** | ✅ Complete | Entity schemas and relationships |
| **contracts/IVehicleService.md** | ✅ Complete | Vehicle service API contract |
| **contracts/IMaintenanceRecordService.md** | ✅ Complete | Maintenance service API contract |
| **quickstart.md** | ✅ Complete | Step-by-step implementation guide |
| **tasks.md** | ⏳ Pending | Run `/speckit.tasks` to generate |

### Next Actions

1. ✅ Planning complete - all design artifacts generated
2. ⏳ **Run `/speckit.tasks`** to create implementation tasks
3. ⏳ Execute tasks in dependency order
4. ⏳ Commit implementation to branch `1-car-maintenance-registration`
5. ⏳ Create pull request for review

### Branch Information

- **Branch**: `1-car-maintenance-registration`
- **Spec Location**: `/specs/1-car-maintenance-registration/spec.md`
- **Plan Location**: `/specs/1-car-maintenance-registration/plan.md`
- **Contracts**: `/specs/1-car-maintenance-registration/contracts/`

---

**Planning Command Completed Successfully** ✅

All Phase 0 (Research) and Phase 1 (Design) deliverables generated. Ready for task generation and implementation.
