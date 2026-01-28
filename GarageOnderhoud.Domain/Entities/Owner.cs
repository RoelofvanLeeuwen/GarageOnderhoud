namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents the owner of a vehicle.
/// </summary>
public class Owner : BaseEntity
{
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

    // Navigation property
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
