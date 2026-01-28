namespace GarageOnderhoud.Application.DTOs;

/// <summary>
/// DTO for creating a new vehicle with owner information.
/// </summary>
public class VehicleCreateDto
{
    /// <summary>
    /// License plate in any reasonable format (with or without dashes, any case).
    /// Will be validated against Dutch RDW patterns and normalized before storage.
    /// Examples: "12AB34", "12-AB-34", "ab-12-cd" (all valid inputs).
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
    /// Manufacturing year (1900 to CurrentYear+1).
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Owner's full name.
    /// </summary>
    public string OwnerName { get; set; } = string.Empty;

    /// <summary>
    /// Owner's city.
    /// </summary>
    public string OwnerCity { get; set; } = string.Empty;

    /// <summary>
    /// Owner's phone number (E.164 format recommended).
    /// </summary>
    public string OwnerPhoneNumber { get; set; } = string.Empty;
}
