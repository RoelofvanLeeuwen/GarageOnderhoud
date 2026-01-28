using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Owner entity operations.
/// </summary>
public class OwnerRepository : IOwnerRepository
{
    private readonly AppDbContext _context;

    public OwnerRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new owner.
    /// </summary>
    public async Task<Owner> CreateAsync(Owner owner)
    {
        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();
        return owner;
    }

    /// <summary>
    /// Gets an owner by its identifier.
    /// </summary>
    public async Task<Owner?> GetByIdAsync(Guid id)
    {
        return await _context.Owners.FindAsync(id);
    }

    /// <summary>
    /// Finds an existing owner by name, city, and phone number.
    /// </summary>
    public async Task<Owner?> FindByDetailsAsync(string name, string city, string phoneNumber)
    {
        return await _context.Owners
            .FirstOrDefaultAsync(o => 
                o.Name == name && 
                o.City == city && 
                o.PhoneNumber == phoneNumber);
    }
}
