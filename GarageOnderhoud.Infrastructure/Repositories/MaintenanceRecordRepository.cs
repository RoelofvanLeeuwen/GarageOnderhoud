using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for MaintenanceRecord entity operations.
/// </summary>
public class MaintenanceRecordRepository : IMaintenanceRecordRepository
{
    private readonly AppDbContext _context;

    public MaintenanceRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    public async Task<MaintenanceRecord> CreateAsync(MaintenanceRecord maintenanceRecord)
    {
        _context.MaintenanceRecords.Add(maintenanceRecord);
        await _context.SaveChangesAsync();
        return maintenanceRecord;
    }

    /// <summary>
    /// Gets all maintenance records for a specific vehicle, ordered by creation date descending.
    /// </summary>
    public async Task<IEnumerable<MaintenanceRecord>> GetByVehicleIdAsync(Guid vehicleId)
    {
        return await _context.MaintenanceRecords
            .Where(m => m.VehicleId == vehicleId)
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// Gets a maintenance record by its identifier.
    /// </summary>
    public async Task<MaintenanceRecord?> GetByIdAsync(Guid id)
    {
        return await _context.MaintenanceRecords.FindAsync(id);
    }
}
