# Tasks: Dutch License Plate Formatting

**Input**: Design documents from `/specs/002-dutch-plate-formatting/`
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/, quickstart.md

**Tests**: This feature does NOT require separate test task creation per the specification. However, testing guidance is included for validation.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Foundation for license plate formatting components

**NOTE**: The GarageOnderhoud project already exists. This phase adds the necessary infrastructure for license plate formatting only.

- [X] T001 Create ValueObjects directory in GarageOnderhoud.Domain/ValueObjects/
- [X] T002 Create Domain.Tests directory structure in GarageOnderhoud.Tests/Domain.Tests/ValueObjects/ (if not exists)
- [X] T003 [P] Verify xUnit and Moq NuGet packages are installed in GarageOnderhoud.Tests

**Checkpoint**: Directory structure ready for value objects and tests

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core pattern recognition and validation logic that ALL user stories depend on

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [X] T004 [P] Create DutchLicensePlatePattern enum in GarageOnderhoud.Domain/ValueObjects/DutchLicensePlatePattern.cs with 6 pattern values (XX9999, Num9999XX, Num99XX99, XX99XX, XXXX99, Num99XXXX)
- [X] T005 [P] Create IDutchLicensePlateFormatter interface in GarageOnderhoud.Application/Interfaces/IDutchLicensePlateFormatter.cs with FormatForDisplay(), TryValidate(), NormalizeInput(), DetectPattern() methods
- [X] T006 Create DutchLicensePlate value object in GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs with StorageValue, DisplayValue, Pattern properties and Create(), TryCreate() factory methods
- [X] T007 Implement DutchLicensePlateFormatter service in GarageOnderhoud.Application/Services/DutchLicensePlateFormatter.cs with compiled regex for all 6 patterns (performance target: <5ms FormatForDisplay, <10ms TryValidate)
- [X] T008 Register IDutchLicensePlateFormatter as Singleton in GarageOnderhoud.Application/Extensions/RegisterApplication.cs
- [X] T009 [P] Write unit tests for DutchLicensePlatePattern enum in GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlatePatternTests.cs
- [X] T010 [P] Write unit tests for DutchLicensePlate value object in GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlateTests.cs (test all 6 patterns, Create(), TryCreate(), equality, edge cases)
- [X] T011 [P] Write unit tests for DutchLicensePlateFormatter in GarageOnderhoud.Tests/Application.Tests/Services/DutchLicensePlateFormatterTests.cs (test all methods, all 6 patterns, edge cases, performance benchmarks)

**Checkpoint**: Foundation ready - all core formatting logic tested and working. User story implementation can now begin in parallel.

---

## Phase 3: User Story 1 - View Formatted License Plates (Priority: P1) 🎯 MVP

**Goal**: Display all Dutch license plates in proper format (e.g., "12-AB-34") across all UI screens

**Independent Test**: View existing vehicle records and verify Dutch license plates display with correct dash placement in vehicle lists, details, and maintenance screens

### Implementation for User Story 1

