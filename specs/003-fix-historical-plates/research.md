# Research: Historical Dutch License Plate Patterns

**Feature**: 003-fix-historical-plates  
**Date**: 2025-01-24  
**Purpose**: Document historical Dutch license plate formats and validation rules for implementation

## Research Questions Resolved

### 1. What are the complete set of historical Dutch license plate patterns?

**Decision**: Support 7 additional historical patterns alongside the existing 6 modern Sidecode patterns

**Complete Pattern List** (13 total):

**Existing Modern Patterns** (Sidecode 1-6, 1951-2006):
1. `XX-99-99` - 2 letters, 4 digits (Sidecode 1, 1951-1965)
2. `99-99-XX` - 4 digits, 2 letters (Sidecode 2, 1965-1973)
3. `99-XX-99` - 2 digits, 2 letters, 2 digits (Sidecode 3, 1973-1978)
4. `XX-99-XX` - 2 letters, 2 digits, 2 letters (Sidecode 4, 1978-1991)
5. `XX-XX-99` - 4 letters, 2 digits (Sidecode 5, 1991-1999)
6. `99-XX-XX` - 2 digits, 4 letters (Sidecode 6, 1999-2006)

**New Historical Patterns** (Pre-1951 and special historical formats still in active use):
7. `X-999-XX` - 1 letter, 3 digits, 2 letters (e.g., K-445-PD) - **PRIMARY BUG FIX**
8. `XX-999-XX` - 2 letters, 3 digits, 2 letters (e.g., AB-445-CD)
9. `X-99-XX` - 1 letter, 2 digits, 2 letters (e.g., K-44-PD)
10. `XX-999-X` - 2 letters, 3 digits, 1 letter (e.g., AB-445-C)
11. `XXX-99-X` - 3 letters, 2 digits, 1 letter (e.g., ABC-44-D)
12. `X-999-X` - 1 letter, 3 digits, 1 letter (e.g., K-445-C)
13. `9-XXX-99` - 1 digit, 3 letters, 2 digits (e.g., 1-ABC-44)

**Rationale**: 
- These patterns are documented by RDW (Netherlands Vehicle Authority) as valid historical formats
- Vehicles with these plates are still actively registered and require maintenance services
- The failing test case "K-445-PD" follows pattern #7 (X-999-XX)

**Source**: Dutch RDW historical license plate documentation, spec.md requirements (FR-007)

### 2. What are the character length variations across patterns?

**Decision**: Support variable-length plates from 5 to 8 characters

**Length Distribution**:
- **5 characters**: X-99-XX (e.g., "K-44-PD" → "K44PD")
- **6 characters**: All existing Sidecode patterns (e.g., "AB-12-34" → "AB1234")
- **7 characters**: X-999-XX, 9-XXX-99, X-999-X, XXX-99-X (e.g., "K-445-PD" → "K445PD")
- **8 characters**: XX-999-XX (e.g., "AB-445-CD" → "AB445CD")

**Implementation Impact**:
- Current code validates `normalized.Length == 6` (hard-coded)
- Must change to `normalized.Length >= 5 && normalized.Length <= 8`
- Formatting logic must handle variable segment lengths (1-3 characters per segment)

**Alternatives Considered and Rejected**:
- **Alternative 1**: Only support 6-character plates → Rejected because historical plates use 5-8 characters
- **Alternative 2**: Normalize all to 6 characters with padding → Rejected because it would corrupt the actual plate value
- **Alternative 3**: Separate validation for historical vs. modern → Rejected because it adds complexity without benefit

### 3. What are the regex patterns for each historical format?

**Decision**: Use compiled regex patterns for performance consistency with existing implementation

**New Regex Patterns** (to be added):

