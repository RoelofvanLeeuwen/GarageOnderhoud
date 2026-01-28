# Tasks: Car Maintenance Registration

**Feature**: Car Maintenance Registration  
**Branch**: `1-car-maintenance-registration`  
**Input**: Design documents from `/specs/1-car-maintenance-registration/`

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `- [ ] [ID] [P?] [Story?] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure that enables all user stories

- [X] T001 Create Visual Studio solution GarageOnderhoud.sln with 5 projects (Domain, Application, Infrastructure, Presentation, Tests)
- [X] T002 Configure .NET 8 Blazor Web App template (Interactive Server, Global render mode) in GarageOnderhoud.Presentation project
- [X] T003 [P] Add Microsoft.EntityFrameworkCore.Sqlite and Microsoft.EntityFrameworkCore.Design packages to GarageOnderhoud.Infrastructure project
- [X] T004 [P] Add Microsoft.EntityFrameworkCore.Tools package to GarageOnderhoud.Presentation project
- [X] T005 [P] Add xUnit and Moq packages to GarageOnderhoud.Tests project
- [X] T006 [P] Add Microsoft.EntityFrameworkCore.Sqlite package to GarageOnderhoud.Tests for in-memory testing
- [X] T007 [P] Enable nullability in all 5 projects (`<Nullable>enable</Nullable>` in .csproj files)
- [X] T008 Set up project references: Application → Domain; Infrastructure → Domain + Application; Presentation → Application + Infrastructure; Tests → all projects

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [X] T009 [P] Create BaseEntity abstract class in GarageOnderhoud.Domain/Entities/BaseEntity.cs with Guid Id, DateTime CreatedDate, DateTime? ModifyDate, DateTime? DeletedDate
- [X] T010 [P] Create AppDbContext in GarageOnderhoud.Infrastructure/Data/AppDbContext.cs with DbSet properties and OnModelCreating configuration
- [X] T011 [P] Implement SaveChangesAsync override in AppDbContext to auto-set CreatedDate, ModifyDate, and Guid Id
- [X] T012 [P] Add SQLite connection string "Data Source=garageonderhoud.db" to GarageOnderhoud.Presentation/appsettings.json
- [X] T013 [P] Create RegisterInfrastructure extension method in GarageOnderhoud.Infrastructure/Extensions/RegisterInfrastructure.cs
- [X] T014 [P] Create RegisterApplication extension method in GarageOnderhoud.Application/Extensions/RegisterApplication.cs
- [X] T015 Configure dependency injection in GarageOnderhoud.Presentation/Program.cs (call RegisterInfrastructure and RegisterApplication)
- [X] T016 [P] Add database initialization code to Program.cs using EnsureCreated() for development
- [X] T017 [P] Create Blazor Layout structure: GarageOnderhoud.Presentation/Components/Layout/MainLayout.razor
- [X] T018 [P] Create navigation menu in GarageOnderhoud.Presentation/Components/Layout/NavMenu.razor
- [X] T019 [P] Configure Routes.razor, App.razor, and _Imports.razor in GarageOnderhoud.Presentation/Components/
- [X] T020 [P] Create ErrorBoundary component in GarageOnderhoud.Presentation/Components/Shared/ErrorBoundary.razor for centralized error handling
- [X] T021 [P] Configure logging (ILogger) in GarageOnderhoud.Presentation/Program.cs
- [X] T022 [P] Create Home.razor page in GarageOnderhoud.Presentation/Components/Pages/ as landing page

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 3 - License Plate Autocomplete (Priority: P1) 🎯

**Goal**: Implement real-time license plate search with autocomplete suggestions as users type

**Independent Test**: Add a few vehicles to database, type partial license plate in search field, verify suggestions appear within 300ms

**Why this priority**: Core UX feature enabling fast vehicle lookup - foundational for both US1 and US2

### Domain Layer for US3

- [X] T023 [P] [US3] Create Vehicle entity in GarageOnderhoud.Domain/Entities/Vehicle.cs with LicensePlate, Make, Model, Year properties (inherits BaseEntity)
- [X] T024 [P] [US3] Create IVehicleRepository interface in GarageOnderhoud.Domain/Interfaces/IVehicleRepository.cs with SearchByLicensePlateAsync method

### Infrastructure Layer for US3

- [X] T025 [US3] Implement VehicleRepository in GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs with SearchByLicensePlateAsync (LINQ StartsWith, Take 10, OrderBy)
- [X] T026 [US3] Configure Vehicle entity in AppDbContext.OnModelCreating: unique index on LicensePlate, max lengths, soft delete filter, add to DbSet
- [X] T027 [US3] Register IVehicleRepository → VehicleRepository as Scoped in RegisterInfrastructure extension method

### Application Layer for US3

- [X] T028 [P] [US3] Create VehicleSearchResultDto in GarageOnderhoud.Application/DTOs/VehicleSearchResultDto.cs with Id, LicensePlate, Make, Model
- [X] T029 [P] [US3] Create IVehicleService interface in GarageOnderhoud.Application/Interfaces/IVehicleService.cs with SearchByLicensePlateAsync method
- [X] T030 [US3] Implement VehicleService.SearchByLicensePlateAsync in GarageOnderhoud.Application/Services/VehicleService.cs with normalization to uppercase
- [X] T031 [US3] Register IVehicleService → VehicleService as Scoped in RegisterApplication extension method
- [X] T032 [US3] Add XML documentation (English) to IVehicleService and VehicleService public methods

### Presentation Layer for US3

- [X] T033 [US3] Create RegisterMaintenance.razor page in GarageOnderhoud.Presentation/Components/Pages/ with license plate search input field
- [X] T034 [US3] Implement @oninput event handler with 300ms debounce using System.Threading.Timer in RegisterMaintenance.razor
- [X] T035 [US3] Add autocomplete dropdown display showing VehicleSearchResultDto results below search field
- [X] T036 [US3] Implement click handler for autocomplete selection to populate selected vehicle
- [X] T037 [US3] Add "Geen resultaten gevonden" message when search returns empty results
- [X] T038 [US3] Add navigation link for "Onderhoud Registreren" to NavMenu.razor
- [X] T039 [US3] Add custom CSS for autocomplete styling in GarageOnderhoud.Presentation/wwwroot/css/app.css

### Testing for US3

- [X] T040 [P] [US3] Write unit test for VehicleRepository.SearchByLicensePlateAsync in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/VehicleRepositoryTests.cs (in-memory SQLite)
- [X] T041 [P] [US3] Write unit test for VehicleService.SearchByLicensePlateAsync in GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs (mock repository)
- [X] T042 [P] [US3] Write unit test for license plate normalization (uppercase conversion) in VehicleServiceTests.cs

**Checkpoint**: At this point, autocomplete search should work independently - can search and select vehicles (even if no vehicles exist yet)

---

## Phase 4: User Story 1 - Register Maintenance for Existing Car (Priority: P1) 🎯 MVP

**Goal**: Allow users to add maintenance records to vehicles that already exist in the system

**Independent Test**: Search for existing vehicle, view maintenance history, add new record, verify success message and updated history

**Why this priority**: Most common use case - provides immediate value for daily operations

### Domain Layer for US1

- [X] T043 [P] [US1] Create Owner entity in GarageOnderhoud.Domain/Entities/Owner.cs with VehicleId (FK), Name, City, PhoneNumber (inherits BaseEntity)
- [X] T044 [P] [US1] Create MaintenanceRecord entity in GarageOnderhoud.Domain/Entities/MaintenanceRecord.cs with VehicleId (FK), Headline, WorkDescription, MaterialsUsed (inherits BaseEntity)
- [X] T045 [P] [US1] Add navigation properties to Vehicle: Owner (nullable), MaintenanceRecords (ICollection)
- [X] T046 [P] [US1] Create IMaintenanceRecordRepository interface in GarageOnderhoud.Domain/Interfaces/IMaintenanceRecordRepository.cs with CreateAsync, GetByVehicleIdAsync, GetByIdAsync

### Infrastructure Layer for US1

- [X] T047 [P] [US1] Configure Owner entity in AppDbContext.OnModelCreating: foreign key to Vehicle with cascade delete, max lengths, soft delete filter, add to DbSet
- [X] T048 [P] [US1] Configure MaintenanceRecord entity in AppDbContext.OnModelCreating: foreign key to Vehicle with cascade delete, max lengths, soft delete filter, add to DbSet
- [X] T049 [US1] Implement MaintenanceRecordRepository in GarageOnderhoud.Infrastructure/Repositories/MaintenanceRecordRepository.cs with all interface methods
- [X] T050 [US1] Add GetByIdAsync method to VehicleRepository with Include for Owner and MaintenanceRecords (ordered by CreatedDate desc)
- [X] T051 [US1] Register IMaintenanceRecordRepository → MaintenanceRecordRepository as Scoped in RegisterInfrastructure extension method
- [X] T052 [US1] Create and apply EF Core migration for Vehicle, Owner, MaintenanceRecord entities

### Application Layer for US1

- [X] T053 [P] [US1] Create MaintenanceRecordDto in GarageOnderhoud.Application/DTOs/MaintenanceRecordDto.cs with Id, VehicleId, Headline, WorkDescription, MaterialsUsed, PerformedDate
- [X] T054 [P] [US1] Create MaintenanceRecordCreateDto in GarageOnderhoud.Application/DTOs/MaintenanceRecordCreateDto.cs with VehicleId, Headline, WorkDescription, MaterialsUsed
- [X] T055 [P] [US1] Create MaintenanceRecordSummaryDto in GarageOnderhoud.Application/DTOs/MaintenanceRecordSummaryDto.cs with Id, Headline, PerformedDate
- [X] T056 [P] [US1] Create OwnerDto in GarageOnderhoud.Application/DTOs/OwnerDto.cs with Id, Name, City, PhoneNumber
- [X] T057 [P] [US1] Create VehicleDetailsDto in GarageOnderhoud.Application/DTOs/VehicleDetailsDto.cs with Id, LicensePlate, Make, Model, Year, Owner, MaintenanceHistory
- [X] T058 [P] [US1] Create VehicleNotFoundException in GarageOnderhoud.Application/Exceptions/VehicleNotFoundException.cs with VehicleId property
- [X] T059 [P] [US1] Create MaintenanceRecordNotFoundException in GarageOnderhoud.Application/Exceptions/MaintenanceRecordNotFoundException.cs
- [X] T060 [P] [US1] Create IMaintenanceRecordService interface in GarageOnderhoud.Application/Interfaces/IMaintenanceRecordService.cs with CreateAsync, GetByVehicleIdAsync, GetByIdAsync
- [X] T061 [US1] Add GetVehicleDetailsAsync method to IVehicleService interface
- [X] T062 [US1] Implement VehicleService.GetVehicleDetailsAsync in GarageOnderhoud.Application/Services/VehicleService.cs (map entity to VehicleDetailsDto, throw VehicleNotFoundException if not found)
- [X] T063 [US1] Implement MaintenanceRecordService.CreateAsync in GarageOnderhoud.Application/Services/MaintenanceRecordService.cs (validate VehicleId exists, create record, return DTO)
- [X] T064 [US1] Implement MaintenanceRecordService.GetByVehicleIdAsync in GarageOnderhoud.Application/Services/MaintenanceRecordService.cs (validate VehicleId, return DTOs ordered by date desc)
- [X] T065 [US1] Implement MaintenanceRecordService.GetByIdAsync in GarageOnderhoud.Application/Services/MaintenanceRecordService.cs
- [X] T066 [US1] Register IMaintenanceRecordService → MaintenanceRecordService as Scoped in RegisterApplication extension method
- [X] T067 [US1] Add XML documentation (English) to IMaintenanceRecordService and MaintenanceRecordService public methods

### Presentation Layer for US1

- [X] T068 [US1] Add IVehicleService and IMaintenanceRecordService injection to RegisterMaintenance.razor
- [X] T069 [US1] Implement vehicle details display section in RegisterMaintenance.razor showing vehicle info and owner when vehicle selected
- [X] T070 [US1] Implement maintenance history display showing MaintenanceRecordSummaryDto list (headlines with dates) in RegisterMaintenance.razor
- [X] T071 [US1] Create maintenance entry form in RegisterMaintenance.razor with fields: Headline (required), WorkDescription (optional), MaterialsUsed (optional)
- [X] T072 [US1] Implement form validation for Headline field (required, max 200 chars) in RegisterMaintenance.razor
- [X] T073 [US1] Implement HandleSubmit method to call MaintenanceRecordService.CreateAsync in RegisterMaintenance.razor
- [X] T074 [US1] Add success message display "Onderhoud succesvol geregistreerd" after successful save in RegisterMaintenance.razor
- [X] T075 [US1] Implement error handling with Dutch message translation for VehicleNotFoundException, MaintenanceRecordNotFoundException in RegisterMaintenance.razor
- [X] T076 [US1] Add generic error message "Kon niet opslaan, probeer opnieuw" for unexpected exceptions in RegisterMaintenance.razor
- [X] T077 [US1] Add ILogger logging for all service calls and exceptions in RegisterMaintenance.razor

### Testing for US1

- [X] T078 [P] [US1] Write unit test for MaintenanceRecordRepository.CreateAsync in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/MaintenanceRecordRepositoryTests.cs
- [X] T079 [P] [US1] Write unit test for MaintenanceRecordRepository.GetByVehicleIdAsync verifying ordered by CreatedDate desc in MaintenanceRecordRepositoryTests.cs
- [X] T080 [P] [US1] Write unit test for VehicleService.GetVehicleDetailsAsync in GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs
- [X] T081 [P] [US1] Write unit test for VehicleService.GetVehicleDetailsAsync throwing VehicleNotFoundException when vehicle not found in VehicleServiceTests.cs
- [X] T082 [P] [US1] Write unit test for MaintenanceRecordService.CreateAsync in GarageOnderhoud.Tests/Application.Tests/Services/MaintenanceRecordServiceTests.cs
- [X] T083 [P] [US1] Write unit test for MaintenanceRecordService.CreateAsync throwing VehicleNotFoundException when VehicleId invalid in MaintenanceRecordServiceTests.cs
- [X] T084 [P] [US1] Write unit test for MaintenanceRecordService.GetByVehicleIdAsync in MaintenanceRecordServiceTests.cs

**Checkpoint**: At this point, User Story 1 should be fully functional - can search vehicle, view history, add maintenance, see success message

---

## Phase 5: User Story 2 - Register Maintenance for New Car (Priority: P2)

**Goal**: Allow users to register completely new vehicles with owner information and first maintenance record

**Independent Test**: Search for non-existent license plate, fill in vehicle + owner details, add first maintenance, verify vehicle is now searchable

**Why this priority**: Essential for growth and new customers, but less frequent than US1

### Domain Layer for US2

- [X] T085 [P] [US2] Add ExistsByLicensePlateAsync method to IVehicleRepository interface
- [X] T086 [P] [US2] Add CreateAsync method to IVehicleRepository interface
- [X] T087 [P] [US2] Create IOwnerRepository interface in GarageOnderhoud.Domain/Interfaces/IOwnerRepository.cs with CreateAsync, GetByIdAsync

### Infrastructure Layer for US2

- [X] T088 [US2] Implement VehicleRepository.ExistsByLicensePlateAsync in GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs (normalize to uppercase, use AnyAsync)
- [X] T089 [US2] Implement VehicleRepository.CreateAsync in GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs
- [X] T090 [US2] Implement OwnerRepository in GarageOnderhoud.Infrastructure/Repositories/OwnerRepository.cs with CreateAsync and GetByIdAsync methods
- [X] T091 [US2] Register IOwnerRepository → OwnerRepository as Scoped in RegisterInfrastructure extension method

### Application Layer for US2

- [X] T092 [P] [US2] Create VehicleCreateDto in GarageOnderhoud.Application/DTOs/VehicleCreateDto.cs with LicensePlate, Make, Model, Year, OwnerName, OwnerCity, OwnerPhoneNumber
- [X] T093 [P] [US2] Create DuplicateLicensePlateException in GarageOnderhoud.Application/Exceptions/DuplicateLicensePlateException.cs with LicensePlate property
- [X] T094 [US2] Add ExistsByLicensePlateAsync method to IVehicleService interface
- [X] T095 [US2] Add CreateVehicleAsync method to IVehicleService interface
- [X] T096 [US2] Implement VehicleService.ExistsByLicensePlateAsync in GarageOnderhoud.Application/Services/VehicleService.cs (normalize input, call repository)
- [X] T097 [US2] Implement VehicleService.CreateVehicleAsync in GarageOnderhoud.Application/Services/VehicleService.cs with license plate normalization (uppercase with dashes)
- [X] T098 [US2] Add duplicate check in CreateVehicleAsync throwing DuplicateLicensePlateException if exists
- [X] T099 [US2] Implement vehicle and owner creation in single transaction in CreateVehicleAsync (Vehicle + Owner entities)
- [X] T100 [US2] Add validation in CreateVehicleAsync: Year range 1900 to CurrentYear+1, required fields, max lengths
- [X] T100a [US2] Add E.164 phone number validation in CreateVehicleAsync using regex `^\+[1-9]\d{1,14}$`. Error message: "Telefoonnummer moet E.164 formaat hebben (bijv. +31612345678)"
- [X] T101 [US2] Update XML documentation for new VehicleService methods

### Presentation Layer for US2

- [X] T102 [US2] Add vehicle registration form to RegisterMaintenance.razor displayed when no vehicle selected or search returns no results
- [X] T103 [US2] Create form fields in RegisterMaintenance.razor: LicensePlate, Make, Model, Year, OwnerName, OwnerCity, OwnerPhoneNumber (all required)
- [X] T104 [US2] Implement form validation in RegisterMaintenance.razor for all required fields and Year range
- [X] T105 [US2] Implement HandleCreateVehicle method in RegisterMaintenance.razor calling VehicleService.CreateVehicleAsync
- [X] T106 [US2] Add error handling for DuplicateLicensePlateException with Dutch message "Kenteken {plate} bestaat al in het systeem"
- [X] T107 [US2] Add success message after vehicle creation, then transition to maintenance entry form
- [X] T108 [US2] Implement combined workflow: create vehicle → auto-select → add first maintenance → success message

### Testing for US2

- [X] T109 [P] [US2] Write unit test for VehicleRepository.ExistsByLicensePlateAsync in VehicleRepositoryTests.cs
- [X] T110 [P] [US2] Write unit test for VehicleRepository.CreateAsync in VehicleRepositoryTests.cs
- [X] T111 [P] [US2] Write unit test for OwnerRepository.CreateAsync in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/OwnerRepositoryTests.cs
- [X] T112 [P] [US2] Write unit test for VehicleService.CreateVehicleAsync in VehicleServiceTests.cs
- [X] T113 [P] [US2] Write unit test for VehicleService.CreateVehicleAsync throwing DuplicateLicensePlateException in VehicleServiceTests.cs
- [X] T114 [P] [US2] Write unit test for license plate normalization in CreateVehicleAsync (e.g., "ab123cd" → "AB-123-CD") in VehicleServiceTests.cs
- [X] T115 [P] [US2] Write unit test for year validation (1900 to CurrentYear+1) in VehicleServiceTests.cs

**Checkpoint**: At this point, User Stories 1 AND 2 should both work - can register new vehicles OR add maintenance to existing ones

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories and final quality checks

- [X] T116 [P] Add seed data to AppDbContext for development testing (2-3 sample vehicles with owner and maintenance history)
- [X] T117 [P] Review and optimize database indexes in AppDbContext (ensure unique index on LicensePlate, index on VehicleId in MaintenanceRecords)
- [X] T118 [P] Add comprehensive input validation messages in Dutch across all forms in RegisterMaintenance.razor
- [X] T119 [P] Implement form reset after successful save in RegisterMaintenance.razor
- [X] T120 [P] Add loading indicators during async operations in RegisterMaintenance.razor
- [X] T121 Code cleanup: verify no business logic in Blazor components (only service calls)
- [X] T122 Verify all async methods have Async suffix across all layers
- [X] T123 Verify all XML documentation is in English across all services and repositories
- [X] T124 Review exception handling: all custom exceptions have English messages, UI translates to Dutch
- [X] T125 Performance testing: verify autocomplete responds within 300ms, maintenance save within 200ms
- [X] T126 Security review: verify input validation prevents SQL injection, XSS, oversized inputs
- [X] T127 [P] Update README.md with setup instructions and feature description
- [X] T128 Final build validation: ensure all projects build without warnings on Release configuration
- [X] T129 Run all unit tests and verify 100% pass rate
- [X] T130 Manual end-to-end testing: complete all acceptance scenarios from spec.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 (Setup)**: No dependencies - can start immediately
- **Phase 2 (Foundational)**: Depends on Phase 1 completion - BLOCKS all user stories
- **Phase 3 (US3 - Autocomplete)**: Depends on Phase 2 completion - foundational for US1 and US2
- **Phase 4 (US1 - Existing Car)**: Depends on Phase 2 + Phase 3 completion (needs autocomplete)
- **Phase 5 (US2 - New Car)**: Depends on Phase 2 + Phase 3 completion (needs autocomplete)
  - Can run in parallel with US1 if different team members
- **Phase 6 (Polish)**: Depends on all desired user stories being complete

### User Story Dependencies

- **US3 (Autocomplete)**: Independent - only depends on Foundational phase
- **US1 (Existing Car)**: Depends on US3 (needs autocomplete to find vehicles)
- **US2 (New Car)**: Depends on US3 (uses autocomplete for duplicate detection)
- **US1 and US2**: Can be implemented in parallel after US3 is complete

### Within Each User Story

**Critical Path per Story**:
1. Domain entities before repository interfaces
2. Repository interfaces before repository implementations  
3. Service interfaces before service implementations
4. Services before Blazor pages
5. Tests can be written in parallel with implementation (TDD: write tests first, watch fail, then implement)

### Parallel Opportunities

**Phase 1 Setup**: All [P] tasks can run in parallel
- T003, T004, T005, T006, T007 (NuGet packages and nullability)

**Phase 2 Foundational**: Most [P] tasks can run in parallel
- T009, T010, T011, T012, T013, T014 (initial infrastructure)
- T017, T018, T019, T020, T021, T022 (Blazor structure)

**Phase 3 (US3)**: Parallel opportunities
- T023, T024 (Domain interfaces)
- T028, T029 (DTOs and service interface)
- T040, T041, T042 (All tests)

**Phase 4 (US1)**: Parallel opportunities
- T043, T044, T045, T046 (Domain entities and interfaces)
- T047, T048 (Entity configurations)
- T053-T060 (All DTOs and exceptions)
- T078-T084 (All tests)

**Phase 5 (US2)**: Parallel opportunities
- T085, T086, T087 (Repository interfaces)
- T092, T093 (DTOs and exceptions)
- T109-T115 (All tests)

**Phase 6 (Polish)**: Many [P] tasks can run in parallel
- T116, T117, T118, T119, T120, T127 (independent improvements)

**Cross-Story Parallelization**:
- Once US3 (Autocomplete) is complete, US1 and US2 can be implemented by different developers in parallel

---

## Parallel Example: User Story 3

```bash
# All tests for US3 can run together:
Launch: T040 - VehicleRepository tests
Launch: T041 - VehicleService tests  
Launch: T042 - Normalization tests

