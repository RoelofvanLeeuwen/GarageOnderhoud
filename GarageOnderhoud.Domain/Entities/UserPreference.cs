namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents a user preference key-value pair for storing UI settings.
/// </summary>
public class UserPreference
{
    /// <summary>
    /// Gets or sets the unique identifier for the preference.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the preference key (e.g., "ViewMode", "SidebarState").
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// Gets or sets the preference value as a string.
    /// </summary>
    public required string Value { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the preference was created.
    /// </summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the preference was last modified.
    /// </summary>
    public DateTime ModifyDate { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the preference was soft-deleted.
    /// Null if the preference is not deleted.
    /// </summary>
    public DateTime? DeletedDate { get; set; }
}
