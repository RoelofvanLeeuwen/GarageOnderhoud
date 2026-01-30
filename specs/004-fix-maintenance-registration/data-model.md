# Data Model: Fix Maintenance Registration Button Non-Functional

**Feature Branch**: `004-fix-maintenance-registration`  
**Date**: 2025-01-30  
**Type**: Bug Fix (No data model changes)

## Overview

This is a **bug fix** that does not introduce new entities or modify existing data structures. The existing data model for maintenance registration is correct and functioning. The issue is purely in the UI layer's button configuration.

## Existing Entities (Reference Only)

### MaintenanceRecord (Domain Entity)

**Location**: `GarageOnderhoud.Domain.Entities.MaintenanceRecord`  
**Status**: ✅ No changes required

```csharp
public class MaintenanceRecord : BaseEntity
{
    public Guid VehicleId { get; set; }
    public string Headline { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
    
    // Inherited from BaseEntity:
    // - Guid Id
    // - DateTime CreatedDate
    // - DateTime? ModifyDate
    // - DateTime? DeletedDate
}
```

**Relationships**:
- Many-to-One with `Vehicle` entity via `VehicleId` foreign key

**Validation Rules** (enforced in service layer):
- `VehicleId` must reference an existing, non-deleted vehicle
- `Headline` is required (validated in UI via DataAnnotations)
- `WorkDescription` and `MaterialsUsed` are optional

**State Transitions**: None - records are immutable once created (no update/delete operations)

### Vehicle (Reference Only)

**Location**: `GarageOnderhoud.Domain.Entities.Vehicle`  
**Status**: ✅ No changes required

```csharp
public class Vehicle : BaseEntity
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public Guid OwnerId { get; set; }
    
    // Navigation properties
    public Owner? Owner { get; set; }
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}
```

## DTOs (Reference Only)

### MaintenanceRecordCreateDto

**Location**: `GarageOnderhoud.Application.DTOs.MaintenanceRecordCreateDto`  
**Status**: ✅ No changes required

```csharp
public class MaintenanceRecordCreateDto
{
    public Guid VehicleId { get; set; }
    public string Headline { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
}
```

**Usage**: Passed from Blazor component to `IMaintenanceRecordService.CreateAsync()`

### MaintenanceRecordDto

**Location**: `GarageOnderhoud.Application.DTOs.MaintenanceRecordDto`  
**Status**: ✅ No changes required

```csharp
public class MaintenanceRecordDto
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public string Headline { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
    public DateTime PerformedDate { get; set; }
}
```

**Usage**: Returned by `IMaintenanceRecordService.CreateAsync()` after successful creation

### VehicleDetailsDto

**Location**: `GarageOnderhoud.Application.DTOs.VehicleDetailsDto`  
**Status**: ✅ No changes required

**Usage**: Contains vehicle information including `MaintenanceHistory` collection displayed in the UI

## Component View Models

### MaintenanceFormModel (Blazor Component)

**Location**: `RegisterMaintenance.razor` (Lines 247-255)  
**Status**: ✅ No changes required

```csharp
private class MaintenanceFormModel
{
    [Required(ErrorMessage = "Kop is verplicht")]
    [StringLength(200, ErrorMessage = "Kop mag maximaal 200 tekens bevatten")]
    public string Headline { get; set; } = string.Empty;
    
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
}
```

**Validation**:
- `Headline`: Required, max 200 characters
- `WorkDescription`: Optional, max 4000 characters (enforced by `maxlength` attribute in UI)
- `MaterialsUsed`: Optional, max 2000 characters (enforced by `maxlength` attribute in UI)

**Field Mappings**:
- `MaintenanceFormModel` → `MaintenanceRecordCreateDto` (in `HandleSubmit()` method)
- Direct property-to-property mapping (no transformation logic)

## Database Schema (Reference Only)

### MaintenanceRecords Table

**Status**: ✅ No changes required

| Column | Type | Nullable | Constraints |
|--------|------|----------|-------------|
| Id | GUID | No | Primary Key |
| VehicleId | GUID | No | Foreign Key → Vehicles.Id |
| Headline | NVARCHAR | No | Max length varies by DB |
| WorkDescription | NVARCHAR | Yes | Max length varies by DB |
| MaterialsUsed | NVARCHAR | Yes | Max length varies by DB |
| CreatedDate | DATETIME | No | Default: UTC now |
| ModifyDate | DATETIME | Yes | Updated on modification |
| DeletedDate | DATETIME | Yes | Soft delete timestamp |

