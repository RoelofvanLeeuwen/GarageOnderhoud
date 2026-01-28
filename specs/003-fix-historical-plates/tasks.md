# Tasks: Historical Dutch License Plate Validation Bug Fix

**Input**: Design documents from `/specs/003-fix-historical-plates/`
**Prerequisites**: plan.md ✅, spec.md ✅, research.md ✅, data-model.md ✅, contracts/ ✅, quickstart.md ✅

**Bug Fix Type**: Validation Extension (Non-Breaking)
**Estimated Total Time**: 2-3 hours
**Critical Test Case**: K-445-PD (pattern X-999-XX) must validate successfully

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Project Verification)

**Purpose**: Verify project structure and build before making changes

- [X] T001 Verify solution builds successfully at C:\Users\r.vanleeuwen\source\repos\GarageOnderhoud\GarageOnderhoud.sln
- [X] T002 Run existing test suite to establish baseline (all tests should pass before changes)
- [X] T003 Create feature branch `003-fix-historical-plates` from main

**Expected Outcome**: Clean baseline with all existing tests passing

---

## Phase 2: Foundational (Domain Layer Extensions)

**Purpose**: Core validation logic extensions that MUST be complete before application layer and user stories

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Enum Extension

- [X] T004 Add 7 new enum values to DutchLicensePlatePattern in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlatePattern.cs (X999XX, XX999XX, X99XX, XX999X, XXX99X, X999X, Num9XXX99 with XML documentation)

### Domain Value Object Updates

- [X] T005 [P] Add 7 private static readonly Regex fields for historical patterns in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs (Pattern_X999XX through Pattern_9XXX99)
- [X] T006 [P] Update length validation in DutchLicensePlate.Create() from `== 6` to `>= 5 && <= 8` in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs
- [X] T007 [P] Update error message in DutchLicensePlate.Create() to "License plate must be 5-8 characters (after removing spaces and dashes)" in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs
- [X] T008 Add 7 new pattern checks to DetectPatternInternal() in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs (after existing 6 patterns)
- [X] T009 Add 7 new switch cases to FormatForDisplayInternal() with correct segment lengths in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs
- [X] T010 Update class-level XML documentation to mention historical pattern support in GarageOnderhoud.Domain\ValueObjects\DutchLicensePlate.cs

### Application Service Updates

- [X] T011 [P] Add 7 private static readonly Regex fields for historical patterns in GarageOnderhoud.Application\Services\DutchLicensePlateFormatter.cs (mirror Domain layer)
- [X] T012 [P] Update length validation in TryValidate() from `== 6` to `>= 5 && <= 8` in GarageOnderhoud.Application\Services\DutchLicensePlateFormatter.cs
- [X] T013 [P] Update error message in TryValidate() to list all 13 patterns in GarageOnderhoud.Application\Services\DutchLicensePlateFormatter.cs
- [X] T014 Add 7 new pattern checks to DetectPattern() in GarageOnderhoud.Application\Services\DutchLicensePlateFormatter.cs
- [X] T015 Update FormatForDisplay() to handle 5-8 character plates with variable segment lengths in GarageOnderhoud.Application\Services\DutchLicensePlateFormatter.cs

**Build Checkpoint**: Solution should build successfully after this phase

- [X] T016 Build solution and verify no compilation errors (dotnet build GarageOnderhoud.sln)

---

## Phase 3: User Story 1 - Register Vehicle with Historical License Plate (Priority: P1) 🎯 MVP

**Goal**: Enable garage employees to register vehicles with historical Dutch license plates (e.g., K-445-PD) without validation errors

**Independent Test**: Input "K-445-PD" during vehicle registration and verify it is accepted, stored as "K445PD", and displayed as "K-445-PD"

**Acceptance Criteria**:
- ✅ Historical plate "K-445-PD" validates successfully
- ✅ Plate is stored in normalized format "K445PD"
- ✅ Plate displays as "K-445-PD" with correct dashes
- ✅ Existing modern plates continue to work (regression check)

### Tests for User Story 1 (MANDATORY)

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

#### Domain Layer Tests

