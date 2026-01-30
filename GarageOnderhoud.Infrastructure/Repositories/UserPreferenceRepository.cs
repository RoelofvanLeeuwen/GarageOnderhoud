using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using GarageOnderhoud.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GarageOnderhoud.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for managing user preferences.
/// </summary>
public class UserPreferenceRepository : IUserPreferenceRepository
{
    private readonly AppDbContext _context;

    public UserPreferenceRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Gets a user preference by its key.
    /// </summary>
    /// <param name="key">The preference key to search for.</param>
    /// <returns>The user preference if found, otherwise null.</returns>
    public async Task<UserPreference?> GetByKeyAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        return await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.Key == key);
    }

    /// <summary>
    /// Inserts a new preference or updates an existing one.
    /// </summary>
    /// <param name="preference">The preference to upsert.</param>
    /// <returns>The upserted preference.</returns>
    public async Task<UserPreference> UpsertAsync(UserPreference preference)
    {
        if (preference == null)
            throw new ArgumentNullException(nameof(preference));

        var existing = await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.Key == preference.Key);

        if (existing != null)
        {
            // Update existing
            existing.Value = preference.Value;
            existing.ModifyDate = DateTime.UtcNow;
            _context.UserPreferences.Update(existing);
        }
        else
        {
            // Insert new
            preference.Id = Guid.NewGuid();
            preference.CreatedDate = DateTime.UtcNow;
            preference.ModifyDate = DateTime.UtcNow;
            await _context.UserPreferences.AddAsync(preference);
        }

        await _context.SaveChangesAsync();
        return existing ?? preference;
    }

    /// <summary>
    /// Soft-deletes a user preference by its key.
    /// </summary>
    /// <param name="key">The preference key to delete.</param>
    /// <returns>True if deleted successfully, false if not found.</returns>
    public async Task<bool> DeleteAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        var preference = await _context.UserPreferences
            .FirstOrDefaultAsync(p => p.Key == key);

        if (preference == null)
            return false;

        preference.DeletedDate = DateTime.UtcNow;
        _context.UserPreferences.Update(preference);
        await _context.SaveChangesAsync();

        return true;
    }
}
