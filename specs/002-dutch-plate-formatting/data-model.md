# Data Model: Dutch License Plate Formatting

**Feature**: 002-dutch-plate-formatting  
**Date**: 2025-01-28  
**Purpose**: Define value objects, enums, and data structures for Dutch license plate handling

---

## Overview

This feature introduces domain logic for Dutch license plate formatting without modifying the database schema. The existing `Vehicle.LicensePlate` property (string) remains unchanged. All formatting and validation logic is encapsulated in value objects and application services.

---

## Value Objects

### DutchLicensePlate

**Location**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs`

**Purpose**: Encapsulates a validated Dutch license plate with storage and display representations.

**Properties**:

| Property | Type | Description |
|----------|------|-------------|
| `StorageValue` | `string` | Normalized format for database storage (uppercase, no dashes, e.g., "12AB34") |
| `DisplayValue` | `string` | Human-readable format with dashes (e.g., "12-AB-34") |
| `Pattern` | `DutchLicensePlatePattern` | The RDW pattern type (enum) |

**Methods**:

| Method | Return Type | Description |
|--------|-------------|-------------|
| `Create(string input)` | `DutchLicensePlate` | Factory method: validates and creates instance from user input |
| `TryCreate(string input, out DutchLicensePlate? result)` | `bool` | Non-throwing factory: returns false if invalid |
| `ToString()` | `string` | Returns `DisplayValue` for easy debugging |

**Validation Rules**:
- Input must not be null or whitespace
- After normalization (remove dashes/spaces, uppercase), must be exactly 6 characters
- Must match one of 6 standard Dutch RDW patterns
- Letters must be A-Z (no special characters like Ñ, É, etc.)
- Digits must be 0-9

**Immutability**: All properties are `get`-only (no setters). Once created, values cannot change.

**Equality**: Two `DutchLicensePlate` instances are equal if their `StorageValue` is identical (case-insensitive).

**Example Usage**:
```csharp
// Valid creation
var plate = DutchLicensePlate.Create("12-AB-34");
Console.WriteLine(plate.StorageValue);  // "12AB34"
Console.WriteLine(plate.DisplayValue);  // "12-AB-34"
Console.WriteLine(plate.Pattern);       // DutchLicensePlatePattern.Num99XX99

// Invalid input throws exception
var invalid = DutchLicensePlate.Create("ABC123");  // Throws ArgumentException

// Safe creation
if (DutchLicensePlate.TryCreate("ab-12-cd", out var result))
{
    Console.WriteLine(result.DisplayValue);  // "AB-12-CD"
}
```

---

## Enums

### DutchLicensePlatePattern

**Location**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlatePattern.cs`

**Purpose**: Identifies which of the 6 standard Dutch RDW patterns a license plate follows.

**Values**:

| Enum Value | Pattern | Example | Sidecode | Years Used |
|------------|---------|---------|----------|------------|
| `XX9999` | XX-99-99 | AB-12-34 | 1 | 1951-1965 |
| `Num9999XX` | 99-99-XX | 12-34-AB | 2 | 1965-1973 |
| `Num99XX99` | 99-XX-99 | 12-AB-34 | 3 | 1973-1978 |
| `XX99XX` | XX-99-XX | AB-12-CD | 4 | 1978-1991 |
| `XXXX99` | XX-XX-99 | AB-CD-12 | 5 | 1991-1999 |
| `Num99XXXX` | 99-XX-XX | 12-AB-CD | 6 | 1999-2006 |

**Usage**: Primarily for internal pattern detection and formatting. UI does not need to display pattern type.

**Extension Methods** (optional future enhancement):
```csharp
public static class DutchLicensePlatePatternExtensions
{
    public static string GetFormatMask(this DutchLicensePlatePattern pattern)
    {
        return pattern switch
        {
            DutchLicensePlatePattern.XX9999 => "XX-99-99",
            DutchLicensePlatePattern.Num9999XX => "99-99-XX",
            // ... etc
        };
    }
}
```

---

## Existing Entities (No Schema Changes)

### Vehicle (existing)

