# Quickstart: Historical Dutch License Plate Support

**Feature**: 003-fix-historical-plates  
**Estimated Implementation Time**: 2-3 hours  
**Complexity**: Low (validation logic extension)

## Prerequisites

- .NET 8 SDK installed
- Visual Studio 2022 or VS Code with C# extensions
- Existing GarageOnderhoud solution cloned and building
- Basic understanding of C# enums, regex, and value objects

## Implementation Checklist

### Phase 1: Extend Pattern Enum (15 minutes)

**File**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlatePattern.cs`

- [ ] Add 7 new enum values with XML documentation
  - [ ] `X999XX` (X-999-XX, e.g., K-445-PD)
  - [ ] `XX999XX` (XX-999-XX, e.g., AB-445-CD)
  - [ ] `X99XX` (X-99-XX, e.g., K-44-PD)
  - [ ] `XX999X` (XX-999-X, e.g., AB-445-C)
  - [ ] `XXX99X` (XXX-99-X, e.g., ABC-44-D)
  - [ ] `X999X` (X-999-X, e.g., K-445-C)
  - [ ] `Num9XXX99` (9-XXX-99, e.g., 1-ABC-44)
- [ ] Verify enum compiles without errors
- [ ] Build solution (Ctrl+Shift+B)

**Expected Result**: Solution builds successfully, no errors

---

### Phase 2: Update Domain Value Object (30 minutes)

**File**: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs`

#### Step 2.1: Add Regex Patterns
- [ ] Add 7 new private static readonly Regex fields (after existing 6)
  ```csharp
  private static readonly Regex Pattern_X999XX = new(@"^[A-Z]\d{3}[A-Z]{2}$", RegexOptions.Compiled);
  private static readonly Regex Pattern_XX999XX = new(@"^[A-Z]{2}\d{3}[A-Z]{2}$", RegexOptions.Compiled);
  private static readonly Regex Pattern_X99XX = new(@"^[A-Z]\d{2}[A-Z]{2}$", RegexOptions.Compiled);
  private static readonly Regex Pattern_XX999X = new(@"^[A-Z]{2}\d{3}[A-Z]$", RegexOptions.Compiled);
  private static readonly Regex Pattern_XXX99X = new(@"^[A-Z]{3}\d{2}[A-Z]$", RegexOptions.Compiled);
  private static readonly Regex Pattern_X999X = new(@"^[A-Z]\d{3}[A-Z]$", RegexOptions.Compiled);
  private static readonly Regex Pattern_9XXX99 = new(@"^\d[A-Z]{3}\d{2}$", RegexOptions.Compiled);
  ```

#### Step 2.2: Update Length Validation
- [ ] In `Create()` method, find: `if (normalized.Length != 6)`
- [ ] Replace with: `if (normalized.Length < 5 || normalized.Length > 8)`
- [ ] Update error message: "License plate must be 5-8 characters (after removing spaces and dashes)"

#### Step 2.3: Extend Pattern Detection
- [ ] In `DetectPatternInternal()`, add 7 new pattern checks after existing 6:
  ```csharp
  if (Pattern_X999XX.IsMatch(normalized)) return DutchLicensePlatePattern.X999XX;
  if (Pattern_XX999XX.IsMatch(normalized)) return DutchLicensePlatePattern.XX999XX;
  if (Pattern_X99XX.IsMatch(normalized)) return DutchLicensePlatePattern.X99XX;
  if (Pattern_XX999X.IsMatch(normalized)) return DutchLicensePlatePattern.XX999X;
  if (Pattern_XXX99X.IsMatch(normalized)) return DutchLicensePlatePattern.XXX99X;
  if (Pattern_X999X.IsMatch(normalized)) return DutchLicensePlatePattern.X999X;
  if (Pattern_9XXX99.IsMatch(normalized)) return DutchLicensePlatePattern.Num9XXX99;
  ```

#### Step 2.4: Update Display Formatting
- [ ] In `FormatForDisplayInternal()`, add 7 new switch cases:
  ```csharp
  DutchLicensePlatePattern.X999XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}",
  DutchLicensePlatePattern.XX999XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 2)}",
  DutchLicensePlatePattern.X99XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 2)}-{normalized.Substring(3, 2)}",
  DutchLicensePlatePattern.XX999X => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 1)}",
  DutchLicensePlatePattern.XXX99X => $"{normalized.Substring(0, 3)}-{normalized.Substring(3, 2)}-{normalized.Substring(5, 1)}",
  DutchLicensePlatePattern.X999X => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 1)}",
  DutchLicensePlatePattern.Num9XXX99 => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}",
  ```

#### Step 2.5: Update XML Documentation
- [ ] Update class-level XML comment to mention historical patterns
- [ ] Build solution to verify changes

