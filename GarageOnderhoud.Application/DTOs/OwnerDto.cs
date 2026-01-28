namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for owner details.
/// </summary>
public class OwnerDto
{
    /// <summary>
    /// Owner unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Owner's full name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Owner's city/town.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Owner's phone number.
    /// </summary>
    public string PhoneNumber { get; set; } = string.Empty;
}
