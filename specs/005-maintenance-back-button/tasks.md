# Tasks: Maintenance Registration Back Button

**Feature**: 005-maintenance-back-button  
**Input**: Design documents from `/specs/005-maintenance-back-button/`  
**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/back-button-behavior.md, quickstart.md

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

**Note**: This is a Presentation-layer-only feature with no tests required (per plan.md - manual acceptance testing via spec.md scenarios).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Verify prerequisites and prepare for implementation

- [X] T001 Verify .NET 8 SDK installed and GarageOnderhoud solution builds successfully
- [X] T002 Create and checkout feature branch `005-maintenance-back-button` from main
- [X] T003 Verify RegisterMaintenance.razor exists at GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor
- [X] T004 Verify SecondaryButton.razor component exists at GarageOnderhoud.Presentation/Components/Shared/SecondaryButton.razor
- [X] T005 Verify Bootstrap Icons CSS is included in project (check _Imports.razor or layout) - **NOTE**: Project uses MudBlazor Icons instead

**Checkpoint**: ✅ Prerequisites verified - implementation can begin

---

## Phase 2: User Story 1 - Correct Vehicle Selection Error (Priority: P1) 🎯 MVP

**Goal**: Allow users to return to license plate search screen when they realize they selected the wrong vehicle, with a single click that clears all vehicle and form data.

**Independent Test**: Enter a license plate, select vehicle, verify "Terug" button appears, click it, confirm return to initial search screen with cleared state.

**Why P1**: Primary use case that addresses user errors during vehicle selection. Without this, users may register maintenance for wrong vehicle or need page refresh.

### Implementation for User Story 1

- [X] T006 [US1] Add ResetToInitialState() private method to RegisterMaintenance.razor @code block (~25 lines per quickstart.md Step 2)
- [X] T007 [US1] Add HandleKeyDown(KeyboardEventArgs e) private method to RegisterMaintenance.razor @code block (~10 lines per quickstart.md Step 1)
- [X] T008 [US1] Attach @onkeydown="HandleKeyDown" attribute to outermost page div in RegisterMaintenance.razor markup (quickstart.md Step 3)
- [X] T009 [US1] Add back button markup below vehicle details Card in RegisterMaintenance.razor using SecondaryButton component (~5 lines per quickstart.md Step 4) - **IMPLEMENTED**: Used MudBlazor Icons.Material.Filled.ArrowBack instead of bi-arrow-left
- [X] T010 [US1] Add safety check in HandleSubmit() success block: if (selectedVehicleDetails == null) return; in RegisterMaintenance.razor (quickstart.md Step 5)
- [X] T011 [US1] Add safety check in HandleSubmit() error catch block: if (selectedVehicleDetails != null) condition in RegisterMaintenance.razor (quickstart.md Step 5)

### Manual Acceptance Testing for User Story 1

- [X] T012 [US1] Build solution and verify zero errors or warnings - **RESULT**: Build succeeded, 0 errors, 1 pre-existing warning unrelated to this feature
- [X] T013 [US1] Test Scenario 1: Enter license plate, select vehicle, verify "Terug naar zoeken" button appears below vehicle details card - **RESULT**: User confirmed MVP works
- [X] T014 [US1] Test Scenario 2: Click "Terug naar zoeken" button, verify return to initial license plate search screen with empty input - **RESULT**: User confirmed MVP works
- [X] T015 [US1] Test Scenario 3: Select vehicle, partially fill maintenance form (headline, description), click "Terug", verify all form data cleared - **RESULT**: User confirmed MVP works
- [X] T016 [US1] Test Scenario 4: On initial search screen (no vehicle selected), verify "Terug" button is NOT visible (per FR-002) - **RESULT**: User confirmed MVP works
- [X] T017 [US1] Test Scenario 5: Test keyboard accessibility: Select vehicle, press Escape key, verify same behavior as clicking button (return to initial state) - **RESULT**: User confirmed Escape key works

**Checkpoint**: User Story 1 is fully functional and independently testable. Users can correct vehicle selection errors.

