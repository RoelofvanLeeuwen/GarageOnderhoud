# Quickstart: Implementing Maintenance Registration Back Button

**Feature**: 005-maintenance-back-button  
**Estimated Time**: 30-45 minutes  
**Complexity**: Low  
**Files Modified**: 1 file (RegisterMaintenance.razor)

## Prerequisites

- [x] Visual Studio 2022 or later with .NET 8 SDK
- [x] GarageOnderhoud solution open
- [x] Feature branch `005-maintenance-back-button` checked out
- [x] Solution builds successfully
- [x] Understanding of Blazor Server components and event handling

## Implementation Steps

### Step 1: Add Keyboard Event Handler Method

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: In the `@code` block, add the following method after `Dispose()`:

```csharp
/// <summary>
/// Handles keyboard shortcuts for the page.
/// Processes Escape key to reset to initial state when vehicle is selected.
/// </summary>
/// <param name="e">Keyboard event arguments</param>
private void HandleKeyDown(KeyboardEventArgs e)
{
    // Only process Escape key when vehicle is selected
    if (e.Key == "Escape" && selectedVehicleDetails != null)
    {
        ResetToInitialState();
    }
}
```

**Time**: 2 minutes

---

### Step 2: Add Reset State Method

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: In the `@code` block, add the following method after `HandleKeyDown()`:

```csharp
/// <summary>
/// Resets the page to its initial state (license plate search screen).
/// Clears all vehicle selection, form data, messages, and loading states.
/// </summary>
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

**Time**: 3 minutes

---

### Step 3: Attach Keyboard Event Handler to Page

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: Find the outermost `<div class="row">` element (line ~15)

**Change**:
```razor
<!-- BEFORE -->
<div class="row">
    <div class="col-md-8">
        <!-- Page content -->
    </div>
</div>

<!-- AFTER -->
<div class="row" @onkeydown="HandleKeyDown">
    <div class="col-md-8">
        <!-- Page content -->
    </div>
</div>
```

**Time**: 1 minute

---

### Step 4: Add Back Button Below Vehicle Details Card

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: Find the `@if (selectedVehicleDetails != null)` block (line ~125)

**Add** the back button markup immediately after the closing `</Card>` tag for "Voertuiggegevens":

```razor
@if (selectedVehicleDetails != null)
{
    <Card Title="Voertuiggegevens" Class="mb-4">
        <dl class="row mb-0">
            <!-- Existing vehicle details display -->
        </dl>
        
        @if (selectedVehicleDetails.Owner != null)
        {
            <!-- Existing owner details -->
        }
    </Card>

    <!-- *** ADD THIS BLOCK *** -->
    <div class="mb-4">
        <SecondaryButton OnClick="@ResetToInitialState">
            <i class="bi bi-arrow-left me-2"></i> Terug naar zoeken
        </SecondaryButton>
    </div>
    <!-- *** END ADD *** -->

    <!-- Maintenance History -->
    @if (selectedVehicleDetails.MaintenanceHistory.Any())
    {
        <Card Title="Onderhoudshistorie" Class="mb-4">
            <!-- Existing maintenance history -->
        </Card>
    }
    
    <!-- Maintenance Entry Form -->
    <Card Title="Nieuw Onderhoud Registreren">
        <!-- Existing maintenance form -->
    </Card>
}
```

**Time**: 2 minutes

---

### Step 5: Add Safety Checks to HandleSubmit

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: In the `HandleSubmit()` method, modify the success and error handling

**Find** the success block (line ~397):
```csharp
var result = await MaintenanceRecordService.CreateAsync(createDto);

successMessage = "Onderhoud succesvol geregistreerd";
maintenanceForm = new MaintenanceFormModel();
```

**Change to**:
```csharp
var result = await MaintenanceRecordService.CreateAsync(createDto);

// Safety check: If user clicked "Terug" during submission, ignore result
if (selectedVehicleDetails == null)
{
    return; // User already left this context
}

successMessage = "Onderhoud succesvol geregistreerd";
maintenanceForm = new MaintenanceFormModel();
```

**Find** the error handling block (line ~412):
```csharp
catch (Exception ex)
{
    Logger.LogError(ex, "Error creating maintenance record");
    errorMessage = "Kon niet opslaan, probeer opnieuw.";
}
```

**Change to**:
```csharp
catch (Exception ex)
{
    // Only show error if still in context
    if (selectedVehicleDetails != null)
    {
        Logger.LogError(ex, "Error creating maintenance record");
        errorMessage = "Kon niet opslaan, probeer opnieuw.";
    }
}
```

**Time**: 3 minutes

---

### Step 6: Build and Verify

Run the following commands:

```powershell
# Navigate to solution directory
cd C:\Users\r.vanleeuwen\source\repos\GarageOnderhoud

# Build the solution
dotnet build

