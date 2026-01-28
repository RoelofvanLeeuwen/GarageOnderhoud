# DutchLicensePlate Value Object Contract

**Feature**: 002-dutch-plate-formatting  
**Location**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs`  
**Purpose**: Immutable value object representing a validated Dutch license plate

---

## Class Definition

```csharp
namespace GarageOnderhoud.Domain.ValueObjects;

/// <summary>
/// Represents a validated Dutch license plate with storage and display formats.
/// </summary>
public sealed class DutchLicensePlate : IEquatable<DutchLicensePlate>
{
    /// <summary>
    /// Normalized storage format (uppercase, no dashes, e.g., "12AB34").
    /// </summary>
    public string StorageValue { get; }

    /// <summary>
    /// Human-readable display format with dashes (e.g., "12-AB-34").
    /// </summary>
    public string DisplayValue { get; }

    /// <summary>
    /// The Dutch RDW pattern type this license plate follows.
    /// </summary>
    public DutchLicensePlatePattern Pattern { get; }

    /// <summary>
    /// Creates a validated Dutch license plate from input.
    /// </summary>
    /// <param name="input">License plate in any format (e.g., "12-AB-34", "12ab34").</param>
    /// <returns>A validated DutchLicensePlate instance.</returns>
    /// <exception cref="ArgumentException">Thrown if input is invalid.</exception>
    public static DutchLicensePlate Create(string input);

    /// <summary>
    /// Attempts to create a validated Dutch license plate from input.
    /// </summary>
    /// <param name="input">License plate in any format.</param>
    /// <param name="result">Output parameter containing the created instance if successful.</param>
    /// <returns>True if creation succeeded, false if input is invalid.</returns>
    public static bool TryCreate(string input, out DutchLicensePlate? result);

    /// <summary>
    /// Returns the display value for string representation.
    /// </summary>
    public override string ToString() => DisplayValue;

    /// <summary>
    /// Determines equality based on storage value (case-insensitive).
    /// </summary>
    public bool Equals(DutchLicensePlate? other);

    /// <summary>
    /// Determines equality based on storage value.
    /// </summary>
    public override bool Equals(object? obj);

    /// <summary>
    /// Generates hash code based on storage value.
    /// </summary>
    public override int GetHashCode();

    /// <summary>
    /// Equality operator.
    /// </summary>
    public static bool operator ==(DutchLicensePlate? left, DutchLicensePlate? right);