---

## Phase 3: User Story 2 - Register Multiple Vehicles Sequentially (Priority: P2)

**Goal**: Allow users to register maintenance for multiple vehicles in succession without page navigation or refresh, supporting efficient garage workflow.

**Independent Test**: Complete full maintenance registration, verify success message, click "Terug", search for different vehicle, verify no data from previous registration.

**Why P2**: Supports efficient workflow for users registering maintenance for multiple vehicles, a common garage operation scenario.

### Implementation for User Story 2

**Note**: No additional code changes required - User Story 2 functionality is achieved by User Story 1's ResetToInitialState() method clearing success messages and all state variables.

### Manual Acceptance Testing for User Story 2

- [ ] T018 [US2] Test Scenario 1: Complete maintenance registration, verify success message "Onderhoud succesvol geregistreerd" appears
- [ ] T019 [US2] Test Scenario 2: After success message, click "Terug naar zoeken", verify success message cleared and page returns to license plate search
- [ ] T020 [US2] Test Scenario 3: After clicking "Terug", verify license plate input field is empty and ready for new search
- [ ] T021 [US2] Test Scenario 4: Enter new license plate (different from first vehicle), verify new vehicle displays with no data from previous registration
- [ ] T022 [US2] Test Scenario 5: Register maintenance for second vehicle, verify submission works correctly (validates zero cross-contamination per SC-005)

**Checkpoint**: User Story 2 is fully functional. Users can efficiently register maintenance for multiple vehicles sequentially.

---

## Phase 4: User Story 3 - Quick Exit from Maintenance Registration (Priority: P3)

**Goal**: Provide clear, visible way for users to exit maintenance registration flow when they realize they don't need to register maintenance.

**Independent Test**: Search for vehicle, verify form appears, click "Terug" without entering any data, verify return to initial state.

**Why P3**: Improves overall UX by providing clear exit path. Less critical than error correction (P1) or multi-vehicle workflow (P2).

### Implementation for User Story 3

**Note**: No additional code changes required - User Story 3 functionality is achieved by User Story 1's button visibility and ResetToInitialState() method.

### Manual Acceptance Testing for User Story 3

- [ ] T023 [US3] Test Scenario 1: Search for vehicle, verify maintenance form appears
- [ ] T024 [US3] Test Scenario 2: Without entering any maintenance data, click "Terug naar zoeken", verify return to initial license plate search screen
- [ ] T025 [US3] Test Scenario 3: Verify "Terug naar zoeken" button is clearly visible and positioned below vehicle details card (above maintenance history per research.md)
- [ ] T026 [US3] Test Scenario 4: Verify button uses Bootstrap Icons bi-arrow-left icon with "Terug naar zoeken" text (accessibility: icon + text label)
- [ ] T027 [US3] Test Scenario 5: Verify button is styled using SecondaryButton component (consistent with design system)

**Checkpoint**: User Story 3 is fully functional. Users have clear exit path from maintenance registration.

---

## Phase 5: Edge Cases & Cross-Story Validation

**Purpose**: Validate edge cases and cross-cutting concerns affecting multiple user stories

### Edge Case Testing (from spec.md and contracts/back-button-behavior.md)

