# Quickstart Guide: Car Maintenance Registration

**Feature**: Car Maintenance Registration  
**Branch**: `1-car-maintenance-registration`  
**Target Audience**: Developers implementing this feature

---

## Overview

This quickstart provides step-by-step instructions to implement the car maintenance registration feature following Clean Architecture principles. Complete all phases in order.

---

## Prerequisites

- ✅ .NET 8 SDK installed
- ✅ Visual Studio 2022 or VS Code with C# Dev Kit
- ✅ SQLite (bundled with Entity Framework Core, no separate install needed)
- ✅ Git repository initialized on branch `1-car-maintenance-registration`

---

## Phase 1: Project Setup (30 minutes)

### Step 1: Create Solution and Projects

```powershell
# Navigate to repository root
cd C:\Users\r.vanleeuwen\source\repos\GarageOnderhoud

# Create solution
dotnet new sln -n GarageOnderhoud

# Create Domain project (Class Library)
dotnet new classlib -n GarageOnderhoud.Domain -f net8.0
dotnet sln add GarageOnderhoud.Domain/GarageOnderhoud.Domain.csproj

# Create Application project (Class Library)
dotnet new classlib -n GarageOnderhoud.Application -f net8.0
dotnet sln add GarageOnderhoud.Application/GarageOnderhoud.Application.csproj

# Create Infrastructure project (Class Library)
dotnet new classlib -n GarageOnderhoud.Infrastructure -f net8.0
dotnet sln add GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj

# Create Presentation project (Blazor Web App)
dotnet new blazor -n GarageOnderhoud.Presentation -f net8.0 --interactivity Server --all-interactive
dotnet sln add GarageOnderhoud.Presentation/GarageOnderhoud.Presentation.csproj

# Create Test project (xUnit)
dotnet new xunit -n GarageOnderhoud.Tests -f net8.0
dotnet sln add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj
```

### Step 2: Configure Project References

```powershell
# Application depends on Domain
dotnet add GarageOnderhoud.Application/GarageOnderhoud.Application.csproj reference GarageOnderhoud.Domain/GarageOnderhoud.Domain.csproj

# Infrastructure depends on Domain and Application
dotnet add GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj reference GarageOnderhoud.Domain/GarageOnderhoud.Domain.csproj
dotnet add GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj reference GarageOnderhoud.Application/GarageOnderhoud.Application.csproj

# Presentation depends on Application
dotnet add GarageOnderhoud.Presentation/GarageOnderhoud.Presentation.csproj reference GarageOnderhoud.Application/GarageOnderhoud.Application.csproj
dotnet add GarageOnderhoud.Presentation/GarageOnderhoud.Presentation.csproj reference GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj

# Tests reference all layers
dotnet add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj reference GarageOnderhoud.Domain/GarageOnderhoud.Domain.csproj
dotnet add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj reference GarageOnderhoud.Application/GarageOnderhoud.Application.csproj
dotnet add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj reference GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj
```

### Step 3: Install NuGet Packages

```powershell
# Infrastructure: Entity Framework Core + SQLite
dotnet add GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add GarageOnderhoud.Infrastructure/GarageOnderhoud.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Design

# Presentation: EF Core Tools (for migrations)
dotnet add GarageOnderhoud.Presentation/GarageOnderhoud.Presentation.csproj package Microsoft.EntityFrameworkCore.Tools

# Tests: Moq for mocking
dotnet add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj package Moq
dotnet add GarageOnderhoud.Tests/GarageOnderhoud.Tests.csproj package Microsoft.EntityFrameworkCore.Sqlite
```

### Step 4: Enable Nullable Reference Types

Edit each `.csproj` file and add inside `<PropertyGroup>`:

```xml
<Nullable>enable</Nullable>
```

**Projects to update**:
- GarageOnderhoud.Domain.csproj
- GarageOnderhoud.Application.csproj
- GarageOnderhoud.Infrastructure.csproj
- GarageOnderhoud.Presentation.csproj
- GarageOnderhoud.Tests.csproj

---

## Phase 2: Domain Layer (45 minutes)

### Step 1: Create BaseEntity

**File**: `GarageOnderhoud.Domain/Entities/BaseEntity.cs`

```csharp
namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Abstract base entity providing common audit fields for all entities.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was last modified (null if never modified).
    /// </summary>
    public DateTime? ModifyDate { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was soft-deleted (null if active).
    /// </summary>
    public DateTime? DeletedDate { get; set; }
}
```

