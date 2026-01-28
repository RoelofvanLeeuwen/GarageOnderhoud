using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Infrastructure.Data;
using GarageOnderhoud.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GarageOnderhoud.Tests.Infrastructure.Tests.Repositories;

public class OwnerRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly OwnerRepository _repository;

    public OwnerRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new AppDbContext(options) { SeedDataEnabled = false };
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new OwnerRepository(_context);
    }

    [Fact]
    public async Task CreateAsync_ValidOwner_ReturnsCreatedOwner()
    {
        // Arrange
        var owner = new Owner
        {
            Name = "Jan Jansen",
            City = "Amsterdam",
            PhoneNumber = "+31612345678"
        };

        // Act
        var result = await _repository.CreateAsync(owner);

        // Assert
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Jan Jansen", result.Name);
        Assert.Equal("Amsterdam", result.City);
        Assert.Equal("+31612345678", result.PhoneNumber);
        
        var savedOwner = await _context.Owners.FindAsync(result.Id);
        Assert.NotNull(savedOwner);
    }

    [Fact]
    public async Task GetByIdAsync_OwnerExists_ReturnsOwner()
    {
        // Arrange
        var owner = new Owner
        {
            Name = "Piet Pietersen",
            City = "Rotterdam",
            PhoneNumber = "+31623456789"
        };
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(owner.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Piet Pietersen", result!.Name);
        Assert.Equal("Rotterdam", result.City);
        Assert.Equal("+31623456789", result.PhoneNumber);
    }

    [Fact]
    public async Task GetByIdAsync_OwnerNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task FindByDetailsAsync_OwnerExists_ReturnsOwner()
    {
        // Arrange
        var owner = new Owner
        {
            Name = "Klaas Klaassen",
            City = "Utrecht",
            PhoneNumber = "+31634567890"
        };
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.FindByDetailsAsync("Klaas Klaassen", "Utrecht", "+31634567890");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(owner.Id, result!.Id);
        Assert.Equal("Klaas Klaassen", result.Name);
    }

    [Fact]
    public async Task FindByDetailsAsync_OwnerNotFound_ReturnsNull()
    {
        // Act
        var result = await _repository.FindByDetailsAsync("NonExistent", "City", "+31600000000");

        // Assert
        Assert.Null(result);
    }

    public void Dispose()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }
}
