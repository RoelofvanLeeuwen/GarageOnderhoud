namespace GarageOnderhoud.Domain.Entities;

/// <summary>
/// Represents a maintenance entry for a vehicle.
/// </summary>
public class MaintenanceRecord : BaseEntity
{
    /// <summary>
    /// Foreign key to the vehicle.
    /// </summary>
    public Guid VehicleId { get; set; }

    /// <summary>
    /// Short summary of maintenance work (e.g., "Olie verversen").
    /// </summary>
    public string Headline { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of work performed.
    /// </summary>
    public string WorkDescription { get; set; } = string.Empty;

    /// <summary>
    /// Materials and parts used.
    /// </summary>
    public string MaterialsUsed { get; set; } = string.Empty;

    // Navigation property
    public Vehicle? Vehicle { get; set; }
}