    /// <summary>
    /// Inequality operator.
    /// </summary>
    public static bool operator !=(DutchLicensePlate? left, DutchLicensePlate? right);
}
```

---

## Property Specifications

### StorageValue

**Type**: `string`  
**Access**: Get-only (immutable)  
**Format**: Uppercase, no dashes, exactly 6 characters  
**Examples**: "12AB34", "AB1234", "ABCD12"

**Purpose**: 
- Used for database storage in `Vehicle.LicensePlate` column
- Used for search/filtering operations (normalized comparison)
- Guaranteed to be in a consistent format for data integrity

**Validation**: Set during construction via factory methods, never null or empty

---

### DisplayValue

**Type**: `string`  
**Access**: Get-only (immutable)  
**Format**: Uppercase with dashes at pattern-specific positions, 8 characters (6 chars + 2 dashes)  
**Examples**: "12-AB-34", "AB-12-34", "AB-CD-12"

**Purpose**:
- Used for UI presentation (forms, lists, reports)
- Human-readable format familiar to Dutch users
- Automatically computed from StorageValue based on Pattern

**Pattern-Specific Formatting**:

| Pattern | StorageValue | DisplayValue |
|---------|--------------|--------------|
| XX-99-99 | "AB1234" | "AB-12-34" |
| 99-99-XX | "1234AB" | "12-34-AB" |
| 99-XX-99 | "12AB34" | "12-AB-34" |
| XX-99-XX | "AB12CD" | "AB-12-CD" |
| XX-XX-99 | "ABCD12" | "AB-CD-12" |
| 99-XX-XX | "12ABCD" | "12-AB-CD" |

---

### Pattern

**Type**: `DutchLicensePlatePattern` (enum)  
**Access**: Get-only (immutable)  
**Values**: One of 6 enum values (XX9999, Num9999XX, Num99XX99, XX99XX, XXXX99, Num99XXXX)

**Purpose**:
- Identifies which RDW pattern the license plate follows
- Used internally for dash placement in DisplayValue
- Can be used for analytics/reporting (e.g., count vehicles by pattern era)

**Auto-Detection**: Determined during construction by regex pattern matching

---

## Factory Methods

### Create (Throwing)

**Signature**:
```csharp
public static DutchLicensePlate Create(string input)
```

**Purpose**: Create a validated instance, throwing on invalid input.

**Parameters**:
- `input`: License plate in any format (e.g., "12-ab-34", "12AB34", "AB 12 CD")

**Returns**: 
- `DutchLicensePlate` instance with validated properties

**Throws**:
- `ArgumentNullException`: If input is null
- `ArgumentException`: If input is invalid (wrong length, wrong pattern, special characters)

**Validation Process**:
1. Check for null/whitespace → throw ArgumentNullException
2. Normalize: remove dashes/spaces, uppercase → "12AB34"
3. Check length (must be 6) → throw ArgumentException if wrong
4. Detect pattern via regex → throw ArgumentException if no match
5. Format for display based on pattern → "12-AB-34"
6. Construct instance with all properties

**Example Usage**:
```csharp
try
{
    var plate = DutchLicensePlate.Create("12-ab-34");
    Console.WriteLine(plate.StorageValue);  // "12AB34"
    Console.WriteLine(plate.DisplayValue);  // "12-AB-34"
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Invalid: {ex.Message}");
}
```

**Error Messages** (same as IDutchLicensePlateFormatter.TryValidate):
- Null/whitespace: "License plate cannot be empty"
- Wrong length: "License plate must be exactly 6 characters (after removing spaces and dashes)"
- No pattern match: "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)"
- Special characters: "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed"

---

### TryCreate (Non-Throwing)

**Signature**:
```csharp
public static bool TryCreate(string input, out DutchLicensePlate? result)
```

**Purpose**: Safely attempt to create an instance without throwing exceptions.

**Parameters**:
- `input`: License plate in any format
- `result`: Output parameter set to instance on success, null on failure

**Returns**:
- `true`: Creation succeeded, `result` contains valid instance
- `false`: Creation failed (invalid input), `result` is null

**Behavior**:
- Never throws exceptions (except for catastrophic failures like OutOfMemoryException)
- Internally catches all ArgumentException from Create method
- Preferred method for user input validation in UI/service layers

**Example Usage**:
```csharp
if (DutchLicensePlate.TryCreate("12-ab-34", out var plate))
{
    Console.WriteLine($"Valid: {plate.DisplayValue}");
}
else
{
    Console.WriteLine("Invalid license plate");
}
```

**Typical Use Cases**:
- Form validation in Blazor components
- Service layer validation before database operations
- Import/migration scripts processing bulk data

---

## Equality and Comparison

### Equality Logic

**Based On**: `StorageValue` (normalized format)  
**Case Sensitivity**: Case-insensitive (though StorageValue is always uppercase)  
**Null Handling**: Null is not equal to any instance

**Implementation**:
```csharp
public bool Equals(DutchLicensePlate? other)
{
    if (other is null) return false;
    return StorageValue.Equals(other.StorageValue, StringComparison.OrdinalIgnoreCase);
}
```

**Examples**:
```csharp
var plate1 = DutchLicensePlate.Create("12-AB-34");
var plate2 = DutchLicensePlate.Create("12ab34");   // Different input
var plate3 = DutchLicensePlate.Create("AB-12-34"); // Different pattern

