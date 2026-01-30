# Tasks: Responsive Design System

**Input**: Design documents from `/specs/001-responsive-design-system/`
**Prerequisites**: plan.md, spec.md (6 user stories), research.md, data-model.md, contracts/service-interfaces.md, quickstart.md

**Tests**: Unit tests are MANDATORY per constitution for all services and repositories. Tests follow TDD approach (write tests FIRST, ensure they FAIL before implementation).

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Domain**: GarageOnderhoud.Domain/
- **Application**: GarageOnderhoud.Application/
- **Infrastructure**: GarageOnderhoud.Infrastructure/
- **Presentation**: GarageOnderhoud.Presentation/
- **Tests**: GarageOnderhoud.Tests/ (application/infrastructure tests)

---

## Phase 1: Setup (MudBlazor & Foundation)

**Purpose**: Install MudBlazor component library and create foundational entities/interfaces

- [X] T001 Install MudBlazor NuGet package in GarageOnderhoud.Presentation project
- [X] T002 Add MudBlazor services to GarageOnderhoud.Presentation/Program.cs (AddMudServices)
- [X] T003 Add MudBlazor namespaces to GarageOnderhoud.Presentation/Components/_Imports.razor
- [X] T004 Update GarageOnderhoud.Presentation/Components/App.razor with MudBlazor CSS/JS references
- [X] T005 [P] Create UserPreference entity in GarageOnderhoud.Domain/Entities/UserPreference.cs (Id, Key, Value, CreatedDate, ModifyDate, DeletedDate)
- [X] T006 [P] Create ViewMode enum in GarageOnderhoud.Domain/Enums/ViewMode.cs (Grid, List)
- [X] T007 [P] Create SidebarState enum in GarageOnderhoud.Domain/Enums/SidebarState.cs (Expanded, Collapsed)
- [X] T008 [P] Create IUserPreferenceRepository interface in GarageOnderhoud.Domain/Interfaces/IUserPreferenceRepository.cs (GetByKeyAsync, UpsertAsync, DeleteAsync)

---

## Phase 2: Foundational (Data & Services Infrastructure)

**Purpose**: Core infrastructure that MUST be complete before ANY user story UI work can begin

**⚠️ CRITICAL**: No user story UI implementation can begin until this phase is complete

- [X] T009 Update AppDbContext in GarageOnderhoud.Infrastructure/Data/AppDbContext.cs with DbSet<UserPreference> and entity configuration (unique constraint on Key, soft delete filter)
- [X] T010 Create EF Core migration for UserPreference entity using dotnet ef migrations add AddUserPreferences
- [X] T011 [P] Implement UserPreferenceRepository in GarageOnderhoud.Infrastructure/Repositories/UserPreferenceRepository.cs (GetByKeyAsync, UpsertAsync, DeleteAsync)
- [X] T012 [P] Create ISessionStorageService interface in GarageOnderhoud.Application/Interfaces/ISessionStorageService.cs (GetItemAsync<T>, SetItemAsync<T>, RemoveItemAsync)
- [X] T013 [P] Implement SessionStorageService in GarageOnderhoud.Application/Services/SessionStorageService.cs (using IJSRuntime, System.Text.Json)
- [X] T014 [P] Create IUserPreferenceService interface in GarageOnderhoud.Application/Interfaces/IUserPreferenceService.cs (GetPreferenceAsync, SetPreferenceAsync, GetViewModeAsync, SetViewModeAsync)
- [X] T015 [P] Create UserPreferenceDto in GarageOnderhoud.Application/DTOs/UserPreferenceDto.cs (Key, Value properties only)
- [X] T016 Implement UserPreferenceService in GarageOnderhoud.Application/Services/UserPreferenceService.cs (validate known keys: ViewMode, SidebarState; validate values; all methods async)
- [X] T017 [P] Register IUserPreferenceRepository in GarageOnderhoud.Infrastructure/Extensions/RegisterInfrastructure.cs
- [X] T018 [P] Register IUserPreferenceService and ISessionStorageService in GarageOnderhoud.Application/Extensions/RegisterApplication.cs
- [X] T019 [P] Create DesignTokens.razor in GarageOnderhoud.Presentation/Components/Shared/DesignTokens.razor (empty component)
- [X] T020 Create DesignTokens.razor.css in GarageOnderhoud.Presentation/Components/Shared/DesignTokens.razor.css (CSS variables: colors, spacing, radius, shadows, breakpoints)

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Desktop User Accesses Modern Dashboard Interface (Priority: P1) 🎯 MVP

