using GarageOnderhoud.Domain.Enums;

namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service interface for managing user UI preferences.
/// </summary>
public interface IUserPreferenceService
{
    /// <summary>
    /// Gets a user preference value by key.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <returns>The preference value if found, otherwise null.</returns>
    Task<string?> GetPreferenceAsync(string key);

    /// <summary>
    /// Sets a user preference value.
    /// </summary>
    /// <param name="key">The preference key.</param>
    /// <param name="value">The preference value.</param>
    Task SetPreferenceAsync(string key, string value);

    /// <summary>
    /// Gets the current view mode preference.
    /// </summary>
    /// <returns>The view mode (Grid or List), defaults to Grid if not set.</returns>
    Task<ViewMode> GetViewModeAsync();

    /// <summary>
    /// Sets the view mode preference.
    /// </summary>
    /// <param name="viewMode">The view mode to set.</param>
    Task SetViewModeAsync(ViewMode viewMode);
}
