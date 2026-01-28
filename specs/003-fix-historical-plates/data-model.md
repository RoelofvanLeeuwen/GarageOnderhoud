# Data Model: Historical Dutch License Plate Validation

**Feature**: 003-fix-historical-plates  
**Date**: 2025-01-24  
**Type**: Bug Fix (No New Entities)

## Overview

This bug fix extends the existing license plate validation model to support 7 additional historical Dutch license plate patterns. **No new entities are created**; only modifications to existing value objects and enums.

## Entities (No Changes)

### Vehicle (Existing - No Modifications)

The `Vehicle` entity stores license plates as a simple string property. No changes are required to the entity itself.

```csharp
// Existing entity in GarageOnderhoud.Domain/Entities/Vehicle.cs
public class Vehicle
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; }  // Stores normalized format (e.g., "K445PD")
    // ... other properties
}
```

**Why No Changes**: 
- License plates are stored as strings, not as complex objects
- Storage format is already normalized (uppercase, no dashes)
- Historical plates fit within existing string constraints (5-8 characters vs. existing 6)

## Value Objects (Modified)

### DutchLicensePlatePattern (Enum)

**File**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlatePattern.cs`

**Purpose**: Enumeration of all valid Dutch license plate patterns (Sidecode and historical)

**Modifications**: Add 7 new enum values

```csharp
/// <summary>
/// Represents all valid Dutch RDW license plate patterns (Sidecode 1-6 plus historical).
/// </summary>
public enum DutchLicensePlatePattern
{
    // EXISTING VALUES (unchanged)
    
    /// <summary>
    /// Pattern XX-99-99: Two letters followed by four digits (e.g., "AB-12-34").
    /// Sidecode 1, used from 1951-1965.
    /// </summary>
    XX9999,

    /// <summary>
    /// Pattern 99-99-XX: Four digits followed by two letters (e.g., "12-34-AB").
    /// Sidecode 2, used from 1965-1973.
    /// </summary>
    Num9999XX,

    /// <summary>
    /// Pattern 99-XX-99: Two digits, two letters, two digits (e.g., "12-AB-34").
    /// Sidecode 3, used from 1973-1978.
    /// </summary>
    Num99XX99,

    /// <summary>
    /// Pattern XX-99-XX: Two letters, two digits, two letters (e.g., "AB-12-CD").
    /// Sidecode 4, used from 1978-1991.
    /// </summary>
    XX99XX,

    /// <summary>
    /// Pattern XX-XX-99: Four letters followed by two digits (e.g., "AB-CD-12").
    /// Sidecode 5, used from 1991-1999.
    /// </summary>
    XXXX99,

    /// <summary>
    /// Pattern 99-XX-XX: Two digits followed by four letters (e.g., "12-AB-CD").
    /// Sidecode 6, used from 1999-2006.
    /// </summary>
    Num99XXXX,

    // NEW VALUES (historical patterns)

    /// <summary>
    /// Pattern X-999-XX: One letter, three digits, two letters (e.g., "K-445-PD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X999XX,

    /// <summary>
    /// Pattern XX-999-XX: Two letters, three digits, two letters (e.g., "AB-445-CD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XX999XX,

    /// <summary>
    /// Pattern X-99-XX: One letter, two digits, two letters (e.g., "K-44-PD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X99XX,

    /// <summary>
    /// Pattern XX-999-X: Two letters, three digits, one letter (e.g., "AB-445-C").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XX999X,

    /// <summary>
    /// Pattern XXX-99-X: Three letters, two digits, one letter (e.g., "ABC-44-D").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XXX99X,

    /// <summary>
    /// Pattern X-999-X: One letter, three digits, one letter (e.g., "K-445-C").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X999X,

