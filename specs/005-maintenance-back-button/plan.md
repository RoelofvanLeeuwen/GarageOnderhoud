# Implementation Plan: Maintenance Registration Back Button

**Branch**: `005-maintenance-back-button` | **Date**: 2025-01-16 | **Spec**: [spec.md](./spec.md)
**Input**: Feature specification from `/specs/005-maintenance-back-button/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/commands/plan.md` for the execution workflow.

## Summary

This feature adds a "Terug" (Back) button to the RegisterMaintenance.razor page that allows users to reset the page to its initial state (license plate search screen). The button provides three key workflows: correcting vehicle selection errors (P1), registering multiple vehicles sequentially (P2), and graceful exit from maintenance registration (P3).

**Technical Approach**: Component-based state management with a state reset method that clears all form data, selected vehicle, and messages. The button will use the existing SecondaryButton component styled with MudBlazor design tokens, positioned prominently near the vehicle details card. Keyboard accessibility via Escape key will be implemented using Blazor's `@onkeydown` event handling.

## Technical Context

**Language/Version**: .NET 8 (C# 12)  
**Primary Framework**: Blazor Web App (Interactive Server, Global render mode)  
**Database**: N/A (no database changes required - UI-only feature)  
**Dependency Injection**: N/A (no new services required)  
**Testing**: Manual testing via acceptance scenarios in spec  
**Project Architecture**: Presentation layer only - no Application/Infrastructure changes  
**UI Components**: MudBlazor design system with custom SecondaryButton component  
**Performance Goals**: Button click response <100ms, state reset <200ms  
**Constraints**: Must preserve existing page functionality, zero data persistence after reset  
**Scale/Scope**: Single-user interaction, affects only RegisterMaintenance.razor page  

**Existing State Variables** (from RegisterMaintenance.razor analysis):
- `searchText` (string): License plate search input
- `selectedVehicleDetails` (VehicleDetailsDto?): Currently selected vehicle
- `maintenanceForm` (MaintenanceFormModel): Maintenance entry form data
- `vehicleForm` (VehicleFormModel): New vehicle registration form data
- `successMessage` (string?): Success notification after registration
- `errorMessage` (string?): Error notification
- `vehicleErrorMessage` (string?): Vehicle form-specific error
- `showNewVehicleForm` (bool): Toggle for new vehicle registration form
- `showAutocomplete` (bool): Autocomplete dropdown visibility
- `searchResults` (List<VehicleSearchResultDto>): Autocomplete results

**Required State Reset**: All of the above must be cleared/reset to initial values

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

Based on Auto Onderhoud Blazor Constitution v1.0.0:

- [x] **Clean Architecture**: Feature design follows Domain → Application → Infrastructure → Presentation structure (Presentation layer only, no cross-layer changes)
- [x] **Repository Pattern**: All data access goes through repository interfaces (no data access in this feature)
- [x] **Entity Base Standard**: All new entities include `Guid Id`, `CreatedDate`, `ModifyDate`, `DeletedDate` (no new entities)
- [x] **Async-First**: All I/O operations use async/await with `Async` method suffix (no I/O operations - UI state only)
- [x] **Thin UI Layer**: No business logic in Blazor components; only service interface calls (state management is UI concern, not business logic)
- [x] **Test Coverage**: Unit tests planned for all services and repositories (no services/repositories - manual acceptance testing per spec)
- [x] **English Codebase**: All code, class names, methods in English; XML docs in English (method: `ResetToInitialState`, comments in English)
- [x] **XML Documentation**: Public services, interfaces, repositories documented (private methods in component - XML docs added per quickstart.md)
- [x] **Naming Conventions**: Interfaces prefixed with `I`, DTOs suffixed with `Dto`, async methods with `Async` (no async methods, no interfaces/DTOs)
- [x] **Error Handling**: Centralized error display planned in Presentation layer (existing error handling preserved, cleared on reset)
- [x] **Nullability**: Enabled in all projects (already enabled in Presentation project)

**Complexity Violations**: None - this is a simple UI-only feature requiring no architectural complexity

**Post-Design Re-evaluation (Phase 1 Complete)**:
- ✅ All constitution principles satisfied
- ✅ No new architectural complexity introduced
- ✅ Design artifacts complete: research.md, data-model.md, contracts/back-button-behavior.md, quickstart.md
- ✅ Agent context updated with .NET 8 (C# 12) technology
- ✅ Ready for Phase 2 (task generation via `/speckit.tasks` command)

## Project Structure

### Documentation (this feature)

```text
specs/005-maintenance-back-button/
├── spec.md              # Feature specification (input)
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output - component interaction patterns
├── data-model.md        # Phase 1 output - state structure documentation
├── quickstart.md        # Phase 1 output - implementation guide
├── contracts/           # Phase 1 output - component behavior contract
│   └── back-button-behavior.md
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
GarageOnderhoud.sln

GarageOnderhoud.Presentation/
├── Components/
│   ├── Pages/
│   │   └── RegisterMaintenance.razor        # MODIFIED: Add back button, ResetToInitialState method, keyboard handler
│   ├── Shared/
│   │   └── SecondaryButton.razor            # EXISTING: Reused for "Terug" button (no changes)
│   └── _Imports.razor                       # EXISTING: No changes needed
└── Program.cs                               # EXISTING: No changes needed

# No changes to Domain, Application, Infrastructure, or Tests projects
```

**Structure Decision**: Single-file change in Presentation layer. The RegisterMaintenance.razor component will be modified to:
1. Add a `ResetToInitialState()` method to clear all state variables
2. Add a "Terug" button using the existing `SecondaryButton` component
3. Add keyboard event handler for Escape key support
4. Conditionally show/hide button based on `selectedVehicleDetails != null`

**Rationale**: This feature is purely presentational with no business logic, data persistence, or service layer involvement. All required functionality exists within component state management, aligning with Blazor's component-centric architecture and the constitution's "Thin UI Layer" principle (state management is a valid UI concern).

## Complexity Tracking

> **No violations - section not applicable**

This feature has zero complexity violations. It is a simple UI enhancement that:
- Adds one button component (using existing SecondaryButton)
- Adds one state reset method (pure UI state management)
- Adds one keyboard event handler (standard Blazor event handling)
- Requires no new services, repositories, entities, or cross-layer dependencies
- Follows all constitution principles without exception