**Goal**: Desktop users see a modern, professional interface with dark navigation sidebar, clean white content area, and organized card-based layouts

**Independent Test**: Open application in desktop browser (1920x1080) and verify that navigation sidebar appears on left with dark styling, main content area displays with light background, and all UI components use modern design tokens (colors, spacing, typography, rounded corners)

### Tests for User Story 1 (MANDATORY per Constitution) ⚠️

> **NOTE: Write these tests FIRST, ensure they FAIL before implementation**

- [X] T021 [P] [US1] Unit test for UserPreferenceService in GarageOnderhoud.Tests/Application.Tests/Services/UserPreferenceServiceTests.cs (test GetPreferenceAsync, SetPreferenceAsync, GetViewModeAsync, SetViewModeAsync with valid/invalid inputs)
- [X] T022 [P] [US1] Unit test for UserPreferenceRepository in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/UserPreferenceRepositoryTests.cs (test GetByKeyAsync, UpsertAsync, DeleteAsync with in-memory SQLite)

### Implementation for User Story 1

- [X] T023 [US1] Update MainLayout.razor in GarageOnderhoud.Presentation/Components/Layout/MainLayout.razor with MudLayout, MudAppBar, MudDrawer structure (inject ISessionStorageService, load sidebar state in OnAfterRenderAsync)
- [X] T024 [US1] Create MainLayout.razor.css in GarageOnderhoud.Presentation/Components/Layout/MainLayout.razor.css (responsive media queries for desktop ≥1024px)
- [X] T025 [US1] Update NavMenu.razor in GarageOnderhoud.Presentation/Components/Layout/NavMenu.razor with MudNavMenu and MudNavLink components
- [X] T026 [US1] Create NavMenu.razor.css in GarageOnderhoud.Presentation/Components/Layout/NavMenu.razor.css (dark sidebar styling using --color-sidebar-bg variable)
- [X] T027 [US1] Include DesignTokens component at top of MainLayout.razor
- [X] T028 [US1] Add XML documentation (English) to IUserPreferenceService, UserPreferenceService, IUserPreferenceRepository, UserPreferenceRepository

**Checkpoint**: At this point, User Story 1 should be fully functional - desktop users see modern layout with dark sidebar, light content, and consistent design tokens

---

## Phase 4: User Story 2 - Tablet User Accesses Responsive Interface (Priority: P2)

**Goal**: Tablet users see an optimized interface where the sidebar can collapse to provide more screen space, touch-friendly controls, and responsive card grids

**Independent Test**: Open application on tablet (768px to 1024px width) or resize desktop browser to tablet dimensions, verify sidebar becomes collapsible, card grids adjust to 2 columns, and all interactive elements are touch-friendly (minimum 44px touch targets)

### Implementation for User Story 2

- [X] T029 [P] [US2] Add tablet responsive media queries to MainLayout.razor.css (768px-1023px: collapsible sidebar)
- [X] T030 [P] [US2] Add tablet breakpoint handling to NavMenu.razor.css (icon-only collapsed state or hamburger menu)
- [X] T031 [US2] Update MudDrawer in MainLayout.razor with responsive breakpoint behavior (auto-collapse on tablet)
- [X] T032 [US2] Implement toggle sidebar method in MainLayout.razor.cs that saves state to SessionStorageService
- [X] T033 [US2] Add sidebar expand/collapse animation to MainLayout.razor.css (smooth transition 150-300ms)
- [X] T034 [US2] Verify all interactive elements meet 44x44px touch target minimum using CSS (--touch-target-min variable)
- [X] T035 [US2] Add auto-collapse on outside tap for tablet sidebar in MainLayout.razor

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently - desktop shows fixed sidebar, tablet shows collapsible sidebar

---

## Phase 5: User Story 3 - Mobile User Accesses Fully Responsive Mobile Interface (Priority: P2)