- [ ] T012 [P] [US1] Update VehicleDetailsDto XML documentation in GarageOnderhoud.Application/DTOs/VehicleDetailsDto.cs to clarify LicensePlate property displays formatted value
- [ ] T013 [P] [US1] Update VehicleSearchResultDto XML documentation in GarageOnderhoud.Application/DTOs/VehicleSearchResultDto.cs to clarify LicensePlate property displays formatted value
- [ ] T014 [US1] Update VehicleService.GetVehicleDetailsAsync() in GarageOnderhoud.Application/Services/VehicleService.cs to inject IDutchLicensePlateFormatter and format LicensePlate for display when mapping to VehicleDetailsDto
- [ ] T015 [US1] Update VehicleService.SearchByLicensePlateAsync() in GarageOnderhoud.Application/Services/VehicleService.cs to format LicensePlate for display when mapping to VehicleSearchResultDto
- [ ] T016 [US1] Update VehicleService.GetAllVehiclesAsync() in GarageOnderhoud.Application/Services/VehicleService.cs (if exists) to format LicensePlate for display in list results
- [ ] T017 [P] [US1] Create LicensePlateDisplay.razor component in GarageOnderhoud.Presentation/Components/Shared/LicensePlateDisplay.razor (inject IDutchLicensePlateFormatter, Parameter: string LicensePlate, display formatted value)
- [ ] T018 [US1] Update Vehicles.razor in GarageOnderhoud.Presentation/Components/Pages/Vehicles.razor to use LicensePlateDisplay component for license plate display in vehicle list
- [ ] T019 [US1] Update VehicleDetails.razor in GarageOnderhoud.Presentation/Components/Pages/VehicleDetails.razor (if exists) to use LicensePlateDisplay component
- [ ] T020 [US1] Update RegisterMaintenance.razor in GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor to use LicensePlateDisplay component for vehicle display
- [ ] T021 [US1] Add using directive for IDutchLicensePlateFormatter to GarageOnderhoud.Presentation/Components/_Imports.razor (if needed)
- [ ] T022 [US1] Update VehicleServiceTests.cs in GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs to mock IDutchLicensePlateFormatter and verify formatted output in DTOs

**Validation Checklist for User Story 1**:
- [ ] View vehicle list - all Dutch plates show with dashes (e.g., "12-AB-34")
- [ ] View vehicle details - license plate shows with dashes
- [ ] View maintenance records - vehicle license plates show with dashes
- [ ] All 6 pattern types display correctly (test with sample data for each pattern)

**Checkpoint**: User Story 1 complete - all displays show formatted license plates. Can deploy as initial release.

---

## Phase 4: User Story 2 - Flexible License Plate Input (Priority: P2)

**Goal**: Accept license plate input with or without dashes, any case (e.g., "12-AB-34", "12ab34", "AB-12-CD" all valid)

**Independent Test**: Create/edit vehicle records with various license plate formats (with dashes, without dashes, mixed case, spaces) and verify system accepts all formats and stores correctly

### Implementation for User Story 2

- [ ] T023 [P] [US2] Update VehicleCreateDto XML documentation in GarageOnderhoud.Application/DTOs/VehicleCreateDto.cs to document flexible input acceptance (with/without dashes, any case)
- [ ] T024 [US2] Update VehicleService.CreateVehicleAsync() in GarageOnderhoud.Application/Services/VehicleService.cs to call IDutchLicensePlateFormatter.TryValidate() and NormalizeInput() before creating vehicle entity
- [ ] T025 [US2] Update VehicleService.UpdateVehicleAsync() in GarageOnderhoud.Application/Services/VehicleService.cs (if exists) to validate and normalize license plate on update
- [ ] T026 [US2] Add validation error handling in VehicleService to throw ArgumentException with detailed error message from TryValidate() when license plate validation fails
- [ ] T027 [US2] Update VehicleServiceTests.cs in GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs to add tests for flexible input acceptance (test with dashes, without dashes, lowercase, uppercase, mixed case, spaces)
- [ ] T028 [US2] Update VehicleServiceTests.cs to add tests for validation error cases (invalid formats: "123456" all digits, "ABCDEF" all letters, "12@AB34" special chars, "12AB3" wrong length)
- [ ] T029 [US2] Update vehicle creation form in Vehicles.razor or create form component to display validation errors from service layer with pattern-specific guidance

**Validation Checklist for User Story 2**:
- [ ] Create vehicle with "12-AB-34" (with dashes) - accepts successfully
- [ ] Create vehicle with "12AB34" (no dashes) - accepts successfully
- [ ] Create vehicle with "ab-12-cd" (lowercase) - accepts successfully, displays as "AB-12-CD"
- [ ] Create vehicle with "12 AB 34" (spaces) - accepts successfully
- [ ] Create vehicle with "123456" (all digits) - shows clear validation error
- [ ] Create vehicle with "ABCDEF" (all letters) - shows clear validation error
- [ ] Create vehicle with "12@AB34" (special chars) - shows clear validation error
- [ ] Validation error messages provide pattern guidance (e.g., "Dutch plates must match XX-99-99, 99-99-XX...")

