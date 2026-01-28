namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for maintenance record details.
/// </summary>
public class MaintenanceRecordDto
{
    /// <summary>
    /// Maintenance record unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Vehicle unique identifier.
    /// </summary>
    public Guid VehicleId { get; set; }

    /// <summary>
    /// Short summary of maintenance work.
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

    /// <summary>
    /// Date when maintenance was performed.
    /// </summary>
    public DateTime PerformedDate { get; set; }
}
