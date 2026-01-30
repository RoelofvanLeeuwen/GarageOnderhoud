# Quickstart: Fix Maintenance Registration Button

**Feature Branch**: `004-fix-maintenance-registration`  
**Date**: 2025-01-30  
**Estimated Time**: 30 minutes

## Problem Statement

The "Registreren" button on the maintenance registration page does nothing when clicked. No database INSERT occurs, no user feedback is shown, and users cannot save maintenance records.

**Root Cause**: The `PrimaryButton` component lacks a `ButtonType` parameter, so form buttons default to `type="button"` instead of `type="submit"`, preventing Blazor's form validation and submission handlers from firing.

## Quick Fix Guide

### Prerequisites

- Visual Studio 2022 or VS Code with C# Dev Kit
- .NET 8 SDK installed
- GarageOnderhoud solution loaded
- Git branch `004-fix-maintenance-registration` checked out

### Step 1: Update PrimaryButton Component (5 minutes)

**File**: `GarageOnderhoud.Presentation/Components/Shared/PrimaryButton.razor`

**Current Code** (Lines 1-22):
```razor
<MudButton Variant="Variant.Filled" 
           Color="Color.Primary" 
           OnClick="@OnClick"
           Disabled="@Disabled"
           Class="@($"primary-button {Class}")">
    @ChildContent
</MudButton>

@code {
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<Microsoft.AspNetCore.Components.Web.MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public string? Class { get; set; }
}
```

**Change Required**: Add `ButtonType` parameter and pass it to `MudButton`

**Updated Code**:
```razor
<MudButton Variant="Variant.Filled" 
           Color="Color.Primary" 
           ButtonType="@ButtonType"
           OnClick="@OnClick"
           Disabled="@Disabled"
           Class="@($"primary-button {Class}")">
    @ChildContent
</MudButton>

@code {
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback<Microsoft.AspNetCore.Components.Web.MouseEventArgs> OnClick { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Specifies the button type. Use ButtonType.Submit for form submission buttons.
    /// </summary>
    [Parameter]
    public ButtonType ButtonType { get; set; } = ButtonType.Button;
}
```

**What Changed**:
1. Added `ButtonType="@ButtonType"` to `MudButton` element (line 3)
2. Added `ButtonType` parameter with default value `ButtonType.Button` (lines 23-27)
3. Added XML documentation comment

### Step 2: Fix Maintenance Registration Form Button (3 minutes)

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: Maintenance form button (around line 211)

**Current Code**:
```razor
<PrimaryButton Disabled="@isSubmitting">
    @if (isSubmitting)
    {
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    }
    Registreren
</PrimaryButton>
```

**Updated Code**:
```razor
<PrimaryButton Disabled="@isSubmitting" ButtonType="ButtonType.Submit">
    @if (isSubmitting)
    {
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    }
    Registreren
</PrimaryButton>
```

**What Changed**: Added `ButtonType="ButtonType.Submit"` parameter

### Step 3: Fix Vehicle Creation Form Button (3 minutes)

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

**Location**: Vehicle form button (around line 112)

**Current Code**:
```razor
<PrimaryButton Disabled="@isCreatingVehicle">
    @if (isCreatingVehicle)
    {
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    }
    Auto Registreren
</PrimaryButton>
```

**Updated Code**:
```razor
<PrimaryButton Disabled="@isCreatingVehicle" ButtonType="ButtonType.Submit">
    @if (isCreatingVehicle)
    {
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    }
    Auto Registreren
</PrimaryButton>
```

**What Changed**: Added `ButtonType="ButtonType.Submit"` parameter

### Step 4: Build and Test (10 minutes)

#### Build the Solution

```powershell
# From repository root
dotnet build
```

**Expected Output**: Build succeeds with 0 errors, 0 warnings

#### Run the Application

```powershell
cd GarageOnderhoud.Presentation
dotnet run
```

**Expected Output**: Application starts, navigate to `https://localhost:5001` (or port shown in console)

#### Manual Test - Maintenance Registration

1. Navigate to "Onderhoud Registreren" page
2. Search for existing vehicle (e.g., "K-445-PD")
3. Select vehicle from dropdown
4. Fill in maintenance form:
   - **Kop**: "Test onderhoud"
   - **Werkzaamheden**: "Dit is een test"
   - **Gebruikte Materialen**: "Testmateriaal"
5. Click **"Registreren"** button

**Expected Results**:
- ✅ Success message appears: "Onderhoud succesvol geregistreerd"
- ✅ New maintenance record appears in "Onderhoudshistorie" section
- ✅ Form fields reset to empty
- ✅ Button shows spinner during save (brief flash)

#### Manual Test - Validation

1. Clear the "Kop" field (leave empty)
2. Click **"Registreren"** button