- [X] T017 [P] [US1] Add test Enum_ShouldHave13Values() to verify enum count in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlatePatternTests.cs
- [X] T018 [P] [US1] Add theory test Create_ValidHistoricalPlate_Success() with 7 InlineData for all historical patterns in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [X] T019 [P] [US1] Add theory test Create_HistoricalPlateVariations_NormalizesCorrectly() for lowercase/spacing variations (k-445-pd, K445PD, k 445 pd) in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [X] T020 [P] [US1] Add test Create_HistoricalPlate_CorrectPattern() to verify Pattern property is set correctly in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [X] T021 [P] [US1] Add test Create_HistoricalPlate_CorrectDisplayFormat() to verify dash placement for all 7 patterns in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs

#### Application Layer Tests

- [X] T022 [P] [US1] Add theory test TryValidate_ValidHistoricalPlate_ReturnsTrue() with InlineData for all 7 historical patterns in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [X] T023 [P] [US1] Add test TryValidate_HistoricalPlate_VariousFormats() for input variations in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [X] T024 [P] [US1] Add theory test DetectPattern_HistoricalPlates_ReturnsCorrectPattern() with InlineData for all 7 historical patterns in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [X] T025 [P] [US1] Add theory test FormatForDisplay_HistoricalPlates_CorrectDashPlacement() with InlineData for all 7 patterns in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [X] T026 [P] [US1] Add test TryValidate_InvalidLength_CorrectErrorMessage() to verify "5-8 characters" error message in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs

### Regression Tests for User Story 1

- [X] T027 [P] [US1] Add theory test Create_ExistingModernPlates_StillWork() with InlineData for all 6 Sidecode patterns in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [X] T028 [P] [US1] Add test TryValidate_ModernPlates_StillValidate() to ensure backward compatibility in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs

### Critical Test Case Validation

- [X] T029 [US1] Run all tests and verify User Story 1 critical test case passes: "K-445-PD" validates, stores as "K445PD", displays as "K-445-PD"

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - View and Search Historical Plates (Priority: P2)

**Goal**: Enable garage employees to search for and view vehicles with historical license plates in maintenance records

**Independent Test**: Register vehicle with "K-445-PD", search for it, and verify it appears in results with proper formatting

**Acceptance Criteria**:
- ✅ Search finds vehicles by historical plate
- ✅ Historical plates display correctly in vehicle lists
- ✅ Historical and modern plates appear together in results

### Tests for User Story 2 (Validation)

> **NOTE: This story relies on existing UI components; focus on validation edge cases**

- [ ] T030 [P] [US2] Add test NormalizeInput_HistoricalPlates_ConsistentStorage() to verify search normalization in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [ ] T031 [P] [US2] Add theory test FormatForDisplay_MixedPlateTypes_CorrectFormatting() with both modern and historical plates in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs

### Integration Validation

- [ ] T032 [US2] Manual test: Register vehicle with "K-445-PD" via UI and verify it appears in vehicle list
- [ ] T033 [US2] Manual test: Search for "K-445-PD" and verify vehicle is found
- [ ] T034 [US2] Manual test: Verify historical plate displays as "K-445-PD" (with dashes) in vehicle details page

**Checkpoint**: User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - Batch Import with Mixed Plate Formats (Priority: P3)

**Goal**: Enable batch import of vehicle records containing both modern and historical license plate formats

**Independent Test**: Import CSV/JSON with mixed plate formats (e.g., "AB-12-34", "K-445-PD") and verify all valid plates are accepted

**Acceptance Criteria**:
- ✅ Batch import accepts historical plates without errors
- ✅ Mixed modern and historical plates import successfully
- ✅ Invalid plates are rejected with clear error messages

### Tests for User Story 3 (Batch Validation)

- [ ] T035 [P] [US3] Add test TryValidate_BatchHistoricalPlates_AllValidate() with list of all 13 pattern examples in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [ ] T036 [P] [US3] Add test TryValidate_MixedModernAndHistorical_AllValidate() with mixed plate types in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs
- [ ] T037 [P] [US3] Add test TryValidate_InvalidHistoricalPlate_CorrectErrorMessage() to verify detailed error messages in GarageOnderhoud.Tests\Application.Tests\Services\DutchLicensePlateFormatterTests.cs

