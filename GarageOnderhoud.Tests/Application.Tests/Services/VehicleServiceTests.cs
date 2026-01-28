using GarageOnderhoud.Application.DTOs;
using GarageOnderhoud.Application.Exceptions;
using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Application.Services;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using Moq;
using Xunit;

namespace GarageOnderhoud.Tests.Application.Tests.Services;

public class VehicleServiceTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly Mock<IOwnerRepository> _ownerRepositoryMock;
    private readonly Mock<IDutchLicensePlateFormatter> _formatterMock;
    private readonly VehicleService _service;

    public VehicleServiceTests()
    {
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _ownerRepositoryMock = new Mock<IOwnerRepository>();
        _formatterMock = new Mock<IDutchLicensePlateFormatter>();
        
        // Setup default formatter behavior
        SetupDefaultFormatterBehavior();
        
        _service = new VehicleService(
            _vehicleRepositoryMock.Object, 
            _ownerRepositoryMock.Object,
            _formatterMock.Object);
    }

    private void SetupDefaultFormatterBehavior()
    {
        // Default formatting behavior
        _formatterMock.Setup(f => f.FormatForDisplay(It.IsAny<string>()))
            .Returns<string>(input => {
                // Simple mock formatting: just return with dashes if 6-7 chars
                if (input.Length == 6)
                    return $"{input.Substring(0, 2)}-{input.Substring(2, 2)}-{input.Substring(4, 2)}";
                if (input.Length == 7) // Legacy test format
                    return $"{input.Substring(0, 2)}-{input.Substring(2, 3)}-{input.Substring(5, 2)}";
                return input;
            });
        
        // Default validation - permissive for testing (accept any mix of letters/digits)
        // Using Callback for out parameter
        _formatterMock.Setup(f => f.TryValidate(It.IsAny<string>(), out It.Ref<string?>.IsAny))
            .Callback(new TryValidateCallback((string input, out string? error) =>
            {
                error = null;
                // Simple validation - must have mix of letters and digits
                var hasLetter = input.Any(char.IsLetter);
                var hasDigit = input.Any(char.IsDigit);
            }))
            .Returns((string input, string? error) =>
            {
                // Simple validation - must have mix of letters and digits
                var hasLetter = input.Any(char.IsLetter);
                var hasDigit = input.Any(char.IsDigit);
                return hasLetter && hasDigit;
            });
        
        // Default normalization
        _formatterMock.Setup(f => f.NormalizeInput(It.IsAny<string>()))
            .Returns<string>(input => input.Replace("-", "").Replace(" ", "").ToUpperInvariant());
    }
    
    // Delegate for TryValidate callback
    private delegate void TryValidateCallback(string input, out string? error);

    [Fact]
    public async Task SearchByLicensePlateAsync_ValidPrefix_ReturnsResults()
    {
        // Arrange
        var vehicles = new List<Vehicle>
        {
            new Vehicle { Id = Guid.NewGuid(), LicensePlate = "AB1234", Make = "Toyota", Model = "Corolla", Year = 2020 },
            new Vehicle { Id = Guid.NewGuid(), LicensePlate = "AB5678", Make = "Honda", Model = "Civic", Year = 2021 }
        };

        _vehicleRepositoryMock
            .Setup(r => r.SearchByLicensePlateAsync("AB", 10))
            .ReturnsAsync(vehicles);

        // Act
        var results = (await _service.SearchByLicensePlateAsync("ab")).ToList();

        // Assert
        Assert.Equal(2, results.Count);
        Assert.Equal("AB-12-34", results[0].LicensePlate); // Formatted display
        Assert.Equal("AB-56-78", results[1].LicensePlate); // Formatted display
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_NormalizesToUpperCase()
    {
        // Arrange
        _vehicleRepositoryMock
            .Setup(r => r.SearchByLicensePlateAsync("AB", 10))
            .ReturnsAsync(new List<Vehicle>());

        // Act
        await _service.SearchByLicensePlateAsync("ab");

        // Assert
        _vehicleRepositoryMock.Verify(r => r.SearchByLicensePlateAsync("AB", 10), Times.Once);
    }

    [Fact]
    public async Task SearchByLicensePlateAsync_EmptyInput_ReturnsEmpty()
    {
        // Act
        var results = await _service.SearchByLicensePlateAsync("");

        // Assert
        Assert.Empty(results);
        _vehicleRepositoryMock.Verify(r => r.SearchByLicensePlateAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetVehicleDetailsAsync_VehicleExists_ReturnsDetails()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var vehicle = new Vehicle
        {
            Id = vehicleId,
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerId = ownerId,
            Owner = new Owner
            {
                Id = ownerId,
                Name = "Jan Jansen",
                City = "Amsterdam",
                PhoneNumber = "+31612345678"
            },
            MaintenanceRecords = new List<MaintenanceRecord>
            {
                new MaintenanceRecord
                {
                    Id = Guid.NewGuid(),
                    VehicleId = vehicleId,
                    Headline = "APK",
                    WorkDescription = "Test",
                    MaterialsUsed = "",
                    CreatedDate = DateTime.UtcNow
                }
            }
        };

        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(vehicleId))
            .ReturnsAsync(vehicle);

        // Act
        var result = await _service.GetVehicleDetailsAsync(vehicleId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("AB-123-CD", result.LicensePlate); // Historical pattern XX-999-XX gets formatted with dashes
        Assert.NotNull(result.Owner);
        Assert.Equal("Jan Jansen", result.Owner.Name);
        Assert.Single(result.MaintenanceHistory);
    }

    [Fact]
    public async Task GetVehicleDetailsAsync_VehicleNotFound_ThrowsException()
    {
        // Arrange
        var vehicleId = Guid.NewGuid();
        _vehicleRepositoryMock
            .Setup(r => r.GetByIdAsync(vehicleId))
            .ReturnsAsync((Vehicle?)null);

        // Act & Assert
        await Assert.ThrowsAsync<VehicleNotFoundException>(() => 
            _service.GetVehicleDetailsAsync(vehicleId));
    }

    [Fact]
    public async Task ExistsByLicensePlateAsync_VehicleExists_ReturnsTrue()
    {
        // Arrange
        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync("AB123CD"))
            .ReturnsAsync(true);

        // Act
        var result = await _service.ExistsByLicensePlateAsync("AB123CD");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByLicensePlateAsync_EmptyInput_ReturnsFalse()
    {
        // Act
        var result = await _service.ExistsByLicensePlateAsync("");

        // Assert
        Assert.False(result);
        _vehicleRepositoryMock.Verify(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateVehicleAsync_ValidData_CreatesVehicleAndOwner()
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = "12-AB-34",  // Valid Dutch plate: 6 chars
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Setup formatter mocks
        _formatterMock.Setup(f => f.TryValidate(It.IsAny<string>(), out It.Ref<string?>.IsAny))
            .Returns((string input, out string? error) =>
            {
                error = null;
                // Simple validation - accept if contains letters and digits
                return input.Length >= 6 && input.Any(char.IsLetter) && input.Any(char.IsDigit);
            });
        
        _formatterMock.Setup(f => f.NormalizeInput(It.IsAny<string>()))
            .Returns<string>(input => input.Replace("-", "").Replace(" ", "").ToUpperInvariant());

        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        var createdOwnerId = Guid.NewGuid();
        var createdVehicleId = Guid.NewGuid();

        // Owner doesn't exist yet
        _ownerRepositoryMock
            .Setup(r => r.FindByDetailsAsync("Jan Jansen", "Amsterdam", "+31612345678"))
            .ReturnsAsync((Owner?)null);

        // Owner creation
        _ownerRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Owner>()))
            .ReturnsAsync((Owner o) => 
            {
                o.Id = createdOwnerId;
                return o;
            });

        // Vehicle creation
        _vehicleRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Vehicle>()))
            .ReturnsAsync((Vehicle v) => 
            {
                v.Id = createdVehicleId;
                return v;
            });

        // Act
        var result = await _service.CreateVehicleAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("12-AB-34", result.LicensePlate); // Display format
        Assert.Equal("Toyota", result.Make);
        Assert.NotNull(result.Owner);
        Assert.Equal("Jan Jansen", result.Owner.Name);
        
        // Verify that owner was created first, then vehicle with OwnerId
        _ownerRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Owner>()), Times.Once);
        _vehicleRepositoryMock.Verify(r => r.CreateAsync(It.Is<Vehicle>(v => v.OwnerId == createdOwnerId)), Times.Once);
    }

    [Fact]
    public async Task CreateVehicleAsync_ExistingOwner_ReusesOwner()
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = "XY789ZZ",
            Make = "Honda",
            Model = "Civic",
            Year = 2021,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        var existingOwnerId = Guid.NewGuid();
        var existingOwner = new Owner
        {
            Id = existingOwnerId,
            Name = "Jan Jansen",
            City = "Amsterdam",
            PhoneNumber = "+31612345678"
        };

        var createdVehicleId = Guid.NewGuid();
        
        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        // Owner already exists
        _ownerRepositoryMock
            .Setup(r => r.FindByDetailsAsync("Jan Jansen", "Amsterdam", "+31612345678"))
            .ReturnsAsync(existingOwner);

        // Vehicle creation
        _vehicleRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Vehicle>()))
            .ReturnsAsync((Vehicle v) => 
            {
                v.Id = createdVehicleId;
                return v;
            });

        // Act
        var result = await _service.CreateVehicleAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("XY-789-ZZ", result.LicensePlate); // Historical pattern XX-999-XX gets formatted with dashes
        Assert.NotNull(result.Owner);
        Assert.Equal("Jan Jansen", result.Owner.Name);
        Assert.Equal(existingOwnerId, result.Owner.Id);
        
        // Verify that owner was NOT created (reused existing)
        _ownerRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Owner>()), Times.Never);
        _vehicleRepositoryMock.Verify(r => r.CreateAsync(It.Is<Vehicle>(v => v.OwnerId == existingOwnerId)), Times.Once);
    }

    [Fact]
    public async Task CreateVehicleAsync_DuplicateLicensePlate_ThrowsException()
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync("AB123CD"))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<DuplicateLicensePlateException>(() => 
            _service.CreateVehicleAsync(createDto));
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(2100)]
    public async Task CreateVehicleAsync_InvalidYear_ThrowsException(int year)
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = "AB123CD",
            Make = "Toyota",
            Model = "Corolla",
            Year = year,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateVehicleAsync(createDto));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task CreateVehicleAsync_EmptyLicensePlate_ThrowsException(string? licensePlate)
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = licensePlate!,
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateVehicleAsync(createDto));
    }

    [Fact]
    public async Task CreateVehicleAsync_LicensePlateNormalization_RemovesDashesAndUppercases()
    {
        // Arrange
        var createDto = new VehicleCreateDto
        {
            LicensePlate = "12-ab-34",  // Valid Dutch plate: 6 chars
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        Vehicle? capturedVehicle = null;
        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        // Simulate database behavior: repository returns vehicle with database-generated ID
        _vehicleRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Vehicle>()))
            .Callback<Vehicle>(v => capturedVehicle = v)
            .ReturnsAsync((Vehicle v) => 
            {
                v.Id = Guid.NewGuid();
                return v;
            });

        _ownerRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Owner>()))
            .ReturnsAsync((Owner o) => o);

        // Act
        await _service.CreateVehicleAsync(createDto);

        // Assert
        Assert.NotNull(capturedVehicle);
        Assert.Equal("12AB34", capturedVehicle!.LicensePlate);  // Normalized storage
    }

    [Fact]
    public async Task CreateVehicleAsync_WithInvalidE164PhoneNumber_ThrowsArgumentException()
    {
        // Arrange
        var invalidPhoneNumbers = new[]
        {
            "0612345678",           // Missing country code
            "+316123456789012345",  // Too many digits (>15 total)
            "+0612345678",          // Country code starts with 0
            "31612345678",          // Missing +
            "+31-6-12345678",       // Contains dashes
            "+31 6 12345678",       // Contains spaces
            "invalid",              // Not a number
            ""                      // Empty (caught by required validation first)
        };

        foreach (var invalidPhone in invalidPhoneNumbers.Where(p => !string.IsNullOrWhiteSpace(p)))
        {
            var createDto = new VehicleCreateDto
            {
                LicensePlate = "12-AB-34",  // Valid Dutch plate: 6 chars
                Make = "Toyota",
                Model = "Corolla",
                Year = 2020,
                OwnerName = "Jan Jansen",
                OwnerCity = "Amsterdam",
                OwnerPhoneNumber = invalidPhone
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.CreateVehicleAsync(createDto));
            
            Assert.Contains("E.164 format", exception.Message);
        }
    }

    [Fact]
    public async Task CreateVehicleAsync_WithValidE164PhoneNumbers_Succeeds()
    {
        // Arrange - various valid E.164 formats
        var validPhoneNumbers = new[]
        {
            "+31612345678",         // Netherlands (11 digits)
            "+12025551234",         // USA (11 digits)
            "+861012345678",        // China (12 digits)
            "+441234567890",        // UK (13 digits)
            "+4915512345678"        // Germany (14 digits)
        };

        _vehicleRepositoryMock
            .Setup(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        _vehicleRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Vehicle>()))
            .ReturnsAsync((Vehicle v) =>
            {
                v.Id = Guid.NewGuid();
                return v;
            });

        _ownerRepositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Owner>()))
            .ReturnsAsync((Owner o) =>
            {
                o.Id = Guid.NewGuid();
                return o;
            });

        foreach (var validPhone in validPhoneNumbers)
        {
            var createDto = new VehicleCreateDto
            {
                LicensePlate = "12-AB-34",  // Valid Dutch plate: 6 chars
                Make = "Toyota",
                Model = "Corolla",
                Year = 2020,
                OwnerName = "Jan Jansen",
                OwnerCity = "Amsterdam",
                OwnerPhoneNumber = validPhone
            };

            // Act
            var result = await _service.CreateVehicleAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(validPhone, result.Owner!.PhoneNumber);
        }
    }

    #region Phase 4: User Story 2 - Flexible Input Tests (T027, T028)

    [Theory]
    [InlineData("12-AB-34")]   // With dashes
    [InlineData("12AB34")]     // Without dashes
    [InlineData("ab-12-cd")]   // Lowercase with dashes
    [InlineData("AB12CD")]     // Uppercase without dashes
    [InlineData("12 AB 34")]   // With spaces
    public async Task CreateVehicleAsync_FlexibleInputFormats_AcceptsAllFormats(string licensePlate)
    {
        // Arrange
        _formatterMock.Setup(f => f.TryValidate(It.IsAny<string>(), out It.Ref<string?>.IsAny))
            .Returns(true);
        _formatterMock.Setup(f => f.NormalizeInput(It.IsAny<string>()))
            .Returns((string input) => input.Replace("-", "").Replace(" ", "").ToUpperInvariant());
        
        _vehicleRepositoryMock.Setup(r => r.ExistsByLicensePlateAsync(It.IsAny<string>()))
            .ReturnsAsync(false);
        _vehicleRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Vehicle>()))
            .ReturnsAsync((Vehicle v) => { v.Id = Guid.NewGuid(); return v; });
        _ownerRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Owner>()))
            .ReturnsAsync((Owner o) => { o.Id = Guid.NewGuid(); return o; });

        var createDto = new VehicleCreateDto
        {
            LicensePlate = licensePlate,
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Act
        var result = await _service.CreateVehicleAsync(createDto);

        // Assert
        Assert.NotNull(result);
        _formatterMock.Verify(f => f.TryValidate(licensePlate, out It.Ref<string?>.IsAny), Times.Once);
        _formatterMock.Verify(f => f.NormalizeInput(licensePlate), Times.Once);
    }

    [Theory]
    [InlineData("123456", "all digits")]           // All digits
    [InlineData("ABCDEF", "all letters")]          // All letters
    [InlineData("12@AB34", "special characters")]  // Special characters
    [InlineData("12AB3", "too short")]             // Too short
    public async Task CreateVehicleAsync_InvalidFormats_ShowsClearValidationError(string licensePlate, string reason)
    {
        // Arrange
        string expectedError = reason switch
        {
            "all digits" => "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)",
            "all letters" => "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)",
            "special characters" => "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed",
            "too short" => "License plate must be exactly 6 characters (after removing spaces and dashes)",
            _ => "Unknown error"
        };

        _formatterMock.Setup(f => f.TryValidate(It.IsAny<string>(), out It.Ref<string?>.IsAny))
            .Returns((string input, out string? error) =>
            {
                error = expectedError;
                return false;
            });

        var createDto = new VehicleCreateDto
        {
            LicensePlate = licensePlate,
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateVehicleAsync(createDto));
        
        Assert.Contains(expectedError, exception.Message);
    }

    [Fact]
    public async Task CreateVehicleAsync_InvalidLicensePlate_ProvidesPatternGuidance()
    {
        // Arrange
        string validationError = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)";
        
        _formatterMock.Setup(f => f.TryValidate("INVALID", out It.Ref<string?>.IsAny))
            .Returns((string input, out string? error) =>
            {
                error = validationError;
                return false;
            });

        var createDto = new VehicleCreateDto
        {
            LicensePlate = "INVALID",
            Make = "Toyota",
            Model = "Corolla",
            Year = 2020,
            OwnerName = "Jan Jansen",
            OwnerCity = "Amsterdam",
            OwnerPhoneNumber = "+31612345678"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateVehicleAsync(createDto));
        
        // Verify error message provides helpful pattern guidance
        Assert.Contains("XX-99-99", exception.Message);
        Assert.Contains("X=letter", exception.Message);
        Assert.Contains("9=digit", exception.Message);
    }

    #endregion
}