**Checkpoint**: User Stories 1 AND 2 complete - displays formatted AND accepts flexible input. Ready for beta testing.

---

## Phase 5: User Story 3 - Consistent Internal Storage (Priority: P3)

**Goal**: Ensure all Dutch license plates stored in normalized format (uppercase, no dashes) for reliable searching and data integrity

**Independent Test**: Enter various formatted license plates, inspect database or perform exact-match searches to verify normalized storage (no dashes, uppercase)

### Implementation for User Story 3

- [ ] T030 [US3] Update VehicleRepository.SearchByLicensePlateAsync() in GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs to ensure prefix search works on normalized values (verify existing implementation handles normalized input correctly)
- [ ] T031 [US3] Verify VehicleRepository.ExistsByLicensePlateAsync() in GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs performs exact match on normalized storage value
- [ ] T032 [US3] Update VehicleService.SearchByLicensePlateAsync() in GarageOnderhoud.Application/Services/VehicleService.cs to normalize search input using IDutchLicensePlateFormatter.NormalizeInput() before calling repository
- [ ] T033 [US3] Add database query logging (if not already enabled) to verify normalized storage in appsettings.json or DbContext configuration
- [ ] T034 [US3] Update VehicleRepositoryTests.cs in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/VehicleRepositoryTests.cs (if exists) to test search with various input formats and verify results
- [ ] T035 [US3] Update VehicleServiceTests.cs in GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs to add tests for case-insensitive prefix search (search "12ab" finds "12AB34")
- [ ] T036 [US3] Add integration test or manual test script to verify database contains only normalized values after various input formats

**Validation Checklist for User Story 3**:
- [ ] Create vehicle with "12-AB-34" - database stores "12AB34" (no dashes, uppercase)
- [ ] Search for "12AB" - finds vehicles with plates starting with "12AB" (e.g., "12AB34", "12AB56")
- [ ] Search for "12-ab" (with dashes, lowercase) - finds same vehicles as "12AB" search
- [ ] Search for "ab-12" - finds vehicles with plates starting with "AB12" (case-insensitive)
- [ ] Query database directly - all LicensePlate values are uppercase, no dashes
- [ ] Duplicate detection works regardless of input format ("12-ab-34" detected as duplicate of "12AB34")

**Checkpoint**: All user stories complete - formatted display, flexible input, AND normalized storage. Feature complete and ready for production.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final improvements and validation across all user stories

- [ ] T037 [P] Add optional CSS styling for .license-plate class in site.css for Dutch license plate visual styling (yellow background, black border, monospace font)
- [ ] T038 [P] Update XML documentation for all public methods in DutchLicensePlateFormatter to ensure English language and completeness
- [ ] T039 [P] Update XML documentation for all public methods in VehicleService related to license plate handling
- [ ] T040 [P] Verify all async methods in VehicleService have Async suffix (CreateVehicleAsync, GetVehicleDetailsAsync, SearchByLicensePlateAsync)
- [ ] T041 [P] Code review: Verify no business logic in Blazor components (all formatting/validation in Application layer)
- [ ] T042 [P] Performance validation: Load vehicle list with 100+ vehicles and verify page load <2 seconds, no visible lag in license plate formatting
- [ ] T043 [P] Security review: Verify validation error messages don't leak sensitive data, SQL injection protected via EF Core parameterization
- [ ] T044 [P] Update README.md or feature documentation with Dutch license plate formatting details and usage examples
- [ ] T045 Run all unit tests and verify 100% pass rate with dotnet test
- [ ] T046 Final build validation: Verify solution builds without warnings with dotnet build
- [ ] T047 Create migration guide document for existing data (optional data quality report to identify invalid legacy plates)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Phase 1 completion - BLOCKS all user stories
- **User Story 1 (Phase 3)**: Depends on Phase 2 completion - No dependencies on other stories
- **User Story 2 (Phase 4)**: Depends on Phase 2 completion - Builds on US1 but independently testable
- **User Story 3 (Phase 5)**: Depends on Phase 2 completion - Builds on US1/US2 but independently testable
- **Polish (Phase 6)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1 - Display)**: Requires formatter service from Phase 2. No dependencies on US2 or US3.
- **User Story 2 (P2 - Input)**: Requires formatter service from Phase 2. Can start in parallel with US1 (different files).
- **User Story 3 (P3 - Storage)**: Requires formatter service from Phase 2. Validates storage from US2, search from US1.