**Location**: `GarageOnderhoud.Domain/Entities/Vehicle.cs`

**Changes**: None to the entity structure. The `LicensePlate` property remains a `string`.

**Current Property**:
```csharp
public string LicensePlate { get; set; } = string.Empty;
```

**Why No Change**:
1. Database already stores normalized uppercase strings without dashes (per current VehicleService logic)
2. EF Core does not require schema migration for logic-only changes
3. Value object (`DutchLicensePlate`) is used during validation/formatting but not persisted directly

**Storage Contract**:
- **Stored**: Normalized format (e.g., "12AB34")
- **Retrieved**: Normalized format (same as stored)
- **Displayed**: Formatted via `DutchLicensePlateFormatter.FormatForDisplay()` in presentation layer

---

## Application Layer DTOs (Modified)

### VehicleCreateDto

**Location**: `GarageOnderhoud.Application/DTOs/VehicleCreateDto.cs`

**Changes**: Update XML documentation only (property structure unchanged)

**Updated Documentation**:
```csharp
/// <summary>
/// License plate in any reasonable format (with or without dashes, any case).
/// Will be validated against Dutch RDW patterns and normalized before storage.
/// Examples: "12AB34", "12-AB-34", "ab-12-cd" (all valid inputs).
/// </summary>
public string LicensePlate { get; set; } = string.Empty;
```

### VehicleDetailsDto

**Location**: `GarageOnderhoud.Application/DTOs/VehicleDetailsDto.cs`

**Changes**: Update XML documentation to clarify display format

**Updated Documentation**:
```csharp
/// <summary>
/// License plate in Dutch display format with dashes (e.g., "12-AB-34").
/// Formatted from normalized storage for presentation.
/// </summary>
public string LicensePlate { get; set; } = string.Empty;
```

**Note**: The DTO still stores a string (not the value object). The service layer maps from `Vehicle.LicensePlate` (storage) to `VehicleDetailsDto.LicensePlate` (display) using the formatter.

### VehicleSearchResultDto

**Location**: `GarageOnderhoud.Application/DTOs/VehicleSearchResultDto.cs`

**Changes**: Same as VehicleDetailsDto (update XML docs)

**Updated Documentation**:
```csharp
/// <summary>
/// License plate in Dutch display format with dashes (e.g., "12-AB-34").
/// </summary>
public string LicensePlate { get; set; } = string.Empty;
```

---

## Validation Logic

### Validation Flow

1. **User Input** → VehicleCreateDto.LicensePlate (any format: "12-ab-34", "12AB34", etc.)
2. **Normalization** → Remove dashes/spaces, convert to uppercase → "12AB34"
3. **Validation** → `DutchLicensePlate.Create(normalized)` → Throws if invalid
4. **Storage** → `Vehicle.LicensePlate = validatedPlate.StorageValue` → "12AB34"
5. **Retrieval** → `Vehicle.LicensePlate` → "12AB34"
6. **Formatting** → `Formatter.FormatForDisplay("12AB34")` → "12-AB-34"
7. **Display** → VehicleDetailsDto.LicensePlate → "12-AB-34"

### Validation Rules (Detailed)

**Input Normalization**:
```csharp
// Remove dashes, spaces, convert to uppercase
var normalized = Regex.Replace(input, @"[\s\-]", "").ToUpperInvariant();
```

**Pattern Validation** (all must pass):
1. Length must be exactly 6 characters after normalization
2. Must match one of these regex patterns:
   - `^[A-Z]{2}\d{4}$` (XX-99-99)
   - `^\d{4}[A-Z]{2}$` (99-99-XX)
   - `^\d{2}[A-Z]{2}\d{2}$` (99-XX-99)
   - `^[A-Z]{2}\d{2}[A-Z]{2}$` (XX-99-XX)
   - `^[A-Z]{4}\d{2}$` (XX-XX-99)
   - `^\d{2}[A-Z]{4}$` (99-XX-XX)
3. Letters must be ASCII A-Z only (no accented characters)
4. Digits must be 0-9 only