**Indexes**: 
- Likely index on `VehicleId` for efficient lookups (verify in DbContext configuration)
- Primary key index on `Id`

**Relationships**:
- Foreign key constraint to `Vehicles` table (ON DELETE behavior should be verified)

## Data Flow (Reference Only)

This documents the CORRECT data flow that will work once the button bug is fixed:

```
User Input (UI)
    ↓
MaintenanceFormModel (Blazor validation)
    ↓
[Validation passes - OnValidSubmit triggered]  ← **BUG FIX ENABLES THIS STEP**
    ↓
HandleSubmit() method
    ↓
MaintenanceRecordCreateDto (Application layer)
    ↓
IMaintenanceRecordService.CreateAsync()
    ↓
[Validates vehicle exists via IVehicleRepository]
    ↓
MaintenanceRecord entity (Domain layer)
    ↓
IMaintenanceRecordRepository.CreateAsync()
    ↓
DbContext.SaveChangesAsync()
    ↓
Database INSERT
    ↓
MaintenanceRecordDto (return value)
    ↓
UI updates (success message + refreshed maintenance history)
```

## Changes Summary

**Data Model Changes**: None  
**DTO Changes**: None  
**Entity Changes**: None  
**Database Schema Changes**: None  
**Validation Rule Changes**: None

**Component Changes**:
- `PrimaryButton.razor`: Add `ButtonType` parameter (UI component only, not data-related)
- `RegisterMaintenance.razor`: Specify `ButtonType.Submit` on form buttons (UI markup only)

## Validation Strategy

### Client-Side Validation (Blazor)

**Current Implementation** (will function correctly after fix):
- `DataAnnotationsValidator` component in `EditForm`
- `Required` attribute on `Headline` field
- `StringLength` attributes on all fields
- `ValidationMessage` components display errors

**After Fix**:
- Form validation triggers on button click (currently does not)
- Validation errors display properly (already working if validation were triggered)

### Server-Side Validation (Application Layer)

**Current Implementation** (already working correctly):
- `MaintenanceRecordService.CreateAsync()` validates `VehicleId` exists
- Throws `VehicleNotFoundException` if vehicle not found
- Caught in Blazor component and displayed as user-friendly error

**No changes needed** - server-side validation is comprehensive.

## Consistency Rules

1. **Vehicle Existence**: A maintenance record cannot be created for a non-existent vehicle
   - Enforced by: `MaintenanceRecordService.CreateAsync()` checking `_vehicleRepository.GetByIdAsync()`
   - Error handling: Throws `VehicleNotFoundException`, displayed to user

2. **Soft Delete Awareness**: Maintenance records should not be created for soft-deleted vehicles
   - Needs verification: Check if `GetByIdAsync()` filters by `DeletedDate == null`
   - **Action item**: Verify this in repository implementation during tasks phase

3. **Timestamp Consistency**: `CreatedDate` represents when maintenance was performed
   - Enforced by: `BaseEntity` automatically sets `CreatedDate` on entity creation
   - Display: Shown to user as `PerformedDate` in DTO

## Performance Considerations

**No performance impact** from this bug fix:
- Database operations remain unchanged
- Entity structure remains unchanged
- Query patterns remain unchanged

**Current Performance** (reference):
- `CreateAsync()` executes 2 queries:
  1. SELECT to validate vehicle exists
  2. INSERT to create maintenance record
- Both queries use primary key lookups (fast)

## Future Considerations

This bug fix does not impact future data model changes. If future features require:
- Adding fields to `MaintenanceRecord` (e.g., cost, technician)
- Adding maintenance categories or tags
- Linking maintenance to parts inventory

...the current fix will not conflict with those changes.

## References

- Domain Entity: `GarageOnderhoud.Domain.Entities.MaintenanceRecord`
- Service: `GarageOnderhoud.Application.Services.MaintenanceRecordService`
- Repository: `GarageOnderhoud.Infrastructure.Repositories.MaintenanceRecordRepository`
- Component: `RegisterMaintenance.razor` (Lines 177-218, 372-422)