### Step 2: Create Entity Classes

**File**: `GarageOnderhoud.Domain/Entities/Vehicle.cs`

```csharp
namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents a vehicle registered in the garage system.
/// </summary>
public class Vehicle : BaseEntity
{
    /// <summary>
    /// License plate (unique, uppercase with dashes, e.g., "AB-123-CD").
    /// </summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// Vehicle manufacturer (e.g., "Toyota").
    /// </summary>
    public string Make { get; set; } = string.Empty;

    /// <summary>
    /// Vehicle model (e.g., "Corolla").
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Manufacturing year.
    /// </summary>
    public int Year { get; set; }

    // Navigation properties
    public Owner? Owner { get; set; }
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}
```

**File**: `GarageOnderhoud.Domain/Entities/Owner.cs`

```csharp
namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents the owner of a vehicle.
/// </summary>
public class Owner : BaseEntity
{
    /// <summary>
    /// Foreign key to the owned vehicle.
    /// </summary>
    public Guid VehicleId { get; set; }

    /// <summary>
    /// Owner's full name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Owner's city/town.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Owner's phone number.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation property
    public Vehicle? Vehicle { get; set; }
}
```

**File**: `GarageOnderhoud.Domain/Entities/MaintenanceRecord.cs`

```csharp
namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents a maintenance entry for a vehicle.
/// </summary>
public class MaintenanceRecord : BaseEntity
{
    /// <summary>
    /// Foreign key to the vehicle.
    /// </summary>
    public Guid VehicleId { get; set; }

    /// <summary>
    /// Short summary of maintenance work (e.g., "Olie verversen").
    /// </summary>
    public string Headline { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of work performed.
    /// </summary>
    public string WorkDescription { get; set; } = string.Empty;

    /// <summary>
    /// Materials and parts used.
    /// </summary>
    public string MaterialsUsed { get; set; } = string.Empty;

    // Navigation property
    public Vehicle? Vehicle { get; set; }
}
```

### Step 3: Create Repository Interfaces

**File**: `GarageOnderhoud.Domain/Interfaces/IVehicleRepository.cs`

```csharp
using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for vehicle data access.
/// </summary>
public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> SearchByLicensePlateAsync(string partialPlate);
    Task<Vehicle?> GetByIdAsync(Guid id);
    Task<bool> ExistsByLicensePlateAsync(string licensePlate);
    Task<Vehicle> CreateAsync(Vehicle vehicle);
    Task UpdateAsync(Vehicle vehicle);
    Task DeleteAsync(Guid id);
}
```

**File**: `GarageOnderhoud.Domain/Interfaces/IOwnerRepository.cs`

```csharp
using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for owner data access.
/// </summary>
public interface IOwnerRepository
{
    Task<Owner?> GetByIdAsync(Guid id);
    Task<Owner> CreateAsync(Owner owner);
    Task UpdateAsync(Owner owner);
}
```

**File**: `GarageOnderhoud.Domain/Interfaces/IMaintenanceRecordRepository.cs`

```csharp
using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for maintenance record data access.
/// </summary>
public interface IMaintenanceRecordRepository
{
    Task<MaintenanceRecord?> GetByIdAsync(Guid id);
    Task<IEnumerable<MaintenanceRecord>> GetByVehicleIdAsync(Guid vehicleId);
    Task<MaintenanceRecord> CreateAsync(MaintenanceRecord record);
}
```

**Delete default Class1.cs** in Domain project.

---

## Phase 3: Infrastructure Layer (60 minutes)

### Step 1: Create DbContext

**File**: `GarageOnderhoud.Infrastructure/Data/AppDbContext.cs`

```csharp
using GarageOnderhoud.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Data;

/// <summary>
/// Application database context for Entity Framework Core.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Vehicle configuration
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Make).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
            entity.HasQueryFilter(e => e.DeletedDate == null); // Soft delete filter

            entity.HasOne(v => v.Owner)
                .WithOne(o => o.Vehicle)
                .HasForeignKey<Owner>(o => o.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(v => v.MaintenanceRecords)
                .WithOne(m => m.Vehicle)
                .HasForeignKey(m => m.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Owner configuration
        modelBuilder.Entity<Owner>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.HasQueryFilter(e => e.DeletedDate == null);
        });

        // MaintenanceRecord configuration
        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Headline).IsRequired().HasMaxLength(200);
            entity.Property(e => e.WorkDescription).HasMaxLength(4000);
            entity.Property(e => e.MaterialsUsed).HasMaxLength(2000);
            entity.HasQueryFilter(e => e.DeletedDate == null);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-set CreatedDate and ModifyDate
        var entries = ChangeTracker.Entries<BaseEntity>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = DateTime.UtcNow;
                entry.Entity.Id = Guid.NewGuid();
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifyDate = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
```

