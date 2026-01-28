# Implementation Plan: Dutch License Plate Formatting

**Branch**: `002-dutch-plate-formatting` | **Date**: 2025-01-28 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/002-dutch-plate-formatting/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

Implement proper Dutch license plate formatting for display while maintaining normalized storage. The system will accept flexible input (with/without dashes, any case), validate against official Dutch RDW patterns, store in normalized format (uppercase, no dashes), and display with correct dash placement based on pattern recognition. This ensures consistent, recognizable presentation of Dutch license plates across all UI components while maintaining data integrity for search and filtering operations.

## Technical Context

**Language/Version**: .NET 8 (C# 12)  
**Primary Framework**: Blazor Web App (Interactive Server, Global render mode)  
**Database**: SQLite with Entity Framework Core 8  
**Dependency Injection**: Extension methods (`RegisterInfrastructure`, `RegisterApplication`)  
**Testing**: xUnit with Moq for mocking  
**Project Architecture**: Clean Architecture (Domain, Application, Infrastructure, Presentation)  
**Performance Goals**: Pattern recognition and formatting <5ms per license plate, validation <10ms  
**Constraints**: Must support all 6 official Dutch RDW license plate patterns (XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX)  
**Scale/Scope**: Real-time formatting for up to 100 vehicles displayed simultaneously on list screens

**Existing Implementation**: 
- Vehicle entity already exists in Domain with LicensePlate property (currently stored as string)
- VehicleService already normalizes to uppercase and removes dashes for storage
- VehicleRepository has SearchByLicensePlateAsync for prefix matching
- No current validation against Dutch patterns
- No current formatting for display (stored format = display format)

**Key Technical Decisions**:
- **Pattern Recognition**: Use regex-based pattern matching for 6 Dutch formats
- **Formatting Strategy**: Value Object pattern for LicensePlate with Display/Storage properties
- **Validation Layer**: Application Services (VehicleService.CreateVehicleAsync)
- **Display Formatting**: Custom Blazor component or extension method for automatic formatting
- **Migration**: Existing data assumed valid; add validation for new/edited records only

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Based on Auto Onderhoud Blazor Constitution v1.0.0:

- [x] **Clean Architecture**: Feature design follows Domain → Application → Infrastructure → Presentation structure (LicensePlate value object in Domain, formatting service in Application, no infra changes, Blazor components in Presentation)
- [x] **Repository Pattern**: All data access goes through repository interfaces (no new data access needed, uses existing VehicleRepository)
- [x] **Entity Base Standard**: All new entities include `Guid Id`, `CreatedDate`, `ModifyDate`, `DeletedDate` (no new entities; LicensePlate is a value object, not an entity)
- [x] **Async-First**: All I/O operations use async/await with `Async` method suffix (no I/O operations for formatting; validation happens in existing async CreateVehicleAsync method)
- [x] **Thin UI Layer**: No business logic in Blazor components; only service interface calls (formatting logic in Application layer, components call services or use display helpers)
- [x] **Test Coverage**: Unit tests planned for all services and repositories (tests for DutchLicensePlateFormatter, pattern validation, normalization)
- [x] **English Codebase**: All code, class names, methods in English; XML docs in English (DutchLicensePlateFormatter, FormatForDisplay, NormalizeInput, etc.)
- [x] **XML Documentation**: Public services, interfaces, repositories documented (all public methods will have XML docs)
- [x] **Naming Conventions**: Interfaces prefixed with `I`, DTOs suffixed with `Dto`, async methods with `Async` (IDutchLicensePlateFormatter interface, no new async methods needed)
- [x] **Error Handling**: Centralized error display planned in Presentation layer (validation errors returned through service layer to UI)
- [x] **Nullability**: Enabled in all projects (existing project setting maintained)

**Complexity Violations**: None - all principles can be followed for this feature.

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
# Dutch License Plate Formatting - Modified Files & New Components

GarageOnderhoud.sln

GarageOnderhoud.Domain/
├── Entities/
│   └── Vehicle.cs                           # No changes to entity structure
└── ValueObjects/                            # NEW
    └── DutchLicensePlate.cs                # NEW - Value object with Display/Storage properties

GarageOnderhoud.Application/
├── DTOs/
│   ├── VehicleCreateDto.cs                 # Updated XML docs for flexible input
│   ├── VehicleDetailsDto.cs                # Updated to use formatted display value
│   └── VehicleSearchResultDto.cs           # Updated to use formatted display value
├── Interfaces/
│   ├── IVehicleService.cs                  # No interface changes
│   └── IDutchLicensePlateFormatter.cs      # NEW - Formatting service interface
├── Services/
│   ├── VehicleService.cs                   # Updated - Add Dutch pattern validation
│   └── DutchLicensePlateFormatter.cs       # NEW - Pattern recognition & formatting logic
└── Extensions/
    └── RegisterApplication.cs              # Updated - Register IDutchLicensePlateFormatter

GarageOnderhoud.Infrastructure/
├── Data/
│   └── AppDbContext.cs                     # No changes (LicensePlate remains string)
└── Repositories/
    └── VehicleRepository.cs                # No changes (search already works with normalized format)

GarageOnderhoud.Presentation/
├── Components/
│   ├── Pages/
│   │   ├── Vehicles.razor                  # Updated - Display formatted plates in list
│   │   ├── VehicleDetails.razor            # Updated - Display formatted plate in details
│   │   └── RegisterMaintenance.razor       # Updated - Display formatted plate in maintenance
│   ├── Shared/                             # NEW
│   │   └── LicensePlateDisplay.razor       # NEW - Reusable component for formatted display
│   └── _Imports.razor                      # Updated - Add using for formatter service

GarageOnderhoud.Tests/
├── Application.Tests/
│   └── Services/
│       ├── VehicleServiceTests.cs          # Updated - Add validation tests
│       └── DutchLicensePlateFormatterTests.cs  # NEW - Pattern recognition tests
└── Domain.Tests/                           # NEW
    └── ValueObjects/
        └── DutchLicensePlateTests.cs       # NEW - Value object tests
```

**Structure Decision**: 
- Introduce Value Object pattern (DutchLicensePlate) in Domain for encapsulation
- Create formatting service (DutchLicensePlateFormatter) in Application for business logic
- Update existing VehicleService for validation only
- Create reusable Blazor component (LicensePlateDisplay) for consistent UI presentation
- No database schema changes (LicensePlate column remains string)

## Complexity Tracking

**Post-Design Re-Evaluation** (2025-01-28): All Constitution principles successfully followed. No violations or complexity justifications needed.

**Design Decisions Summary**:
1. **Value Object Pattern**: Introduced `DutchLicensePlate` in Domain layer for encapsulation (follows Clean Architecture)
2. **Formatting Service**: Created `IDutchLicensePlateFormatter` in Application layer (business logic separation)
3. **Reusable UI Component**: Created `LicensePlateDisplay.razor` in Presentation layer (DRY principle)
4. **No Database Changes**: Existing `Vehicle.LicensePlate` property remains string (backward compatible)
5. **Singleton Lifetime**: Formatter registered as Singleton (stateless, thread-safe, performant)

All decisions align with constitution requirements for Clean Architecture, testability, and layer separation.
