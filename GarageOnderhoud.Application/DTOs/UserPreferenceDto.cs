namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for user preferences.
/// </summary>
public class UserPreferenceDto
{
    /// <summary>
    /// Gets or sets the preference key.
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// Gets or sets the preference value.
    /// </summary>
    public required string Value { get; set; }
}