### Step 2: Create Repository Implementations

**File**: `GarageOnderhoud.Infrastructure/Repositories/VehicleRepository.cs`

```csharp
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for vehicle data access.
/// </summary>
public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _context;

    public VehicleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehicle>> SearchByLicensePlateAsync(string partialPlate)
    {
        if (string.IsNullOrWhiteSpace(partialPlate)) return Enumerable.Empty<Vehicle>();

        return await _context.Vehicles
            .Where(v => v.LicensePlate.StartsWith(partialPlate.ToUpperInvariant()))
            .OrderBy(v => v.LicensePlate)
            .Take(10)
            .ToListAsync();
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        return await _context.Vehicles
            .Include(v => v.Owner)
            .Include(v => v.MaintenanceRecords.OrderByDescending(m => m.CreatedDate))
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<bool> ExistsByLicensePlateAsync(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate)) return false;

        return await _context.Vehicles
            .AnyAsync(v => v.LicensePlate == licensePlate.ToUpperInvariant());
    }

    public async Task<Vehicle> CreateAsync(Vehicle vehicle)
    {
        await _context.Vehicles.AddAsync(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task UpdateAsync(Vehicle vehicle)
    {
        _context.Vehicles.Update(vehicle);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle != null)
        {
            vehicle.DeletedDate = DateTime.UtcNow; // Soft delete
            await _context.SaveChangesAsync();
        }
    }
}
```

Create similar implementations for `OwnerRepository.cs` and `MaintenanceRecordRepository.cs` in the same folder.

### Step 3: Create DI Extension

**File**: `GarageOnderhoud.Infrastructure/Extensions/RegisterInfrastructure.cs`

```csharp
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GarageOnderhoud.Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering Infrastructure layer services.
/// </summary>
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
```

**Delete default Class1.cs** in Infrastructure project.

---

## Phase 4: Application Layer (90 minutes)

See `/specs/1-car-maintenance-registration/contracts/` for detailed service interfaces and DTOs.

Create DTOs, service interfaces, service implementations, and extension method for DI registration.

**Key Files**:
- `Application/DTOs/` - All DTO classes from contracts
- `Application/Interfaces/` - IVehicleService, IMaintenanceRecordService
- `Application/Services/` - VehicleService, MaintenanceRecordService
- `Application/Exceptions/` - Custom exceptions
- `Application/Extensions/RegisterApplication.cs`

---

## Phase 5: Presentation Layer (120 minutes)

### Step 1: Configure appsettings.json

**File**: `GarageOnderhoud.Presentation/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=garageonderhoud.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Step 2: Register Services in Program.cs

**File**: `GarageOnderhoud.Presentation/Program.cs`

```csharp
using GarageOnderhoud.Application.Extensions;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Feature services
builder.Services.RegisterInfrastructure(builder.Configuration);
builder.Services.RegisterApplication();

var app = builder.Build();

// Ensure database created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
```

### Step 3: Create Razor Page

**File**: `GarageOnderhoud.Presentation/Components/Pages/RegisterMaintenance.razor`

(Full implementation in tasks.md)

---

## Phase 6: Testing (60 minutes)

Create unit tests for services and repositories as per constitution requirements.

---

## Running the Application

```powershell
# Navigate to Presentation project
cd GarageOnderhoud.Presentation

# Run application
dotnet run

# Open browser to https://localhost:5001
```

---

## Verification Checklist

- [ ] All projects build without warnings
- [ ] Database file `garageonderhoud.db` created in Presentation folder
- [ ] Can search for license plates (autocomplete works)
- [ ] Can create new vehicle with owner
- [ ] Can add maintenance to existing vehicle
- [ ] Success message displays after save
- [ ] Unit tests pass (`dotnet test`)

---

## Next Steps

After completing this quickstart:
1. Run `/speckit.tasks` to generate detailed implementation tasks
2. Execute tasks in dependency order
3. Commit feature to branch `1-car-maintenance-registration`
4. Create pull request for code review
