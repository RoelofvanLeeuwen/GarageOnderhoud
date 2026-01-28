using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageOnderhoud.Tests.Infrastructure.Tests.Repositories;

public class VehicleRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly VehicleRepository _repository;
    private Guid _testOwnerId;

    public VehicleRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new AppDbContext(options) { SeedDataEnabled = false };
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new VehicleRepository(_context);
        
        // Create a default test owner for all vehicle tests
        _testOwnerId = CreateTestOwner().Result;
    }

    private async Task<Guid> CreateTestOwner(string name = "Test Owner", string city = "Test City", string phone = "+31612345678")
    {
        var owner = new Owner
        {
            Name = name,
            City = city,
            PhoneNumber = phone
        };
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();
        return owner.Id;
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_WithMatchingPrefix_ReturnsVehicles()
    {
        // Arrange
        var vehicle1 = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        var vehicle2 = new Vehicle { LicensePlate = "AB456EF", Make = "Honda", Model = "Civic", Year = 2021, OwnerId = _testOwnerId };
        var vehicle3 = new Vehicle { LicensePlate = "CD789GH", Make = "BMW", Model = "X5", Year = 2022, OwnerId = _testOwnerId };
        
        _context.Vehicles.AddRange(vehicle1, vehicle2, vehicle3);
        await _context.SaveChangesAsync();

        // Act
        var results = await _repository.SearchByLicensePlateAsync("AB");

        // Assert
        Assert.Equal(2, results.Count());
        Assert.Contains(results, v => v.LicensePlate == "AB123CD");
        Assert.Contains(results, v => v.LicensePlate == "AB456EF");
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_CaseInsensitive_ReturnsVehicles()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        // Act
        var results = await _repository.SearchByLicensePlateAsync("ab");

        // Assert
        Assert.Single(results);
        Assert.Equal("AB123CD", results.First().LicensePlate);
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_NoMatches_ReturnsEmpty()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        // Act
        var results = await _repository.SearchByLicensePlateAsync("XY");

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_OrderedByLicensePlate_ReturnsOrderedResults()
    {
        // Arrange
        var vehicle1 = new Vehicle { LicensePlate = "CD123AB", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        var vehicle2 = new Vehicle { LicensePlate = "AB456CD", Make = "Honda", Model = "Civic", Year = 2021, OwnerId = _testOwnerId };
        var vehicle3 = new Vehicle { LicensePlate = "BC789EF", Make = "BMW", Model = "X5", Year = 2022, OwnerId = _testOwnerId };
        
        _context.Vehicles.AddRange(vehicle1, vehicle2, vehicle3);
        await _context.SaveChangesAsync();

        // Act
        var results = (await _repository.SearchByLicensePlateAsync("")).ToList();

        // Assert
        Assert.Equal(3, results.Count);
        Assert.Equal("AB456CD", results[0].LicensePlate);
        Assert.Equal("BC789EF", results[1].LicensePlate);
        Assert.Equal("CD123AB", results[2].LicensePlate);
    }

    [Fact]
    public async Task GetByIdAsync_VehicleExists_ReturnsVehicleWithRelations()
    {
        // Arrange
        var owner = new Owner 
        { 
            Name = "Jan Jansen", 
            City = "Amsterdam", 
            PhoneNumber = "+31612345678" 
        };
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        var vehicle = new Vehicle 
        { 
            LicensePlate = "AB123CD", 
            Make = "Toyota", 
            Model = "Corolla", 
            Year = 2020,
            OwnerId = owner.Id
        };
        
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        var maintenance = new MaintenanceRecord 
        { 
            VehicleId = vehicle.Id, 
            Headline = "APK", 
            WorkDescription = "Test", 
            MaterialsUsed = "" 
        };

        _context.MaintenanceRecords.Add(maintenance);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(vehicle.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("AB123CD", result!.LicensePlate);
        Assert.NotNull(result.Owner);
        Assert.Equal("Jan Jansen", result.Owner.Name);
        Assert.Single(result.MaintenanceRecords);
    }

    [Fact]
    public async Task GetByIdAsync_VehicleNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ExistsByLicensePlateAsync_VehicleExists_ReturnsTrue()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.ExistsByLicensePlateAsync("AB123CD");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByLicensePlateAsync_CaseInsensitive_ReturnsTrue()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.ExistsByLicensePlateAsync("ab123cd");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByLicensePlateAsync_VehicleNotFound_ReturnsFalse()
    {
        // Act
        var result = await _repository.ExistsByLicensePlateAsync("XY999ZZ");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CreateAsync_ValidVehicle_ReturnsCreatedVehicle()
    {
        // Arrange
        var vehicle = new Vehicle 
        { 
            LicensePlate = "AB123CD", 
            Make = "Toyota", 
            Model = "Corolla", 
            Year = 2020,
            OwnerId = _testOwnerId
        };

        // Act
        var result = await _repository.CreateAsync(vehicle);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("AB123CD", result.LicensePlate);
        
        var savedVehicle = await _context.Vehicles.FindAsync(result.Id);
        Assert.NotNull(savedVehicle);
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }
}