**Goal**: Mobile users see a fully mobile-optimized interface where sidebar is hidden by default, cards stack vertically in single column, and all features remain accessible through mobile-friendly navigation

**Independent Test**: Open application on mobile device (320px to 767px width) and verify that navigation is hidden behind hamburger menu, all content displays in single-column layouts, and interface remains usable with thumb-friendly touch targets

### Implementation for User Story 3

- [X] T036 [P] [US3] Add mobile responsive media queries to MainLayout.razor.css (<768px: hide sidebar, show hamburger)
- [X] T037 [P] [US3] Add mobile breakpoint handling to NavMenu.razor.css (full-screen overlay navigation)
- [X] T038 [US3] Update MudDrawer in MainLayout.razor with mobile overlay mode (slide in from left)
- [X] T039 [US3] Add hamburger menu icon to MudAppBar in MainLayout.razor (visible only on mobile)
- [X] T040 [US3] Implement mobile navigation close on menu item select in MainLayout.razor
- [X] T041 [US3] Make top navigation bar sticky on mobile in MainLayout.razor.css (position: sticky)
- [X] T042 [US3] Verify single-column card stacking on mobile (all grids become 1 column) in global app.css

**Checkpoint**: All responsive breakpoints (desktop, tablet, mobile) should now work independently - sidebar behavior adapts to viewport size

---

## Phase 6: User Story 4 - User Interacts with Modern UI Components (Priority: P1)

**Goal**: Users interact with consistently styled modern UI components (search inputs, buttons, cards, filters) that provide visual feedback and maintain design system aesthetic

**Independent Test**: Navigate through key application workflows (vehicle search, maintenance record filtering, form submission) and verify all UI components match design specifications - buttons have correct colors and hover states, inputs show proper icon alignment and focus states, cards display consistent shadows and borders

### Implementation for User Story 4

- [X] T043 [P] [US4] Create PrimaryButton.razor in GarageOnderhoud.Presentation/Components/Shared/PrimaryButton.razor (wrapper for MudButton with Variant.Filled, Color.Primary)
- [X] T044 [P] [US4] Create PrimaryButton.razor.css in GarageOnderhoud.Presentation/Components/Shared/PrimaryButton.razor.css (indigo background, white text, hover state)
- [X] T045 [P] [US4] Create SecondaryButton.razor in GarageOnderhoud.Presentation/Components/Shared/SecondaryButton.razor (wrapper for MudButton with Variant.Outlined)
- [X] T046 [P] [US4] Create SecondaryButton.razor.css in GarageOnderhoud.Presentation/Components/Shared/SecondaryButton.razor.css (outlined style, transparent background, hover state)
- [X] T047 [P] [US4] Create Card.razor in GarageOnderhoud.Presentation/Components/Shared/Card.razor (wrapper for MudCard with Elevation, rounded corners)
- [X] T048 [P] [US4] Create Card.razor.css in GarageOnderhoud.Presentation/Components/Shared/Card.razor.css (white background, 8px radius, subtle shadow, 16-24px padding)
- [X] T049 [P] [US4] Create SearchInput.razor in GarageOnderhoud.Presentation/Components/Shared/SearchInput.razor (wrapper for MudTextField with magnifying glass icon, rounded border)
- [X] T050 [P] [US4] Create SearchInput.razor.css in GarageOnderhoud.Presentation/Components/Shared/SearchInput.razor.css (left-aligned icon, focus state with colored border)
- [X] T051 [US4] Update Home.razor in GarageOnderhoud.Presentation/Components/Pages/Home.razor to use Card components for content layout
- [X] T052 [US4] Update RegisterMaintenance.razor in GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor to use PrimaryButton, SecondaryButton, SearchInput components
- [X] T053 [US4] Update Counter.razor in GarageOnderhoud.Presentation/Components/Pages/Counter.razor to use PrimaryButton component
- [X] T054 [US4] Update Weather.razor in GarageOnderhoud.Presentation/Components/Pages/Weather.razor to use Card components for weather data display
- [X] T055 [US4] Verify all components use design tokens (CSS variables) consistently across pages
- [X] T056 [US4] Verify all hover states work correctly (color changes, shadows) on pointer devices