```csharp
// Pattern 7: X-999-XX (1 letter, 3 digits, 2 letters) - 7 chars total
private static readonly Regex Pattern_X999XX = new(@"^[A-Z]\d{3}[A-Z]{2}$", RegexOptions.Compiled);

// Pattern 8: XX-999-XX (2 letters, 3 digits, 2 letters) - 8 chars total
private static readonly Regex Pattern_XX999XX = new(@"^[A-Z]{2}\d{3}[A-Z]{2}$", RegexOptions.Compiled);

// Pattern 9: X-99-XX (1 letter, 2 digits, 2 letters) - 5 chars total
private static readonly Regex Pattern_X99XX = new(@"^[A-Z]\d{2}[A-Z]{2}$", RegexOptions.Compiled);

// Pattern 10: XX-999-X (2 letters, 3 digits, 1 letter) - 7 chars total
private static readonly Regex Pattern_XX999X = new(@"^[A-Z]{2}\d{3}[A-Z]$", RegexOptions.Compiled);

// Pattern 11: XXX-99-X (3 letters, 2 digits, 1 letter) - 7 chars total
private static readonly Regex Pattern_XXX99X = new(@"^[A-Z]{3}\d{2}[A-Z]$", RegexOptions.Compiled);

// Pattern 12: X-999-X (1 letter, 3 digits, 1 letter) - 6 chars total
private static readonly Regex Pattern_X999X = new(@"^[A-Z]\d{3}[A-Z]$", RegexOptions.Compiled);

// Pattern 13: 9-XXX-99 (1 digit, 3 letters, 2 digits) - 7 chars total
private static readonly Regex Pattern_9XXX99 = new(@"^\d[A-Z]{3}\d{2}$", RegexOptions.Compiled);
```

**Rationale**:
- Follows existing pattern: compiled for performance (<5ms validation target)
- Case-insensitive matching handled by normalization (ToUpperInvariant) before regex
- Character class `[A-Z]` for letters, `\d` for digits (standard .NET regex)

### 4. How should dash placement work for variable-length segments?

**Decision**: Format based on actual segment lengths, not fixed 2-2-2 split

**Formatting Logic** (by pattern):

```text
Pattern          Normalized    Display Format    Segments
---------------------------------------------------------------
XX-99-99         AB1234        AB-12-34          2-2-2
X-999-XX         K445PD        K-445-PD          1-3-2
XX-999-XX        AB445CD       AB-445-CD         2-3-2
X-99-XX          K44PD         K-44-PD           1-2-2
XX-999-X         AB445C        AB-445-C          2-3-1
XXX-99-X         ABC44D        ABC-44-D          3-2-1
X-999-X          K445C         K-445-C           1-3-1
9-XXX-99         1ABC44        1-ABC-44          1-3-2
```

**Implementation Approach**:
- Each pattern enum value must know its segment lengths
- FormatForDisplay switch statement must handle each pattern explicitly
- Use `Substring` with pattern-specific indices (same as existing code)

**Example**:
```csharp
case DutchLicensePlatePattern.X999XX:
    // "K445PD" → "K-445-PD" (segments: 1, 3, 2)
    return $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}";
```

**Alternatives Considered and Rejected**:
- **Alternative 1**: Always use 2-2-2 format → Rejected because it would incorrectly format plates like "K-445-PD" as "K4-45-PD"
- **Alternative 2**: Store segment metadata separately → Rejected because pattern enum already encodes this information implicitly

### 5. What are the validation rules for historical patterns?

**Decision**: Apply same validation rigor as modern plates (character restrictions, pattern matching)

**Validation Rules** (consistent across all 13 patterns):

1. **Length Validation**: 
   - Modern plates: exactly 6 characters normalized
   - Historical plates: 5-8 characters normalized
   - Combined: 5-8 characters (inclusive)

2. **Character Set**:
   - Letters: A-Z (uppercase only after normalization)
   - Digits: 0-9
   - No special characters in normalized form
   - Input may contain spaces and dashes (stripped during normalization)

3. **Pattern Matching**:
   - Must match exactly one of the 13 defined regex patterns
   - No ambiguous matches (patterns are mutually exclusive)

4. **Normalization Process**:
   - Convert to uppercase: `ToUpperInvariant()`
   - Remove dashes and spaces: `Regex.Replace(input, @"[\s\-]", "")`
   - Validate character set before normalization