**Dependency Graph**:
```
Phase 1 (Setup)
    ↓
Phase 2 (Foundational: Formatter + Value Objects) ← CRITICAL BLOCKER
    ↓
    ├─→ Phase 3 (US1: Display) ← MVP TARGET
    ├─→ Phase 4 (US2: Input) ← Can start in parallel with US1
    └─→ Phase 5 (US3: Storage) ← Can start in parallel with US1/US2
         ↓
    Phase 6 (Polish)
```

### Within Each User Story

**User Story 1 (Display)**:
1. Update DTOs (T012, T013) - can run in parallel [P]
2. Update VehicleService methods (T014, T015, T016) - sequential dependencies
3. Create LicensePlateDisplay component (T017) - can run in parallel with service updates [P]
4. Update Blazor pages (T018, T019, T020) - depends on component creation
5. Update tests (T022) - can run in parallel with pages [P]

**User Story 2 (Input)**:
1. Update VehicleCreateDto docs (T023) - can run in parallel [P]
2. Update VehicleService validation (T024, T025, T026) - sequential
3. Update tests (T027, T028) - can run in parallel with service updates [P]
4. Update UI validation display (T029) - depends on service updates

**User Story 3 (Storage)**:
1. Verify repository methods (T030, T031) - can run in parallel [P]
2. Update service search normalization (T032) - depends on repository verification
3. Add logging (T033) - can run in parallel [P]
4. Update tests (T034, T035, T036) - can run in parallel [P]

### Parallel Opportunities

**Within Phase 2 (Foundational)**:
- T004 (enum) and T005 (interface) can run in parallel [P]
- T009, T010, T011 (all tests) can run in parallel [P] after implementations complete

**Within Phase 3 (User Story 1)**:
- T012 and T013 (DTO docs) can run in parallel [P]
- T017 (component) can run in parallel with T014-T016 (service updates) [P]
- T022 (tests) can start after T014-T016 complete [P]

**Within Phase 6 (Polish)**:
- T037, T038, T039, T040, T041, T042, T043, T044 can all run in parallel [P]

**Across User Stories** (after Phase 2 completes):
- Phases 3, 4, 5 can all start in parallel if team capacity allows
- Different developers can work on US1, US2, US3 simultaneously

---

## Parallel Example: Foundational Phase

```bash
# After T004-T007 complete, launch all test tasks together:
Task T009: "Write unit tests for DutchLicensePlatePattern enum"
Task T010: "Write unit tests for DutchLicensePlate value object"
Task T011: "Write unit tests for DutchLicensePlateFormatter"

# All three test files target different files, no conflicts
```

## Parallel Example: User Story 1

```bash
# After service updates (T014-T016) complete:
Task T017: "Create LicensePlateDisplay.razor component"
Task T022: "Update VehicleServiceTests.cs"

# Component and tests work on different files, can run in parallel
```

## Parallel Example: Polish Phase