**Expected Result**: Solution builds, no errors

---

### Phase 3: Update Application Service (30 minutes)

**File**: `GarageOnderhoud.Application/Services/DutchLicensePlateFormatter.cs`

**Note**: These changes mirror Phase 2 (Domain layer changes)

- [ ] Add 7 new private static readonly Regex fields (same as Phase 2.1)
- [ ] Update length validation in `TryValidate()` (same as Phase 2.2)
- [ ] Extend `DetectPattern()` method (same as Phase 2.3)
- [ ] Update `FormatForDisplay()` method to handle 5-8 character plates
- [ ] Update error message in `TryValidate()` to list all 13 patterns:
  ```csharp
  errorMessage = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX, X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99 (X=letter, 9=digit)";
  ```
- [ ] Build solution

**Expected Result**: Solution builds, no errors

---

### Phase 4: Write Unit Tests (45 minutes)

#### Test File 1: DutchLicensePlatePatternTests.cs

**File**: `GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlatePatternTests.cs`

- [ ] Add test to verify enum has 13 values:
  ```csharp
  [Fact]
  public void Enum_ShouldHave13Values()
  {
      var values = Enum.GetValues<DutchLicensePlatePattern>();
      Assert.Equal(13, values.Length);
  }
  ```

#### Test File 2: DutchLicensePlateTests.cs

**File**: `GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlateTests.cs`

- [ ] Add theory test for all 7 historical patterns:
  ```csharp
  [Theory]
  [InlineData("K-445-PD", "K445PD", "K-445-PD", DutchLicensePlatePattern.X999XX)]
  [InlineData("AB-445-CD", "AB445CD", "AB-445-CD", DutchLicensePlatePattern.XX999XX)]
  [InlineData("K-44-PD", "K44PD", "K-44-PD", DutchLicensePlatePattern.X99XX)]
  [InlineData("AB-445-C", "AB445C", "AB-445-C", DutchLicensePlatePattern.XX999X)]
  [InlineData("ABC-44-D", "ABC44D", "ABC-44-D", DutchLicensePlatePattern.XXX99X)]
  [InlineData("K-445-C", "K445C", "K-445-C", DutchLicensePlatePattern.X999X)]
  [InlineData("1-ABC-44", "1ABC44", "1-ABC-44", DutchLicensePlatePattern.Num9XXX99)]
  public void Create_ValidHistoricalPlate_Success(string input, string expectedStorage, string expectedDisplay, DutchLicensePlatePattern expectedPattern)
  {
      var plate = DutchLicensePlate.Create(input);
      Assert.Equal(expectedStorage, plate.StorageValue);
      Assert.Equal(expectedDisplay, plate.DisplayValue);
      Assert.Equal(expectedPattern, plate.Pattern);
  }
  ```

- [ ] Add test for lowercase/spacing variations:
  ```csharp
  [Theory]
  [InlineData("k-445-pd")]
  [InlineData("K445PD")]
  [InlineData("k 445 pd")]
  [InlineData("  K-445-PD  ")]
  public void Create_HistoricalPlateVariations_NormalizesCorrectly(string input)
  {
      var plate = DutchLicensePlate.Create(input);
      Assert.Equal("K445PD", plate.StorageValue);
      Assert.Equal("K-445-PD", plate.DisplayValue);
  }
  ```

#### Test File 3: DutchLicensePlateFormatterTests.cs

**File**: `GarageOnderhoud.Tests/Application.Tests/Services/DutchLicensePlateFormatterTests.cs`

- [ ] Add test for TryValidate with historical plates:
  ```csharp
  [Theory]
  [InlineData("K-445-PD")]
  [InlineData("AB-445-CD")]
  [InlineData("K-44-PD")]
  [InlineData("1-ABC-44")]
  public void TryValidate_ValidHistoricalPlate_ReturnsTrue(string input)
  {
      var formatter = new DutchLicensePlateFormatter();
      var result = formatter.TryValidate(input, out var error);
      Assert.True(result);
      Assert.Null(error);
  }
  ```

- [ ] Add test for invalid length:
  ```csharp
  [Fact]
  public void TryValidate_TooLong_ReturnsFalse()
  {
      var formatter = new DutchLicensePlateFormatter();
      var result = formatter.TryValidate("ABCDEFGHI", out var error);
      Assert.False(result);
      Assert.Contains("5-8 characters", error);
  }
  ```

- [ ] Run all tests: `dotnet test` or Test Explorer in Visual Studio

**Expected Result**: All tests green (existing + new)

---

### Phase 5: Regression Testing (15 minutes)

- [ ] Run full test suite: `dotnet test`
- [ ] Verify all existing tests still pass (modern plates)
- [ ] Verify new tests pass (historical plates)
- [ ] Check for any warnings or errors

