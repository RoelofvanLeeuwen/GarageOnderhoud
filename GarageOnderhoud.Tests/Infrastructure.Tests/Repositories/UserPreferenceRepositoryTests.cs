using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageOnderhoud.Tests.Infrastructure.Tests.Repositories;

/// <summary>
/// Unit tests for UserPreferenceRepository using in-memory SQLite.
/// </summary>
public class UserPreferenceRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly IUserPreferenceRepository _repository;

    public UserPreferenceRepositoryTests()
    {
        // Create and open SQLite in-memory connection
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // Create DbContext with in-memory database
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.SeedDataEnabled = false; // Disable seed data for tests
        _context.Database.EnsureCreated();

        _repository = new UserPreferenceRepository(_context);
    }

    [Fact]
    public async Task GetByKeyAsync_PreferenceExists_ReturnsPreference()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "Grid" };
        await _context.UserPreferences.AddAsync(preference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByKeyAsync("ViewMode");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ViewMode", result.Key);
        Assert.Equal("Grid", result.Value);
    }

    [Fact]
    public async Task GetByKeyAsync_PreferenceNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByKeyAsync("NonExistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByKeyAsync_SoftDeletedPreference_ReturnsNull()
    {
        // Arrange
        var preference = new UserPreference 
        { 
            Key = "ViewMode", 
            Value = "Grid",
            DeletedDate = DateTime.UtcNow
        };
        await _context.UserPreferences.AddAsync(preference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByKeyAsync("ViewMode");

        // Assert
        Assert.Null(result); // Soft delete filter should exclude this
    }

    [Fact]
    public async Task GetByKeyAsync_NullKey_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _repository.GetByKeyAsync(null!));
    }

    [Fact]
    public async Task UpsertAsync_NewPreference_InsertsPreference()
    {
        // Arrange
        var preference = new UserPreference { Key = "ViewMode", Value = "Grid" };

        // Act
        var result = await _repository.UpsertAsync(preference);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ViewMode", result.Key);
        Assert.Equal("Grid", result.Value);
        Assert.NotEqual(Guid.Empty, result.Id);

        var saved = await _context.UserPreferences.FindAsync(result.Id);
        Assert.NotNull(saved);
        Assert.Equal("ViewMode", saved.Key);
    }

    [Fact]
    public async Task UpsertAsync_ExistingPreference_UpdatesPreference()
    {
        // Arrange
        var originalModifyDate = DateTime.UtcNow.AddSeconds(-1); // Ensure time difference
        var original = new UserPreference 
        { 
            Id = Guid.NewGuid(),
            Key = "ViewMode", 
            Value = "Grid",
            CreatedDate = DateTime.UtcNow.AddSeconds(-1),
            ModifyDate = originalModifyDate
        };
        await _context.UserPreferences.AddAsync(original);
        await _context.SaveChangesAsync();

        var update = new UserPreference { Key = "ViewMode", Value = "List" };

        // Act
        var result = await _repository.UpsertAsync(update);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(original.Id, result.Id); // Same ID as original
        Assert.Equal("List", result.Value); // Updated value
        Assert.Equal(original.CreatedDate, result.CreatedDate); // CreatedDate unchanged
        Assert.True(result.ModifyDate >= originalModifyDate); // ModifyDate updated or same
    }

    [Fact]
    public async Task UpsertAsync_NullPreference_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _repository.UpsertAsync(null!));
    }

    [Fact]
    public async Task DeleteAsync_PreferenceExists_SoftDeletesPreference()
    {
        // Arrange
        var preference = new UserPreference 
        { 
            Id = Guid.NewGuid(),
            Key = "ViewMode", 
            Value = "Grid",
            CreatedDate = DateTime.UtcNow,
            ModifyDate = DateTime.UtcNow
        };
        await _context.UserPreferences.AddAsync(preference);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.DeleteAsync("ViewMode");

        // Assert
        Assert.True(result);
        
        // Verify soft delete (query with filter disabled)
        var deleted = await _context.UserPreferences.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Key == "ViewMode");
        Assert.NotNull(deleted);
        Assert.NotNull(deleted.DeletedDate);
    }

    [Fact]
    public async Task DeleteAsync_PreferenceNotFound_ReturnsFalse()
    {
        // Act
        var result = await _repository.DeleteAsync("NonExistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_NullKey_ThrowsArgumentException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _repository.DeleteAsync(null!));
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _connection.Close();
        _connection.Dispose();
    }
}
