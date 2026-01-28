# Quickstart Guide: Dutch License Plate Formatting

**Feature**: 002-dutch-plate-formatting  
**Date**: 2025-01-28  
**Audience**: Developers implementing this feature

---

## Overview

This feature adds proper Dutch license plate formatting to the GarageOnderhoud application. License plates are stored in a normalized format (uppercase, no dashes) but displayed with proper Dutch dash placement (e.g., "12AB34" stored, "12-AB-34" displayed).

**Key Components**:
1. `DutchLicensePlate` - Value object (Domain layer)
2. `DutchLicensePlateFormatter` - Formatting service (Application layer)
3. `LicensePlateDisplay` - Blazor component (Presentation layer)
4. Updated `VehicleService` - Validation logic (Application layer)

---

## Implementation Checklist

### Phase 1: Domain Layer (GarageOnderhoud.Domain)

- [ ] **Create ValueObjects directory** (if not exists)
  ```bash
  mkdir GarageOnderhoud.Domain/ValueObjects
  ```

- [ ] **Create DutchLicensePlatePattern enum**
  - Location: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlatePattern.cs`
  - Values: `XX9999`, `Num9999XX`, `Num99XX99`, `XX99XX`, `XXXX99`, `Num99XXXX`
  - See [data-model.md](./data-model.md) for full spec

- [ ] **Create DutchLicensePlate value object**
  - Location: `GarageOnderhoud.Domain/ValueObjects/DutchLicensePlate.cs`
  - Properties: `StorageValue`, `DisplayValue`, `Pattern`
  - Methods: `Create()`, `TryCreate()`, `Equals()`, `GetHashCode()`
  - See [contracts/DutchLicensePlate.md](./contracts/DutchLicensePlate.md) for full spec

- [ ] **Write unit tests for value object**
  - Location: `GarageOnderhoud.Tests/Domain.Tests/ValueObjects/DutchLicensePlateTests.cs`
  - Test all 6 patterns, edge cases, equality, null handling
  - See [contracts/DutchLicensePlate.md](./contracts/DutchLicensePlate.md) testing section

---

### Phase 2: Application Layer (GarageOnderhoud.Application)

- [ ] **Create IDutchLicensePlateFormatter interface**
  - Location: `GarageOnderhoud.Application/Interfaces/IDutchLicensePlateFormatter.cs`
  - Methods: `FormatForDisplay()`, `TryValidate()`, `NormalizeInput()`, `DetectPattern()`
  - See [contracts/IDutchLicensePlateFormatter.md](./contracts/IDutchLicensePlateFormatter.md)

- [ ] **Implement DutchLicensePlateFormatter service**
  - Location: `GarageOnderhoud.Application/Services/DutchLicensePlateFormatter.cs`
  - Use compiled regex for all 6 patterns
  - Performance target: <5ms for FormatForDisplay, <10ms for TryValidate
  - See [research.md](./research.md) section 3 for regex optimization

- [ ] **Register formatter in DI container**
  - Location: `GarageOnderhoud.Application/Extensions/RegisterApplication.cs`
  - Add: `services.AddSingleton<IDutchLicensePlateFormatter, DutchLicensePlateFormatter>();`

- [ ] **Update VehicleService for validation**
  - Location: `GarageOnderhoud.Application/Services/VehicleService.cs`
  - Inject `IDutchLicensePlateFormatter` in constructor
  - Update `CreateVehicleAsync()`: call `TryValidate()` before creating vehicle
  - Update `GetVehicleDetailsAsync()`: call `FormatForDisplay()` when mapping to DTO
  - Update `SearchByLicensePlateAsync()`: call `FormatForDisplay()` for search results
  - **Remove old NormalizeLicensePlate() method** (replaced by formatter)

- [ ] **Update DTO XML documentation**
  - `VehicleCreateDto.LicensePlate`: Document flexible input
  - `VehicleDetailsDto.LicensePlate`: Document formatted output
  - `VehicleSearchResultDto.LicensePlate`: Document formatted output

- [ ] **Write unit tests for formatter**
  - Location: `GarageOnderhoud.Tests/Application.Tests/Services/DutchLicensePlateFormatterTests.cs`
  - Test all methods with all 6 patterns
  - Test edge cases (null, empty, invalid, special chars)
  - Performance benchmarks

- [ ] **Update VehicleService tests**
  - Location: `GarageOnderhoud.Tests/Application.Tests/Services/VehicleServiceTests.cs`
  - Add tests for license plate validation errors
  - Add tests for formatted output in DTOs
  - Mock `IDutchLicensePlateFormatter` in existing tests

---

### Phase 3: Presentation Layer (GarageOnderhoud.Presentation)

- [ ] **Create LicensePlateDisplay component**
  - Location: `GarageOnderhoud.Presentation/Components/Shared/LicensePlateDisplay.razor`
  - Inject `IDutchLicensePlateFormatter`
  - Parameter: `[Parameter] public string LicensePlate { get; set; }`
  - Display: `@Formatter.FormatForDisplay(LicensePlate)`
  - Optional CSS: Add `class="license-plate"` for styling

- [ ] **Update Vehicles.razor (list page)**
  - Replace: `@vehicle.LicensePlate`
  - With: `<LicensePlateDisplay LicensePlate="@vehicle.LicensePlate" />`

- [ ] **Update VehicleDetails.razor (if exists)**
  - Replace: `@vehicle.LicensePlate`
  - With: `<LicensePlateDisplay LicensePlate="@vehicle.LicensePlate" />`

- [ ] **Update RegisterMaintenance.razor**
  - Update vehicle display to use `<LicensePlateDisplay />`
  - Ensure search results show formatted plates

- [ ] **Update _Imports.razor** (if needed)
  - Add: `@using GarageOnderhoud.Application.Interfaces`

- [ ] **Add validation message styling** (optional)
  - Update CSS for license plate validation errors
  - Ensure error messages are user-friendly

---

### Phase 4: Testing & Validation

- [ ] **Run all unit tests**
  ```bash
  dotnet test
  ```
  - Ensure all tests pass (green)
  - Fix any broken tests due to formatting changes

- [ ] **Manual testing checklist**:
  - [ ] Create vehicle with valid Dutch plate (e.g., "12-AB-34")
  - [ ] Create vehicle without dashes (e.g., "12AB34")
  - [ ] Create vehicle with lowercase (e.g., "ab-12-cd")
  - [ ] Verify validation error for invalid plate (e.g., "ABC123")
  - [ ] Verify duplicate plate detection still works
  - [ ] Search for vehicle by partial plate (e.g., "12AB")
  - [ ] View vehicle list - verify all plates formatted correctly
  - [ ] View vehicle details - verify plate formatted correctly
  - [ ] Register maintenance - verify plate formatted in vehicle selector

- [ ] **Performance testing**:
  - [ ] Load vehicle list with 100+ vehicles
  - [ ] Verify page load time <2 seconds
  - [ ] Verify no visible lag in license plate formatting

- [ ] **Error message testing**:
  - [ ] Try creating vehicle with "123456" (all digits)
  - [ ] Verify error message: "Invalid license plate format. Dutch plates must match one of: XX-99-99, ..."
  - [ ] Try creating vehicle with "ABCDEF" (all letters)
  - [ ] Verify appropriate error message
  - [ ] Try creating vehicle with "12@AB-34" (special chars)
  - [ ] Verify error about invalid characters

---

## Code Examples

### Example 1: DutchLicensePlateFormatter Implementation

```csharp
namespace GarageOnderhoud.Application.Services;