Console.WriteLine(plate1 == plate2); // TRUE (same storage value "12AB34")
Console.WriteLine(plate1 == plate3); // FALSE (different storage values)
```

### Hash Code

**Based On**: `StorageValue.GetHashCode()` (case-insensitive)

**Purpose**: 
- Enables use in HashSet, Dictionary, etc.
- Two equal instances produce same hash code
- Consistent with Equals implementation

**Implementation**:
```csharp
public override int GetHashCode()
{
    return StorageValue.GetHashCode(StringComparison.OrdinalIgnoreCase);
}
```

---

## Usage Scenarios

### Scenario 1: Vehicle Creation (VehicleService)

```csharp
public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto dto)
{
    // Validate and create value object
    if (!DutchLicensePlate.TryCreate(dto.LicensePlate, out var plate))
    {
        throw new ArgumentException("Invalid Dutch license plate format", nameof(dto.LicensePlate));
    }
    
    // Use storage value for database
    var vehicle = new Vehicle
    {
        LicensePlate = plate.StorageValue, // "12AB34"
        // ... other properties
    };
    
    await _repository.CreateAsync(vehicle);
    
    // Return DTO with display value
    return new VehicleDetailsDto
    {
        LicensePlate = plate.DisplayValue, // "12-AB-34"
        // ... other properties
    };
}
```

### Scenario 2: Display Formatting (Read Operations)

```csharp
public async Task<VehicleDetailsDto> GetVehicleDetailsAsync(Guid id)
{
    var vehicle = await _repository.GetByIdAsync(id);
    
    // Format stored value for display
    var plate = DutchLicensePlate.TryCreate(vehicle.LicensePlate, out var formatted)
        ? formatted.DisplayValue
        : vehicle.LicensePlate; // Fallback to as-is if invalid
    
    return new VehicleDetailsDto
    {
        LicensePlate = plate, // "12-AB-34"
        // ... other properties
    };
}
```

### Scenario 3: Validation in UI (Blazor Component)

```razor
@code {
    private string licensePlateInput = "";
    private string? validationError;
    
    private void ValidateInput()
    {
        if (DutchLicensePlate.TryCreate(licensePlateInput, out var plate))
        {
            validationError = null;
            // Show formatted preview
            StateHasChanged();
        }
        else
        {
            validationError = "Invalid Dutch license plate format";
        }
    }
}
```

---

## Immutability Guarantees

**All properties are read-only** (get-only):
- `StorageValue` set during construction, never changes
- `DisplayValue` set during construction, never changes
- `Pattern` set during construction, never changes

**No setters or mutable state**:
- Cannot modify an instance after creation
- To change a license plate, create a new instance

**Thread Safety**:
- All instances are immutable → inherently thread-safe
- Safe to share across threads, cache, etc.

**Benefits**:
- Prevents accidental corruption
- Simplifies reasoning about state
- Enables safe caching and sharing
- Follows Value Object pattern principles

---

## Testing Requirements

### Unit Tests (Minimum Coverage)

**Happy Path Tests**:
- [ ] Create with each of 6 patterns (valid inputs)
- [ ] TryCreate returns true for all 6 patterns
- [ ] StorageValue correctly normalized (uppercase, no dashes)
- [ ] DisplayValue correctly formatted with dashes
- [ ] Pattern property correctly detected

**Edge Case Tests**:
- [ ] Input with dashes: "12-AB-34" → StorageValue "12AB34"
- [ ] Input without dashes: "12AB34" → Same result
- [ ] Input with lowercase: "12ab34" → Normalized to "12AB34"
- [ ] Input with spaces: "12 AB 34" → Normalized to "12AB34"
- [ ] Mixed case: "Ab-12-Cd" → "AB12CD", "AB-12-CD"

**Error Tests**:
- [ ] Null input → ArgumentNullException (Create) or false (TryCreate)
- [ ] Empty string → ArgumentException or false
- [ ] Whitespace only → ArgumentException or false
- [ ] Too short: "12AB3" (5 chars) → ArgumentException or false
- [ ] Too long: "12AB345" (7 chars) → ArgumentException or false
- [ ] Invalid pattern: "123456" (all digits) → ArgumentException or false
- [ ] Invalid pattern: "ABCDEF" (all letters) → ArgumentException or false
- [ ] Special characters: "12-A@-34" → ArgumentException or false

**Equality Tests**:
- [ ] Same storage value → Equal (plate1 == plate2)
- [ ] Different storage value → Not equal
- [ ] Null comparison → Not equal
- [ ] HashCode consistency → Equal instances have same hash

**Performance Tests**:
- [ ] Create from valid input: <10ms (including validation)
- [ ] TryCreate from valid input: <10ms
- [ ] Equality check: <1ms

---

## Implementation Notes

**Private Constructor**: 
- Constructor should be private to enforce factory method usage
- Ensures all instances are validated

**No Public Setters**:
- Properties must be init-only or get-only
- Set during construction via factory methods

**Validation in Factory**:
- All validation logic in factory methods (Create/TryCreate)
- Constructor assumes valid input (already validated)

**Regex Reuse**:
- Can reuse IDutchLicensePlateFormatter internally
- Alternatively, implement pattern detection directly in value object

**Error Consistency**:
- Error messages should match IDutchLicensePlateFormatter.TryValidate
- Ensure consistent user experience

---

## Design Decision Rationale

**Why Value Object instead of Entity?**
- License plates have no identity (equality based on value, not ID)
- Immutability is natural for license plates (don't change once issued)
- No lifecycle (no creation date, modification date needed)

**Why not use just string?**
- Type safety: can't accidentally assign invalid string
- Encapsulation: formatting/validation logic in one place
- Explicitness: `DutchLicensePlate` type documents intent

**Why both Create and TryCreate?**
- `Create`: For scenarios where invalid input is truly exceptional (throw early)
- `TryCreate`: For user input validation (no exceptions for bad data)

**Why separate StorageValue and DisplayValue?**
- Clear separation of concerns (persistence vs presentation)
- Prevents accidental use of formatted value in database queries
- Enables easy format changes without touching storage logic

---

## Contract Verification Checklist

- [ ] All properties are immutable (get-only)
- [ ] Factory methods validate all inputs
- [ ] Error messages are clear and actionable
- [ ] Equality based on storage value only
- [ ] HashCode consistent with Equals
- [ ] ToString returns human-readable value
- [ ] No dependencies on infrastructure or UI layers
- [ ] Thread-safe (immutable)
- [ ] Unit tests cover all scenarios
- [ ] XML documentation on all public members
