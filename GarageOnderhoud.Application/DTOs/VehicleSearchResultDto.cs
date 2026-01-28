namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// Data transfer object for vehicle search results.
/// </summary>
public class VehicleSearchResultDto
{
    /// <summary>
    /// Vehicle unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// License plate in Dutch display format with dashes (e.g., "12-AB-34").
    /// Formatted from normalized storage for presentation.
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
}