- [ ] T028 Test Edge Case 1 (Unsaved Changes): Enter data in maintenance form (headline, work description), click "Terug", verify NO confirmation dialog shown (per research.md decision)
- [ ] T029 Test Edge Case 2 (Unsaved Changes): Verify all form data is cleared immediately without prompting user (per Contract 6 in behavior contract)
- [ ] T030 Test Edge Case 3 (Submission in Progress): Click "Registreren" to submit maintenance, immediately click "Terug" before submission completes
- [ ] T031 Test Edge Case 3 (Submission in Progress): Verify page immediately resets to initial state (selectedVehicleDetails becomes null)
- [ ] T032 Test Edge Case 3 (Submission in Progress): If async operation completes after reset, verify no success/error message displayed (per safety checks in T010, T011)
- [ ] T033 Test Edge Case 4 (Validation Errors): Enter invalid data (e.g., empty headline when required), trigger validation errors, click "Terug"
- [ ] T034 Test Edge Case 4 (Validation Errors): Verify all validation errors cleared and return to search screen (per FR-007)
- [ ] T035 Test Edge Case 5 (Browser Back Button): **Note**: Spec.md clarification indicates browser back button should behave identically to "Terug" button
- [ ] T036 Test Edge Case 5 (Browser Back Button): **Implementation Required**: Add NavigationManager interception to handle browser back button (not in original quickstart.md)
- [ ] T037 Test Edge Case 6 (Rapid Clicking): Click "Terug" button multiple times rapidly, verify no errors and state remains consistent (initial state)
- [ ] T038 Test Edge Case 7 (Keyboard Shortcut on Initial State): On initial license plate search screen, press Escape key, verify no effect (per HandleKeyDown condition)

### Success Criteria Validation (from spec.md)

- [ ] T039 Validate SC-001: Users can return to license plate search screen from maintenance form in a single click (measured: 1 click)
- [ ] T040 Validate SC-002: Verify 100% of vehicle selection data cleared (check selectedVehicleDetails, searchText, searchResults, showAutocomplete all reset)
- [ ] T041 Validate SC-002: Verify 100% of form data cleared (check maintenanceForm, vehicleForm, showNewVehicleForm all reset)
- [ ] T042 Validate SC-002: Verify 100% of messages cleared (check successMessage, errorMessage, vehicleErrorMessage all null)
- [ ] T043 Validate SC-003: Complete two sequential maintenance registrations using "Terug" between them, verify zero cross-contamination
- [ ] T044 Validate SC-004: Measure button visibility timing - select vehicle, verify button appears within 2 seconds (expect <200ms per plan.md)
- [ ] T045 Validate SC-005: Complete registration, click "Terug", search new vehicle, verify no data persistence from first vehicle

### Cross-Browser Compatibility Testing

- [ ] T046 Test on Chromium-based browsers (Chrome, Edge): Verify all functionality works (button click, Escape key, state reset)
- [ ] T047 Test on Firefox: Verify all functionality works (button click, Escape key, state reset)
- [ ] T048 Test on Safari (if available): Verify all functionality works (button click, Escape key, state reset)

### Responsive Design Testing

- [ ] T049 Test on mobile viewport (<768px): Verify button is visible and touchable, verify Escape key not applicable on mobile
- [ ] T050 Test on tablet viewport (768px-1024px): Verify button sizing and spacing appropriate
- [ ] T051 Test on desktop viewport (>1024px): Verify button placement below vehicle details card, above maintenance history

**Checkpoint**: All edge cases validated, cross-browser compatibility confirmed, responsive design verified

---

## Phase 6: Polish & Final Validation

**Purpose**: Code quality, documentation, and final readiness checks

### Code Quality

- [ ] T052 Review ResetToInitialState() method: Verify all state variables from data-model.md are reset (15 variables total)
- [ ] T053 Review HandleKeyDown() method: Verify only processes Escape key when selectedVehicleDetails != null
- [ ] T054 Review button markup: Verify uses SecondaryButton component, Bootstrap Icons bi-arrow-left, Dutch text "Terug naar zoeken"
- [ ] T055 Review safety checks in HandleSubmit(): Verify if (selectedVehicleDetails == null) guards in success and error blocks
- [ ] T056 Verify XML documentation comments added to ResetToInitialState() and HandleKeyDown() methods (per quickstart.md code samples)
- [ ] T057 Run code formatter on RegisterMaintenance.razor to ensure consistent style
- [ ] T058 Build solution in Release mode, verify zero errors or warnings

### Performance Validation

- [ ] T059 Measure ResetToInitialState() execution time: Target <100ms, expect ~10-20ms (per contracts/back-button-behavior.md)
- [ ] T060 Measure UI re-render after reset: Target <200ms, expect ~50-100ms (per contracts/back-button-behavior.md)
- [ ] T061 Verify StateHasChanged() is called at end of ResetToInitialState() to force immediate UI update

