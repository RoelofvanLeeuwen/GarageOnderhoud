# Back Button Behavior Contract

**Feature**: 005-maintenance-back-button  
**Component**: RegisterMaintenance.razor  
**Date**: 2025-01-16

## Component Interface

### New Public Methods

None - `ResetToInitialState()` is a private method.

### New Event Handlers

#### `ResetToInitialState()`
```csharp
/// <summary>
/// Resets the page to its initial state (license plate search screen).
/// Clears all vehicle selection, form data, messages, and loading states.
/// </summary>
private void ResetToInitialState()
```

**Preconditions**: None  
**Postconditions**:
- `selectedVehicleDetails` is `null`
- `searchText` is empty string
- `searchResults` is empty list
- `showAutocomplete` is `false`
- `maintenanceForm` is new instance
- `vehicleForm` is new instance
- `showNewVehicleForm` is `false`
- `successMessage` is `null`
- `errorMessage` is `null`
- `vehicleErrorMessage` is `null`
- All loading states are `false`
- `StateHasChanged()` has been called

**Side Effects**: Forces UI re-render via `StateHasChanged()`

#### `HandleKeyDown(KeyboardEventArgs e)`
```csharp
/// <summary>
/// Handles keyboard shortcuts for the page.
/// Processes Escape key to reset to initial state when vehicle is selected.
/// </summary>
/// <param name="e">Keyboard event arguments</param>
private void HandleKeyDown(KeyboardEventArgs e)
```

**Preconditions**: None  
**Postconditions**:
- If `e.Key == "Escape"` AND `selectedVehicleDetails != null`: `ResetToInitialState()` is called
- Otherwise: No action

**Side Effects**: May invoke `ResetToInitialState()` based on conditions

## UI Rendering Contract

### Button Visibility

```razor
@if (selectedVehicleDetails != null)
{
    <!-- Back button is rendered here -->
}
```

**Condition**: Button MUST be rendered if and only if `selectedVehicleDetails != null`

**Invariant**: Button is NEVER visible on initial license plate search screen (per FR-002)

### Button Markup

```razor
<div class="mb-4">
    <SecondaryButton OnClick="@ResetToInitialState">
        <i class="bi bi-arrow-left me-2"></i> Terug naar zoeken
    </SecondaryButton>
</div>
```

**Properties**:
- **Component**: `SecondaryButton` (existing shared component)
- **Event**: `OnClick` bound to `ResetToInitialState`
- **Icon**: Bootstrap Icons `bi-arrow-left` with `me-2` spacing
- **Text**: "Terug naar zoeken" (Dutch for "Back to search")
- **Container**: `<div class="mb-4">` for consistent spacing with cards

**Accessibility**:
- Text label is explicit (screen reader friendly)
- Icon is decorative (paired with text, not icon-only)
- Click handler is standard button interaction
- No custom aria-label needed (text is self-explanatory)

### Keyboard Event Handler Attachment

```razor
<div @onkeydown="HandleKeyDown">
    <!-- All page content -->
</div>
```

**Scope**: Page-level keyboard event handling  
**Events Processed**: `keydown` events (not `keyup`)  
**Active Keys**: Escape key only (when `selectedVehicleDetails != null`)

## Behavioral Contracts

### Contract 1: Initial State Reset

**Given**: User has selected a vehicle and is viewing the maintenance registration form  
**When**: User clicks the "Terug naar zoeken" button  
**Then**:
1. All state variables are reset to initial values (as defined in data-model.md)
2. Page displays license plate search input field
3. Vehicle details card is hidden
4. Maintenance form is hidden
5. Any success/error messages are cleared

**Acceptance Criteria**: Maps to User Story 1, Scenario 1 in spec.md

### Contract 2: Post-Registration Reset

**Given**: User has successfully registered maintenance and sees success message  
**When**: User clicks the "Terug naar zoeken" button  
**Then**:
1. Success message is cleared
2. Page returns to initial license plate search screen
3. License plate input is empty
4. No vehicle is selected

**Acceptance Criteria**: Maps to User Story 2, Scenarios 1 and 3 in spec.md

### Contract 3: Keyboard Shortcut

**Given**: User has selected a vehicle and is viewing the maintenance registration form  
**When**: User presses the Escape key  
**Then**:
1. Same behavior as clicking the "Terug naar zoeken" button
2. All state is reset to initial values
3. Page displays license plate search input field

**Acceptance Criteria**: Supports FR-009 (keyboard accessibility requirement implied by spec)

### Contract 4: No Interference with Initial State

**Given**: User is on the initial license plate search screen (no vehicle selected)  
**When**: User observes the page  
**Then**:
1. "Terug naar zoeken" button is NOT visible
2. Pressing Escape key has no effect (no state to reset)

**Acceptance Criteria**: Maps to User Story 1, Scenario 4 in spec.md (FR-002)

