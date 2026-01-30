# Data Model: Maintenance Registration Back Button

**Feature**: 005-maintenance-back-button  
**Date**: 2025-01-16  
**Phase**: Phase 1 - Design

## Overview

This feature is **UI state-only** with no database entities, DTOs, or domain models. All data structures are existing component-level state variables in `RegisterMaintenance.razor`.

## Component State Structure

### State Variables (Existing - No New Models)

All state variables below already exist in `RegisterMaintenance.razor.cs` and will be reset by the `ResetToInitialState()` method:

#### Search State
```csharp
// License plate search input
private string searchText = string.Empty;

// Autocomplete dropdown results
private List<VehicleSearchResultDto> searchResults = new();

// Autocomplete visibility toggle
private bool showAutocomplete = false;

// Debounce timer for search input
private System.Threading.Timer? debounceTimer;
```

#### Vehicle Selection State
```csharp
// Currently selected vehicle (null = no vehicle selected)
private VehicleDetailsDto? selectedVehicleDetails;

// Loading indicator for vehicle details fetch
private bool isLoadingVehicle = false;
```

#### Form State
```csharp
// Maintenance entry form model
private MaintenanceFormModel maintenanceForm = new();

// New vehicle registration form model
private VehicleFormModel vehicleForm = new();

// Toggle for new vehicle registration form visibility
private bool showNewVehicleForm = false;

// Loading indicator for vehicle creation
private bool isCreatingVehicle = false;

// Loading indicator for maintenance submission
private bool isSubmitting = false;
```

#### Message State
```csharp
// Success message (shown after maintenance registration)
private string? successMessage;

// General error message (shown for maintenance operations)
private string? errorMessage;

// Vehicle form-specific error message
private string? vehicleErrorMessage;
```

### State Transitions

#### Initial State → Vehicle Selected
**Trigger**: User selects vehicle from autocomplete dropdown  
**State Changes**:
- `selectedVehicleDetails`: `null` → `VehicleDetailsDto` instance
- `searchText`: Partial input → Selected vehicle's license plate
- `showAutocomplete`: `true` → `false`
- `searchResults`: List of results → Empty list
- `maintenanceForm`: Reset to new instance
- `errorMessage`: Cleared
- `successMessage`: Cleared

#### Vehicle Selected → Initial State (RESET)
**Trigger**: User clicks "Terug" button OR presses Escape key  
**State Changes** (implemented by `ResetToInitialState()` method):
```csharp
// Search state
searchText = string.Empty;
searchResults.Clear();
showAutocomplete = false;

// Vehicle selection
selectedVehicleDetails = null;

// Forms
maintenanceForm = new MaintenanceFormModel();
vehicleForm = new VehicleFormModel();
showNewVehicleForm = false;

// Messages
successMessage = null;
errorMessage = null;
vehicleErrorMessage = null;

// Loading states (safety - should already be false)
isLoadingVehicle = false;
isSubmitting = false;
isCreatingVehicle = false;
```

#### Maintenance Registered → Vehicle Selected
**Trigger**: Successful maintenance record creation  
**State Changes**:
- `successMessage`: `null` → "Onderhoud succesvol geregistreerd"
- `maintenanceForm`: Cleared to new instance
- `selectedVehicleDetails`: Refreshed with updated maintenance history

**Note**: User can then click "Terug" to transition back to Initial State

### State Validation Rules

#### Button Visibility
```csharp
// Button is visible ONLY when:
selectedVehicleDetails != null
```

**Rationale**: Button should only appear after vehicle selection, not on initial license plate search screen (per FR-002 in spec)

#### Keyboard Shortcut Activation
```csharp
// Escape key is processed ONLY when:
e.Key == "Escape" && selectedVehicleDetails != null
```

**Rationale**: Prevent accidental resets during license plate search or other interactions

#### Form Submission Safety
```csharp
// In HandleSubmit(), check:
if (selectedVehicleDetails == null)
{
    errorMessage = "Geen voertuig geselecteerd.";
    return;
}
```

**Rationale**: Prevent submission if user clicked "Terug" during async operation

## Referenced DTOs (No Changes)