**Checkpoint**: All existing pages should now use design system components with consistent styling, hover states, and visual feedback

---

## Phase 7: User Story 5 - User Switches Between Grid and List View Layouts (Priority: P3)

**Goal**: Users can toggle between grid and list views for browsing content, with preference persisting across browser sessions

**Independent Test**: Navigate to a page with multiple items, click grid/list toggle buttons, verify layout switches smoothly while maintaining all data visibility and responsive behavior, preference persists after browser close/reopen

### Tests for User Story 5 (MANDATORY per Constitution) ⚠️

> **NOTE: These tests should already exist from Phase 3 (T021, T022) but verify they cover view mode scenarios**

- [X] T057 [US5] Verify UserPreferenceServiceTests covers GetViewModeAsync and SetViewModeAsync scenarios
- [X] T058 [US5] Verify UserPreferenceRepositoryTests covers view mode preference upsert and retrieval

### Implementation for User Story 5

- [X] T059 [P] [US5] Create ViewToggle.razor in GarageOnderhoud.Presentation/Components/Shared/ViewToggle.razor (grid/list toggle buttons with icons)
- [X] T060 [P] [US5] Create ViewToggle.razor.css in GarageOnderhoud.Presentation/Components/Shared/ViewToggle.razor.css (toggle button styling, active state)
- [X] T061 [US5] Inject IUserPreferenceService in ViewToggle.razor and implement toggle click handlers (call SetViewModeAsync)
- [X] T062 [US5] Add ViewToggle component to pages with list/grid views (e.g., future vehicle list, maintenance records)
- [X] T063 [US5] Implement grid view layout using MudGrid with responsive breakpoints (xs=12, sm=6, md=4, lg=3)
- [X] T064 [US5] Implement list view layout using single-column dense format with expanded information
- [X] T065 [US5] Add conditional rendering based on current view mode (load from GetViewModeAsync in OnInitializedAsync)
- [X] T066 [US5] Verify view mode persists across page navigation and browser sessions (database storage)
- [X] T067 [US5] Ensure mobile automatically displays single-column regardless of toggle state (<768px)

**Checkpoint**: View mode toggle should work independently, persist across sessions, and respect mobile breakpoint constraints

---

## Phase 8: User Story 6 - User Navigates with Breadcrumb Trail (Priority: P3)

**Goal**: Users see breadcrumb navigation trail showing current page hierarchy, allowing quick navigation to parent sections

**Independent Test**: Navigate through multiple levels of application, verify breadcrumbs appear at top of content area showing current path, clicking any breadcrumb segment navigates to that level

### Implementation for User Story 6

- [X] T068 [P] [US6] Create Breadcrumb.razor in GarageOnderhoud.Presentation/Components/Shared/Breadcrumb.razor (wrapper for MudBreadcrumbs)
- [X] T069 [P] [US6] Create Breadcrumb.razor.css in GarageOnderhoud.Presentation/Components/Shared/Breadcrumb.razor.css (subtle gray text, current page darker/highlighted)
- [X] T070 [US6] Add breadcrumb navigation to all pages (Home, RegisterMaintenance, Counter, Weather) showing hierarchy
- [X] T071 [US6] Implement mobile breadcrumb truncation (ellipsis for middle sections, preserve first/last) in Breadcrumb.razor.css
- [X] T072 [US6] Verify breadcrumb click navigation works correctly to parent sections

**Checkpoint**: All user stories should now be independently functional with breadcrumb navigation enhancing UX

---

## Phase 9: Testing & Validation (Priority: P1)

**Purpose**: Validate performance, accessibility, and functionality across all user stories