**Error Messages**:
- Invalid format: `"Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)"`
- Too short/long: `"License plate must be exactly 6 characters (after removing spaces and dashes)"`
- Special characters: `"License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed"`

---

## Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────────────┐
│ User Input Layer (Blazor Components)                               │
│ Input: "12-ab-34" or "12AB34" or "ab-12-cd"                        │
└────────────────────────┬────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ Application Layer (VehicleService)                                 │
│ • Normalize input: "12AB34"                                        │
│ • Validate: DutchLicensePlate.Create("12AB34")                    │
│ • Extract storage value: "12AB34"                                  │
└────────────────────────┬────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ Infrastructure Layer (VehicleRepository)                           │
│ • Store in database: LicensePlate = "12AB34"                      │
└────────────────────────┬────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ Database (SQLite)                                                  │
│ Vehicle.LicensePlate (VARCHAR): "12AB34"                          │
└────────────────────────┬────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ Repository → Service (Retrieval)                                   │
│ • Fetch: Vehicle.LicensePlate = "12AB34"                          │
│ • Format: DutchLicensePlateFormatter.FormatForDisplay("12AB34")   │
│ • Result: "12-AB-34"                                               │
│ • Map to DTO: VehicleDetailsDto.LicensePlate = "12-AB-34"        │
└────────────────────────┬────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│ Presentation Layer (Blazor Components)                             │
│ Display: "12-AB-34" (formatted with dashes)                        │
└─────────────────────────────────────────────────────────────────────┘
```

---

## State Transitions

### License Plate Lifecycle

```
[User Input] 
    ↓ (any format: "12-ab-34", "12AB34", "AB-12-CD")
[Normalization]
    ↓ (remove dashes/spaces, uppercase: "12AB34")
[Validation]
    ↓ (DutchLicensePlate.Create)
    ├─ VALID → [Storage State: "12AB34"]
    │              ↓
    │          [Retrieval]
    │              ↓
    │          [Formatting: "12-AB-34"]
    │              ↓
    │          [Display State]
    │
    └─ INVALID → [Validation Error] → User must correct input
```

### Validation States

| State | Description | Next Action |
|-------|-------------|-------------|
| **Pending** | User is typing input | No validation yet (client-side only) |
| **Validating** | Service validates on form submit | Create DutchLicensePlate value object |
| **Valid** | Matches Dutch pattern | Store normalized value, return success |
| **Invalid** | Fails pattern validation | Return error message, user must re-enter |

---

## Non-Dutch License Plates

**Handling**: The spec states non-Dutch plates should bypass Dutch validation.

**Implementation Decision**: 
For this feature (Phase 1), we focus on Dutch plates only. Non-Dutch plates are out of scope but the design allows for future extension:

**Future Extension Point**:
```csharp
public interface ILicensePlateFormatter
{
    string FormatForDisplay(string licensePlate, string? countryCode = null);
    bool TryValidate(string licensePlate, string? countryCode = null, out string? error);
}

public class DutchLicensePlateFormatter : ILicensePlateFormatter
{
    // Current implementation for Dutch plates
}

// Future: BelgianLicensePlateFormatter, GermanLicensePlateFormatter, etc.
```

**For MVP**: All license plates processed as Dutch. If validation fails, user sees error.

---

## Summary

| Component | Type | Purpose | Changes |
|-----------|------|---------|---------|
| **DutchLicensePlate** | Value Object | Encapsulates storage/display values | NEW |
| **DutchLicensePlatePattern** | Enum | Identifies RDW pattern type | NEW |
| **Vehicle.LicensePlate** | Entity Property | Stores normalized string | No change |
| **VehicleCreateDto.LicensePlate** | DTO Property | Accepts flexible input | Docs updated |
| **VehicleDetailsDto.LicensePlate** | DTO Property | Returns formatted display | Docs updated |
| **VehicleSearchResultDto.LicensePlate** | DTO Property | Returns formatted display | Docs updated |

**Database Impact**: None - no schema changes, no migrations required.

**Backward Compatibility**: Existing data continues to work. New validation applies to new/edited records only.
