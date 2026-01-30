using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Application.Services;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Enums;
using GarageOnderhoud.Domain.Interfaces;
using Moq;
using Xunit;

namespace GarageOnderhoud.Tests.Application.Tests.Services;

/// <summary>
/// Unit tests for UserPreferenceService.
/// </summary>
public class UserPreferenceServiceTests
{
    private readonly Mock<IUserPreferenceRepository> _mockRepository;
    private readonly IUserPreferenceService _service;

    public UserPreferenceServiceTests()
    {
        _mockRepository = new Mock<IUserPreferenceRepository>();
        _service = new UserPreferenceService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetPreferenceAsync_ValidKey_ReturnsValue()
    {
        // Arrange
        var key = "ViewMode";
        var expectedValue = "Grid";
        var preference = new UserPreference { Key = key, Value = expectedValue };
        _mockRepository.Setup(r => r.GetByKeyAsync(key)).ReturnsAsync(preference);

        // Act
        var result = await _service.GetPreferenceAsync(key);

        // Assert
        Assert.Equal(expectedValue, result);
        _mockRepository.Verify(r => r.GetByKeyAsync(key), Times.Once);
    }

    [Fact]
    public async Task GetPreferenceAsync_KeyNotFound_ReturnsNull()
    {
        // Arrange
        var key = "ViewMode";
        _mockRepository.Setup(r => r.GetByKeyAsync(key)).ReturnsAsync((UserPreference?)null);

        // Act
        var result = await _service.GetPreferenceAsync(key);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetPreferenceAsync_InvalidKey_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetPreferenceAsync("InvalidKey"));
    }

    [Fact]
    public async Task GetPreferenceAsync_NullKey_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetPreferenceAsync(null!));
    }

    [Fact]
    public async Task SetPreferenceAsync_ValidKeyAndValue_CallsRepository()
    {
        // Arrange
        var key = "ViewMode";
        var value = "Grid";
        var preference = new UserPreference { Key = key, Value = value };
        _mockRepository.Setup(r => r.UpsertAsync(It.IsAny<UserPreference>())).ReturnsAsync(preference);

        // Act
        await _service.SetPreferenceAsync(key, value);

        // Assert
        _mockRepository.Verify(r => r.UpsertAsync(It.Is<UserPreference>(p => p.Key == key && p.Value == value)), Times.Once);
    }

    [Fact]
    public async Task SetPreferenceAsync_InvalidKey_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SetPreferenceAsync("InvalidKey", "Value"));
    }

    [Fact]
    public async Task SetPreferenceAsync_InvalidViewModeValue_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SetPreferenceAsync("ViewMode", "InvalidValue"));
    }

    [Fact]
    public async Task SetPreferenceAsync_InvalidSidebarStateValue_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SetPreferenceAsync("SidebarState", "InvalidValue"));
    }

    [Fact]
    public async Task GetViewModeAsync_PreferenceExists_ReturnsViewMode()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "List" };
        _mockRepository.Setup(r => r.GetByKeyAsync("ViewMode")).ReturnsAsync(preference);

        // Act
        var result = await _service.GetViewModeAsync();

        // Assert
        Assert.Equal(ViewMode.List, result);
    }

    [Fact]
    public async Task GetViewModeAsync_PreferenceNotFound_ReturnsDefaultGrid()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByKeyAsync("ViewMode")).ReturnsAsync((UserPreference?)null);

        // Act
        var result = await _service.GetViewModeAsync();

        // Assert
        Assert.Equal(ViewMode.Grid, result);
    }

    [Fact]
    public async Task GetViewModeAsync_InvalidValue_ReturnsDefaultGrid()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "InvalidValue" };
        _mockRepository.Setup(r => r.GetByKeyAsync("ViewMode")).ReturnsAsync(preference);

        // Act
        var result = await _service.GetViewModeAsync();

        // Assert
        Assert.Equal(ViewMode.Grid, result);
    }

    [Fact]
    public async Task SetViewModeAsync_Grid_SetsPreference()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "Grid" };
        _mockRepository.Setup(r => r.UpsertAsync(It.IsAny<UserPreference>())).ReturnsAsync(preference);

        // Act
        await _service.SetViewModeAsync(ViewMode.Grid);

        // Assert
        _mockRepository.Verify(r => r.UpsertAsync(It.Is<UserPreference>(p => p.Key == "ViewMode" && p.Value == "Grid")), Times.Once);
    }

    [Fact]
    public async Task SetViewModeAsync_List_SetsPreference()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "List" };
        _mockRepository.Setup(r => r.UpsertAsync(It.IsAny<UserPreference>())).ReturnsAsync(preference);

        // Act
        await _service.SetViewModeAsync(ViewMode.List);

        // Assert
        _mockRepository.Verify(r => r.UpsertAsync(It.Is<UserPreference>(p => p.Key == "ViewMode" && p.Value == "List")), Times.Once);
    }
}
