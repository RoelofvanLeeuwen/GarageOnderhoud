using GarageOnderhoud.Application.DTOs;

namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service interface for maintenance record operations.
/// </summary>
public interface IMaintenanceRecordService
{
    /// <summary>
    /// Creates a new maintenance record.
    /// </summary>
    /// <param name="createDto">The maintenance record data.</param>
    /// <returns>The created maintenance record.</returns>
    Task<MaintenanceRecordDto> CreateAsync(MaintenanceRecordCreateDto createDto);

    /// <summary>
    /// Gets all maintenance records for a specific vehicle.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>A collection of maintenance records ordered by date descending.</returns>
    Task<IEnumerable<MaintenanceRecordSummaryDto>> GetByVehicleIdAsync(Guid vehicleId);

    /// <summary>
    /// Gets a maintenance record by its identifier.
    /// </summary>
    /// <param name="id">The maintenance record identifier.</param>
    /// <returns>The maintenance record details.</returns>
    Task<MaintenanceRecordDto> GetByIdAsync(Guid id);
}
