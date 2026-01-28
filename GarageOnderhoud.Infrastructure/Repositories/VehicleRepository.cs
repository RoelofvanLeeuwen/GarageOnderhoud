using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Vehicle entity operations.
/// </summary>
public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _context;

    public VehicleRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Searches for vehicles by license plate prefix.
    /// </summary>
    /// <param name="licensePlatePrefix">The license plate prefix to search for (case-insensitive).</param>
    /// <param name="maxResults">Maximum number of results to return (default: 10).</param>
    /// <returns>A collection of vehicles matching the search criteria, ordered by license plate.</returns>
    public async Task<IEnumerable<Vehicle>> SearchByLicensePlateAsync(string licensePlatePrefix, int maxResults = 10)
    {
        var normalizedPrefix = licensePlatePrefix.ToUpperInvariant();
        
        return await _context.Vehicles
            .Where(v => v.LicensePlate.StartsWith(normalizedPrefix))
            .OrderBy(v => v.LicensePlate)
            .Take(maxResults)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a vehicle by its identifier with owner and maintenance records included (ordered by date descending).
    /// </summary>
    /// <param name="id">The vehicle identifier.</param>
    /// <returns>The vehicle with related data if found, otherwise null.</returns>
    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.Owner)
            .Include(v => v.MaintenanceRecords)
            .FirstOrDefaultAsync(v => v.Id == id);

        // Order maintenance records in memory
        if (vehicle?.MaintenanceRecords != null)
        {
            vehicle.MaintenanceRecords = vehicle.MaintenanceRecords
                .OrderByDescending(m => m.CreatedDate)
                .ToList();
        }

        return vehicle;
    }

    /// <summary>
    /// Checks if a vehicle with the specified license plate exists.
    /// </summary>
    /// <param name="licensePlate">The license plate to check (case-insensitive, normalized to uppercase).</param>
    /// <returns>True if the vehicle exists, otherwise false.</returns>
    public async Task<bool> ExistsByLicensePlateAsync(string licensePlate)
    {
        var normalizedPlate = licensePlate.ToUpperInvariant();
        return await _context.Vehicles.AnyAsync(v => v.LicensePlate == normalizedPlate);
    }

    /// <summary>
    /// Creates a new vehicle.
    /// </summary>
    /// <param name="vehicle">The vehicle to create.</param>
    /// <returns>The created vehicle.</returns>
    public async Task<Vehicle> CreateAsync(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }
}