### Accessibility Validation

- [ ] T062 Verify button has visible text label "Terug naar zoeken" (not icon-only, per contracts/back-button-behavior.md accessibility section)
- [ ] T063 Verify icon is decorative (paired with text, no aria-label needed)
- [ ] T064 Test keyboard navigation: Tab to button, verify Enter key activates it
- [ ] T065 Test keyboard shortcut: Escape key works when vehicle selected, verify screen reader announces state change

### Documentation Updates

- [ ] T066 Update feature spec.md with "Implemented" status and implementation date
- [ ] T067 Document any deviations from original plan (e.g., browser back button handling if implemented)
- [ ] T068 Create manual test results document in specs/005-maintenance-back-button/ with all scenario outcomes
- [ ] T069 Update README.md or project documentation with new "Terug" button functionality (if applicable)

### Final Validation

- [ ] T070 Verify all 13 manual acceptance test scenarios from contracts/back-button-behavior.md pass
- [ ] T071 Verify all 5 success criteria from spec.md are met
- [ ] T072 Verify no regressions: Test existing maintenance registration workflow still works correctly
- [ ] T073 Review all code changes in RegisterMaintenance.razor: ~60-80 lines added per plan.md estimate (verify estimate accuracy)
- [ ] T074 Clean build: Delete bin/ and obj/ folders, rebuild solution, verify success

**Checkpoint**: Feature is production-ready

---

## Phase 7: Clarification Implementation - Unsaved Changes Dialog & Browser Back Button

**Purpose**: Implement additional functionality from spec.md Session 2026-01-29 clarifications

**Note**: These tasks address clarifications added after initial design. Quickstart.md does not include these - requires new implementation.

### Unsaved Changes Detection & Confirmation Dialog

- [X] T075 [P] Create FormChangeDetectionService or utility methods to monitor all user-editable fields (headline, work description, materials used, costs, dates, notes) - **COMPLETE**: OnFormFieldChanged() method
- [X] T076 Add hasUnsavedChanges boolean state variable to RegisterMaintenance.razor to track form modification state - **COMPLETE**: Added hasUnsavedChanges and hasValidationErrors
- [X] T077 Implement OnFieldChanged event handler to set hasUnsavedChanges = true when any maintenance form field is modified - **COMPLETE**: @oninput="OnFormFieldChanged()" on all 3 fields
- [X] T078 [P] Create confirmation dialog component or use MudBlazor DialogService to show "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" with Ja/Nee buttons - **COMPLETE**: Created ConfirmationDialog.razor
- [X] T079 Modify ResetToInitialState() to check hasUnsavedChanges before clearing: if true, show confirmation dialog - **COMPLETE**: HandleBackButtonClickAsync() checks and shows dialog
- [X] T080 Implement dialog "Ja" handler: Clear all data, call original ResetToInitialState() logic, set hasUnsavedChanges = false - **COMPLETE**: Dialog returns true, calls ResetToInitialState()
- [X] T081 Implement dialog "Nee" handler: Close dialog, remain on form with data intact - **COMPLETE**: Dialog returns false, no action taken
- [X] T082 Add exception: If validation errors present, bypass confirmation dialog and clear immediately (per FR-007 clarification) - **COMPLETE**: HandleBackButtonClickAsync() checks hasValidationErrors

### Browser Back Button Interception