The following DTOs are used by the component but are **not modified** by this feature:

### VehicleSearchResultDto
```csharp
// Defined in: GarageOnderhoud.Application/DTOs/VehicleSearchResultDto.cs
public class VehicleSearchResultDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}
```

**Usage**: Populated by `VehicleService.SearchByLicensePlateAsync()`, displayed in autocomplete dropdown, cleared on reset.

### VehicleDetailsDto
```csharp
// Defined in: GarageOnderhoud.Application/DTOs/VehicleDetailsDto.cs
public class VehicleDetailsDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public OwnerDto? Owner { get; set; }
    public List<MaintenanceRecordSummaryDto> MaintenanceHistory { get; set; } = new();
}
```

**Usage**: Populated by `VehicleService.GetVehicleDetailsAsync()`, set to `null` on reset.

### MaintenanceFormModel (Component-Local)
```csharp
// Defined in: RegisterMaintenance.razor @code block
private class MaintenanceFormModel
{
    [Required(ErrorMessage = "Kop is verplicht")]
    [StringLength(200, ErrorMessage = "Kop mag maximaal 200 tekens bevatten")]
    public string Headline { get; set; } = string.Empty;
    
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
}
```

**Usage**: Bound to maintenance entry form, reset to new instance on reset.

### VehicleFormModel (Component-Local)
```csharp
// Defined in: RegisterMaintenance.razor @code block
private class VehicleFormModel
{
    [Required(ErrorMessage = "Kenteken is verplicht")]
    [StringLength(20, ErrorMessage = "Kenteken mag maximaal 20 tekens bevatten")]
    public string LicensePlate { get; set; } = string.Empty;

    [Required(ErrorMessage = "Merk is verplicht")]
    [StringLength(100, ErrorMessage = "Merk mag maximaal 100 tekens bevatten")]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model is verplicht")]
    [StringLength(100, ErrorMessage = "Model mag maximaal 100 tekens bevatten")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bouwjaar is verplicht")]
    [Range(1900, 2100, ErrorMessage = "Bouwjaar moet tussen 1900 en 2100 zijn")]
    public int Year { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Naam eigenaar is verplicht")]
    [StringLength(200, ErrorMessage = "Naam mag maximaal 200 tekens bevatten")]
    public string OwnerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Woonplaats is verplicht")]
    [StringLength(100, ErrorMessage = "Woonplaats mag maximaal 100 tekens bevatten")]
    public string OwnerCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefoonnummer is verplicht")]
    [StringLength(20, ErrorMessage = "Telefoonnummer mag maximaal 20 tekens bevatten")]
    public string OwnerPhoneNumber { get; set; } = string.Empty;
}
```

**Usage**: Bound to new vehicle registration form, reset to new instance on reset.

## State Persistence

**Database**: None - this feature does not persist any state to the database  
**Browser Storage**: None - no localStorage or sessionStorage usage  
**Server Memory**: Component state exists only in Blazor Server circuit memory  
**Lifetime**: State is destroyed when user navigates away from `/onderhoud-registreren` page

## Invariants

The following conditions must ALWAYS be true:

1. **Initial State Invariant**:
   ```csharp
   selectedVehicleDetails == null 
   ⇒ (searchText == "" ∧ showAutocomplete == false ∧ maintenanceForm is new instance)
   ```

2. **Button Visibility Invariant**:
   ```csharp
   selectedVehicleDetails != null ⇔ "Terug" button is rendered
   ```

3. **Message Exclusivity** (not enforced, but expected):
   ```csharp
   At most one of {successMessage, errorMessage, vehicleErrorMessage} should be non-null at any time
   ```

4. **Form Visibility Exclusivity**:
   ```csharp
   showNewVehicleForm == true ⇒ selectedVehicleDetails == null
   ```

5. **Loading State Safety**:
   ```csharp
   After ResetToInitialState():
   isLoadingVehicle == false ∧ isSubmitting == false ∧ isCreatingVehicle == false
   ```

## No Database Changes

This feature requires **ZERO database changes**:
- No new entities
- No new migrations
- No schema modifications
- No stored procedures
- No indexes

All functionality is achieved through component state management in the Presentation layer.
