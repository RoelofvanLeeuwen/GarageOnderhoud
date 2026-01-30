# Research: Maintenance Registration Back Button

**Feature**: 005-maintenance-back-button  
**Date**: 2025-01-16  
**Phase**: Phase 0 - Research & Decisions

## State Reset Pattern in Blazor Server Components

### Decision: Private Method with Explicit State Clearing

**Rationale**: Use a private `ResetToInitialState()` method that explicitly sets each state variable to its initial value. This approach provides:

1. **Explicit Control**: Each state variable is visibly reset, making it clear what the "initial state" means
2. **Maintainability**: New state variables can be easily added to the reset logic
3. **Predictability**: No hidden side effects - all reset logic in one place
4. **Testability**: Method can be manually tested via acceptance scenarios
5. **Performance**: Direct assignment is faster than recreating component instance

**Implementation Pattern**:
```csharp
private void ResetToInitialState()
{
    // Clear search state
    searchText = string.Empty;
    searchResults.Clear();
    showAutocomplete = false;
    
    // Clear selected vehicle
    selectedVehicleDetails = null;
    
    // Clear forms
    maintenanceForm = new MaintenanceFormModel();
    vehicleForm = new VehicleFormModel();
    showNewVehicleForm = false;
    
    // Clear messages
    successMessage = null;
    errorMessage = null;
    vehicleErrorMessage = null;
    
    // Clear loading states (safety measure)
    isLoadingVehicle = false;
    isSubmitting = false;
    isCreatingVehicle = false;
    
    // Force UI update
    StateHasChanged();
}
```

### Alternatives Considered

**1. Component Re-initialization via NavigationManager**
- **Approach**: Use `NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true)` to force component reload
- **Rejected Because**: 
  - Causes full page reload, poor user experience
  - Resets scroll position and focus
  - Network overhead (even in Blazor Server)
  - Unnecessary complexity for simple state reset

**2. `OnInitialized` / `OnInitializedAsync` Re-invocation**
- **Approach**: Create a separate initialization method and call it from both `OnInitialized` and reset button
- **Rejected Because**:
  - `OnInitialized` is a lifecycle hook, not meant for manual invocation
  - Confusing semantics - appears to be initialization but is actually reset
  - No performance or clarity advantage over explicit reset method

**3. Property Initializers with Reset Flag**
- **Approach**: Use property initializers and trigger re-initialization via state flag
- **Rejected Because**:
  - Property initializers only run on component construction
  - Would require complex state management to detect "reset flag"
  - Less explicit than direct assignment

---

## Button Placement Strategy

### Decision: Positioned Below Vehicle Details Card, Above Maintenance History

**Rationale**: Button should be placed in a consistent, predictable location that:

1. **Visibility**: Always visible when vehicle is selected (primary use case)
2. **Accessibility**: Near the top of the form area (within viewport on most devices)
3. **Workflow Alignment**: Logical position for "undo vehicle selection" action
4. **Separation**: Clear visual separation from form submission buttons

**Placement Specification**:
```razor
@if (selectedVehicleDetails != null)
{
    <Card Title="Voertuiggegevens" Class="mb-4">
        <!-- Vehicle details display -->
    </Card>
    
    <!-- BACK BUTTON PLACEMENT HERE -->
    <div class="mb-4">
        <SecondaryButton OnClick="@ResetToInitialState">
            <i class="bi bi-arrow-left me-2"></i> Terug naar zoeken
        </SecondaryButton>
    </div>
    
    <!-- Maintenance History -->
    @if (selectedVehicleDetails.MaintenanceHistory.Any())
    {
        <Card Title="Onderhoudshistorie" Class="mb-4">
            ...
        </Card>
    }
    
    <!-- Maintenance Entry Form -->
    <Card Title="Nieuw Onderhoud Registreren">
        ...
    </Card>
}
```

**Responsive Behavior**:
- Mobile (<768px): Full width button for easy touch target
- Tablet/Desktop (≥768px): Auto width (content-based sizing from SecondaryButton)
- All viewports: `mb-4` spacing (consistent with card spacing)

### Alternatives Considered

**1. Top of Page (Above License Plate Search)**
- **Rejected Because**: Would be visible even when not applicable (initial state), clutters search interface

**2. Inside Vehicle Details Card Header**
- **Rejected Because**: Card headers are for titles only per design system, would break visual consistency

**3. Below Maintenance Form Submission Button**
- **Rejected Because**: Too far down the page, easy to miss, counter-intuitive placement for "go back" action

**4. Floating Action Button (FAB)**
- **Rejected Because**: Not part of existing design system, would require custom CSS, accessibility concerns

