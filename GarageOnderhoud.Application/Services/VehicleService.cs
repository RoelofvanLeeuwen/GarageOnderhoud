using GarageOnderhoud.Application.DTOs;
using GarageOnderhoud.Application.Exceptions;
using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Domain.Entities;
using GarageOnderhoud.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace GarageOnderhoud.Application.Services;

/// <summary>
/// Service implementation for vehicle-related operations.
/// </summary>
public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IOwnerRepository _ownerRepository;
    private readonly IDutchLicensePlateFormatter _licensePlateFormatter;

    public VehicleService(
        IVehicleRepository vehicleRepository, 
        IOwnerRepository ownerRepository,
        IDutchLicensePlateFormatter licensePlateFormatter)
    {
        _vehicleRepository = vehicleRepository;
        _ownerRepository = ownerRepository;
        _licensePlateFormatter = licensePlateFormatter;
    }

    /// <summary>
    /// Searches for vehicles by license plate prefix with normalization to uppercase.
    /// </summary>
    /// <param name="licensePlatePrefix">The license plate prefix to search for.</param>
    /// <returns>A collection of matching vehicle search results.</returns>
    public async Task<IEnumerable<VehicleSearchResultDto>> SearchByLicensePlateAsync(string licensePlatePrefix)
    {
        if (string.IsNullOrWhiteSpace(licensePlatePrefix))
        {
            return Enumerable.Empty<VehicleSearchResultDto>();
        }

        // Normalize input to uppercase
        var normalizedPrefix = licensePlatePrefix.ToUpperInvariant();

        var vehicles = await _vehicleRepository.SearchByLicensePlateAsync(normalizedPrefix);

        return vehicles.Select(v => new VehicleSearchResultDto
        {
            Id = v.Id,
            LicensePlate = _licensePlateFormatter.FormatForDisplay(v.LicensePlate), // Format for display
            Make = v.Make,
            Model = v.Model
        });
    }

    /// <summary>
    /// Gets vehicle details including owner and maintenance history.
    /// </summary>
    /// <param name="vehicleId">The vehicle identifier.</param>
    /// <returns>The vehicle details.</returns>
    /// <exception cref="VehicleNotFoundException">Thrown when the vehicle is not found.</exception>
    public async Task<VehicleDetailsDto> GetVehicleDetailsAsync(Guid vehicleId)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId);
        
        if (vehicle == null)
        {
            throw new VehicleNotFoundException(vehicleId);
        }

        return new VehicleDetailsDto
        {
            Id = vehicle.Id,
            LicensePlate = _licensePlateFormatter.FormatForDisplay(vehicle.LicensePlate), // Format for display
            Make = vehicle.Make,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Owner = new OwnerDto
            {
                Id = vehicle.Owner.Id,
                Name = vehicle.Owner.Name,
                City = vehicle.Owner.City,
                PhoneNumber = vehicle.Owner.PhoneNumber
            },
            MaintenanceHistory = vehicle.MaintenanceRecords
                .Select(m => new MaintenanceRecordSummaryDto
                {
                    Id = m.Id,
                    Headline = m.Headline,
                    PerformedDate = m.CreatedDate
                })
                .ToList()
        };
    }

    /// <summary>
    /// Checks if a vehicle with the specified license plate exists.
    /// </summary>
    /// <param name="licensePlate">The license plate to check.</param>
    /// <returns>True if the vehicle exists, otherwise false.</returns>
    public async Task<bool> ExistsByLicensePlateAsync(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            return false;
        }

        var normalizedPlate = NormalizeLicensePlate(licensePlate);
        return await _vehicleRepository.ExistsByLicensePlateAsync(normalizedPlate);
    }

    /// <summary>
    /// Creates a new vehicle with owner information.
    /// </summary>
    /// <param name="createDto">The vehicle creation data.</param>
    /// <returns>The created vehicle details.</returns>
    /// <exception cref="DuplicateLicensePlateException">Thrown when a vehicle with the same license plate already exists.</exception>
    /// <exception cref="ArgumentException">Thrown when validation fails.</exception>
    public async Task<VehicleDetailsDto> CreateVehicleAsync(VehicleCreateDto createDto)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(createDto.LicensePlate))
            throw new ArgumentException("License plate is required.", nameof(createDto.LicensePlate));
        if (string.IsNullOrWhiteSpace(createDto.Make))
            throw new ArgumentException("Make is required.", nameof(createDto.Make));
        if (string.IsNullOrWhiteSpace(createDto.Model))
            throw new ArgumentException("Model is required.", nameof(createDto.Model));
        if (string.IsNullOrWhiteSpace(createDto.OwnerName))
            throw new ArgumentException("Owner name is required.", nameof(createDto.OwnerName));
        if (string.IsNullOrWhiteSpace(createDto.OwnerCity))
            throw new ArgumentException("Owner city is required.", nameof(createDto.OwnerCity));
        if (string.IsNullOrWhiteSpace(createDto.OwnerPhoneNumber))
            throw new ArgumentException("Owner phone number is required.", nameof(createDto.OwnerPhoneNumber));

        // Validate year range (1900 to current year + 1)
        var currentYear = DateTime.Now.Year;
        if (createDto.Year < 1900 || createDto.Year > currentYear + 1)
            throw new ArgumentException($"Year must be between 1900 and {currentYear + 1}.", nameof(createDto.Year));

        // Validate E.164 phone number format
        if (!IsValidE164PhoneNumber(createDto.OwnerPhoneNumber))
            throw new ArgumentException("Phone number must be in E.164 format (e.g., +31612345678).", nameof(createDto.OwnerPhoneNumber));

        // Validate Dutch license plate format
        if (!_licensePlateFormatter.TryValidate(createDto.LicensePlate, out var validationError))
        {
            throw new ArgumentException(validationError, nameof(createDto.LicensePlate));
        }

        // Normalize license plate for storage
        var normalizedPlate = _licensePlateFormatter.NormalizeInput(createDto.LicensePlate);

        // Check for duplicate
        if (await _vehicleRepository.ExistsByLicensePlateAsync(normalizedPlate))
        {
            throw new DuplicateLicensePlateException(normalizedPlate);
        }

        // Step 1: Find or create Owner
        var owner = await _ownerRepository.FindByDetailsAsync(
            createDto.OwnerName, 
            createDto.OwnerCity, 
            createDto.OwnerPhoneNumber);

        if (owner == null)
        {
            // Create new owner if not found
            owner = new Owner
            {
                Name = createDto.OwnerName,
                City = createDto.OwnerCity,
                PhoneNumber = createDto.OwnerPhoneNumber
            };
            owner = await _ownerRepository.CreateAsync(owner);
        }

        // Step 2: Create vehicle with OwnerId
        var vehicle = new Vehicle
        {
            LicensePlate = normalizedPlate,
            Make = createDto.Make,
            Model = createDto.Model,
            Year = createDto.Year,
            OwnerId = owner.Id
        };

        var createdVehicle = await _vehicleRepository.CreateAsync(vehicle);

        // Return vehicle details
        return new VehicleDetailsDto
        {
            Id = createdVehicle.Id,
            LicensePlate = _licensePlateFormatter.FormatForDisplay(createdVehicle.LicensePlate), // Format for display
            Make = createdVehicle.Make,
            Model = createdVehicle.Model,
            Year = createdVehicle.Year,
            Owner = new OwnerDto
            {
                Id = owner.Id,
                Name = owner.Name,
                City = owner.City,
                PhoneNumber = owner.PhoneNumber
            },
            MaintenanceHistory = new List<MaintenanceRecordSummaryDto>()
        };
    }

    /// <summary>
    /// Normalizes license plate to uppercase with dashes (e.g., "ab123cd" -> "AB-123-CD").
    /// </summary>
    private static string NormalizeLicensePlate(string licensePlate)
    {
        // Remove all dashes and spaces, convert to uppercase
        var cleaned = Regex.Replace(licensePlate, @"[\s\-]", "").ToUpperInvariant();

        // Dutch license plate formats (simplified normalization)
        // Format: XX-99-99, 99-XX-99, 99-99-XX, XX-99-XX, 99-XX-XX, XX-XX-99
        // For simplicity, we'll just store uppercase without dashes
        return cleaned;
    }

    /// <summary>
    /// Validates phone number against E.164 format.
    /// </summary>
    /// <param name="phoneNumber">The phone number to validate.</param>
    /// <returns>True if the phone number is in valid E.164 format, otherwise false.</returns>
    private static bool IsValidE164PhoneNumber(string phoneNumber)
    {
        // E.164 format: +[1-9][0-9]{1,14}
        // Must start with +, followed by country code (1-9), then 1-14 digits
        var e164Pattern = @"^\+[1-9]\d{1,14}$";
        return Regex.IsMatch(phoneNumber, e164Pattern);
    }
}