- [X] T073 [P] Run all unit tests (UserPreferenceServiceTests, UserPreferenceRepositoryTests) and verify 100% pass rate
- [X] T074 [P] Chrome DevTools performance test on desktop (measure FCP <1s, LCP <2s, CLS = 0)
- [X] T075 [P] Chrome DevTools performance test on mobile with Fast 3G throttling (measure FCP <1.5s, LCP <3s, CLS = 0)
- [X] T076 [P] Lighthouse accessibility audit (verify WCAG AA compliance: 4.5:1 text contrast, 3:1 large text contrast)
- [X] T077 [P] Verify all interactive elements meet 44x44px minimum touch target on mobile/tablet (use Chrome DevTools touch target issues)
- [X] T078 [P] Manual keyboard navigation testing (verify tab order, focus indicators visible)
- [X] T079 [P] Test responsive breakpoints manually (resize browser from 320px to 1920px, verify smooth transitions)
- [X] T080 [P] Test browser zoom levels (verify functionality at 100%, 125%, 150%, 200% zoom)
- [X] T081 [P] Cross-browser testing (Chrome, Firefox, Edge - verify consistent behavior)
- [X] T082 Document performance metrics in quickstart.md (record actual FCP, LCP, CLS values)

**Checkpoint**: All performance, accessibility, and functionality criteria met across all breakpoints and browsers

---

## Phase 10: Polish & Cross-Cutting Concerns

**Purpose**: Final improvements affecting multiple user stories

- [X] T083 [P] Code cleanup and refactoring (ensure no business logic in Blazor components, only service calls)
- [X] T084 [P] Verify all async methods have Async suffix (UserPreferenceService, SessionStorageService, repositories)
- [X] T085 [P] Verify all XML documentation is in English (services, repositories, interfaces)
- [X] T086 [P] Update global app.css in GarageOnderhoud.Presentation/wwwroot/app.css with responsive utilities
- [X] T087 [P] Security review (input validation in UserPreferenceService, error messages don't leak sensitive data)
- [X] T088 [P] Performance optimization (review component re-renders, optimize session storage calls)
- [X] T089 [P] Update README.md with design system usage guide and component library documentation
- [X] T090 Final build validation (dotnet build - all projects build without warnings or errors)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user story UI work
- **User Stories (Phases 3-8)**: All depend on Foundational phase completion
  - User Story 1 (P1 - Desktop): Can start after Foundational
  - User Story 2 (P2 - Tablet): Depends on User Story 1 (builds on MainLayout)
  - User Story 3 (P2 - Mobile): Depends on User Story 1 (builds on MainLayout)
  - User Story 4 (P1 - Components): Can start after Foundational (parallel with US1)
  - User Story 5 (P3 - View Toggle): Depends on Foundational (uses UserPreferenceService)
  - User Story 6 (P3 - Breadcrumbs): Can start after Foundational (independent component)
- **Testing & Validation (Phase 9)**: Depends on all P1 user stories complete (US1, US4)
- **Polish (Phase 10)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1 - Desktop)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P2 - Tablet)**: Depends on US1 MainLayout structure - extends with responsive behavior
- **User Story 3 (P2 - Mobile)**: Depends on US1 MainLayout structure - extends with mobile behavior
- **User Story 4 (P1 - Components)**: Can run in parallel with US1 - creates reusable components
- **User Story 5 (P3 - View Toggle)**: Depends on Foundational services - independently testable
- **User Story 6 (P3 - Breadcrumbs)**: Independent - can run after Foundational

### Within Each User Story

- Tests MUST be written and FAIL before implementation (per constitution - T021, T022)
- Domain entities/enums before repository interfaces (T005-T008 before T011)
- Repository interfaces before implementations (T008 before T011)
- Service interfaces before implementations (T012, T014 before T013, T016)
- Services registered in DI before UI usage (T017, T018 before T023)
- All methods performing I/O MUST use async/await with Async suffix
- XML documentation MUST be added to all services and repositories (English)

### Parallel Opportunities

- **Phase 1 Setup**: T005, T006, T007, T008 can run in parallel (different entity/enum files)
- **Phase 2 Foundational**: T011-T020 can run in parallel (different services, CSS)
- **Phase 3 US1 Tests**: T021, T022 can run in parallel (different test files)
- **Phase 6 US4 Components**: T043-T050 can run in parallel (different component files)
- **Phase 6 US4 Page Updates**: T051-T054 can run in parallel (different page files)
- **Phase 9 Testing**: T073-T081 can run in parallel (different validation types)
- **Phase 10 Polish**: T083-T089 can run in parallel (different concerns)