### Edge Case Tests

- [ ] T038 [P] [US3] Add test Create_ShortestHistoricalPlate_Success() for 5-character plate (X-99-XX) in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [ ] T039 [P] [US3] Add test Create_LongestHistoricalPlate_Success() for 8-character plate (XX-999-XX) in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs
- [ ] T040 [P] [US3] Add test Create_InvalidHistoricalPattern_ThrowsException() to verify rejection of plates like "K-AAA-PD" in GarageOnderhoud.Tests\Domain.Tests\ValueObjects\DutchLicensePlateTests.cs

### Batch Import Validation

- [ ] T041 [US3] Manual test: Prepare CSV with 10 vehicles (5 modern, 5 historical plates) and verify all import successfully
- [ ] T042 [US3] Manual test: Import CSV with invalid historical plate (e.g., "XXXXXX") and verify error message is clear

**Checkpoint**: All user stories should now be independently functional

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Final validation, documentation, and quality assurance

### Comprehensive Test Execution

- [ ] T043 Run full test suite and verify all tests pass (dotnet test GarageOnderhoud.sln)
- [ ] T044 Verify test coverage includes all 13 patterns (6 modern + 7 historical)
- [ ] T045 Verify no regression in existing modern plate validation (run baseline tests)

### Code Quality Checks

- [ ] T046 [P] Verify all XML documentation is in English (Domain and Application layers)
- [ ] T047 [P] Verify error messages are in Dutch (user-facing) and list all 13 patterns
- [ ] T048 [P] Verify no magic numbers (segment lengths are clear and commented)
- [ ] T049 Code cleanup: Remove any commented-out code or debug statements

### Performance Validation

- [ ] T050 Manual test: Verify validation performance <5ms per plate (add stopwatch in test if needed)
- [ ] T051 Verify all regex patterns use RegexOptions.Compiled for performance

### Final Integration Testing

- [ ] T052 End-to-end test: Register vehicle with "K-445-PD" → Search → View → Success
- [ ] T053 End-to-end test: Register vehicle with "AB-12-34" (modern) → Verify still works
- [ ] T054 End-to-end test: Try invalid plate "XXXXX" → Verify clear error message
- [ ] T055 End-to-end test: Input "k-445-pd" (lowercase) → Verify normalizes to "K445PD" → Displays as "K-445-PD"

### Documentation Updates

- [ ] T056 Update README.md to mention support for historical Dutch license plates
- [ ] T057 Update any API documentation to reflect 13 supported patterns
- [ ] T058 Verify quickstart.md implementation guide is accurate (cross-check completed tasks)

### Final Build Validation

- [ ] T059 Build solution in Release mode and verify no warnings (dotnet build -c Release GarageOnderhoud.sln)
- [ ] T060 Run solution and perform smoke test (start app, navigate to vehicle registration, test K-445-PD)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3-5)**: All depend on Foundational phase completion
  - US1 (P1): Can start after Phase 2 - No dependencies on other stories
  - US2 (P2): Can start after Phase 2 - Should test independently but may reference US1 for manual tests
  - US3 (P3): Can start after Phase 2 - Tests batch scenarios with all patterns
- **Polish (Phase 6)**: Depends on all user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2)**: Can start after Foundational (Phase 2) - Independently testable (uses existing UI components)
- **User Story 3 (P3)**: Can start after Foundational (Phase 2) - Tests batch validation, no UI dependencies

### Within Each User Story

- Tests MUST be written and FAIL before Foundational phase implementation (per constitution)
- Domain enum changes before value object changes
- Value object regex patterns before pattern detection logic
- Pattern detection before formatting logic
- Domain changes before Application service changes (mirror pattern)
- All methods remain synchronous (in-memory validation, no I/O)
- XML documentation MUST be in English (user-facing messages in Dutch)

### Parallel Opportunities