**Expected Result**: 100% tests passing

---

### Phase 6: Manual Testing (15 minutes)

**Run the application**:
- [ ] Start Blazor app: `dotnet run --project GarageOnderhoud.Presentation`
- [ ] Navigate to Vehicle Registration page

**Test Cases**:
1. [ ] Register vehicle with "K-445-PD" → Should succeed, display "K-445-PD"
2. [ ] Register vehicle with "AB-12-34" → Should succeed, display "AB-12-34" (existing modern plate)
3. [ ] Try invalid plate "XXXXXX" → Should show error message
4. [ ] Search for "K-445-PD" → Should find vehicle
5. [ ] View vehicle list → Historical plates display correctly with dashes

**Expected Result**: All test cases pass

---

## Verification Checklist

Before marking as complete:

- [ ] Solution builds without errors or warnings
- [ ] All unit tests pass (existing + new)
- [ ] Manual testing confirms "K-445-PD" works end-to-end
- [ ] Existing modern plates (e.g., "AB-12-34") still work
- [ ] Error messages updated to include historical patterns
- [ ] XML documentation updated
- [ ] No database migrations required (verified)

---

## Troubleshooting

### Issue: Tests fail with "Substring out of range"

**Cause**: Formatting logic uses incorrect indices for segment lengths

**Fix**: Verify substring indices match pattern segments:
- `X999XX` (7 chars): segments 0-1 (1), 1-4 (3), 4-6 (2)
- `XX999XX` (8 chars): segments 0-2 (2), 2-5 (3), 5-7 (2)

### Issue: Pattern not detected (returns null)

**Cause**: Regex pattern incorrect or pattern check order wrong

**Fix**: 
1. Verify regex pattern matches normalized format (uppercase, no dashes)
2. Test regex in online tool like regex101.com
3. Check pattern is added to `DetectPattern` method

### Issue: Existing tests fail after changes

**Cause**: Breaking change introduced (e.g., changed existing enum values)

**Fix**: Ensure only NEW enum values added, existing 6 values unchanged

---

## Quick Reference: Pattern Segments

| Pattern | Normalized | Segments | Substring Calls |
|---------|------------|----------|-----------------|
| X-999-XX | K445PD (7) | 1-3-2 | (0,1)-(1,3)-(4,2) |
| XX-999-XX | AB445CD (8) | 2-3-2 | (0,2)-(2,3)-(5,2) |
| X-99-XX | K44PD (5) | 1-2-2 | (0,1)-(1,2)-(3,2) |
| XX-999-X | AB445C (7) | 2-3-1 | (0,2)-(2,3)-(5,1) |
| XXX-99-X | ABC44D (7) | 3-2-1 | (0,3)-(3,2)-(5,1) |
| X-999-X | K445C (6) | 1-3-1 | (0,1)-(1,3)-(4,1) |
| 9-XXX-99 | 1ABC44 (7) | 1-3-2 | (0,1)-(1,3)-(4,2) |

---

## Post-Implementation

After implementation is complete:

1. [ ] Commit changes to feature branch `003-fix-historical-plates`
2. [ ] Push to remote repository
3. [ ] Create pull request with description referencing spec.md
4. [ ] Request code review
5. [ ] Address review feedback
6. [ ] Merge to main after approval

**Deployment**: No database migration or configuration changes required

---

## Estimated Timeline

| Phase | Task | Time | Cumulative |
|-------|------|------|------------|
| 1 | Extend enum | 15 min | 15 min |
| 2 | Update Domain value object | 30 min | 45 min |
| 3 | Update Application service | 30 min | 75 min |
| 4 | Write unit tests | 45 min | 120 min |
| 5 | Regression testing | 15 min | 135 min |
| 6 | Manual testing | 15 min | 150 min |

**Total**: ~2.5 hours for experienced developer

---

## Success Criteria

✅ Feature is complete when:

1. All 7 historical patterns validate correctly
2. "K-445-PD" (the failing test case) is accepted and formatted properly
3. All existing modern plates continue to work
4. All unit tests pass (existing + new)
5. Manual testing confirms end-to-end functionality
6. No breaking changes introduced
7. Code follows Auto Onderhoud constitution (Clean Architecture, XML docs, async patterns, etc.)

**Definition of Done** (per constitution):
- [x] Tests Green
- [x] Build Green
- [x] Use Case Implemented (validation extended)
- [x] Infrastructure Complete (no changes needed)
- [x] UI Connected (no changes needed, uses existing formatter)
- [x] Error Handling (messages updated)
- [x] XML Documentation (updated)
- [x] Async Conventions (not applicable, synchronous validation)