# Expected output: Build succeeded with 0 errors
```

**Time**: 2 minutes

---

### Step 7: Run Manual Acceptance Tests

Start the application:

```powershell
cd GarageOnderhoud.Presentation
dotnet run
```

Navigate to: `https://localhost:5001/onderhoud-registreren`

#### Test Checklist

**User Story 1 (P1) - Correct Vehicle Selection Error**:
1. [ ] Enter a license plate and select a vehicle → Verify "Terug naar zoeken" button appears
2. [ ] Click "Terug naar zoeken" → Verify return to initial license plate search screen
3. [ ] Select vehicle, partially fill form, click "Terug" → Verify all form data cleared
4. [ ] Verify button is NOT visible on initial search screen

**User Story 2 (P2) - Register Multiple Vehicles**:
5. [ ] Complete full maintenance registration → Verify success message appears
6. [ ] Click "Terug naar zoeken" → Verify success message cleared, return to search
7. [ ] Enter new license plate → Verify no data from previous registration

**User Story 3 (P3) - Quick Exit**:
8. [ ] Select vehicle, click "Terug" without entering data → Verify return to initial state
9. [ ] Verify button is clearly visible and accessible

**Keyboard Accessibility**:
10. [ ] Select vehicle, press Escape key → Verify same behavior as clicking button
11. [ ] Press Escape on initial state → Verify no effect

**Edge Cases**:
12. [ ] Click "Terug" immediately after clicking "Registreren" → Verify immediate reset
13. [ ] Verify no confirmation dialog for unsaved changes

**Time**: 10-15 minutes

---

## Verification Checklist

Before committing:

- [ ] Code builds without errors or warnings
- [ ] All 13 manual acceptance tests pass
- [ ] Button text is in Dutch ("Terug naar zoeken")
- [ ] Button uses Bootstrap Icons `bi-arrow-left`
- [ ] Button uses existing `SecondaryButton` component
- [ ] Keyboard handler attached to page-level div
- [ ] `ResetToInitialState()` clears all state variables
- [ ] Safety checks added to `HandleSubmit()`
- [ ] XML documentation comments added to new methods
- [ ] No console errors in browser developer tools
- [ ] Button is NOT visible on initial state

## Common Issues

### Issue 1: Button Not Appearing
**Symptom**: "Terug naar zoeken" button not visible after selecting vehicle  
**Solution**: Verify `@if (selectedVehicleDetails != null)` wraps the button markup

### Issue 2: Escape Key Not Working
**Symptom**: Pressing Escape has no effect  
**Solution**: Verify `@onkeydown="HandleKeyDown"` is on outermost container div, not inner elements

### Issue 3: State Not Fully Cleared
**Symptom**: Some data persists after clicking "Terug"  
**Solution**: Verify all state variables are reset in `ResetToInitialState()` method

### Issue 4: Icon Not Displaying
**Symptom**: Arrow icon not visible  
**Solution**: Verify Bootstrap Icons are loaded (check `_Imports.razor` and browser console)

### Issue 5: Button Styling Incorrect
**Symptom**: Button doesn't match design system  
**Solution**: Verify using `<SecondaryButton>` component (not `<button>`)

## File Diff Summary

**Files Modified**: 1  
**Lines Added**: ~40  
**Lines Removed**: 0

**RegisterMaintenance.razor Changes**:
- Added `HandleKeyDown()` method (~10 lines)
- Added `ResetToInitialState()` method (~25 lines)
- Added `@onkeydown` attribute to outer div (1 line)
- Added button markup (5 lines)
- Added safety checks in `HandleSubmit()` (~5 lines)

## Next Steps

After successful implementation:

1. **Commit Changes**:
   ```powershell
   git add .
   git commit -m "feat: Add back button to maintenance registration page"
   git push origin 005-maintenance-back-button
   ```

2. **Update Tasks**: Mark implementation tasks as complete in `tasks.md` (generated by `/speckit.tasks` command)

3. **Manual Testing Report**: Document test results in spec folder

4. **Create Pull Request**: Submit PR with:
   - Description linking to spec.md
   - Manual testing checklist results
   - Screenshots of button in action

## Reference Documentation

- [Spec](./spec.md) - Feature requirements and user stories
- [Research](./research.md) - Technical decisions and alternatives
- [Data Model](./data-model.md) - State structure documentation
- [Behavior Contract](./contracts/back-button-behavior.md) - Component behavior specification
- [Blazor Event Handling](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/event-handling) - Official Microsoft docs
- [Bootstrap Icons](https://icons.getbootstrap.com/) - Icon reference

## Estimated Total Time

| Phase | Time |
|-------|------|
| Implementation (Steps 1-5) | 15 minutes |
| Build & Verification (Step 6) | 2 minutes |
| Manual Testing (Step 7) | 15 minutes |
| **Total** | **~30-35 minutes** |

Additional time for troubleshooting or familiarization: +10-15 minutes

**Total with buffer**: 45 minutes for first-time implementation