**User Stories in Parallel** (if team capacity allows):
- After Foundational complete: US1 + US4 can run in parallel (different files)
- After US1 complete: US2 + US3 can run in parallel (different responsive breakpoints)
- After Foundational complete: US5 + US6 can run in parallel (independent features)

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together (Phase 3):
Task T021: "Unit test for UserPreferenceService in GarageOnderhoud.Tests/Application.Tests/Services/UserPreferenceServiceTests.cs"
Task T022: "Unit test for UserPreferenceRepository in GarageOnderhoud.Tests/Infrastructure.Tests/Repositories/UserPreferenceRepositoryTests.cs"

# After tests pass, these UI tasks can run in parallel:
# (None - US1 MainLayout tasks are sequential due to same file dependencies)
```

---

## Implementation Strategy

### MVP First (User Stories 1 + 4 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1 (Desktop Layout)
4. Complete Phase 6: User Story 4 (Modern Components)
5. **STOP and VALIDATE**: Test desktop layout with modern components independently
6. Deploy/demo if ready - **MVP delivers modern desktop interface**

### Incremental Delivery (Priority Order)

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 (Desktop) → Test independently → Deploy/Demo (P1 MVP!)
3. Add User Story 4 (Components) → Test independently → Deploy/Demo (P1 complete)
4. Add User Story 2 (Tablet) → Test independently → Deploy/Demo (P2 partial)
5. Add User Story 3 (Mobile) → Test independently → Deploy/Demo (P2 complete)
6. Add User Story 5 (View Toggle) → Test independently → Deploy/Demo (P3 partial)
7. Add User Story 6 (Breadcrumbs) → Test independently → Deploy/Demo (P3 complete)
8. Each story adds value without breaking previous stories

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - **Developer A**: User Story 1 (Desktop Layout)
   - **Developer B**: User Story 4 (Reusable Components)
   - After US1 complete:
     - **Developer A**: User Story 2 (Tablet)
     - **Developer C**: User Story 5 (View Toggle)
3. After US1 complete:
   - **Developer B**: User Story 3 (Mobile)
   - **Developer C**: User Story 6 (Breadcrumbs)
4. Stories complete and integrate independently

---

## Task Count Summary

- **Total Tasks**: 90
- **Phase 1 (Setup)**: 8 tasks
- **Phase 2 (Foundational)**: 12 tasks
- **Phase 3 (US1 - Desktop)**: 8 tasks
- **Phase 4 (US2 - Tablet)**: 7 tasks
- **Phase 5 (US3 - Mobile)**: 7 tasks
- **Phase 6 (US4 - Components)**: 14 tasks
- **Phase 7 (US5 - View Toggle)**: 11 tasks
- **Phase 8 (US6 - Breadcrumbs)**: 5 tasks
- **Phase 9 (Testing)**: 10 tasks
- **Phase 10 (Polish)**: 8 tasks

**Parallelizable Tasks**: 41 tasks marked [P] can run in parallel (45.6% of total)

**Independent Test Criteria**:
- **US1**: Desktop browser test (1920x1080) - sidebar dark, content light, design tokens applied
- **US2**: Tablet browser test (768-1024px) - sidebar collapsible, 2-column grids, 44px touch targets
- **US3**: Mobile browser test (320-767px) - sidebar behind hamburger, single column, thumb-friendly
- **US4**: Component workflow test - search, filter, submit use consistent styled components
- **US5**: View toggle test - grid/list switch persists across sessions
- **US6**: Breadcrumb test - hierarchy displayed, click navigation works

**Suggested MVP Scope**: Phase 1 + Phase 2 + Phase 3 (US1) + Phase 6 (US4) = Modern desktop interface with reusable components (28 tasks)

---

## Notes

- [P] tasks = different files, no dependencies, can run in parallel
- [Story] label maps task to specific user story for traceability (US1-US6)
- Each user story should be independently completable and testable
- Tests written FIRST, ensure they FAIL before implementation (TDD approach)
- All async methods MUST have Async suffix (per constitution)
- All XML documentation MUST be in English (per constitution)
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- MudBlazor breakpoints (xs, sm, md, lg) used for grids, custom CSS breakpoints (768px, 1024px) for layout
- Session storage for sidebar state (resets on browser close), database for view mode (persists across sessions)
