namespace GarageOnderhoud.Application.Exceptions;

/// <summary>
/// Exception thrown when attempting to create a vehicle with a license plate that already exists.
/// </summary>
public class DuplicateLicensePlateException : Exception
{
    /// <summary>
    /// The duplicate license plate.
    /// </summary>
    public string LicensePlate { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateLicensePlateException"/> class.
    /// </summary>
    /// <param name="licensePlate">The duplicate license plate.</param>
    public DuplicateLicensePlateException(string licensePlate)
        : base($"Vehicle with license plate '{licensePlate}' already exists.")
    {
        LicensePlate = licensePlate;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateLicensePlateException"/> class with a custom message.
    /// </summary>
    /// <param name="licensePlate">The duplicate license plate.</param>
    /// <param name="message">Custom error message.</param>
    public DuplicateLicensePlateException(string licensePlate, string message)
        : base(message)
    {
        LicensePlate = licensePlate;
    }
}
