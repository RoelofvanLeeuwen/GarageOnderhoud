# Research & Technical Decisions: Car Maintenance Registration

**Feature**: Car Maintenance Registration  
**Branch**: `1-car-maintenance-registration`  
**Date**: 2026-01-25

## Overview

This document consolidates technical research and design decisions for the car maintenance registration feature, resolving all unknowns from the Technical Context and establishing patterns for implementation.

---

## Decision 1: Real-time License Plate Autocomplete Implementation

**Context**: Users need fast, real-time autocomplete when typing license plates (FR-001: <300ms response with debounce).

**Decision**: Use Blazor's `@oninput` event with client-side debouncing via JavaScript Interop and server-side LINQ filtering.

**Rationale**:
- **Blazor Interactive Server** already maintains WebSocket connection for real-time updates
- **Client-side debouncing** (300ms) reduces server round-trips during fast typing
- **Server-side LINQ** with `StartsWith` provides efficient filtering on SQLite
- No need for external libraries - built-in Blazor capabilities sufficient for MVP scale (~100 vehicles)

**Implementation Pattern**:
```csharp
// Application layer service method
public async Task<IEnumerable<VehicleSearchResultDto>> SearchByLicensePlateAsync(string partialPlate)
{
    if (string.IsNullOrWhiteSpace(partialPlate)) return Enumerable.Empty<VehicleSearchResultDto>();
    
    var vehicles = await _vehicleRepository.SearchByLicensePlateAsync(partialPlate);
    return vehicles.Select(v => new VehicleSearchResultDto 
    { 
        Id = v.Id, 
        LicensePlate = v.LicensePlate,
        Make = v.Make,
        Model = v.Model
    });
}

// Repository implementation (Infrastructure)
public async Task<IEnumerable<Vehicle>> SearchByLicensePlateAsync(string partialPlate)
{
    return await _context.Vehicles
        .Where(v => v.LicensePlate.StartsWith(partialPlate.ToUpperInvariant()))
        .OrderBy(v => v.LicensePlate)
        .Take(10) // Limit results for performance
        .ToListAsync();
}
```

**Alternatives Considered**:
- **Full-text search with FTS5**: Rejected - overkill for license plate matching, adds complexity
- **Client-side filtering (WebAssembly)**: Rejected - Interactive Server mandated by constitution, would require data download
- **Third-party autocomplete libraries**: Rejected - adds dependencies, Blazor native sufficient

**Performance Notes**:
- SQLite `StartsWith` indexed on LicensePlate column provides <10ms query time for 100-1000 records
- 300ms debounce masks any network latency
- Limit to 10 results prevents UI overflow and reduces payload

---

## Decision 2: Entity Relationship Design

**Context**: Three core entities (Vehicle, Owner, MaintenanceRecord) need clear relationships while following Entity Base Standard.

**Decision**: 
- **Vehicle ↔ Owner**: One-to-One relationship (VehicleId FK in Owner table)
- **Vehicle ↔ MaintenanceRecord**: One-to-Many (VehicleId FK in MaintenanceRecord)
- All entities inherit from `BaseEntity` abstract class

**Rationale**:
- **One-to-One Vehicle-Owner**: Simplifies MVP - each vehicle has exactly one current owner
- **Soft Delete Support**: BaseEntity provides `DeletedDate` for audit trail without hard deletes
- **Constitution Compliance**: Guarantees `Guid Id`, `CreatedDate`, `ModifyDate`, `DeletedDate` on all entities
- **Future Extensibility**: Can evolve to Many-to-Many if owner history tracking needed

**Entity Definitions**:

```csharp
// Domain/Entities/BaseEntity.cs
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifyDate { get; set; }
    public DateTime? DeletedDate { get; set; }
}

// Domain/Entities/Vehicle.cs
public class Vehicle : BaseEntity
{
    public string LicensePlate { get; set; } = string.Empty; // Unique, indexed
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    
    // Navigation properties
    public Owner? Owner { get; set; }
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}

// Domain/Entities/Owner.cs
public class Owner : BaseEntity
{
    public Guid VehicleId { get; set; } // FK to Vehicle
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    
    // Navigation property
    public Vehicle? Vehicle { get; set; }
}

// Domain/Entities/MaintenanceRecord.cs
public class MaintenanceRecord : BaseEntity
{
    public Guid VehicleId { get; set; } // FK to Vehicle
    public string Headline { get; set; } = string.Empty;
    public string WorkDescription { get; set; } = string.Empty;
    public string MaterialsUsed { get; set; } = string.Empty;
    
    // Navigation property
    public Vehicle? Vehicle { get; set; }
}
```

**Alternatives Considered**:
- **Many-to-Many Vehicle-Owner**: Rejected - over-engineering for MVP, adds complexity without immediate value
- **Embedded Owner in Vehicle**: Rejected - violates normalization, harder to query owner-specific data
- **Separate AuditLog table**: Rejected - BaseEntity fields sufficient for MVP audit needs

**Database Configuration**:
```csharp
// Infrastructure/Data/AppDbContext.cs configuration
modelBuilder.Entity<Vehicle>(entity =>
{
    entity.HasKey(e => e.Id);
    entity.HasIndex(e => e.LicensePlate).IsUnique();
    entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
    entity.HasQueryFilter(e => e.DeletedDate == null); // Soft delete
    
    entity.HasOne(v => v.Owner)
        .WithOne(o => o.Vehicle)
        .HasForeignKey<Owner>(o => o.VehicleId)
        .OnDelete(DeleteBehavior.Cascade);
        
    entity.HasMany(v => v.MaintenanceRecords)
        .WithOne(m => m.Vehicle)
        .HasForeignKey(m => m.VehicleId)
        .OnDelete(DeleteBehavior.Cascade);
});
```

---

## Decision 3: Error Handling Strategy

**Context**: System must display user-friendly Dutch messages while logging technical details (Constitution requirement).

**Decision**: Three-tier error handling approach:
1. **Service Layer**: Throw custom exceptions with English technical messages
2. **Presentation Layer**: ErrorBoundary catches exceptions, maps to Dutch user messages
3. **Logging**: ILogger logs full stack traces at Error level

**Rationale**:
- **Separation of Concerns**: Business layer doesn't know about UI language
- **User Experience**: Dutch messages directly in Blazor components where UI context exists
- **Debugging**: English logs and exceptions follow industry standard
- **Constitution Compliance**: Meets "centralized error display" and "English codebase" requirements

**Implementation Pattern**:

```csharp
// Application layer custom exception
public class DuplicateLicensePlateException : Exception
{
    public string LicensePlate { get; }
    
    public DuplicateLicensePlateException(string licensePlate) 
        : base($"Vehicle with license plate '{licensePlate}' already exists.")
    {
        LicensePlate = licensePlate;
    }
}

// Service throws English exception
public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto dto)
{
    var exists = await _vehicleRepository.ExistsByLicensePlateAsync(dto.LicensePlate);
    if (exists)
    {
        throw new DuplicateLicensePlateException(dto.LicensePlate);
    }
    // ... create logic
}

// Presentation layer catches and translates
@code {
    private string? errorMessage;
    
    private async Task HandleSubmit()
    {
        try
        {
            await VehicleService.CreateVehicleAsync(vehicleDto);
            errorMessage = null;
            successMessage = "Onderhoud succesvol geregistreerd";
        }
        catch (DuplicateLicensePlateException ex)
        {
            errorMessage = $"Kenteken {ex.LicensePlate} bestaat al in het systeem";
            logger.LogError(ex, "Duplicate license plate attempted");
        }
        catch (Exception ex)
        {
            errorMessage = "Kon niet opslaan, probeer opnieuw";
            logger.LogError(ex, "Failed to create vehicle");
        }
    }
}
```

**Alternatives Considered**:
- **Resource files (.resx) for localization**: Rejected - overkill for MVP with single language (Dutch UI)
- **Exception messages in Dutch**: Rejected - violates constitution "English codebase" principle
- **Global error handler with mapping dictionary**: Rejected - centralized mapping harder to maintain than inline translation