**Expected Results**:
- ✅ Validation error appears: "Kop is verplicht"
- ✅ No success message
- ✅ Other fields preserve their values

#### Manual Test - Vehicle Creation

1. Search for non-existent license plate (e.g., "XX-999-YY")
2. Click "Nieuwe auto registreren" link
3. Fill in all vehicle and owner fields
4. Click **"Auto Registreren"** button

**Expected Results**:
- ✅ Success message appears
- ✅ Vehicle details card displays
- ✅ Form transitions to maintenance registration mode

### Step 5: Verify Database Changes (5 minutes)

#### Check Database File

**Location**: `GarageOnderhoud.Presentation/garage-onderhoud.db`

**Using SQLite Browser** (or similar tool):
```sql
SELECT * FROM MaintenanceRecords 
ORDER BY CreatedDate DESC 
LIMIT 5;
```

**Expected Results**:
- ✅ New record exists with entered data
- ✅ `VehicleId` matches selected vehicle
- ✅ `CreatedDate` is recent (within last minute)

#### Check Application Logs

**Console Output** should show:
```
info: GarageOnderhoud.Presentation.Components.Pages.RegisterMaintenance[0]
      Creating maintenance record for vehicle: {VehicleId}
info: GarageOnderhoud.Presentation.Components.Pages.RegisterMaintenance[0]
      Maintenance record created: {RecordId}
```

**No errors** should appear in logs.

## Troubleshooting

### Issue: Button still does nothing when clicked

**Possible Causes**:
1. Forgot to add `ButtonType="ButtonType.Submit"` to button in RegisterMaintenance.razor
2. Typo in parameter name (case-sensitive: must be `ButtonType`)
3. Application not restarted after changes (hot reload may not pick up parameter changes)

**Solution**:
- Stop application (`Ctrl+C`)
- Rebuild: `dotnet build`
- Restart: `dotnet run`
- Hard refresh browser (`Ctrl+Shift+R`)

### Issue: Build errors about ButtonType not found

**Possible Cause**: Missing MudBlazor import

**Solution**: `ButtonType` is part of MudBlazor namespace, which is already imported in `_Imports.razor`. Verify that file includes:
```razor
@using MudBlazor
```

### Issue: Validation message shows but form still submits

**Possible Cause**: Using `OnSubmit` instead of `OnValidSubmit` in EditForm

**Solution**: Verify EditForm uses `OnValidSubmit`:
```razor
<EditForm Model="@maintenanceForm" OnValidSubmit="HandleSubmit">
```
**Not**: ~~`<EditForm Model="@maintenanceForm" OnSubmit="HandleSubmit">`~~

### Issue: Multiple records created from single click

**Possible Cause**: Button not disabled during submission

**Solution**: Verify button has `Disabled="@isSubmitting"`:
```razor
<PrimaryButton Disabled="@isSubmitting" ButtonType="ButtonType.Submit">
```

## Testing Checklist

After implementing the fix, verify:

- [ ] Build succeeds with no errors
- [ ] Application starts without errors
- [ ] Can register maintenance for existing vehicle
- [ ] Success message appears after save
- [ ] New record appears in maintenance history
- [ ] Database INSERT occurs (check logs or database)
- [ ] Validation error shows when headline is empty
- [ ] Button disabled during save (shows spinner)
- [ ] Can create new vehicle from registration page
- [ ] Form fields reset after successful save
- [ ] No duplicate records created from double-click

## Verification Commands

```powershell
# Build solution
dotnet build

# Run all tests (if any exist)
dotnet test

# Check for other forms using PrimaryButton
Select-String -Path "**/*.razor" -Pattern "EditForm.*OnValidSubmit" -Context 0,10 | 
    Where-Object { $_.Context.PostContext -match "PrimaryButton" }

# Start application
cd GarageOnderhoud.Presentation
dotnet run
```

## Next Steps

After verifying the fix works:

1. **Search for other affected forms**: Other EditForm + PrimaryButton combinations may have the same bug
2. **Update SecondaryButton**: Consider adding `ButtonType` parameter for consistency
3. **Document pattern**: Add to developer guidelines
4. **Code review**: Have another developer verify the changes
5. **Merge to main**: Once all tests pass and review complete

## Related Documentation

- **Research Document**: `research.md` - Detailed root cause analysis
- **Data Model**: `data-model.md` - Entity and DTO reference
- **Component Contract**: `contracts/PrimaryButton-contract.md` - Full API specification
- **Feature Spec**: `spec.md` - Original bug report and requirements

## Estimated Impact

- **Lines Changed**: ~15 lines across 2 files
- **Files Modified**: 2 files
- **Breaking Changes**: None (default value preserves backward compatibility)
- **Migration Required**: Yes, for other forms using PrimaryButton (search required)
- **Risk Level**: Low (isolated change with fallback default)
