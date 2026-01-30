using GarageOnderhoud.Domain.Entities;

namespace GarageOnderhoud.Domain.Interfaces;

/// <summary>
/// Repository interface for managing user preferences.
/// </summary>
public interface IUserPreferenceRepository
{
    /// <summary>
    /// Gets a user preference by its key.
    /// </summary>
    /// <param name="key">The preference key to search for.</param>
    /// <returns>The user preference if found, otherwise null.</returns>
    Task<UserPreference?> GetByKeyAsync(string key);

    /// <summary>
    /// Inserts a new preference or updates an existing one.
    /// </summary>
    /// <param name="preference">The preference to upsert.</param>
    /// <returns>The upserted preference.</returns>
    Task<UserPreference> UpsertAsync(UserPreference preference);

    /// <summary>
    /// Soft-deletes a user preference by its key.
    /// </summary>
    /// <param name="key">The preference key to delete.</param>
    /// <returns>True if deleted successfully, false if not found.</returns>
    Task<bool> DeleteAsync(string key);
}