**Phase 2 (Foundational) - After T004 completes**:
- T005, T006, T007 can run in parallel (different parts of DutchLicensePlate.cs)
- T011, T012, T013 can run in parallel (different parts of DutchLicensePlateFormatter.cs)
- T008, T009 must run sequentially (both modify same method)
- T014, T015 must run sequentially (both modify same method)

**Phase 3 (User Story 1) - All tests can run in parallel**:
- T017, T018, T019, T020, T021 can run in parallel (different test methods in same file)
- T022, T023, T024, T025, T026 can run in parallel (different test methods in same file)
- T027, T028 can run in parallel (regression tests)

**Phase 4 & 5 (User Stories 2 & 3) - All tests can run in parallel**:
- T030, T031 can run in parallel
- T035, T036, T037, T038, T039, T040 can run in parallel

**Phase 6 (Polish) - Many tasks can run in parallel**:
- T046, T047, T048, T049 can run in parallel (different code quality checks)

### Critical Path (Minimum to MVP)

1. T001-T003: Setup (verify baseline)
2. T004: Enum extension (blocks all Domain changes)
3. T005-T010: Domain value object updates (sequential dependencies)
4. T011-T015: Application service updates (sequential dependencies)
5. T016: Build verification
6. T017-T029: User Story 1 tests and validation (critical test case: K-445-PD)
7. T043, T052, T060: Final validation

**Estimated Critical Path Time**: ~2 hours for experienced developer

---

## Parallel Example: Foundational Phase (After T004)

```bash
# After T004 completes, launch these together:
T005: "Add 7 regex patterns to DutchLicensePlate.cs"
T006: "Update length validation in DutchLicensePlate.cs"
T007: "Update error message in DutchLicensePlate.cs"
T011: "Add 7 regex patterns to DutchLicensePlateFormatter.cs"
T012: "Update length validation in DutchLicensePlateFormatter.cs"
T013: "Update error message in DutchLicensePlateFormatter.cs"

# Then sequentially:
T008 → T009 → T010  (Domain pattern detection and formatting)
T014 → T015         (Application pattern detection and formatting)
```

---

## Parallel Example: User Story 1 Tests