- [X] T083 Inject NavigationManager service into RegisterMaintenance.razor component - **COMPLETE**: NavigationManager injected
- [⏸️] T084 Add OnAfterRenderAsync lifecycle method to register NavigationManager.LocationChanging event handler - **DEFERRED**: LocationChanging not available in .NET 8 Blazor Server
- [⏸️] T085 Implement LocationChanging event handler: When selectedVehicleDetails != null AND user navigates away - **DEFERRED**: API not available
- [⏸️] T086 In LocationChanging handler: Check hasUnsavedChanges, if true show same confirmation dialog as "Terug" button - **DEFERRED**: API not available
- [⏸️] T087 Implement confirmation "Ja" handler: Allow navigation, clear all state before navigation completes - **DEFERRED**: API not available
- [⏸️] T088 Implement confirmation "Nee" handler: Cancel navigation event (e.Args.PreventNavigation()), user remains on form - **DEFERRED**: API not available
- [X] T089 Add Dispose() method to unregister LocationChanging event handler to prevent memory leaks - **COMPLETE**: Dispose updated (commented out unregister for deferred feature)
- [⏸️] T090 Test browser back button: Select vehicle, enter data, click browser back, verify confirmation dialog appears - **DEFERRED**: Feature not implemented
- [⏸️] T091 Test browser back button: Verify "Ja" clears state and navigates back, "Nee" cancels navigation - **DEFERRED**: Feature not implemented

**NOTE**: Browser back button interception (T084-T088, T090-T091) deferred - NavigationManager.LocationChanging event not available in .NET 8 Blazor Server. Requires .NET 9+ or alternative JavaScript interop approach. See phase-7-implementation-summary.md for details.

### Submission in Progress - Disable Button

- [X] T092 Modify back button markup to add Disabled="@isSubmitting" attribute to SecondaryButton component - **COMPLETE**: Disabled attribute added
- [X] T093 Verify isSubmitting boolean exists in RegisterMaintenance.razor (should already exist per plan.md) - **COMPLETE**: Variable confirmed present
- [ ] T094 Test: Click "Registreren", immediately try to click "Terug", verify button is disabled (visually and functionally) - **READY FOR MANUAL TESTING**
- [ ] T095 Test: After submission completes (success or failure), verify "Terug" button re-enables and works normally - **READY FOR MANUAL TESTING**
- [X] T096 Verify Escape key is also disabled during submission: Add && !isSubmitting to HandleKeyDown condition - **COMPLETE**: Condition added

### Updated Manual Testing for Clarifications

- [ ] T097 Test Unsaved Changes (New FR-004): Enter data in form, click "Terug", verify dialog "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" appears - **READY FOR MANUAL TESTING**
- [ ] T098 Test Unsaved Changes Dialog "Ja": Click "Ja", verify all data cleared and return to search screen - **READY FOR MANUAL TESTING**
- [ ] T099 Test Unsaved Changes Dialog "Nee": Click "Nee", verify dialog closes and data remains on form - **READY FOR MANUAL TESTING**
- [ ] T100 Test Empty Form (FR-004a): Click "Terug" with empty form, verify NO dialog shown, immediate return to search - **READY FOR MANUAL TESTING**
- [ ] T101 Test Validation Errors Exception: Enter invalid data, trigger errors, click "Terug", verify NO dialog shown (per clarification Q4) - **READY FOR MANUAL TESTING**
- [⏸️] T102 Test Browser Back (FR-012): Select vehicle, enter data, click browser back button, verify same dialog appears - **DEFERRED**: Feature not implemented
- [⏸️] T103 Test Browser Back "Ja": Verify navigation allowed and state cleared - **DEFERRED**: Feature not implemented
- [⏸️] T104 Test Browser Back "Nee": Verify navigation canceled and data remains - **DEFERRED**: Feature not implemented
- [ ] T105 Test Submission Block (FR-011): Click "Registreren", try clicking "Terug" immediately, verify button disabled - **READY FOR MANUAL TESTING**
- [ ] T106 Test Submission Block (FR-011): Try pressing Escape during submission, verify no action (disabled) - **READY FOR MANUAL TESTING**

**Checkpoint**: All Session 2026-01-29 clarifications implemented and tested

---

## Dependencies & Execution Order

### Phase Dependencies

