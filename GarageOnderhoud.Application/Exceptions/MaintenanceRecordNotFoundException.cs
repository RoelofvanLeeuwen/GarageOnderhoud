namespace GarageOnderhoud.Application.Exceptions;

/// <summary>
/// Exception thrown when a maintenance record is not found.
/// </summary>
public class MaintenanceRecordNotFoundException : Exception
{
    /// <summary>
    /// Gets the maintenance record identifier that was not found.
    /// </summary>
    public Guid MaintenanceRecordId { get; }

    public MaintenanceRecordNotFoundException(Guid maintenanceRecordId) 
        : base($"Maintenance record with ID '{maintenanceRecordId}' was not found.")
    {
        MaintenanceRecordId = maintenanceRecordId;
    }

    public MaintenanceRecordNotFoundException(Guid maintenanceRecordId, string message) 
        : base(message)
    {
        MaintenanceRecordId = maintenanceRecordId;
    }

    public MaintenanceRecordNotFoundException(Guid maintenanceRecordId, string message, Exception innerException) 
        : base(message, innerException)
    {
        MaintenanceRecordId = maintenanceRecordId;
    }
}
