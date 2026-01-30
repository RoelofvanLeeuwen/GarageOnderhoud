using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Enums;
using GarageOnderhoud.Domain.Interfaces;

namespace GarageOnderhoud.Application.Services;

/// <summary>
/// Service implementation for managing user UI preferences with validation.
/// </summary>
public class UserPreferenceService : IUserPreferenceService
{
    private readonly IUserPreferenceRepository _repository;
    private static readonly HashSet<string> ValidKeys = new() { "ViewMode", "SidebarState" };

    public UserPreferenceService(IUserPreferenceRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Gets a user preference value by key.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <returns>The preference value if found, otherwise null.</returns>
    public async Task<string?> GetPreferenceAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        if (!ValidKeys.Contains(key))
            throw new ArgumentException($"Invalid preference key: {key}. Valid keys: {string.Join(", ", ValidKeys)}", nameof(key));

        var preference = await _repository.GetByKeyAsync(key);
        return preference?.Value;
    }

    /// <summary>
    /// Sets a user preference value.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <param name="value">The preference value.</param>
    public async Task SetPreferenceAsync(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or whitespace.", nameof(key));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(value));

        if (!ValidKeys.Contains(key))
            throw new ArgumentException($"Invalid preference key: {key}. Valid keys: {string.Join(", ", ValidKeys)}", nameof(key));

        // Validate value based on key
        ValidatePreferenceValue(key, value);

        var preference = new UserPreference
        {
            Key = key,
            Value = value
        };

        await _repository.UpsertAsync(preference);
    }

    /// <summary>
    /// Gets the current view mode preference.
    /// </summary>
    /// <returns>The view mode (Grid or List), defaults to Grid if not set.</returns>
    public async Task<ViewMode> GetViewModeAsync()
    {
        var value = await GetPreferenceAsync("ViewMode");

        if (string.IsNullOrEmpty(value) || !Enum.TryParse<ViewMode>(value, out var viewMode))
        {
            return ViewMode.Grid; // Default
        }

        return viewMode;
    }

    /// <summary>
    /// Sets the view mode preference.
    /// </summary>
    /// <param name="viewMode">The view mode to set.</param>
    public async Task SetViewModeAsync(ViewMode viewMode)
    {
        await SetPreferenceAsync("ViewMode", viewMode.ToString());
    }

    private static void ValidatePreferenceValue(string key, string value)
    {
        switch (key)
        {
            case "ViewMode":
                if (!Enum.TryParse<ViewMode>(value, out _))
                    throw new ArgumentException($"Invalid ViewMode value: {value}. Valid values: Grid, List", nameof(value));
                break;

            case "SidebarState":
                if (!Enum.TryParse<SidebarState>(value, out _))
                    throw new ArgumentException($"Invalid SidebarState value: {value}. Valid values: Expanded, Collapsed", nameof(value));
                break;

            default:
                throw new ArgumentException($"No validation defined for key: {key}", nameof(key));
        }
    }
}
