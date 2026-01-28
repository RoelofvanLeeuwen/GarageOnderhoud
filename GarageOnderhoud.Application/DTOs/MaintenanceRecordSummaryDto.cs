namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for maintenance record summary in lists.
/// </summary>
public class MaintenanceRecordSummaryDto
{
    /// <summary>
    /// Maintenance record unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Short summary of maintenance work.
    /// </summary>
    public string Headline { get; set; } = string.Empty;

    /// <summary>
    /// Date when maintenance was performed.
    /// </summary>
    public DateTime PerformedDate { get; set; }
}