    /// <summary>
    /// Pattern 9-XXX-99: One digit, three letters, two digits (e.g., "1-ABC-44").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    Num9XXX99
}
```

**Field Breakdown**:
- **Existing**: 6 values (XX9999 through Num99XXXX)
- **New**: 7 values (X999XX through Num9XXX99)
- **Total**: 13 enumeration values

**Naming Convention**:
- `X` = letter position
- `9` = digit position
- `Num` prefix = pattern starts with digit (e.g., `Num9XXX99` for 9-XXX-99)

**Validation Rules**: None (enum is compile-time constant)

---

### DutchLicensePlate (Value Object)

**File**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs`

**Purpose**: Immutable value object representing a validated Dutch license plate with storage and display formats

**Modifications**:
1. Add 7 new compiled regex patterns (private static readonly fields)
2. Update length validation from `== 6` to `>= 5 && <= 8`
3. Add 7 new cases to `DetectPatternInternal` method
4. Add 7 new cases to `FormatForDisplayInternal` method
5. Update exception message to list historical patterns

**Modified Properties** (no changes to existing properties):

```csharp
public sealed class DutchLicensePlate : IEquatable<DutchLicensePlate>
{
    /// <summary>
    /// Normalized storage format (uppercase, no dashes, e.g., "K445PD").
    /// Length: 5-8 characters (was: exactly 6).
    /// </summary>
    public string StorageValue { get; }

    /// <summary>
    /// Human-readable display format with dashes (e.g., "K-445-PD").
    /// </summary>
    public string DisplayValue { get; }

    /// <summary>
    /// The Dutch RDW pattern type this license plate follows (Sidecode or historical).
    /// </summary>
    public DutchLicensePlatePattern Pattern { get; }
}
```

**New Private Fields** (regex patterns):

```csharp
// NEW: Historical pattern regexes
private static readonly Regex Pattern_X999XX = new(@"^[A-Z]\d{3}[A-Z]{2}$", RegexOptions.Compiled);
private static readonly Regex Pattern_XX999XX = new(@"^[A-Z]{2}\d{3}[A-Z]{2}$", RegexOptions.Compiled);
private static readonly Regex Pattern_X99XX = new(@"^[A-Z]\d{2}[A-Z]{2}$", RegexOptions.Compiled);
private static readonly Regex Pattern_XX999X = new(@"^[A-Z]{2}\d{3}[A-Z]$", RegexOptions.Compiled);
private static readonly Regex Pattern_XXX99X = new(@"^[A-Z]{3}\d{2}[A-Z]$", RegexOptions.Compiled);
private static readonly Regex Pattern_X999X = new(@"^[A-Z]\d{3}[A-Z]$", RegexOptions.Compiled);
private static readonly Regex Pattern_9XXX99 = new(@"^\d[A-Z]{3}\d{2}$", RegexOptions.Compiled);
```

**Modified Validation Logic**:

```csharp
// BEFORE (existing):
if (normalized.Length != 6)
{
    throw new ArgumentException(
        "License plate must be exactly 6 characters (after removing spaces and dashes)",
        nameof(input));
}

// AFTER (modified):
if (normalized.Length < 5 || normalized.Length > 8)
{
    throw new ArgumentException(
        "License plate must be 5-8 characters (after removing spaces and dashes)",
        nameof(input));
}
```

**Modified Pattern Detection**:

```csharp
private static DutchLicensePlatePattern? DetectPatternInternal(string normalized)
{
    // Existing checks (unchanged)
    if (Pattern_XX9999.IsMatch(normalized)) return DutchLicensePlatePattern.XX9999;
    if (Pattern_9999XX.IsMatch(normalized)) return DutchLicensePlatePattern.Num9999XX;
    if (Pattern_99XX99.IsMatch(normalized)) return DutchLicensePlatePattern.Num99XX99;
    if (Pattern_XX99XX.IsMatch(normalized)) return DutchLicensePlatePattern.XX99XX;
    if (Pattern_XXXX99.IsMatch(normalized)) return DutchLicensePlatePattern.XXXX99;
    if (Pattern_99XXXX.IsMatch(normalized)) return DutchLicensePlatePattern.Num99XXXX;

    // NEW: Historical pattern checks
    if (Pattern_X999XX.IsMatch(normalized)) return DutchLicensePlatePattern.X999XX;
    if (Pattern_XX999XX.IsMatch(normalized)) return DutchLicensePlatePattern.XX999XX;
    if (Pattern_X99XX.IsMatch(normalized)) return DutchLicensePlatePattern.X99XX;
    if (Pattern_XX999X.IsMatch(normalized)) return DutchLicensePlatePattern.XX999X;
    if (Pattern_XXX99X.IsMatch(normalized)) return DutchLicensePlatePattern.XXX99X;
    if (Pattern_X999X.IsMatch(normalized)) return DutchLicensePlatePattern.X999X;
    if (Pattern_9XXX99.IsMatch(normalized)) return DutchLicensePlatePattern.Num9XXX99;

    return null;
}
```