public class DutchLicensePlateFormatter : IDutchLicensePlateFormatter
{
    // Compiled regex for performance
    private static readonly Regex Pattern1 = new(@"^[A-Z]{2}\d{4}$", RegexOptions.Compiled);
    private static readonly Regex Pattern2 = new(@"^\d{4}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern3 = new(@"^\d{2}[A-Z]{2}\d{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern4 = new(@"^[A-Z]{2}\d{2}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern5 = new(@"^[A-Z]{4}\d{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern6 = new(@"^\d{2}[A-Z]{4}$", RegexOptions.Compiled);

    public string FormatForDisplay(string normalizedPlate)
    {
        if (string.IsNullOrWhiteSpace(normalizedPlate) || normalizedPlate.Length != 6)
            return normalizedPlate; // Return as-is if invalid

        var pattern = DetectPattern(normalizedPlate);
        
        return pattern switch
        {
            DutchLicensePlatePattern.XX9999 => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            DutchLicensePlatePattern.Num9999XX => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            DutchLicensePlatePattern.Num99XX99 => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            DutchLicensePlatePattern.XX99XX => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            DutchLicensePlatePattern.XXXX99 => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            DutchLicensePlatePattern.Num99XXXX => $"{normalizedPlate[0..2]}-{normalizedPlate[2..4]}-{normalizedPlate[4..6]}",
            _ => normalizedPlate // Unknown pattern, return as-is
        };
    }

    public bool TryValidate(string input, out string? errorMessage)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "License plate cannot be empty";
            return false;
        }

        var normalized = NormalizeInput(input);

        if (normalized.Length != 6)
        {
            errorMessage = "License plate must be exactly 6 characters (after removing spaces and dashes)";
            return false;
        }

        if (!Regex.IsMatch(normalized, @"^[A-Z0-9]+$"))
        {
            errorMessage = "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed";
            return false;
        }

        if (DetectPattern(normalized) == null)
        {
            errorMessage = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)";
            return false;
        }

        errorMessage = null;
        return true;
    }

    public string NormalizeInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        return Regex.Replace(input, @"[\s\-]", "").ToUpperInvariant();
    }