---

## Decision 4: Testing Strategy

**Context**: Constitution mandates unit tests for all services and repositories.

**Decision**: 
- **xUnit** as test framework (widely adopted in .NET ecosystem)
- **Moq** for mocking repository interfaces in service tests
- **SQLite In-Memory** database for repository integration tests
- **AAA Pattern** (Arrange-Act-Assert) for all tests

**Rationale**:
- **xUnit**: Modern, extensible, default choice for .NET Core/8 projects
- **Moq**: Mature mocking library, simpler syntax than NSubstitute for this use case
- **In-Memory SQLite**: Allows testing actual EF Core queries without external dependencies
- **AAA Pattern**: Industry standard, improves test readability

**Test Examples**:

```csharp
// Application.Tests/Services/VehicleServiceTests.cs
public class VehicleServiceTests
{
    [Fact]
    public async Task CreateVehicleAsync_WithDuplicateLicensePlate_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IVehicleRepository>();
        mockRepo.Setup(r => r.ExistsByLicensePlateAsync("AB-123-CD"))
            .ReturnsAsync(true);
        var service = new VehicleService(mockRepo.Object, Mock.Of<IOwnerRepository>());
        
        var dto = new VehicleCreateDto { LicensePlate = "AB-123-CD" };
        
        // Act & Assert
        await Assert.ThrowsAsync<DuplicateLicensePlateException>(
            () => service.CreateVehicleAsync(dto)
        );
    }
}

// Infrastructure.Tests/Repositories/VehicleRepositoryTests.cs
public class VehicleRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly VehicleRepository _repository;
    
    public VehicleRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;
        _context = new AppDbContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new VehicleRepository(_context);
    }
    
    [Fact]
    public async Task SearchByLicensePlateAsync_ReturnsMatchingVehicles()
    {
        // Arrange
        _context.Vehicles.AddRange(
            new Vehicle { LicensePlate = "AB-123-CD", Make = "Toyota" },
            new Vehicle { LicensePlate = "AB-456-EF", Make = "Honda" },
            new Vehicle { LicensePlate = "CD-789-GH", Make = "Ford" }
        );
        await _context.SaveChangesAsync();
        
        // Act
        var results = await _repository.SearchByLicensePlateAsync("AB");
        
        // Assert
        Assert.Equal(2, results.Count());
        Assert.All(results, v => Assert.StartsWith("AB", v.LicensePlate));
    }
    
    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }
}
```

**Coverage Goals**:
- **Service Layer**: 80%+ coverage - focus on business logic paths
- **Repository Layer**: 70%+ coverage - focus on query correctness
- **Presentation Layer**: Manual testing - Blazor component testing complex for MVP

**Alternatives Considered**:
- **NSubstitute instead of Moq**: Rejected - both are fine, Moq more familiar to team
- **bUnit for Blazor component tests**: Rejected - defer to Phase 2, manual testing sufficient for MVP
- **Actual SQLite file for tests**: Rejected - slower, requires cleanup, in-memory isolation better

---

## Decision 5: Dependency Injection Registration

**Context**: Constitution requires extension methods (`RegisterInfrastructure`, `RegisterApplication`) for DI setup.

**Decision**: Use static extension methods in each layer's Extensions folder with clear lifetimes:
- **Scoped**: DbContext, Repositories, Services (align with Blazor circuit lifetime)
- **Transient**: None needed for this feature
- **Singleton**: None needed for this feature

**Rationale**:
- **Scoped Lifetime**: Matches Blazor Server's circuit-scoped model - one instance per user session
- **Clean Separation**: Each layer registers its own dependencies
- **Testability**: Easy to override registrations in test projects
- **Constitution Compliance**: Follows mandated pattern

**Implementation**:

```csharp
// Infrastructure/Extensions/RegisterInfrastructure.cs
public static class InfrastructureExtensions
{
    public static IServiceCollection RegisterInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));
        
        // Repositories
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IMaintenanceRecordRepository, MaintenanceRecordRepository>();
        
        return services;
    }
}

// Application/Extensions/RegisterApplication.cs
public static class ApplicationExtensions
{
    public static IServiceCollection RegisterApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IMaintenanceRecordService, MaintenanceRecordService>();
        
        return services;
    }
}

// Presentation/Program.cs
var builder = WebApplication.CreateBuilder(args);

// Blazor setup
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Feature registrations
builder.Services.RegisterInfrastructure(builder.Configuration);
builder.Services.RegisterApplication();

var app = builder.Build();

// Ensure database created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // For development; use Migrate() in production
}

app.Run();
```

**Alternatives Considered**:
- **Singleton services**: Rejected - unsafe with mutable state in Blazor Server
- **Transient repositories**: Rejected - new DbContext per call is wasteful
- **Manual registration in Program.cs**: Rejected - violates constitution's extension method pattern

---

## Decision 6: License Plate Validation & Normalization

**Context**: Dutch license plates have multiple formats (XX-99-99, 99-XX-99, etc.). Need consistent storage.

**Decision**: 
- **Store uppercase with dashes**: e.g., "AB-123-CD"
- **Accept flexible input**: User can type with/without dashes, any case
- **Normalize before search/save**: Convert to uppercase, ensure dash format
- **No strict format validation**: Accept any input pattern for flexibility

**Rationale**:
- **User Flexibility**: Garage staff may type quickly without formatting
- **Consistent Storage**: Uppercase with dashes simplifies querying and display
- **Search Reliability**: Normalization before search ensures matches (e.g., "ab123cd" finds "AB-123-CD")
- **Future-Proof**: No validation allows for new license plate formats without code changes

**Implementation Pattern**:

```csharp
// Application/Services/VehicleService.cs
private string NormalizeLicensePlate(string licensePlate)
{
    if (string.IsNullOrWhiteSpace(licensePlate)) return string.Empty;
    
    // Remove existing dashes and whitespace, convert to uppercase
    var cleaned = new string(licensePlate.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray()).ToUpperInvariant();
    
    // Insert dashes: XX-99-99 pattern (common format)
    if (cleaned.Length == 6)
    {
        return $"{cleaned.Substring(0, 2)}-{cleaned.Substring(2, 3)}-{cleaned.Substring(5, 1)}";
    }
    
    // For other lengths, just return uppercase (flexible)
    return cleaned;
}

public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto dto)
{
    var normalizedPlate = NormalizeLicensePlate(dto.LicensePlate);
    // ... rest of logic uses normalizedPlate
}
```

**Alternatives Considered**:
- **Strict regex validation**: Rejected - Dutch plates have many formats, too restrictive
- **Store as-entered**: Rejected - causes search failures due to case/dash inconsistencies
- **External RDW API validation**: Rejected - adds external dependency, overkill for MVP

---

## Summary of Key Patterns

| Aspect | Pattern | Location |
|--------|---------|----------|
| **Autocomplete** | `@oninput` + 300ms debounce + LINQ `StartsWith` | Presentation → Application → Infrastructure |
| **Entities** | BaseEntity inheritance with Guid Id, audit fields | Domain/Entities |
| **Relationships** | Vehicle 1:1 Owner, Vehicle 1:N MaintenanceRecord | EF Core configuration |
| **Error Handling** | Custom exceptions (English) → UI translation (Dutch) | Application → Presentation |
| **Testing** | xUnit + Moq (services), xUnit + In-Memory SQLite (repos) | *.Tests projects |
| **DI Registration** | Extension methods, Scoped lifetime | Extensions/ folders |
| **Validation** | Normalize license plates to uppercase with dashes | VehicleService |

---

## Next Steps (Phase 1)

1. Create `data-model.md` with detailed entity schemas
2. Generate OpenAPI contract for service interfaces in `/contracts/`
3. Create `quickstart.md` with setup instructions
4. Validate all decisions against constitution compliance
