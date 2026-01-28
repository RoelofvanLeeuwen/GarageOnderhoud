using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageOnderhoud.Tests.Infrastructure.Tests.Repositories;

public class MaintenanceRecordRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly MaintenanceRecordRepository _repository;
    private Guid _testOwnerId;

    public MaintenanceRecordRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new AppDbContext(options) { SeedDataEnabled = false };
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new MaintenanceRecordRepository(_context);
        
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
    public async Task CreateAsync_ValidRecord_ReturnsCreatedRecord()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        var record = new MaintenanceRecord
        {
            VehicleId = vehicle.Id,
            Headline = "Oil Change",
            WorkDescription = "Changed engine oil and filter",
            MaterialsUsed = "5L oil, oil filter"
        };

        // Act
        var result = await _repository.CreateAsync(record);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Oil Change", result.Headline);
        
        var savedRecord = await _context.MaintenanceRecords.FindAsync(result.Id);
        Assert.NotNull(savedRecord);
    }

    [Fact]
    public async Task GetByVehicleIdAsync_RecordsExist_ReturnsOrderedByDateDescending()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        var record1 = new MaintenanceRecord
        {
            VehicleId = vehicle.Id,
            Headline = "First Service",
            WorkDescription = "",
            MaterialsUsed = ""
        };
        var record2 = new MaintenanceRecord
        {
            VehicleId = vehicle.Id,
            Headline = "Second Service",
            WorkDescription = "",
            MaterialsUsed = ""
        };
        var record3 = new MaintenanceRecord
        {
            VehicleId = vehicle.Id,
            Headline = "Third Service",
            WorkDescription = "",
            MaterialsUsed = ""
        };

        _context.MaintenanceRecords.Add(record1);
        await _context.SaveChangesAsync();
        await Task.Delay(10); // Ensure different timestamps
        
        _context.MaintenanceRecords.Add(record2);
        await _context.SaveChangesAsync();
        await Task.Delay(10);
        
        _context.MaintenanceRecords.Add(record3);
        await _context.SaveChangesAsync();

        // Act
        var results = (await _repository.GetByVehicleIdAsync(vehicle.Id)).ToList();

        // Assert
        Assert.Equal(3, results.Count);
        // Most recent should be first
        Assert.Equal("Third Service", results[0].Headline);
        Assert.Equal("Second Service", results[1].Headline);
        Assert.Equal("First Service", results[2].Headline);
    }

    [Fact]
    public async Task GetByVehicleIdAsync_NoRecords_ReturnsEmpty()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        // Act
        var results = await _repository.GetByVehicleIdAsync(vehicle.Id);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task GetByVehicleIdAsync_OnlyReturnsRecordsForSpecificVehicle()
    {
        // Arrange
        var vehicle1 = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        var vehicle2 = new Vehicle { LicensePlate = "XY456ZZ", Make = "Honda", Model = "Civic", Year = 2021, OwnerId = _testOwnerId };
        _context.Vehicles.AddRange(vehicle1, vehicle2);
        await _context.SaveChangesAsync();

        var record1 = new MaintenanceRecord { VehicleId = vehicle1.Id, Headline = "Service 1", WorkDescription = "", MaterialsUsed = "" };
        var record2 = new MaintenanceRecord { VehicleId = vehicle2.Id, Headline = "Service 2", WorkDescription = "", MaterialsUsed = "" };
        _context.MaintenanceRecords.AddRange(record1, record2);
        await _context.SaveChangesAsync();

        // Act
        var results = await _repository.GetByVehicleIdAsync(vehicle1.Id);

        // Assert
        Assert.Single(results);
        Assert.Equal("Service 1", results.First().Headline);
    }

    [Fact]
    public async Task GetByIdAsync_RecordExists_ReturnsRecord()
    {
        // Arrange
        var vehicle = new Vehicle { LicensePlate = "AB123CD", Make = "Toyota", Model = "Corolla", Year = 2020, OwnerId = _testOwnerId };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        var record = new MaintenanceRecord
        {
            VehicleId = vehicle.Id,
            Headline = "APK",
            WorkDescription = "Annual inspection",
            MaterialsUsed = ""
        };
        _context.MaintenanceRecords.Add(record);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(record.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("APK", result!.Headline);
    }

    [Fact]
    public async Task GetByIdAsync_RecordNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }
}
