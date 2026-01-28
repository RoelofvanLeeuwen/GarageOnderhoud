using GarageOnderhoud.Domain.ValueObjects;

namespace GarageOnderhoud.Application.Interfaces;

/// <summary>
/// Service for formatting and validating Dutch license plates.
/// </summary>
public interface IDutchLicensePlateFormatter
{
    /// <summary>
    /// Formats a normalized license plate for display with proper Dutch dash placement.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 6 characters, e.g., "12AB34").
    /// </param>
    /// <returns>
    /// Formatted license plate with dashes (e.g., "12-AB-34").
    /// Returns input as-is if pattern is not recognized.
    /// </returns>
    /// <remarks>
    /// This method does not throw exceptions. If the input doesn't match a known
    /// Dutch pattern, it returns the input unchanged for backward compatibility
    /// with existing data that may not conform to modern RDW patterns.
    /// </remarks>
    string FormatForDisplay(string normalizedPlate);

    /// <summary>
    /// Validates a license plate input against Dutch RDW patterns.
    /// </summary>
    /// <param name="input">
    /// License plate input in any format (e.g., "12-AB-34", "12ab34", "AB-12-CD").
    /// </param>
    /// <param name="errorMessage">
    /// Output parameter containing detailed validation error if validation fails.
    /// Null if validation succeeds.
    /// </param>
    /// <returns>
    /// True if the input is a valid Dutch license plate (after normalization).
    /// False if validation fails.
    /// </returns>
    /// <remarks>
    /// Normalization process: removes dashes and spaces, converts to uppercase.
    /// Validation checks: length (must be 6), pattern matching (one of 6 RDW formats).
    /// </remarks>
    bool TryValidate(string input, out string? errorMessage);

    /// <summary>
    /// Normalizes license plate input to storage format (uppercase, no dashes).
    /// </summary>
    /// <param name="input">
    /// License plate in any format (e.g., "12-AB-34", "12ab34").
    /// </param>
    /// <returns>
    /// Normalized license plate (e.g., "12AB34").
    /// </returns>
    /// <remarks>
    /// This method only performs normalization (remove dashes/spaces, uppercase).
    /// It does NOT validate. Use TryValidate for validation.
    /// </remarks>
    string NormalizeInput(string input);

    /// <summary>
    /// Detects which Dutch RDW pattern a normalized license plate matches.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 6 characters).
    /// </param>
    /// <returns>
    /// The detected pattern enum value, or null if no pattern matches.
    /// </returns>
    DutchLicensePlatePattern? DetectPattern(string normalizedPlate);
}