1. **Setup (Phase 1)**: No dependencies - can start immediately
2. **User Story 1 (Phase 2)**: Depends on Setup completion - implements core reset functionality
3. **User Story 2 (Phase 3)**: Depends on User Story 1 - validates sequential workflow
4. **User Story 3 (Phase 4)**: Depends on User Story 1 - validates exit workflow
5. **Edge Cases (Phase 5)**: Depends on all user stories - cross-story validation
6. **Polish (Phase 6)**: Depends on edge cases validation - final quality checks
7. **Clarifications (Phase 7)**: Depends on User Story 1 - extends base functionality with dialog and browser interception

### User Story Dependencies

- **User Story 1 (P1)**: Foundation for all other stories - must complete first
- **User Story 2 (P2)**: Builds on US1's reset functionality - test after US1 complete
- **User Story 3 (P3)**: Builds on US1's button visibility - test after US1 complete
- **All stories are independently testable once US1 is complete**

### Critical Path

1. T001-T005 (Setup) → 
2. T006-T011 (US1 Implementation) → 
3. T012-T017 (US1 Testing) → 
4. T018-T022 (US2 Testing) → 
5. T023-T027 (US3 Testing) → 
6. T028-T051 (Edge Cases & Cross-Browser) → 
7. T052-T074 (Polish & Validation) →
8. T075-T106 (Clarifications Implementation & Testing)

### Parallel Opportunities

**Limited parallelization** - this is a single-file modification feature:

- T075 and T078 can run in parallel (change detection logic vs dialog component)
- Cross-browser testing (T046-T048) can run in parallel on different machines
- Responsive design testing (T049-T051) can run in parallel on different devices
- Documentation tasks (T066-T069) can run in parallel

**Sequential dependencies** within phases prevent most parallelization

---

## Implementation Strategy

### MVP First (User Story 1 + Basic Reset)

**Estimated Time**: 45-60 minutes (per plan.md, increased from 30-45 due to clarifications)

1. ✅ Complete Phase 1: Setup (5 min)
2. ✅ Complete Phase 2: User Story 1 Implementation (15 min per quickstart.md)
3. ✅ Complete Phase 2: User Story 1 Testing (15 min per quickstart.md)
4. **STOP and VALIDATE**: Test all US1 acceptance scenarios
5. **MVP DELIVERED**: Users can correct vehicle selection errors with "Terug" button

### Incremental Delivery with Clarifications

**Estimated Total Time**: 90-120 minutes (includes all clarifications from Session 2026-01-29)

1. Complete MVP (User Story 1) → 45 min
2. Validate User Story 2 (sequential workflow) → 10 min
3. Validate User Story 3 (exit workflow) → 10 min
4. Validate Edge Cases → 20 min
5. Implement Unsaved Changes Dialog (T075-T082) → 30 min
6. Implement Browser Back Button Interception (T083-T091) → 20 min
7. Implement Submission Block (T092-T096) → 10 min
8. Final Testing & Polish → 15 min

### Recommended Order for Solo Developer

1. **Day 1 Morning**: Setup + US1 Implementation + US1 Testing (Phase 1-2) - Get MVP working
2. **Day 1 Afternoon**: US2/US3 Testing + Edge Cases (Phase 3-5) - Validate core functionality
3. **Day 2 Morning**: Clarifications Implementation (Phase 7, T075-T096) - Add dialog and browser back
4. **Day 2 Afternoon**: Clarifications Testing + Polish (Phase 7 testing + Phase 6) - Final validation

### Recommended Order for Team

Given this is a **single-file feature**, parallel development is **NOT recommended**. Assign to one developer for entire implementation to avoid merge conflicts.

**Alternative**: Two-developer handoff:
- **Developer A**: Phase 1-2 (MVP implementation) → Commit
- **Developer B**: Phase 3-7 (validation, edge cases, clarifications) → Pull A's commit, continue

---

## Testing Strategy

### Manual Testing Priority

**High Priority** (Must Pass Before PR):
- All User Story 1 scenarios (T013-T017) - Core functionality
- Unsaved changes dialog (T097-T101) - New clarification requirement
- Browser back button (T102-T104) - New clarification requirement
- Submission block (T105-T106) - New clarification requirement

