# IDutchLicensePlateFormatter Interface Contract

**Feature**: 002-dutch-plate-formatting  
**Location**: `GarageOnderhoud.Application/Interfaces/IDutchLicensePlateFormatter.cs`  
**Purpose**: Service interface for Dutch license plate formatting and validation

---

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
    /// Normalized license plate (uppercase, no dashes, 6 characters, e.g., "12AB34").
    /// </param>
    /// <returns>
    /// Formatted license plate with dashes (e.g., "12-AB-34").
    /// Returns input as-is if pattern is not recognized.
    /// </returns>
    /// <remarks>
    /// This method does not throw exceptions. If the input doesn't match a known
    /// Dutch pattern, it returns the input unchanged for backward compatibility
    /// with existing data that may not conform to modern RDW patterns.
    /// </remarks>
    string FormatForDisplay(string normalizedPlate);

    /// <summary>
    /// Validates a license plate input against Dutch RDW patterns.
    /// </summary>
    /// <param name="input">
    /// License plate input in any format (e.g., "12-AB-34", "12ab34", "AB-12-CD").
    /// </param>
    /// <param name="errorMessage">
    /// Output parameter containing detailed validation error if validation fails.
    /// Null if validation succeeds.
    /// </param>
    /// <returns>
    /// True if the input is a valid Dutch license plate (after normalization).
    /// False if validation fails.
    /// </returns>
    /// <remarks>
    /// Normalization process: removes dashes and spaces, converts to uppercase.
    /// Validation checks: length (must be 6), pattern matching (one of 6 RDW formats).
    /// </remarks>
    bool TryValidate(string input, out string? errorMessage);

    /// <summary>
    /// Normalizes license plate input to storage format (uppercase, no dashes).
    /// </summary>
    /// <param name="input">
    /// License plate in any format (e.g., "12-AB-34", "12ab34").
    /// </param>
    /// <returns>
    /// Normalized license plate (e.g., "12AB34").
    /// </returns>
    /// <remarks>
    /// This method only performs normalization (remove dashes/spaces, uppercase).
    /// It does NOT validate. Use TryValidate for validation.
    /// </remarks>
    string NormalizeInput(string input);

    /// <summary>
    /// Detects which Dutch RDW pattern a normalized license plate matches.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 6 characters).
    /// </param>
    /// <returns>
    /// The detected pattern enum value, or null if no pattern matches.
    /// </returns>
    DutchLicensePlatePattern? DetectPattern(string normalizedPlate);
}
```

---

## Method Specifications

### FormatForDisplay

**Purpose**: Convert stored (normalized) license plate to human-readable display format.

**Input**:
- `normalizedPlate`: "12AB34" (uppercase, no dashes, 6 characters)

**Output**:
- "12-AB-34" (formatted with dashes according to detected pattern)

**Behavior**:
- Detects pattern using regex matching
- Inserts dashes at appropriate positions based on pattern
- Returns input unchanged if pattern not recognized (graceful degradation)
- Never throws exceptions

**Pattern Mapping**:
| Input | Detected Pattern | Output |
|-------|------------------|--------|
| "AB1234" | XX-99-99 | "AB-12-34" |
| "1234AB" | 99-99-XX | "12-34-AB" |
| "12AB34" | 99-XX-99 | "12-AB-34" |
| "AB12CD" | XX-99-XX | "AB-12-CD" |
| "ABCD12" | XX-XX-99 | "AB-CD-12" |
| "12ABCD" | 99-XX-XX | "12-AB-CD" |
| "INVALID" | None | "INVALID" (unchanged) |

**Performance**: <5ms per call (compiled regex)

---

### TryValidate

**Purpose**: Validate user input against Dutch RDW patterns before storage.

**Input**:
- `input`: "12-ab-34" or "12AB34" or "AB-12-CD" (any format)

**Output**:
- `bool`: true if valid, false if invalid
- `errorMessage`: detailed error or null if valid

**Validation Steps**:
1. Normalize input (remove dashes/spaces, uppercase)
2. Check length (must be exactly 6 characters)
3. Check pattern (must match one of 6 RDW patterns)
4. Check character set (A-Z letters, 0-9 digits only)

**Error Messages**:

| Validation Failure | Error Message |
|-------------------|---------------|
| Null/whitespace input | "License plate cannot be empty" |
| Wrong length after normalization | "License plate must be exactly 6 characters (after removing spaces and dashes)" |
| No pattern match | "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)" |
| Special characters | "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed" |

**Example Usage**:
```csharp
if (formatter.TryValidate("12-ab-34", out var error))
{
    // Valid - proceed with storage
    var normalized = formatter.NormalizeInput("12-ab-34"); // "12AB34"
}
else
{
    // Invalid - show error to user
    Console.WriteLine(error); // "Invalid license plate format..."
}
```

---

### NormalizeInput

**Purpose**: Convert user input to normalized storage format.

**Input**:
- `input`: "12-AB-34" or "12ab34" or "AB 12 CD" (any format)

**Output**:
- "12AB34" (uppercase, no dashes or spaces)

**Process**:
1. Remove all dashes (`-`)
2. Remove all spaces (` `)
3. Convert to uppercase invariant culture

**No Validation**: This method does NOT check if the result is a valid Dutch pattern. Always use `TryValidate` before calling `NormalizeInput` if validation is needed.

**Example**:
```csharp
var result1 = formatter.NormalizeInput("12-ab-34"); // "12AB34"
var result2 = formatter.NormalizeInput("AB 12 CD"); // "AB12CD"
var result3 = formatter.NormalizeInput("invalid123"); // "INVALID123" (no validation!)
```

---

### DetectPattern

**Purpose**: Identify which of the 6 Dutch RDW patterns a license plate matches.

**Input**:
- `normalizedPlate`: "12AB34" (must already be normalized)

**Output**:
- `DutchLicensePlatePattern?`: Enum value or null if no match

**Pattern Detection Logic**:

| Pattern | Regex | Example Input | Returns |
|---------|-------|---------------|---------|
| XX-99-99 | `^[A-Z]{2}\d{4}$` | "AB1234" | `DutchLicensePlatePattern.XX9999` |
| 99-99-XX | `^\d{4}[A-Z]{2}$` | "1234AB" | `DutchLicensePlatePattern.Num9999XX` |
| 99-XX-99 | `^\d{2}[A-Z]{2}\d{2}$` | "12AB34" | `DutchLicensePlatePattern.Num99XX99` |
| XX-99-XX | `^[A-Z]{2}\d{2}[A-Z]{2}$` | "AB12CD" | `DutchLicensePlatePattern.XX99XX` |
| XX-XX-99 | `^[A-Z]{4}\d{2}$` | "ABCD12" | `DutchLicensePlatePattern.XXXX99` |
| 99-XX-XX | `^\d{2}[A-Z]{4}$` | "12ABCD" | `DutchLicensePlatePattern.Num99XXXX` |
| No match | - | "INVALID" | `null` |

**Example Usage**:
```csharp
var pattern = formatter.DetectPattern("12AB34");
if (pattern.HasValue)
{
    Console.WriteLine(pattern.Value); // "Num99XX99"
}
else
{
    Console.WriteLine("Unknown pattern");
}
```

---

## Dependency Injection Registration

**Location**: `GarageOnderhoud.Application/Extensions/RegisterApplication.cs`

**Registration**:
```csharp
public static IServiceCollection RegisterApplication(this IServiceCollection services)
{
    // Existing registrations
    services.AddScoped<IVehicleService, VehicleService>();
    services.AddScoped<IMaintenanceRecordService, MaintenanceRecordService>();
    
    // NEW: Register Dutch license plate formatter
    services.AddSingleton<IDutchLicensePlateFormatter, DutchLicensePlateFormatter>();
    
    return services;
}
```

**Lifetime**: `Singleton` - The formatter is stateless and uses compiled regex, making it safe and efficient to share across all requests.

---

## Implementation Notes

**Thread Safety**: The implementation must be thread-safe (stateless, compiled regex are thread-safe).

**Performance Optimization**:
- Use `RegexOptions.Compiled` for all pattern regex instances
- Cache regex instances as static readonly fields
- Avoid LINQ/allocations in hot paths

**Backward Compatibility**:
- `FormatForDisplay` must NOT throw on invalid input (graceful degradation for legacy data)
- `TryValidate` provides opt-in strict validation for new data

**Testing Requirements**:
- Unit tests for each method
- Test all 6 pattern types
- Test edge cases (null, empty, special characters, wrong length)
- Performance benchmarks (<5ms for FormatForDisplay, <10ms for TryValidate)

---

## Usage Examples

### Example 1: Creating a Vehicle (VehicleService)

```csharp
public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto createDto)
{
    // Validate Dutch license plate format
    if (!_formatter.TryValidate(createDto.LicensePlate, out var validationError))
    {
        throw new ArgumentException(validationError, nameof(createDto.LicensePlate));
    }
    
    // Normalize for storage
    var normalizedPlate = _formatter.NormalizeInput(createDto.LicensePlate);
    
    // Check for duplicate
    if (await _vehicleRepository.ExistsByLicensePlateAsync(normalizedPlate))
    {
        throw new DuplicateLicensePlateException(normalizedPlate);
    }
    
    // Create vehicle with normalized plate
    var vehicle = new Vehicle
    {
        LicensePlate = normalizedPlate, // "12AB34"
        // ... other properties
    };
    
    var created = await _vehicleRepository.CreateAsync(vehicle);
    
    // Return DTO with formatted display value
    return new VehicleDetailsDto
    {
        LicensePlate = _formatter.FormatForDisplay(created.LicensePlate), // "12-AB-34"
        // ... other properties
    };
}
```

### Example 2: Displaying License Plates (Blazor Component)

```razor
@inject IDutchLicensePlateFormatter Formatter

@foreach (var vehicle in vehicles)
{
    <div>
        <strong>@Formatter.FormatForDisplay(vehicle.LicensePlate)</strong>
        <span>@vehicle.Make @vehicle.Model</span>
    </div>
}
```

### Example 3: Search Normalization (VehicleService)

```csharp
public async Task<IEnumerable<VehicleSearchResultDto>> SearchByLicensePlateAsync(string searchTerm)
{
    // Normalize search input (same as storage normalization)
    var normalized = _formatter.NormalizeInput(searchTerm);
    
    var vehicles = await _vehicleRepository.SearchByLicensePlateAsync(normalized);
    
    return vehicles.Select(v => new VehicleSearchResultDto
    {
        LicensePlate = _formatter.FormatForDisplay(v.LicensePlate), // Format for display
        // ... other properties
    });
}
```

---

## Contract Verification Checklist

- [ ] All methods have XML documentation
- [ ] Input parameters are validated (null checks, etc.)
- [ ] Error messages are clear and actionable
- [ ] No business logic leaks into presentation layer
- [ ] Thread-safe implementation (stateless)
- [ ] Performance targets documented
- [ ] Backward compatibility maintained
- [ ] Unit tests cover all methods and patterns
