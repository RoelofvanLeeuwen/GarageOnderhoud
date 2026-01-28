# Contract: IDutchLicensePlateFormatter Interface

**Namespace**: `GarageOnderhoud.Application.Interfaces`  
**Type**: Service Interface  
**Purpose**: Define contract for license plate validation, normalization, and formatting operations  
**Implementation**: `DutchLicensePlateFormatter` (Application layer)

## Interface Definition

```csharp
namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service for formatting and validating Dutch license plates.
/// </summary>
public interface IDutchLicensePlateFormatter
{
    /// <summary>
    /// Formats a normalized license plate for display with proper Dutch dash placement.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 5-8 characters, e.g., "K445PD").
    /// </param>
    /// <returns>
    /// Formatted license plate with dashes (e.g., "K-445-PD").
    /// Returns input as-is if pattern is not recognized (graceful degradation).
    /// </returns>
    string FormatForDisplay(string normalizedPlate);

    /// <summary>
    /// Validates a license plate input against Dutch RDW patterns.
    /// </summary>
    /// <param name="input">
    /// License plate input in any format (e.g., "k-445-pd", "K445PD", "K-445-PD").
    /// </param>
    /// <param name="errorMessage">
    /// Output parameter containing detailed validation error if validation fails.
    /// Null if validation succeeds.
    /// </param>
    /// <returns>
    /// True if the input is a valid Dutch license plate (after normalization).
    /// False if validation fails.
    /// </returns>
    bool TryValidate(string input, out string? errorMessage);

    /// <summary>
    /// Normalizes license plate input to storage format (uppercase, no dashes).
    /// </summary>
    /// <param name="input">
    /// License plate in any format (e.g., "k-445-pd", "K445PD", "K-445-PD").
    /// </param>
    /// <returns>
    /// Normalized license plate (e.g., "K445PD").
    /// </returns>
    string NormalizeInput(string input);

    /// <summary>
    /// Detects which Dutch RDW pattern a normalized license plate matches.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 5-8 characters).
    /// </param>
    /// <returns>
    /// The detected pattern enum value, or null if no pattern matches.
    /// </returns>
    DutchLicensePlatePattern? DetectPattern(string normalizedPlate);
}
```

## Method Contracts

### FormatForDisplay

**Purpose**: Convert normalized storage format to human-readable display format with dashes

**Pre-conditions**:
- Input should be normalized (uppercase, no dashes)
- Input length should be 5-8 characters for valid Dutch plates

**Post-conditions**:
- Returns formatted string with dashes at correct positions
- Returns input unchanged if pattern not recognized (graceful degradation)
- Never throws exceptions

**Examples**:
```csharp
FormatForDisplay("K445PD")   → "K-445-PD"    // Historical pattern
FormatForDisplay("AB1234")   → "AB-12-34"    // Modern pattern
FormatForDisplay("INVALID")  → "INVALID"     // Unknown pattern, returns as-is
```

**Performance**: <5ms per call (using compiled regex)

---

### TryValidate

**Purpose**: Validate user input against all 13 Dutch license plate patterns

**Pre-conditions**:
- Input can be any string (null, empty, formatted, unformatted)

**Post-conditions**:
- Returns `true` if input matches one of 13 patterns after normalization
- Returns `false` if validation fails
- Sets `errorMessage` to detailed error if validation fails
- Sets `errorMessage` to `null` if validation succeeds
- Never throws exceptions

**Validation Sequence**:
1. Check for null/whitespace → Error: "License plate cannot be empty"
2. Check for invalid characters → Error: "License plate contains invalid characters..."
3. Normalize input (uppercase, remove dashes/spaces)
4. Check length (5-8 characters) → Error: "License plate must be 5-8 characters..."
5. Check pattern match → Error: "Invalid license plate format. Dutch plates must match..."

**Examples**:
```csharp
// Valid historical plate
TryValidate("K-445-PD", out var error)  → true, error = null

// Valid modern plate (lowercase, spaces)
TryValidate("ab 12 34", out var error)  → true, error = null

// Invalid length
TryValidate("ABC", out var error)  → false, error = "License plate must be 5-8 characters..."

// Invalid pattern
TryValidate("AAAAAA", out var error)  → false, error = "Invalid license plate format..."
```

**Error Messages** (user-facing, in Dutch):
- Empty: `"License plate cannot be empty"`
- Invalid characters: `"License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed"`
- Wrong length: `"License plate must be 5-8 characters (after removing spaces and dashes)"`
- Invalid format: `"Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX, X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99 (X=letter, 9=digit)"`

---

### NormalizeInput

**Purpose**: Convert any input format to consistent storage format

**Pre-conditions**: None (accepts any string including null/empty)

**Post-conditions**:
- Returns uppercase string with dashes and spaces removed
- Returns empty string for null/whitespace input
- Never throws exceptions

**Normalization Rules**:
1. Convert to uppercase: `ToUpperInvariant()`
2. Remove dashes: `Regex.Replace(input, @"[\s\-]", "")`
3. Remove spaces: (same regex as above)

**Examples**:
```csharp
NormalizeInput("k-445-pd")    → "K445PD"
NormalizeInput("K 445 PD")    → "K445PD"
NormalizeInput("K445PD")      → "K445PD"
NormalizeInput("  k-445-pd ") → "K445PD"
NormalizeInput(null)          → ""
```

**Performance**: <1ms per call (simple string operations)

---

### DetectPattern

**Purpose**: Identify which of the 13 patterns a normalized plate matches

**Pre-conditions**:
- Input should be normalized (uppercase, no dashes)
- Input should be 5-8 characters for valid Dutch plates

