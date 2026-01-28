namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents a vehicle registered in the garage system.
/// </summary>
public class Vehicle : BaseEntity
{
    /// <summary>
    /// License plate (unique, uppercase with dashes, e.g., "AB-123-CD").
    /// </summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// Vehicle manufacturer (e.g., "Toyota").
    /// </summary>
    public string Make { get; set; } = string.Empty;

    /// <summary>
    /// Vehicle model (e.g., "Corolla").
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Manufacturing year.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Foreign key to the owner (required).
    /// </summary>
    public Guid OwnerId { get; set; }

    // Navigation properties
    public Owner Owner { get; set; } = null!;
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}