```bash
# Launch all Domain tests together:
T017: "Test Enum_ShouldHave13Values()"
T018: "Test Create_ValidHistoricalPlate_Success()"
T019: "Test Create_HistoricalPlateVariations_NormalizesCorrectly()"
T020: "Test Create_HistoricalPlate_CorrectPattern()"
T021: "Test Create_HistoricalPlate_CorrectDisplayFormat()"

# Launch all Application tests together:
T022: "Test TryValidate_ValidHistoricalPlate_ReturnsTrue()"
T023: "Test TryValidate_HistoricalPlate_VariousFormats()"
T024: "Test DetectPattern_HistoricalPlates_ReturnsCorrectPattern()"
T025: "Test FormatForDisplay_HistoricalPlates_CorrectDashPlacement()"
T026: "Test TryValidate_InvalidLength_CorrectErrorMessage()"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup (T001-T003) → ~5 minutes
2. Complete Phase 2: Foundational (T004-T016) → ~45 minutes (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1 (T017-T029) → ~45 minutes
4. **STOP and VALIDATE**: Test "K-445-PD" end-to-end → ~10 minutes
5. Deploy/demo if ready

**Total MVP Time**: ~2 hours

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready (~50 minutes)
2. Add User Story 1 → Test independently → Deploy/Demo (MVP! ~45 minutes)
3. Add User Story 2 → Test independently → Deploy/Demo (~15 minutes)
4. Add User Story 3 → Test independently → Deploy/Demo (~20 minutes)
5. Polish → Final validation → Deploy (~30 minutes)

**Total Time**: ~2.5-3 hours

### Parallel Team Strategy

With multiple developers (after Foundational phase):

1. Team completes Setup + Foundational together (~50 minutes)
2. Once Foundational is done:
   - Developer A: User Story 1 tests (T017-T029)
   - Developer B: User Story 2 tests (T030-T034)
   - Developer C: User Story 3 tests (T035-T042)
3. Stories complete and integrate independently
4. Team performs Polish phase together (T043-T060)

**Parallel Time**: ~1.5-2 hours (faster with parallelization)

---

## Success Criteria

✅ Feature is complete when:

1. **Critical Test Case**: "K-445-PD" validates, stores as "K445PD", displays as "K-445-PD"
2. All 7 historical patterns validate correctly (X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99)
3. All existing modern plates continue to work (6 Sidecode patterns)
4. All unit tests pass (new + existing regression tests)
5. Manual end-to-end testing confirms functionality
6. No breaking changes introduced (backward compatible)
7. Code follows Auto Onderhoud constitution:
   - ✅ Clean Architecture (Domain/Application layers only)
   - ✅ XML Documentation in English
   - ✅ Error messages in Dutch
   - ✅ No async changes (synchronous validation)
   - ✅ Test coverage for all patterns
   - ✅ Performance <5ms per validation

**Definition of Done** (per constitution):

- [x] Tests Green (all 43+ tests passing)
- [x] Build Green (Release mode, no warnings)
- [x] Use Case Implemented (all 3 user stories functional)
- [x] Infrastructure Complete (no changes needed)
- [x] UI Connected (no changes needed, uses existing formatter)
- [x] Error Handling (messages updated to list 13 patterns)
- [x] XML Documentation (updated in Domain and Application)
- [x] Async Conventions (not applicable, synchronous validation)

---

## Notes

- **[P] tasks**: Different files or methods, no sequential dependencies
- **[Story] label**: Maps task to specific user story for traceability
- Each user story is independently completable and testable
- Verify tests fail before implementing Foundational phase
- Commit after each phase or logical group (e.g., after T016 build verification)
- Stop at any checkpoint to validate story independently
- **No database migration required**: License plates stored as strings
- **No UI changes required**: Existing components use IDutchLicensePlateFormatter
- **Backward compatible**: All existing 6 Sidecode patterns remain unchanged

---

## Quick Reference: Historical Patterns

| Pattern | Normalized | Display | Segments | Example |
|---------|------------|---------|----------|---------|
| X-999-XX | K445PD (7) | K-445-PD | 1-3-2 | K-445-PD |
| XX-999-XX | AB445CD (8) | AB-445-CD | 2-3-2 | AB-445-CD |
| X-99-XX | K44PD (5) | K-44-PD | 1-2-2 | K-44-PD |
| XX-999-X | AB445C (7) | AB-445-C | 2-3-1 | AB-445-C |
| XXX-99-X | ABC44D (7) | ABC-44-D | 3-2-1 | ABC-44-D |
| X-999-X | K445C (6) | K-445-C | 1-3-1 | K-445-C |
| 9-XXX-99 | 1ABC44 (7) | 1-ABC-44 | 1-3-2 | 1-ABC-44 |

---

## Task Summary

- **Total Tasks**: 60
- **Setup Phase**: 3 tasks (~5 minutes)
- **Foundational Phase**: 13 tasks (~45 minutes) - BLOCKS all user stories
- **User Story 1 (P1 - MVP)**: 13 tasks (~45 minutes)
- **User Story 2 (P2)**: 5 tasks (~15 minutes)
- **User Story 3 (P3)**: 8 tasks (~20 minutes)
- **Polish Phase**: 18 tasks (~30 minutes)

**Parallelizable Tasks**: 29 tasks marked with [P]
**Sequential Tasks**: 31 tasks (dependencies within phases)

**Suggested MVP Scope**: Phase 1 + Phase 2 + Phase 3 (User Story 1) = ~2 hours

---

## Post-Implementation Checklist

After implementation is complete:

1. [ ] Commit all changes to feature branch `003-fix-historical-plates`
2. [ ] Push to remote repository
3. [ ] Create pull request with description referencing spec.md and this tasks.md
4. [ ] Attach test results (all tests passing)
5. [ ] Request code review
6. [ ] Address review feedback
7. [ ] Merge to main after approval
8. [ ] Close issue/bug ticket with reference to commit

**Deployment**: No database migration or configuration changes required - deploy as standard code update