**Modified Display Formatting**:

```csharp
private static string FormatForDisplayInternal(string normalized, DutchLicensePlatePattern pattern)
{
    return pattern switch
    {
        // Existing cases (unchanged - all 6 characters with 2-2-2 split)
        DutchLicensePlatePattern.XX9999 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
        DutchLicensePlatePattern.Num9999XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
        DutchLicensePlatePattern.Num99XX99 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
        DutchLicensePlatePattern.XX99XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
        DutchLicensePlatePattern.XXXX99 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
        DutchLicensePlatePattern.Num99XXXX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",

        // NEW: Historical patterns with variable segment lengths
        DutchLicensePlatePattern.X999XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}",   // 1-3-2
        DutchLicensePlatePattern.XX999XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 2)}",  // 2-3-2
        DutchLicensePlatePattern.X99XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 2)}-{normalized.Substring(3, 2)}",    // 1-2-2
        DutchLicensePlatePattern.XX999X => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 1)}",   // 2-3-1
        DutchLicensePlatePattern.XXX99X => $"{normalized.Substring(0, 3)}-{normalized.Substring(3, 2)}-{normalized.Substring(5, 1)}",   // 3-2-1
        DutchLicensePlatePattern.X999X => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 1)}",    // 1-3-1
        DutchLicensePlatePattern.Num9XXX99 => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}", // 1-3-2

        _ => normalized
    };
}
```

**Invariants** (maintained):
- StorageValue is always uppercase, no dashes, 5-8 characters
- DisplayValue always has dashes in correct positions
- Pattern always matches one of the 13 enum values
- Equality based on StorageValue (case-insensitive)
- Immutable after construction

---

## Services (Modified)

### DutchLicensePlateFormatter (Service)

**File**: `GarageOnderhoud.Application/Services/DutchLicensePlateFormatter.cs`

**Purpose**: Application layer service for validating and formatting license plates (used by UI and business logic)

**Modifications**: Mirror the changes made to `DutchLicensePlate` value object

1. Add 7 new compiled regex patterns (private static readonly fields)
2. Update error message in `TryValidate` from "exactly 6 characters" to "5-8 characters"
3. Update error message to list historical patterns
4. Add 7 new cases to `DetectPattern` method
5. Update `FormatForDisplay` to handle variable-length segments

**Modified Methods**:

```csharp
public bool TryValidate(string input, out string? errorMessage)
{
    // ... existing validation logic

    // BEFORE:
    if (normalized.Length != 6)
    {
        errorMessage = "License plate must be exactly 6 characters (after removing spaces and dashes)";
        return false;
    }

    // AFTER:
    if (normalized.Length < 5 || normalized.Length > 8)
    {
        errorMessage = "License plate must be 5-8 characters (after removing spaces and dashes)";
        return false;
    }

    // ... pattern detection

    // BEFORE error message:
    errorMessage = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)";

    // AFTER error message (add historical patterns):
    errorMessage = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX, X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99 (X=letter, 9=digit)";
}

public string FormatForDisplay(string normalizedPlate)
{
    // ... existing logic
    
    // MODIFY: Handle variable-length plates (5-8 characters instead of just 6)
    if (normalizedPlate.Length >= 5 && normalizedPlate.Length <= 8)
    {
        var pattern = DetectPattern(normalizedPlate);
        if (!pattern.HasValue)
        {
            return normalizedPlate; // Graceful degradation
        }

        // Use pattern-specific formatting (same switch logic as value object)
        return pattern.Value switch
        {
            // ... existing cases
            // ... new historical pattern cases
        };
    }

    return normalizedPlate;
}
```