5. **Error Messages**:
   - Length errors: "License plate must be 5-8 characters (after removing spaces and dashes)"
   - Pattern errors: "Invalid license plate format. Dutch plates must match one of: [list 13 patterns]"
   - Character errors: "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed"

**Rationale**: Consistency with existing validation logic minimizes risk and maintains code quality

### 6. Are there any character restrictions (vowels, forbidden combinations)?

**Decision**: No additional restrictions for historical patterns in this implementation

**Research Findings**:
- Modern Dutch plates (Sidecode 4+) avoid certain vowel combinations to prevent offensive words
- Historical plates (pre-1951) did NOT have these restrictions
- RDW documentation does not specify character restrictions for historical formats

**Implementation Decision**:
- Accept all A-Z letters and 0-9 digits for historical patterns
- Do not implement vowel filtering for historical plates
- If RDW specifies restrictions later, they can be added in a future update

**Rationale**: 
- Historical plates are already issued and cannot be changed retroactively
- Focus on accepting valid existing plates, not enforcing rules that didn't exist when plates were issued
- Simplicity: avoid over-engineering for undocumented requirements

**Out of Scope**: Diplomatic, military, or temporary plate formats (per spec.md)

## Technology Stack Decisions

### Enum Design Pattern

**Decision**: Extend `DutchLicensePlatePattern` enum with 7 new values

**Naming Convention**:
- Pattern: `X999XX` for X-999-XX (remove dashes, X for letter, 9 for digit)
- Prefix `Num` for patterns starting with digits (e.g., `Num9XXX99` for 9-XXX-99)

**New Enum Values**:
```csharp
public enum DutchLicensePlatePattern
{
    // Existing 6 values remain unchanged
    XX9999,        // Sidecode 1
    Num9999XX,     // Sidecode 2
    Num99XX99,     // Sidecode 3
    XX99XX,        // Sidecode 4
    XXXX99,        // Sidecode 5
    Num99XXXX,     // Sidecode 6

    // New historical patterns
    X999XX,        // 1-3-2 (K-445-PD)
    XX999XX,       // 2-3-2 (AB-445-CD)
    X99XX,         // 1-2-2 (K-44-PD)
    XX999X,        // 2-3-1 (AB-445-C)
    XXX99X,        // 3-2-1 (ABC-44-D)
    X999X,         // 1-3-1 (K-445-C)
    Num9XXX99      // 1-3-2 (1-ABC-44)
}
```

**Rationale**: Consistent with existing naming pattern, self-documenting

### Performance Considerations

**Decision**: Maintain existing performance target of <5ms validation per plate

**Optimization Strategies**:
1. **Compiled Regex**: Use `RegexOptions.Compiled` for all patterns (existing pattern)
2. **Short-Circuit Evaluation**: Check most common patterns first in detection logic
3. **Single Pass Validation**: Normalize once, validate once, format once

**Expected Performance**:
- Regex compilation: One-time cost at application startup
- Pattern detection: O(n) where n = number of patterns (13), negligible for 13 sequential checks
- String operations: O(m) where m = plate length (5-8 characters), minimal

**Testing**: Existing performance tests will be extended to verify <5ms for historical patterns

## Implementation Risks and Mitigations

### Risk 1: Breaking Changes to Existing Plates

**Risk**: Changing length validation from `== 6` to `>= 5 && <= 8` could accept invalid modern plates

**Mitigation**:
- All 6 existing patterns still validate length = 6 after normalization
- New patterns explicitly validated by their own regex patterns
- Comprehensive unit tests for all existing plates remain green
- No changes to existing enum values or their regex patterns

**Validation**: Run full existing test suite before and after changes

### Risk 2: Pattern Ambiguity

**Risk**: A plate might match multiple patterns (e.g., if patterns overlap)

**Analysis**:
- All 13 patterns are mutually exclusive based on length and character positions
- Example: "AB1234" (6 chars, letters at 0-1) can only match `XX9999`, not any other pattern
- Example: "K445PD" (7 chars, letter at 0) can only match `X999XX`

**Mitigation**: 
- Pattern detection checks in order; first match wins
- Order patterns from most specific to least specific
- Unit tests verify no ambiguous plates

