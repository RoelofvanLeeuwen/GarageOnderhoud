using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for MaintenanceRecord entity operations.
/// </summary>
public interface IMaintenanceRecordRepository
{
    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    /// <param name="maintenanceRecord">The maintenance record to create.</param>
    /// <returns>The created maintenance record.</returns>
    Task<MaintenanceRecord> CreateAsync(MaintenanceRecord maintenanceRecord);

    /// <summary>
    /// Gets all maintenance records for a specific vehicle.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>A collection of maintenance records ordered by creation date descending.</returns>
    Task<IEnumerable<MaintenanceRecord>> GetByVehicleIdAsync(Guid vehicleId);

    /// <summary>
    /// Gets a maintenance record by its identifier.
    /// </summary>
    /// <param name="id">The maintenance record identifier.</param>
    /// <returns>The maintenance record if found, otherwise null.</returns>
    Task<MaintenanceRecord?> GetByIdAsync(Guid id);
}