    public DutchLicensePlatePattern? DetectPattern(string normalizedPlate)
    {
        if (string.IsNullOrWhiteSpace(normalizedPlate) || normalizedPlate.Length != 6)
            return null;

        if (Pattern1.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX9999;
        if (Pattern2.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num9999XX;
        if (Pattern3.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num99XX99;
        if (Pattern4.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX99XX;
        if (Pattern5.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XXXX99;
        if (Pattern6.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num99XXXX;

        return null;
    }
}
```

### Example 2: Updated VehicleService.CreateVehicleAsync

```csharp
public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto createDto)
{
    // ... existing validation for other fields ...

    // Validate license plate format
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

    // ... existing owner creation logic ...

    // Create vehicle with normalized plate
    var vehicle = new Vehicle
    {
        LicensePlate = normalizedPlate, // Store: "12AB34"
        Make = createDto.Make,
        Model = createDto.Model,
        Year = createDto.Year,
        OwnerId = owner.Id
    };

    var createdVehicle = await _vehicleRepository.CreateAsync(vehicle);

    // Return DTO with formatted display value
    return new VehicleDetailsDto
    {
        Id = createdVehicle.Id,
        LicensePlate = _formatter.FormatForDisplay(createdVehicle.LicensePlate), // Display: "12-AB-34"
        Make = createdVehicle.Make,
        Model = createdVehicle.Model,
        Year = createdVehicle.Year,
        Owner = new OwnerDto { /* ... */ },
        MaintenanceHistory = new List<MaintenanceRecordSummaryDto>()
    };
}
```

### Example 3: LicensePlateDisplay Component

```razor
@* GarageOnderhoud.Presentation/Components/Shared/LicensePlateDisplay.razor *@
@inject IDutchLicensePlateFormatter Formatter

<span class="license-plate">@FormattedPlate</span>

@code {
    [Parameter]
    public string LicensePlate { get; set; } = string.Empty;

    private string FormattedPlate => Formatter.FormatForDisplay(LicensePlate);
}
```

**Optional CSS** (in site.css or scoped CSS):
```css
.license-plate {
    font-family: 'Courier New', monospace;
    font-weight: bold;
    font-size: 1.1em;
    color: #000;
    background-color: #ffe135; /* Dutch license plate yellow */
    padding: 2px 6px;
    border: 2px solid #000;
    border-radius: 3px;
}
```

---

## Common Pitfalls & Solutions

### Pitfall 1: Forgetting to Format for Display

**Problem**: DTOs return normalized storage value instead of formatted value.

**Solution**: Always call `FormatForDisplay()` when mapping from entity to DTO:
```csharp
// ❌ WRONG
LicensePlate = vehicle.LicensePlate // Returns "12AB34"

// ✅ CORRECT
LicensePlate = _formatter.FormatForDisplay(vehicle.LicensePlate) // Returns "12-AB-34"
```

### Pitfall 2: Validating Displayed Value

**Problem**: Trying to validate already-formatted license plate (e.g., "12-AB-34") when searching.

**Solution**: Normalize before validation/search:
```csharp
// ❌ WRONG
var vehicles = await _repository.SearchByLicensePlateAsync(userInput); // Might have dashes

// ✅ CORRECT
var normalized = _formatter.NormalizeInput(userInput);
var vehicles = await _repository.SearchByLicensePlateAsync(normalized);
```

### Pitfall 3: Not Handling Legacy/Invalid Data

**Problem**: Existing database records might have invalid formats, causing display errors.

**Solution**: `FormatForDisplay()` returns input as-is if pattern not recognized:
```csharp
// Graceful degradation
var display = _formatter.FormatForDisplay("INVALID"); // Returns "INVALID" (no crash)
```

### Pitfall 4: Forgetting DI Registration

**Problem**: `IDutchLicensePlateFormatter` not registered → runtime error.

**Solution**: Check `RegisterApplication.cs`:
```csharp
services.AddSingleton<IDutchLicensePlateFormatter, DutchLicensePlateFormatter>();
```

### Pitfall 5: Case Sensitivity in Search

**Problem**: Search for "12ab" doesn't find "12AB34".

**Solution**: Normalize search input (already handles case):
```csharp
var normalized = _formatter.NormalizeInput(searchTerm); // "12ab" → "12AB"
```

---

## Rollback Plan

If issues arise after deployment:

1. **Revert code changes**:
   ```bash
   git revert <commit-hash>
   ```

2. **No database rollback needed** (no schema changes)

3. **Existing data remains valid** (stored format unchanged)

4. **Re-deploy previous version**

---

## Performance Optimization Tips

1. **Use Singleton for Formatter**: Already stateless, safe to share across requests
2. **Compiled Regex**: Use `RegexOptions.Compiled` for all patterns
3. **Avoid String Allocations**: Use `Span<char>` if formatting becomes a bottleneck (premature optimization)
4. **Cache Formatted Values**: If same license plate displayed multiple times on one page, consider caching

---

## Next Steps After Implementation

1. **Create tasks.md**: Use `/speckit.tasks` command to generate actionable task list
2. **Create GitHub issues**: Convert tasks to GitHub issues for tracking
3. **Implement in order**: Domain → Application → Presentation
4. **Test continuously**: Run unit tests after each component
5. **Manual testing**: Test UI after presentation layer complete

---

## Additional Resources

- [Feature Specification](./spec.md) - Full requirements and user stories
- [Research Document](./research.md) - Technical decisions and alternatives
- [Data Model](./data-model.md) - Entity and value object structures
- [Contracts](./contracts/) - Interface and class contracts
- [Auto Onderhoud Constitution](../../.specify/memory/constitution.md) - Architecture principles

---

**Ready to implement? Start with Phase 1 (Domain Layer) and work your way up through the layers!**
