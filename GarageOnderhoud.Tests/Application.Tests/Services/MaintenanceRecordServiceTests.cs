using GarageOnderhoud.Application.DTOs;
using GarageOnderhoud.Application.Exceptions;
using GarageOnderhoud.Application.Services;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using Moq;
using Xunit;

namespace GarageOnderhoud.Tests.Application.Tests.Services;

public class MaintenanceRecordServiceTests
{
    private readonly Mock<IMaintenanceRecordRepository> _maintenanceRecordRepositoryMock;
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly MaintenanceRecordService _service;

    public MaintenanceRecordServiceTests()
    {
        _maintenanceRecordRepositoryMock = new Mock<IMaintenanceRecordRepository>();
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _service = new MaintenanceRecordService(_maintenanceRecordRepositoryMock.Object, _vehicleRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidData_CreatesRecord()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        var createDto = new MaintenanceRecordCreateDto
        {
            VehicleId = vehicleId,
            Headline = "Oil Change",
            WorkDescription = "Changed engine oil",
            MaterialsUsed = "5L oil"
        };

        var vehicle = new Vehicle
        {
            Id = vehicleId,
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020
        };

        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(vehicleId))
            .ReturnsAsync(vehicle);

        _maintenanceRecordRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<MaintenanceRecord>()))
            .ReturnsAsync((MaintenanceRecord m) => m);

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Oil Change", result.Headline);
        Assert.Equal("Changed engine oil", result.WorkDescription);
        Assert.Equal("5L oil", result.MaterialsUsed);
    }

    [Fact]
    public async Task CreateAsync_VehicleNotFound_ThrowsException()
    {
        // Arrange
        var createDto = new MaintenanceRecordCreateDto
        {
            VehicleId = Guid.NewGuid(),
            Headline = "Oil Change",
            WorkDescription = "",
            MaterialsUsed = ""
        };

        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Vehicle?)null);

        // Act & Assert
        await Assert.ThrowsAsync<VehicleNotFoundException>(() => 
            _service.CreateAsync(createDto));
    }

    [Fact]
    public async Task GetByVehicleIdAsync_VehicleExists_ReturnsRecords()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        var vehicle = new Vehicle
        {
            Id = vehicleId,
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020
        };

        var records = new List<MaintenanceRecord>
        {
            new MaintenanceRecord
            {
                Id = Guid.NewGuid(),
                VehicleId = vehicleId,
                Headline = "Service 1",
                WorkDescription = "",
                MaterialsUsed = "",
                CreatedDate = DateTime.UtcNow
            },
            new MaintenanceRecord
            {
                Id = Guid.NewGuid(),
                VehicleId = vehicleId,
                Headline = "Service 2",
                WorkDescription = "",
                MaterialsUsed = "",
                CreatedDate = DateTime.UtcNow.AddDays(-1)
            }
        };

        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(vehicleId))
            .ReturnsAsync(vehicle);

        _maintenanceRecordRepositoryMock
            .Setup(r => r.GetByVehicleIdAsync(vehicleId))
            .ReturnsAsync(records);

        // Act
        var results = (await _service.GetByVehicleIdAsync(vehicleId)).ToList();

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal("Service 1", results[0].Headline);
        Assert.Equal("Service 2", results[1].Headline);
    }

    [Fact]
    public async Task GetByVehicleIdAsync_VehicleNotFound_ThrowsException()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(vehicleId))
            .ReturnsAsync((Vehicle?)null);

        // Act & Assert
        await Assert.ThrowsAsync<VehicleNotFoundException>(() => 
            _service.GetByVehicleIdAsync(vehicleId));
    }

    [Fact]
    public async Task GetByIdAsync_RecordExists_ReturnsRecord()
    {
        // Arrange
        var recordId = Guid.NewGuid();
        var record = new MaintenanceRecord
        {
            Id = recordId,
            VehicleId = Guid.NewGuid(),
            Headline = "APK",
            WorkDescription = "Annual inspection",
            MaterialsUsed = "",
            CreatedDate = DateTime.UtcNow
        };

        _maintenanceRecordRepositoryMock
            .Setup(r => r.GetByIdAsync(recordId))
            .ReturnsAsync(record);

        // Act
        var result = await _service.GetByIdAsync(recordId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("APK", result.Headline);
    }

    [Fact]
    public async Task GetByIdAsync_RecordNotFound_ThrowsException()
    {
        // Arrange
        var recordId = Guid.NewGuid();
        _maintenanceRecordRepositoryMock
            .Setup(r => r.GetByIdAsync(recordId))
            .ReturnsAsync((MaintenanceRecord?)null);

        // Act & Assert
        await Assert.ThrowsAsync<MaintenanceRecordNotFoundException>(() => 
            _service.GetByIdAsync(recordId));
    }
}