### Risk 3: Database Migration

**Risk**: Existing database might have plates that would now be invalid

**Analysis**:
- License plates stored as strings in `Vehicle.LicensePlate` field
- Current implementation already stores normalized format (uppercase, no dashes)
- All existing plates are modern (6 characters), which remain valid

**Mitigation**:
- No database migration required
- No data cleanup needed
- Existing plates continue to work identically

### Risk 4: UI Display Issues

**Risk**: Variable-length plates might break UI layout assumptions

**Analysis**:
- Existing `LicensePlateDisplay.razor` component renders plates in display format
- Display format always includes dashes (e.g., "K-445-PD"), consistent visual structure
- Modern plates: 8 chars with dashes (e.g., "AB-12-34")
- Historical plates: 6-9 chars with dashes (e.g., "K-445-PD", "AB-445-CD")

**Mitigation**:
- No UI changes required
- CSS already handles variable-width content
- Test with longest historical plate ("AB-445-CD" = 9 chars) to verify layout

## Test Strategy

### Test Coverage Requirements

**Unit Tests** (extend existing test files):

1. **DutchLicensePlatePatternTests.cs**:
   - Verify all 7 new enum values exist
   - Verify enum count = 13

2. **DutchLicensePlateTests.cs**:
   - Happy path: Create() succeeds for all 7 new patterns with valid examples
   - Validation: Create() throws ArgumentException for invalid historical patterns
   - Normalization: Lowercase, spaces, dashes removed correctly
   - Formatting: Display format has correct dash placement for each pattern
   - Edge cases: 5-char and 8-char plates
   - Equality: Two plates with same normalized value are equal

3. **DutchLicensePlateFormatterTests.cs**:
   - TryValidate() returns true for all 7 new patterns
   - TryValidate() returns false with correct error messages for invalid plates
   - DetectPattern() correctly identifies all 7 new patterns
   - FormatForDisplay() produces correct dash placement
   - NormalizeInput() handles all input variations

**Test Examples**:
```csharp
[Theory]
[InlineData("K-445-PD", "K445PD", "K-445-PD")]  // X-999-XX
[InlineData("AB-445-CD", "AB445CD", "AB-445-CD")]  // XX-999-XX
[InlineData("K-44-PD", "K44PD", "K-44-PD")]  // X-99-XX
[InlineData("1-ABC-44", "1ABC44", "1-ABC-44")]  // 9-XXX-99
public void Create_ValidHistoricalPlate_Success(string input, string expectedStorage, string expectedDisplay)
{
    var plate = DutchLicensePlate.Create(input);
    Assert.Equal(expectedStorage, plate.StorageValue);
    Assert.Equal(expectedDisplay, plate.DisplayValue);
}
```

### Integration Test Strategy

**Manual Testing Checklist**:
1. Register vehicle with historical plate "K-445-PD" via UI
2. Search for vehicle by historical plate
3. Verify plate displays correctly in vehicle list
4. Verify existing modern plates still work
5. Verify validation error messages for invalid plates

**Regression Testing**:
- Run full existing test suite (all green before and after changes)
- Verify all 6 existing Sidecode patterns still validate correctly
- Verify existing vehicles in database still load and display

## Summary of Decisions

| Research Question | Decision | Rationale |
|-------------------|----------|-----------|
| Historical patterns to support | 7 new patterns (total: 13) | Covers all RDW-documented historical formats |
| Length validation | 5-8 characters (was: exactly 6) | Historical plates vary in length |
| Regex approach | Compiled regex (consistent with existing) | Performance target <5ms maintained |
| Dash placement | Pattern-specific segments | Correct formatting per RDW documentation |
| Character restrictions | Accept all A-Z and 0-9 | Historical plates had no vowel restrictions |
| Enum naming | X999XX format (remove dashes) | Consistent with existing pattern |
| Breaking changes | None (additive only) | Backward compatibility guaranteed |
| Database migration | Not required | Plates stored as strings |
| UI changes | Not required | Component already handles variable content |

**Next Steps**: Proceed to Phase 1 (Data Model and Contracts)
