namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for creating a maintenance record.
/// </summary>
public class MaintenanceRecordCreateDto
{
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
}