### Contract 5: Submission in Progress

**Given**: User has clicked "Registreren" to submit maintenance and async operation is in progress  
**When**: User clicks "Terug naar zoeken" button before submission completes  
**Then**:
1. State is reset immediately (does not wait for async completion)
2. `selectedVehicleDetails` becomes `null`
3. If async operation completes after reset, result is ignored (safety check in `HandleSubmit`)
4. No error message is displayed to user

**Acceptance Criteria**: Edge case handling (mentioned in spec.md edge cases section)

### Contract 6: Unsaved Changes

**Given**: User has partially filled in the maintenance form (e.g., entered headline)  
**When**: User clicks "Terug naar zoeken" button  
**Then**:
1. No confirmation dialog is shown
2. All form data is cleared immediately
3. User is returned to license plate search screen

**Acceptance Criteria**: Maps to User Story 1, Scenario 3 in spec.md

## Integration Points

### Dependencies (Existing Services - No Changes)

- **IVehicleService**: Used for vehicle search and details (no changes to this feature)
- **IMaintenanceRecordService**: Used for maintenance registration (no changes to this feature)
- **ILogger**: Used for logging (existing patterns maintained)

### Component Dependencies (Existing Components - No Changes)

- **SecondaryButton**: Reused for "Terug naar zoeken" button (no modifications)
- **Card**: Existing card component (no changes)
- **Breadcrumb**: Existing breadcrumb component (no changes)
- **PrimaryButton**: Existing button for form submission (no changes)

### No New Dependencies

This feature introduces:
- Zero new services
- Zero new components
- Zero new packages
- Zero new external libraries

## Error Handling

### No Error States for Reset

The `ResetToInitialState()` method **cannot fail** because:
- It only performs in-memory variable assignments
- No async operations
- No service calls
- No validation logic

### Existing Error Handling Preserved

```csharp
// Existing error handling in HandleSubmit() - UNCHANGED
try
{
    var result = await MaintenanceRecordService.CreateAsync(createDto);
    
    // NEW: Safety check after reset during submission
    if (selectedVehicleDetails == null)
    {
        return; // User already left this context
    }
    
    successMessage = "Onderhoud succesvol geregistreerd";
    // ...
}
catch (Exception ex)
{
    // NEW: Only show error if still in context
    if (selectedVehicleDetails != null)
    {
        Logger.LogError(ex, "Error creating maintenance record");
        errorMessage = "Kon niet opslaan, probeer opnieuw.";
    }
}
```

**Change**: Added safety checks to prevent showing success/error messages if user clicked "Terug" during async operation.

## Performance Characteristics

### Reset Operation Performance

- **Target**: <100ms for `ResetToInitialState()` execution
- **Expected**: ~10-20ms (simple variable assignments + StateHasChanged)
- **No async operations**: Method is synchronous
- **No network calls**: Pure client-side state management

### UI Re-render Performance

- **Target**: <200ms for full page re-render after reset
- **Expected**: ~50-100ms (Blazor Server render cycle)
- **Bottlenecks**: None expected (simple conditional rendering)

## Testing Contract

### Manual Acceptance Testing

All scenarios from spec.md must pass:

#### User Story 1 (P1) - Correct Vehicle Selection Error
- [ ] Scenario 1: Click "Terug" after vehicle selection → returns to license plate search
- [ ] Scenario 2: Click "Terug" → vehicle selection data is cleared
- [ ] Scenario 3: Click "Terug" after partial form entry → form data is cleared
- [ ] Scenario 4: Initial state → "Terug" button is NOT visible

#### User Story 2 (P2) - Register Multiple Vehicles Sequentially
- [ ] Scenario 1: Click "Terug" after success message → message is cleared, returns to search
- [ ] Scenario 2: Search for new vehicle after reset → no data from previous registration
- [ ] Scenario 3: After reset → license plate input is empty

#### User Story 3 (P3) - Quick Exit
- [ ] Scenario 1: Click "Terug" without entering data → returns to initial state
- [ ] Scenario 2: "Terug" button is clearly visible and accessible

#### Edge Cases
- [ ] Click "Terug" during maintenance submission → immediate reset, async completion ignored
- [ ] Click "Terug" with unsaved changes → no confirmation, immediate reset
- [ ] Press Escape key when vehicle selected → same as clicking button
- [ ] Press Escape key on initial state → no effect

### Success Criteria Validation

- [ ] **SC-001**: Single click returns to license plate search screen ✓
- [ ] **SC-002**: 100% of data cleared (verify all state variables) ✓
- [ ] **SC-003**: Sequential registrations have zero cross-contamination ✓
- [ ] **SC-004**: Button visible within 2 seconds of vehicle selection ✓
- [ ] **SC-005**: No data persistence between registrations ✓

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025-01-16 | Initial contract for 005-maintenance-back-button feature |
