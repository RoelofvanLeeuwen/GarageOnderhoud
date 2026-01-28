# Contract: DutchLicensePlatePattern Enum

**Namespace**: `GarageOnderhoud.Domain.ValueObjects`  
**Type**: Enumeration  
**Purpose**: Define all valid Dutch RDW license plate patterns (Sidecode 1-6 plus historical formats)

## Enum Definition

```csharp
namespace GarageOnderhoud.Domain.ValueObjects;

/// <summary>
/// Represents all valid Dutch RDW license plate patterns.
/// </summary>
public enum DutchLicensePlatePattern
{
    // Modern Sidecode patterns (1951-2006)
    XX9999,        // Sidecode 1: XX-99-99 (e.g., AB-12-34)
    Num9999XX,     // Sidecode 2: 99-99-XX (e.g., 12-34-AB)
    Num99XX99,     // Sidecode 3: 99-XX-99 (e.g., 12-AB-34)
    XX99XX,        // Sidecode 4: XX-99-XX (e.g., AB-12-CD)
    XXXX99,        // Sidecode 5: XX-XX-99 (e.g., AB-CD-12)
    Num99XXXX,     // Sidecode 6: 99-XX-XX (e.g., 12-AB-CD)

    // Historical patterns (pre-1951, still in active use)
    X999XX,        // X-999-XX (e.g., K-445-PD) - PRIMARY BUG FIX
    XX999XX,       // XX-999-XX (e.g., AB-445-CD)
    X99XX,         // X-99-XX (e.g., K-44-PD)
    XX999X,        // XX-999-X (e.g., AB-445-C)
    XXX99X,        // XXX-99-X (e.g., ABC-44-D)
    X999X,         // X-999-X (e.g., K-445-C)
    Num9XXX99      // 9-XXX-99 (e.g., 1-ABC-44)
}
```

## Enum Values

| Value | Display Pattern | Normalized Length | Example (Display) | Example (Storage) | Era |
|-------|-----------------|-------------------|-------------------|-------------------|-----|
| `XX9999` | XX-99-99 | 6 | AB-12-34 | AB1234 | Sidecode 1 (1951-1965) |
| `Num9999XX` | 99-99-XX | 6 | 12-34-AB | 1234AB | Sidecode 2 (1965-1973) |
| `Num99XX99` | 99-XX-99 | 6 | 12-AB-34 | 12AB34 | Sidecode 3 (1973-1978) |
| `XX99XX` | XX-99-XX | 6 | AB-12-CD | AB12CD | Sidecode 4 (1978-1991) |
| `XXXX99` | XX-XX-99 | 6 | AB-CD-12 | ABCD12 | Sidecode 5 (1991-1999) |
| `Num99XXXX` | 99-XX-XX | 6 | 12-AB-CD | 12ABCD | Sidecode 6 (1999-2006) |
| `X999XX` | X-999-XX | 7 | K-445-PD | K445PD | Historical (pre-1951) |
| `XX999XX` | XX-999-XX | 8 | AB-445-CD | AB445CD | Historical (pre-1951) |
| `X99XX` | X-99-XX | 5 | K-44-PD | K44PD | Historical (pre-1951) |
| `XX999X` | XX-999-X | 7 | AB-445-C | AB445C | Historical (pre-1951) |
| `XXX99X` | XXX-99-X | 7 | ABC-44-D | ABC44D | Historical (pre-1951) |
| `X999X` | X-999-X | 6 | K-445-C | K445C | Historical (pre-1951) |
| `Num9XXX99` | 9-XXX-99 | 7 | 1-ABC-44 | 1ABC44 | Historical (pre-1951) |

## Pattern Notation

- **X** = Letter (A-Z, uppercase)
- **9** = Digit (0-9)
- **-** = Dash (display format only, not stored)

## Naming Convention

**Rule**: Remove dashes from pattern, use `X` for letters and `9` for digits, prefix with `Num` if starting with digit

**Examples**:
- Pattern `X-999-XX` → Enum value `X999XX`
- Pattern `9-XXX-99` → Enum value `Num9XXX99` (prefixed with `Num`)
- Pattern `XX-99-99` → Enum value `XX9999`

**Rationale**: Consistent with existing Sidecode naming (e.g., `Num9999XX` for `99-99-XX`)

## Validation Rules

**Mutually Exclusive**: Each normalized plate matches exactly one pattern

**Coverage**: All 13 patterns cover the complete set of valid Dutch license plates as of 2025

**Ordering**: Enum values ordered by:
1. Modern Sidecode patterns (chronological: 1-6)
2. Historical patterns (alphabetical by pattern structure)

## Usage Examples

```csharp
// Detect pattern for a normalized plate
var pattern = DutchLicensePlate.Create("K-445-PD").Pattern;
Console.WriteLine(pattern); // Output: X999XX

// Check if pattern is historical
bool isHistorical = pattern >= DutchLicensePlatePattern.X999XX;

// Get pattern count
int totalPatterns = Enum.GetValues<DutchLicensePlatePattern>().Length; // 13
```

## Breaking Changes

**From v1 (Sidecode only) → v2 (with Historical)**:
- ✅ All existing enum values remain unchanged
- ✅ No enum values renamed or removed
- ✅ New values added at the end (additive change)
- ✅ Existing code using `XX9999` through `Num99XXXX` unaffected

## Dependencies

- **Used By**: 
  - `DutchLicensePlate` value object (Domain layer)
  - `DutchLicensePlateFormatter` service (Application layer)
  - Test classes
- **Depends On**: None (pure enum, no dependencies)

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025-01-20 | Initial release with 6 Sidecode patterns |
| 2.0 | 2025-01-24 | Added 7 historical patterns (bug fix 003) |
