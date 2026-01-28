using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for Owner entity operations.
/// </summary>
public interface IOwnerRepository
{
    /// <summary>
    /// Creates a new owner.
    /// </summary>
    /// <param name="owner">The owner to create.</param>
    /// <returns>The created owner.</returns>
    Task<Owner> CreateAsync(Owner owner);

    /// <summary>
    /// Gets an owner by its identifier.
    /// </summary>
    /// <param name="id">The owner identifier.</param>
    /// <returns>The owner if found, otherwise null.</returns>
    Task<Owner?> GetByIdAsync(Guid id);

    /// <summary>
    /// Finds an existing owner by name, city, and phone number.
    /// </summary>
    /// <param name="name">The owner's name.</param>
    /// <param name="city">The owner's city.</param>
    /// <param name="phoneNumber">The owner's phone number.</param>
    /// <returns>The owner if found, otherwise null.</returns>
    Task<Owner?> FindByDetailsAsync(string name, string city, string phoneNumber);
}