**Signature Changes**: None (all public method signatures remain identical)

**Interface Changes**: None (`IDutchLicensePlateFormatter` unchanged)

---

## Database Schema (No Changes)

**Table**: `Vehicles`

**Affected Column**: `LicensePlate` (VARCHAR/TEXT)

**Migration Required**: ❌ No

**Reason**: 
- Column already stores strings
- Historical plates (5-8 chars) fit within existing VARCHAR/TEXT constraints
- Storage format is normalized (no dashes), same as before
- Existing data remains valid (all modern plates are 6 characters normalized)

**Data Validation**:
- No cleanup scripts required
- Existing plates continue to work without modification
- New plates follow same storage conventions

---

## State Transitions

### License Plate Lifecycle (No Changes)

1. **Input** → User enters plate in any format (e.g., "k-445-pd", "K445PD", "K-445-PD")
2. **Normalization** → System converts to uppercase, removes dashes/spaces ("K445PD")
3. **Validation** → System checks against 13 patterns (was: 6 patterns)
4. **Storage** → Normalized format stored in database ("K445PD")
5. **Display** → Formatted with dashes for UI ("K-445-PD")

**State Diagram**: No changes to lifecycle; only validation step now checks more patterns

---

## Relationships (No Changes)

The `DutchLicensePlate` value object has no direct relationships with other entities. It is used as a property of `Vehicle`:

```
Vehicle (Entity)
  └── LicensePlate: string (validated by DutchLicensePlate.Create)
```

**No Changes**: Historical plates do not introduce new relationships or foreign keys

---

## Validation Rules Summary

### Field-Level Validation

| Field | Rule (Before) | Rule (After) | Change |
|-------|---------------|--------------|--------|
| StorageValue | Length = 6, uppercase, no dashes | Length = 5-8, uppercase, no dashes | ✏️ Length range expanded |
| DisplayValue | Format: XX-XX-XX (8 chars) | Format: X-XXX-XX to XXX-XX-X (6-9 chars) | ✏️ Variable format |
| Pattern | One of 6 enum values | One of 13 enum values | ✏️ More options |

### Business Rules

1. **Uniqueness**: License plates must be unique per vehicle (unchanged, enforced at repository level)
2. **Format**: Must match one of 13 RDW-defined patterns (was: 6 patterns)
3. **Character Set**: Letters A-Z and digits 0-9 only (unchanged)
4. **Case Insensitivity**: "k-445-pd" = "K-445-PD" (unchanged)
5. **Normalization**: Input always normalized before validation (unchanged)

### Cross-Field Validation

No cross-field validation rules exist for license plates (they are standalone value objects)

---

## Summary of Changes

| Component | Change Type | Specific Modifications |
|-----------|-------------|------------------------|
| `DutchLicensePlatePattern` enum | **ADD** | 7 new enum values (X999XX through Num9XXX99) |
| `DutchLicensePlate` value object | **MODIFY** | Add 7 regex patterns, update length validation, update formatting |
| `DutchLicensePlateFormatter` service | **MODIFY** | Add 7 regex patterns, update error messages, update formatting |
| `IDutchLicensePlateFormatter` interface | **NO CHANGE** | Interface signature remains identical |
| `Vehicle` entity | **NO CHANGE** | LicensePlate property unchanged |
| Database schema | **NO CHANGE** | No migration required |

**Backward Compatibility**: ✅ All existing code, data, and tests remain functional

**Breaking Changes**: ❌ None
