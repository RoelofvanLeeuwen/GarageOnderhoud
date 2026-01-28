using GarageOnderhoud.Application.DTOs;
using GarageOnderhoud.Application.Exceptions;
using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;

namespace GarageOnderhoud.Application.Services;

/// <summary>
/// Service implementation for maintenance record operations.
/// </summary>
public class MaintenanceRecordService : IMaintenanceRecordService
{
    private readonly IMaintenanceRecordRepository _maintenanceRecordRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public MaintenanceRecordService(
        IMaintenanceRecordRepository maintenanceRecordRepository,
        IVehicleRepository vehicleRepository)
    {
        _maintenanceRecordRepository = maintenanceRecordRepository;
        _vehicleRepository = vehicleRepository;
    }

    /// <summary>
    /// Creates a new maintenance record after validating that the vehicle exists.
    /// </summary>
    /// <param name="createDto">The maintenance record data.</param>
    /// <returns>The created maintenance record.</returns>
    /// <exception cref="VehicleNotFoundException">Thrown when the vehicle is not found.</exception>
    public async Task<MaintenanceRecordDto> CreateAsync(MaintenanceRecordCreateDto createDto)
    {
        // Validate vehicle exists
        var vehicle = await _vehicleRepository.GetByIdAsync(createDto.VehicleId);
        if (vehicle == null)
        {
            throw new VehicleNotFoundException(createDto.VehicleId);
        }

        var maintenanceRecord = new MaintenanceRecord
        {
            VehicleId = createDto.VehicleId,
            Headline = createDto.Headline,
            WorkDescription = createDto.WorkDescription,
            MaterialsUsed = createDto.MaterialsUsed
        };

        var created = await _maintenanceRecordRepository.CreateAsync(maintenanceRecord);

        return new MaintenanceRecordDto
        {
            Id = created.Id,
            VehicleId = created.VehicleId,
            Headline = created.Headline,
            WorkDescription = created.WorkDescription,
            MaterialsUsed = created.MaterialsUsed,
            PerformedDate = created.CreatedDate
        };
    }

    /// <summary>
    /// Gets all maintenance records for a specific vehicle, ordered by date descending.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>A collection of maintenance record summaries.</returns>
    /// <exception cref="VehicleNotFoundException">Thrown when the vehicle is not found.</exception>
    public async Task<IEnumerable<MaintenanceRecordSummaryDto>> GetByVehicleIdAsync(Guid vehicleId)
    {
        // Validate vehicle exists
        var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
        if (vehicle == null)
        {
            throw new VehicleNotFoundException(vehicleId);
        }

        var records = await _maintenanceRecordRepository.GetByVehicleIdAsync(vehicleId);

        return records.Select(r => new MaintenanceRecordSummaryDto
        {
            Id = r.Id,
            Headline = r.Headline,
            PerformedDate = r.CreatedDate
        });
    }

    /// <summary>
    /// Gets a maintenance record by its identifier.
    /// </summary>
    /// <param name="id">The maintenance record identifier.</param>
    /// <returns>The maintenance record details.</returns>
    /// <exception cref="MaintenanceRecordNotFoundException">Thrown when the record is not found.</exception>
    public async Task<MaintenanceRecordDto> GetByIdAsync(Guid id)
    {
        var record = await _maintenanceRecordRepository.GetByIdAsync(id);
        
        if (record == null)
        {
            throw new MaintenanceRecordNotFoundException(id);
        }

        return new MaintenanceRecordDto
        {
            Id = record.Id,
            VehicleId = record.VehicleId,
            Headline = record.Headline,
            WorkDescription = record.WorkDescription,
            MaterialsUsed = record.MaterialsUsed,
            PerformedDate = record.CreatedDate
        };
    }
}