```bash
# All polish tasks can run simultaneously:
Task T037: "Add CSS styling for .license-plate"
Task T038: "Update XML docs for DutchLicensePlateFormatter"
Task T039: "Update XML docs for VehicleService"
Task T040: "Verify async method naming"
Task T041: "Code review business logic separation"
Task T042: "Performance validation"
Task T043: "Security review"
Task T044: "Update documentation"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

**Goal**: Deliver formatted display as quickly as possible

1. Complete Phase 1: Setup (T001-T003) - ~15 minutes
2. Complete Phase 2: Foundational (T004-T011) - ~4-6 hours (includes tests)
3. Complete Phase 3: User Story 1 (T012-T022) - ~2-3 hours
4. **STOP and VALIDATE**: Manual testing per validation checklist
5. **RESULT**: All Dutch license plates display in proper format across all screens

**Total MVP Time**: ~1 day (with testing)

### Incremental Delivery

**Iteration 1: Display Formatting (MVP)**
- Complete Phase 1 + Phase 2 + Phase 3 (User Story 1)
- Deploy to staging/production
- Users see properly formatted license plates
- **Value delivered**: Improved readability, professional appearance

**Iteration 2: Flexible Input**
- Add Phase 4 (User Story 2)
- Deploy to staging/production
- Users can enter license plates without worrying about formatting
- **Value delivered**: Improved data entry efficiency, reduced errors

**Iteration 3: Data Integrity**
- Add Phase 5 (User Story 3)
- Deploy to staging/production
- Searches work reliably, data consistency guaranteed
- **Value delivered**: Reliable filtering, database integrity

**Iteration 4: Polish**
- Add Phase 6 (Polish)
- Final production deployment
- **Value delivered**: Performance optimization, documentation, visual polish

### Parallel Team Strategy

**With 2 developers**:
1. Both complete Phase 1 + Phase 2 together (~4-6 hours)
2. Developer A: Phase 3 (User Story 1 - Display)
3. Developer B: Phase 4 (User Story 2 - Input)
4. Both merge and test integration
5. Developer A: Phase 5 (User Story 3 - Storage)
6. Developer B: Phase 6 (Polish)

**Result**: Feature complete in ~1-2 days instead of 2-3 days sequential

---

## Testing Strategy

### Unit Tests (Included in Tasks)

**Coverage Requirements** (per Constitution):
- All services MUST have unit tests (VehicleService, DutchLicensePlateFormatter)
- All repositories SHOULD have unit tests (VehicleRepository - verify existing tests)
- Value objects MUST have unit tests (DutchLicensePlate)

**Test Files**:
- `GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlateTests.cs` (T010)
- `GarageOnderhoud.Tests/Application.Tests/Services/DutchLicensePlateFormatterTests.cs` (T011)
- `GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs` (T022, T027, T028, T035)

### Manual Testing (Validation Checklists)

**Per User Story**:
- User Story 1: Display validation checklist (4 items)
- User Story 2: Input validation checklist (8 items)
- User Story 3: Storage validation checklist (6 items)

**Total**: 18 manual validation points across all user stories

### Integration Testing (Optional)

**Recommended Tests**:
- End-to-end test: Create vehicle → Display in list → Search → View details (all formatted)
- Database verification: Direct SQL query to verify normalized storage
- Performance test: Load 100+ vehicles and measure render time

---

## Rollback Plan

**No Database Changes**: This feature makes NO schema changes to the Vehicle entity or database. Rollback is low-risk.

**Rollback Steps**:
1. Revert code changes via Git: `git revert <commit-hash>`
2. Redeploy previous version
3. No database migrations to rollback
4. Existing data remains valid (already in normalized format)

**Risk Assessment**: **LOW**
- No data loss possible (read-only formatting, write normalization already exists)
- No schema changes to rollback
- Graceful degradation: Invalid plates display as-is (no crashes)

---

## Notes

- **Total Tasks**: 47 tasks across 6 phases
- **Parallelizable Tasks**: 20 tasks marked [P] (42% can run in parallel)
- **MVP Task Count**: 25 tasks (Setup + Foundational + User Story 1)
- **Estimated MVP Time**: 1 day (single developer) or 4-6 hours (2 developers in parallel)
- **Full Feature Time**: 2-3 days (single developer) or 1-2 days (2 developers)
- **Independent Test Criteria**: Each user story has clear validation checklist
- **Constitution Compliance**: All tasks follow Clean Architecture, async-first, English docs, test coverage
- **Performance Targets**: <5ms formatting, <10ms validation, <2s page load with 100+ vehicles
- **No Breaking Changes**: Existing VehicleService.NormalizeLicensePlate logic replaced by formatter (backward compatible)
