using GarageOnderhoud.Application.DTOs;

namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service interface for vehicle-related operations.
/// </summary>
public interface IVehicleService
{
    /// <summary>
    /// Searches for vehicles by license plate prefix.
    /// </summary>
    /// <param name="licensePlatePrefix">The license plate prefix to search for.</param>
    /// <returns>A collection of matching vehicle search results.</returns>
    Task<IEnumerable<VehicleSearchResultDto>> SearchByLicensePlateAsync(string licensePlatePrefix);

    /// <summary>
    /// Gets vehicle details including owner and maintenance history.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>The vehicle details.</returns>
    /// <exception cref="Exceptions.VehicleNotFoundException">Thrown when the vehicle is not found.</exception>
    Task<VehicleDetailsDto> GetVehicleDetailsAsync(Guid vehicleId);

    /// <summary>
    /// Checks if a vehicle with the specified license plate exists.
    /// </summary>
    /// <param name="licensePlate">The license plate to check.</param>
    /// <returns>True if the vehicle exists, otherwise false.</returns>
    Task<bool> ExistsByLicensePlateAsync(string licensePlate);

    /// <summary>
    /// Creates a new vehicle with owner information.
    /// </summary>
    /// <param name="createDto">The vehicle creation data.</param>
    /// <returns>The created vehicle details.</returns>
    /// <exception cref="Exceptions.DuplicateLicensePlateException">Thrown when a vehicle with the same license plate already exists.</exception>
    Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto createDto);
}
