using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for Vehicle entity operations.
/// </summary>
public interface IVehicleRepository
{
    /// <summary>
    /// Searches for vehicles by license plate prefix.
    /// </summary>
    /// <param name="licensePlatePrefix">The license plate prefix to search for (case-insensitive).</param>
    /// <param name="maxResults">Maximum number of results to return (default: 10).</param>
    /// <returns>A collection of vehicles matching the search criteria.</returns>
    Task<IEnumerable<Vehicle>> SearchByLicensePlateAsync(string licensePlatePrefix, int maxResults = 10);

    /// <summary>
    /// Gets a vehicle by its identifier with owner and maintenance records included.
    /// </summary>
    /// <param name="id">The vehicle identifier.</param>
    /// <returns>The vehicle with related data if found, otherwise null.</returns>
    Task<Vehicle?> GetByIdAsync(Guid id);

    /// <summary>
    /// Checks if a vehicle with the specified license plate exists.
    /// </summary>
    /// <param name="licensePlate">The license plate to check (case-insensitive).</param>
    /// <returns>True if the vehicle exists, otherwise false.</returns>
    Task<bool> ExistsByLicensePlateAsync(string licensePlate);

    /// <summary>
    /// Creates a new vehicle.
    /// </summary>
    /// <param name="vehicle">The vehicle to create.</param>
    /// <returns>The created vehicle.</returns>
    Task<Vehicle> CreateAsync(Vehicle vehicle);
}