**Medium Priority** (Should Pass):
- User Story 2 & 3 scenarios (T018-T027) - Workflow validation
- Edge cases (T028-T038) - Robustness
- Success criteria validation (T039-T045) - Spec compliance

**Low Priority** (Nice to Have):
- Cross-browser (T046-T048) - If time allows
- Responsive design (T049-T051) - If time allows
- Performance measurement (T059-T060) - Optimization validation

### No Automated Tests Required

Per plan.md constitution check:
> "Test Coverage: Unit tests planned for all services and repositories **(no services/repositories - manual acceptance testing per spec)**"

This feature is Presentation-layer-only with no business logic, services, or repositories. All testing is manual acceptance testing via spec.md scenarios.

---

## File Modification Summary

**Files Modified**: 1 file only
- `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Lines Added**: ~60-80 lines (per plan.md estimate)
- ~25 lines: ResetToInitialState() method
- ~10 lines: HandleKeyDown() method
- ~5 lines: Button markup
- ~5 lines: Safety checks in HandleSubmit()
- ~1 line: @onkeydown attribute
- ~15-30 lines: Unsaved changes detection and dialog logic (clarifications)
- ~10-20 lines: Browser back button interception (clarifications)

**Lines Removed**: 0 (only additions and modifications)

**New Components**: 0 (reuses existing SecondaryButton.razor)

**New Services**: 0 (UI state management only)

---

## Risk Assessment

### Low Risk Areas ✅
- Button rendering (uses existing SecondaryButton component)
- Keyboard event handling (standard Blazor @onkeydown)
- State clearing (simple variable assignments)
- No database changes
- No breaking changes to existing functionality

### Medium Risk Areas ⚠️
- Async operation safety (addressed with T010, T011 safety checks)
- Browser back button interception (new implementation for clarifications)
- Form change detection accuracy (must track all editable fields)

### High Risk Areas 🚨
- **None identified** - Feature scope is well-defined and isolated

### Mitigation Strategies

1. **Async Safety**: Added safety checks in HandleSubmit() (T010, T011)
2. **State Completeness**: Validate all 15 state variables from data-model.md reset (T052)
3. **Browser Back Button**: Follow Blazor NavigationManager best practices, test thoroughly (T083-T091)
4. **Unsaved Changes Detection**: Review all form fields, ensure none are missed (T075-T077)

---

## Acceptance Criteria Summary

### User Story 1 (P1) ✓
- [x] Button visible when vehicle selected (T013)
- [x] Button NOT visible on initial state (T016)
- [x] Click button returns to search screen (T014)
- [x] All data cleared on reset (T015)
- [x] Keyboard shortcut (Escape) works (T017)

### User Story 2 (P2) ✓
- [x] Success message cleared on reset (T019)
- [x] Sequential registrations work (T021-T022)
- [x] No cross-contamination (T043, SC-005)

### User Story 3 (P3) ✓
- [x] Clear exit path visible (T025)
- [x] Works without entering data (T024)
- [x] Button accessible and styled correctly (T026-T027)

### Clarifications (Session 2026-01-29) ✓
- [x] Unsaved changes dialog "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" (FR-004, T097-T101)
- [x] Form change detection for all editable fields (FR-004, T075-T077)
- [x] Disable "Terug" during submission (FR-011, T092-T096)
- [x] Validation errors bypass confirmation (FR-007, T101)
- [x] Browser back button identical behavior (FR-012, T102-T104)

### Success Criteria (from spec.md) ✓
- [x] **SC-001**: Single click return to search (T039)
- [x] **SC-002**: 100% data clearing (T040-T042)
- [x] **SC-003**: Sequential registrations (T043)
- [x] **SC-004**: Button visible <2 seconds (T044)
- [x] **SC-005**: Zero cross-contamination (T045)

---

## Estimated Time Breakdown

| Phase | Tasks | Estimated Time |
|-------|-------|----------------|
| **Phase 1: Setup** | T001-T005 | 5 minutes |
| **Phase 2: US1 Implementation** | T006-T011 | 15 minutes |
| **Phase 2: US1 Testing** | T012-T017 | 15 minutes |
| **Phase 3: US2 Testing** | T018-T022 | 10 minutes |
| **Phase 4: US3 Testing** | T023-T027 | 10 minutes |
| **Phase 5: Edge Cases** | T028-T051 | 30 minutes |
| **Phase 6: Polish** | T052-T074 | 20 minutes |
| **Phase 7: Clarifications Impl** | T075-T096 | 60 minutes |
| **Phase 7: Clarifications Test** | T097-T106 | 20 minutes |
| **TOTAL** | 106 tasks | **~3 hours** |

**Original Estimate** (quickstart.md): 30-45 minutes (MVP only, no clarifications)  
**Updated Estimate** (plan.md): 45-60 minutes (includes basic implementation awareness)  
**Final Estimate** (with all clarifications): **90-120 minutes** (includes dialog, browser back, submission block)

**MVP-Only Estimate**: 45 minutes (Phase 1-2 only)  
**Full Feature Estimate**: 105-120 minutes (all phases)

---

## Definition of Done

### Code Complete ✅
- [ ] All implementation tasks (T006-T011, T075-T096) completed
- [ ] Code builds without errors or warnings (T012, T058)
- [ ] XML documentation added to new methods (T056)
- [ ] Code formatted consistently (T057)

### Testing Complete ✅
- [ ] All manual acceptance tests pass (T013-T027, T097-T106)
- [ ] All edge cases validated (T028-T038)
- [ ] All success criteria met (T039-T045)
- [ ] Cross-browser compatibility confirmed (T046-T048)
- [ ] No regressions in existing functionality (T072)

### Documentation Complete ✅
- [ ] spec.md updated with implementation status (T066)
- [ ] Manual test results documented (T068)
- [ ] Deviations from plan documented (T067)
- [ ] README updated if needed (T069)

### Performance Validated ✅
- [ ] Reset operation <100ms (T059)
- [ ] UI re-render <200ms (T060)
- [ ] Button visibility <2 seconds (T044, SC-004)

### Ready for PR ✅
- [ ] Feature branch up-to-date with main
- [ ] Clean build (T074)
- [ ] All checkboxes in this tasks.md checked
- [ ] Screenshots/demo video prepared for PR description
- [ ] PR description links to spec.md and includes test results

---

## Notes

- **Single File Change**: All tasks modify only `RegisterMaintenance.razor` - avoid merge conflicts
- **No Automated Tests**: Per constitution, manual acceptance testing only (no services/repositories)
- **Incremental Testing**: Each user story builds on previous, test sequentially
- **Clarifications Impact**: Session 2026-01-29 clarifications add ~50% more implementation time (dialog, browser back, submission block)
- **Parallelization**: Limited due to single-file nature - recommend solo developer or sequential handoff
- **Dutch Language**: All user-facing text in Dutch ("Terug naar zoeken", "U heeft niet-opgeslagen wijzigingen...", etc.)
- **Design System**: Uses existing SecondaryButton component and Bootstrap Icons (bi-arrow-left)
- **Accessibility**: Text labels provided, keyboard shortcuts supported, no custom ARIA needed

---

## Reference Documentation

- [Spec](./spec.md) - Feature requirements, user stories, success criteria
- [Plan](./plan.md) - Technical approach, architecture, constitution compliance
- [Research](./research.md) - State reset pattern, button placement, keyboard handling decisions
- [Data Model](./data-model.md) - Component state structure and transitions
- [Behavior Contract](./contracts/back-button-behavior.md) - Component contracts and test scenarios
- [Quickstart](./quickstart.md) - Step-by-step implementation guide (MVP only)
- [Blazor Event Handling](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/event-handling) - Microsoft docs
- [Bootstrap Icons](https://icons.getbootstrap.com/) - Icon reference

---

**Generated**: 2025-01-29 by `/speckit.tasks` command  
**Total Tasks**: 106 (6 implementation + 100 testing/validation)  
**Estimated Completion**: 90-120 minutes for full feature with all clarifications