**Post-conditions**:
- Returns matching `DutchLicensePlatePattern` enum value if found
- Returns `null` if no pattern matches
- Never throws exceptions

**Pattern Matching Order** (first match wins):
1. XX9999 (Sidecode 1)
2. Num9999XX (Sidecode 2)
3. Num99XX99 (Sidecode 3)
4. XX99XX (Sidecode 4)
5. XXXX99 (Sidecode 5)
6. Num99XXXX (Sidecode 6)
7. X999XX (Historical)
8. XX999XX (Historical)
9. X99XX (Historical)
10. XX999X (Historical)
11. XXX99X (Historical)
12. X999X (Historical)
13. Num9XXX99 (Historical)

**Examples**:
```csharp
DetectPattern("K445PD")   → DutchLicensePlatePattern.X999XX
DetectPattern("AB1234")   → DutchLicensePlatePattern.XX9999
DetectPattern("INVALID")  → null
DetectPattern("ABC")      → null  // Too short
```

**Performance**: <5ms per call (compiled regex, worst case 13 checks)

---

## Implementation Requirements

**Thread Safety**: Implementation must be thread-safe (stateless service, compiled regex)

**Performance**: 
- FormatForDisplay: <5ms per call
- TryValidate: <5ms per call (including normalization and pattern detection)
- NormalizeInput: <1ms per call
- DetectPattern: <5ms per call

**Error Handling**: 
- All methods must use graceful degradation (no exceptions)
- Use `out` parameters for error reporting, not exceptions
- Return sensible defaults (empty string, null, false) for invalid input

**Logging**: Implementation may log validation failures for diagnostics

---

## Usage Examples

### Blazor Component (Presentation Layer)

```csharp
@inject IDutchLicensePlateFormatter PlateFormatter

<EditForm Model="vehicle">
    <InputText @bind-Value="vehicle.LicensePlate" />
    <button type="button" @onclick="ValidatePlate">Validate</button>
    @if (!string.IsNullOrEmpty(validationError))
    {
        <div class="alert alert-danger">@validationError</div>
    }
</EditForm>

@code {
    private string? validationError;

    private void ValidatePlate()
    {
        if (PlateFormatter.TryValidate(vehicle.LicensePlate, out var error))
        {
            validationError = null;
            vehicle.LicensePlate = PlateFormatter.NormalizeInput(vehicle.LicensePlate);
        }
        else
        {
            validationError = error;
        }
    }
}
```

### Service Layer (Application Layer)

```csharp
public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _repository;
    private readonly IDutchLicensePlateFormatter _plateFormatter;

    public async Task<Vehicle> RegisterVehicleAsync(string licensePlate, ...)
    {
        // Validate plate
        if (!_plateFormatter.TryValidate(licensePlate, out var error))
        {
            throw new ArgumentException(error);
        }

        // Normalize for storage
        var normalized = _plateFormatter.NormalizeInput(licensePlate);

        // Check for duplicates
        if (await _repository.ExistsByLicensePlateAsync(normalized))
        {
            throw new DuplicateLicensePlateException(normalized);
        }

        // Create vehicle
        var vehicle = new Vehicle { LicensePlate = normalized, ... };
        return await _repository.AddAsync(vehicle);
    }
}
```

### Display Helper (Presentation Layer)

```csharp
@inject IDutchLicensePlateFormatter PlateFormatter

<div class="license-plate">
    @PlateFormatter.FormatForDisplay(vehicle.LicensePlate)
</div>
```

---

## Breaking Changes

**From v1 (Sidecode only) → v2 (with Historical)**:
- ✅ No method signatures changed
- ✅ No return types changed
- ✅ No parameter types changed
- ⚠️ Behavior change: `TryValidate` now accepts 5-8 character plates (was: exactly 6)
- ⚠️ Behavior change: Error messages now list 13 patterns (was: 6)
- ⚠️ Behavior change: `DetectPattern` returns 7 additional enum values

**Backward Compatibility**: 
- ✅ All existing calls remain valid
- ✅ All existing plates (6 characters) still validate correctly
- ✅ No code changes required in consuming services/components

---

## Dependencies

**Depends On**:
- `DutchLicensePlatePattern` enum (Domain layer)

**Used By**:
- Blazor components (Presentation layer)
- VehicleService (Application layer)
- Test classes

**Injected Via**: Dependency Injection (registered in `RegisterApplication` extension method)

---

## Testing Contract

**Test Coverage Requirements**:

1. **FormatForDisplay**:
   - ✅ All 13 patterns format correctly
   - ✅ Invalid input returns input unchanged
   - ✅ Null/empty returns empty

2. **TryValidate**:
   - ✅ All 13 patterns validate successfully
   - ✅ Invalid lengths return false with correct error
   - ✅ Invalid patterns return false with correct error
   - ✅ Invalid characters return false with correct error
   - ✅ Null/empty returns false with correct error

3. **NormalizeInput**:
   - ✅ Lowercase converted to uppercase
   - ✅ Dashes removed
   - ✅ Spaces removed
   - ✅ Mixed case handled
   - ✅ Null/empty returns empty

4. **DetectPattern**:
   - ✅ All 13 patterns detected correctly
   - ✅ Invalid plates return null
   - ✅ Short plates return null
   - ✅ Long plates return null

**Test Files**:
- `DutchLicensePlateFormatterTests.cs` (Application.Tests)

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025-01-20 | Initial release with 6 Sidecode patterns |
| 2.0 | 2025-01-24 | Extended to support 7 historical patterns (bug fix 003) |