---

## Keyboard Event Handling - Escape Key

### Decision: Page-Level `@onkeydown` with Conditional Processing

**Rationale**: Blazor supports keyboard event handling via `@onkeydown` directive. For page-level shortcuts like Escape, attach to the outermost container div.

**Implementation Pattern**:
```razor
<div @onkeydown="HandleKeyDown">
    <!-- Page content -->
</div>

@code {
    private void HandleKeyDown(KeyboardEventArgs e)
    {
        // Only process Escape key when vehicle is selected
        if (e.Key == "Escape" && selectedVehicleDetails != null)
        {
            ResetToInitialState();
        }
    }
}
```

**Accessibility Considerations**:
1. **Non-Interference**: Only processes Escape when vehicle is selected (not during license plate search)
2. **Expected Behavior**: Escape key is standard for "cancel" / "go back" actions
3. **Focus Preservation**: After reset, focus can naturally fall to license plate input (browser default)
4. **Screen Reader Compatibility**: Button has visible text "Terug naar zoeken" (no aria-label needed)

### Alternatives Considered

**1. JavaScript Interop with `addEventListener`**
- **Approach**: Use JS interop to attach global keyboard listener
- **Rejected Because**:
  - Unnecessary complexity for simple key handler
  - Blazor's `@onkeydown` is sufficient and more maintainable
  - Additional JS file to manage
  - Potential memory leaks if not properly disposed

**2. `@onkeyup` Instead of `@onkeydown`**
- **Approach**: Use keyup event instead of keydown
- **Rejected Because**:
  - Less responsive (triggers after key release)
  - Keydown is standard for action shortcuts
  - No advantage for this use case

**3. Component-Level Event (on Button Only)**
- **Approach**: Attach keyboard event only to the button element
- **Rejected Because**:
  - Button already has `OnClick` handler
  - Escape should work anywhere on page when vehicle is selected
  - Page-level handler provides better UX

---

## Edge Case: Submission in Progress

### Decision: Allow Reset, Ignore Async Operation Completion

**Rationale**: If user clicks "Terug" while a maintenance submission is in progress:

1. **Immediate Reset**: Clear state immediately (don't wait for async completion)
2. **Ignore Result**: If submission completes after reset, ignore success/error (component already in initial state)
3. **Race Condition Safety**: State check in `HandleSubmit` callback (`if (selectedVehicleDetails == null) return;`)

**Implementation Pattern**:
```csharp
private async Task HandleSubmit()
{
    if (selectedVehicleDetails == null)
    {
        errorMessage = "Geen voertuig geselecteerd.";
        return;
    }

    isSubmitting = true;
    errorMessage = null;
    successMessage = null;
    StateHasChanged();

    try
    {
        var createDto = new MaintenanceRecordCreateDto
        {
            VehicleId = selectedVehicleDetails.Id,
            Headline = maintenanceForm.Headline,
            WorkDescription = maintenanceForm.WorkDescription,
            MaterialsUsed = maintenanceForm.MaterialsUsed
        };

        var result = await MaintenanceRecordService.CreateAsync(createDto);
        
        // SAFETY CHECK: If user clicked "Terug" during submission,
        // selectedVehicleDetails will be null - don't update state
        if (selectedVehicleDetails == null)
        {
            return; // User already left this context
        }
        
        successMessage = "Onderhoud succesvol geregistreerd";
        maintenanceForm = new MaintenanceFormModel();
        selectedVehicleDetails = await VehicleService.GetVehicleDetailsAsync(selectedVehicleDetails.Id);
    }
    catch (Exception ex)
    {
        // Only show error if still in context
        if (selectedVehicleDetails != null)
        {
            Logger.LogError(ex, "Error creating maintenance record");
            errorMessage = "Kon niet opslaan, probeer opnieuw.";
        }
    }
    finally
    {
        isSubmitting = false;
        StateHasChanged();
    }
}
```

**Rationale for "Allow Reset During Submission"**:
- User intent is clear: they want to go back, regardless of ongoing operations
- Blocking the reset would be frustrating and confusing
- Async operation will complete safely (error is caught, success is ignored if context lost)
- No data corruption risk (database transaction completes or fails independently)

### Alternatives Considered

**1. Disable "Terug" Button During Submission**
- **Approach**: Add `Disabled="@isSubmitting"` to button
- **Rejected Because**:
  - Poor UX - user should always be able to cancel/go back
  - Doesn't solve keyboard shortcut (Escape key)
  - Creates confusion: "Why can't I go back?"

**2. Show Confirmation Dialog if Submission in Progress**
- **Approach**: Detect `isSubmitting` and show "Are you sure?" modal
- **Rejected Because**:
  - Over-engineered for simple state reset
  - No data loss risk (form data is already submitted to server)
  - Adds UI complexity (modal component)
  - Not mentioned in spec requirements

**3. Cancel Async Operation on Reset**
- **Approach**: Use `CancellationToken` to abort HTTP request
- **Rejected Because**:
  - Server-side operation may still complete (cancellation isn't guaranteed)
  - Adds complexity to service layer (need to thread CancellationToken through)
  - No benefit: letting operation complete is safer than aborting mid-flight
  - Spec doesn't require this behavior

---

## Edge Case: Unsaved Changes Warning

### Decision: No Confirmation Dialog

**Rationale**: Do NOT show "unsaved changes" warning when user clicks "Terug". This decision is based on:

1. **Spec Alignment**: Spec does not mention unsaved changes handling or confirmation dialogs
2. **Use Case Priority**: P1 use case is "Correct Vehicle Selection Error" - user explicitly wants to discard data
3. **Workflow Assumption**: If user is clicking "Terug", they have already mentally decided to abandon the form
4. **Simplicity**: Confirmation dialogs add friction to the "quick exit" user story (P3)
5. **Consistency**: Other parts of the application don't have unsaved changes warnings (e.g., browser back button)

**Implementation**: `ResetToInitialState()` clears all data immediately without any confirmation prompts.

### Alternatives Considered

**1. Show Confirmation if Form Has Data**
- **Approach**: Check if `maintenanceForm.Headline` or other fields are non-empty, show dialog
- **Rejected Because**:
  - Not required by spec
  - Adds friction to P1 use case (user wants to correct mistake quickly)
  - Over-engineering for simple reset functionality
  - Would require modal component implementation

**2. Auto-Save Draft Before Reset**
- **Approach**: Save form data to browser localStorage before resetting
- **Rejected Because**:
  - Not required by spec
  - Spec explicitly states "100% data clearing guarantee" (SC-002)
  - Would require localStorage management and recovery UI
  - YAGNI violation (You Aren't Gonna Need It)

---

## Icon Selection for Button

### Decision: Bootstrap Icons `bi-arrow-left`

**Rationale**: Use Bootstrap Icons (already included in project) with left arrow icon:

1. **Existing Dependency**: Bootstrap Icons already used in project (verified in design system research)
2. **Semantic Clarity**: Left arrow universally means "go back" / "previous"
3. **Accessibility**: Icon paired with text label "Terug naar zoeken" (not icon-only)
4. **Consistency**: Other buttons in system use Bootstrap Icons

**HTML**:
```html
<i class="bi bi-arrow-left me-2"></i> Terug naar zoeken
```

**Spacing**: `me-2` (margin-end 2 units) provides consistent spacing between icon and text per Bootstrap conventions.

### Alternatives Considered

**1. MudBlazor Icons**
- **Approach**: Use MudBlazor's icon system (`<MudIcon Icon="@Icons.Material.Filled.ArrowBack" />`)
- **Rejected Because**:
  - Existing buttons (PrimaryButton, SecondaryButton) use Bootstrap Icons
  - Mixing icon systems creates inconsistency
  - No functional advantage

**2. No Icon (Text Only)**
- **Approach**: Just "Terug naar zoeken" text without icon
- **Rejected Because**:
  - Icon improves visual scanning and recognition
  - Other buttons in system have icons (e.g., submission button likely has icon)
  - Reduces cognitive load (icon provides instant visual cue)

---

## Summary of Research Decisions

| Aspect | Decision | Key Rationale |
|--------|----------|---------------|
| **State Reset Pattern** | Private `ResetToInitialState()` method with explicit variable clearing | Explicit control, maintainability, predictability |
| **Button Placement** | Below vehicle details card, above maintenance history | Visibility, accessibility, workflow alignment |
| **Keyboard Handling** | Page-level `@onkeydown` with Escape key | Standard Blazor event handling, no JS interop needed |
| **Submission in Progress** | Allow reset, ignore async completion | User intent is clear, no data corruption risk |
| **Unsaved Changes** | No confirmation dialog | Spec doesn't require it, aligns with use cases |
| **Button Icon** | Bootstrap Icons `bi-arrow-left` | Existing dependency, semantic clarity, consistency |
| **Button Component** | Reuse existing `SecondaryButton.razor` | Design system consistency, zero new components |
| **Button Text** | "Terug naar zoeken" | Clear action description, Dutch language requirement |

**Zero NEEDS CLARIFICATION Items**: All technical decisions resolved through analysis of existing codebase, design system research, and spec requirements.