# Domain layer for US3:
Launch: T023 - Vehicle entity
Launch: T024 - IVehicleRepository interface

# DTOs for US3:
Launch: T028 - VehicleSearchResultDto
Launch: T029 - IVehicleService interface
```

---

## Implementation Strategy

### Recommended: Incremental Delivery by Priority

**Sprint 1: MVP Foundation (Autocomplete + Existing Car)**
1. Complete Phase 1: Setup (Tasks T001-T008) → ~2 hours
2. Complete Phase 2: Foundational (Tasks T009-T022) → ~4 hours  
3. Complete Phase 3: US3 Autocomplete (Tasks T023-T042) → ~6 hours
4. Complete Phase 4: US1 Existing Car (Tasks T043-T084) → ~10 hours
5. **VALIDATE MVP**: Can search vehicles and add maintenance
6. **Total: ~22 hours for deployable MVP**

**Sprint 2: New Car Registration**
1. Complete Phase 5: US2 New Car (Tasks T085-T115) → ~8 hours
2. **VALIDATE**: Can create new vehicles with owners
3. **Total: ~8 hours for complete feature**

**Sprint 3: Polish & Quality**
1. Complete Phase 6: Polish (Tasks T116-T130) → ~6 hours
2. **VALIDATE**: All quality checks pass
3. **Total: ~6 hours for production-ready**

**Grand Total: ~36 hours estimated effort**

### Alternative: Parallel Team Strategy

With 2 developers after Foundational phase:

**Week 1**: Both complete Phase 1 + 2 together (Foundation)
**Week 2**: 
- Developer A: US3 (Autocomplete)
- Developer B: Set up test infrastructure, write tests for US3
**Week 3**:
- Developer A: US1 (Existing Car maintenance)  
- Developer B: US2 (New Car registration)
**Week 4**: Both work on Phase 6 (Polish) together

---

## Notes

- **[P] tasks**: Different files, no dependencies - safe to parallelize
- **[Story] labels**: Map tasks to user stories for traceability and MVP scoping
- **Tests included**: Per constitution requirement for all services and repositories
- **Async-first**: All I/O operations use async/await with Async suffix
- **XML docs**: Required on all public services and repositories (English)
- **Error handling**: Custom exceptions in English, UI translation to Dutch
- **Nullability**: Enabled in all projects for compile-time null safety
- **Commit strategy**: Commit after each logical group or completed user story phase
- **Validation checkpoints**: Stop after each user story phase to test independently

---

## Total Task Summary

- **Setup**: 8 tasks (T001-T008)
- **Foundational**: 14 tasks (T009-T022)  
- **US3 (Autocomplete)**: 20 tasks (T023-T042)
- **US1 (Existing Car)**: 42 tasks (T043-T084)
- **US2 (New Car)**: 31 tasks (T085-T115)
- **Polish**: 15 tasks (T116-T130)
- **Grand Total**: 130 tasks

**Estimated effort by phase**:
- Setup: ~2 hours
- Foundational: ~4 hours
- US3: ~6 hours
- US1: ~10 hours  
- US2: ~8 hours
- Polish: ~6 hours
- **Total: ~36 hours**
