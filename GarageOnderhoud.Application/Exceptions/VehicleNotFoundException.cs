namespace GarageOnderhoud.Application.Exceptions;

/// <summary>
/// Exception thrown when a vehicle is not found.
/// </summary>
public class VehicleNotFoundException : Exception
{
    /// <summary>
    /// Gets the vehicle identifier that was not found.
    /// </summary>
    public Guid VehicleId { get; }

    public VehicleNotFoundException(Guid vehicleId) 
        : base($"Vehicle with ID '{vehicleId}' was not found.")
    {
        VehicleId = vehicleId;
    }

    public VehicleNotFoundException(Guid vehicleId, string message) 
        : base(message)
    {
        VehicleId = vehicleId;
    }

    public VehicleNotFoundException(Guid vehicleId, string message, Exception innerException) 
        : base(message, innerException)
    {
        VehicleId = vehicleId;
    }
}
