using System.Text.RegularExpressions;
using GarageOnderhoud.Application.Interfaces;
using GarageOnderhoud.Domain.ValueObjects;

namespace GarageOnderhoud.Application.Services;

/// <summary>
/// Service for formatting and validating Dutch license plates.
/// Thread-safe singleton implementation.
/// </summary>
public class DutchLicensePlateFormatter : IDutchLicensePlateFormatter
{
    // Compiled regex patterns for performance (<5ms target) - Modern Sidecode patterns
    private static readonly Regex Pattern_XX9999 = new(@"^[A-Z]{2}\d{4}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_9999XX = new(@"^\d{4}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_99XX99 = new(@"^\d{2}[A-Z]{2}\d{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_XX99XX = new(@"^[A-Z]{2}\d{2}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_XXXX99 = new(@"^[A-Z]{4}\d{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_99XXXX = new(@"^\d{2}[A-Z]{4}$", RegexOptions.Compiled);

    // Historical pattern regex (pre-1951)
    private static readonly Regex Pattern_X999XX = new(@"^[A-Z]\d{3}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_XX999XX = new(@"^[A-Z]{2}\d{3}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_X99XX = new(@"^[A-Z]\d{2}[A-Z]{2}$", RegexOptions.Compiled);
    private static readonly Regex Pattern_XX999X = new(@"^[A-Z]{2}\d{3}[A-Z]$", RegexOptions.Compiled);
    private static readonly Regex Pattern_XXX99X = new(@"^[A-Z]{3}\d{2}[A-Z]$", RegexOptions.Compiled);
    private static readonly Regex Pattern_X999X = new(@"^[A-Z]\d{3}[A-Z]$", RegexOptions.Compiled);
    private static readonly Regex Pattern_9XXX99 = new(@"^\d[A-Z]{3}\d{2}$", RegexOptions.Compiled);

    /// <summary>
    /// Formats a normalized license plate for display with proper Dutch dash placement.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 5-8 characters, e.g., "K445PD").
    /// </param>
    /// <returns>
    /// Formatted license plate with dashes (e.g., "K-445-PD").
    /// Returns input as-is if pattern is not recognized.
    /// </returns>
    public string FormatForDisplay(string normalizedPlate)
    {
        if (string.IsNullOrWhiteSpace(normalizedPlate))
        {
            return normalizedPlate ?? string.Empty;
        }

        var pattern = DetectPattern(normalizedPlate);
        if (!pattern.HasValue)
        {
            // Graceful degradation: return input unchanged for backward compatibility
            return normalizedPlate;
        }

        // Format based on pattern-specific segment lengths
        return pattern.Value switch
        {
            // Modern Sidecode patterns (all 6 chars, 2-2-2 format)
            DutchLicensePlatePattern.XX9999 => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",
            DutchLicensePlatePattern.Num9999XX => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",
            DutchLicensePlatePattern.Num99XX99 => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",
            DutchLicensePlatePattern.XX99XX => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",
            DutchLicensePlatePattern.XXXX99 => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",
            DutchLicensePlatePattern.Num99XXXX => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 2)}-{normalizedPlate.Substring(4, 2)}",

            // Historical patterns (variable length, pattern-specific segments)
            DutchLicensePlatePattern.X999XX => $"{normalizedPlate.Substring(0, 1)}-{normalizedPlate.Substring(1, 3)}-{normalizedPlate.Substring(4, 2)}",   // 1-3-2 (7 chars)
            DutchLicensePlatePattern.XX999XX => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 3)}-{normalizedPlate.Substring(5, 2)}",  // 2-3-2 (8 chars)
            DutchLicensePlatePattern.X99XX => $"{normalizedPlate.Substring(0, 1)}-{normalizedPlate.Substring(1, 2)}-{normalizedPlate.Substring(3, 2)}",    // 1-2-2 (5 chars)
            DutchLicensePlatePattern.XX999X => $"{normalizedPlate.Substring(0, 2)}-{normalizedPlate.Substring(2, 3)}-{normalizedPlate.Substring(5, 1)}",   // 2-3-1 (7 chars)
            DutchLicensePlatePattern.XXX99X => $"{normalizedPlate.Substring(0, 3)}-{normalizedPlate.Substring(3, 2)}-{normalizedPlate.Substring(5, 1)}",   // 3-2-1 (7 chars)
            DutchLicensePlatePattern.X999X => $"{normalizedPlate.Substring(0, 1)}-{normalizedPlate.Substring(1, 3)}-{normalizedPlate.Substring(4, 1)}",    // 1-3-1 (6 chars)
            DutchLicensePlatePattern.Num9XXX99 => $"{normalizedPlate.Substring(0, 1)}-{normalizedPlate.Substring(1, 3)}-{normalizedPlate.Substring(4, 2)}", // 1-3-2 (7 chars)

            _ => normalizedPlate
        };
    }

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
    public bool TryValidate(string input, out string? errorMessage)
    {
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "License plate cannot be empty";
            return false;
        }

        // Check for invalid characters BEFORE normalization
        // Only allow A-Z, a-z, 0-9, spaces, and dashes
        if (!Regex.IsMatch(input, @"^[A-Za-z0-9\s\-]+$"))
        {
            errorMessage = "License plate contains invalid characters. Only letters (A-Z) and digits (0-9) are allowed";
            return false;
        }

        // Normalize input
        var normalized = NormalizeInput(input);

        // Check length (modern: 6 chars, historical: 5-8 chars)
        if (normalized.Length < 5 || normalized.Length > 8)
        {
            errorMessage = "License plate must be 5-8 characters (after removing spaces and dashes)";
            return false;
        }

        // Check pattern match
        var pattern = DetectPattern(normalized);
        if (!pattern.HasValue)
        {
            errorMessage = "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX, X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99 (X=letter, 9=digit)";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Normalizes license plate input to storage format (uppercase, no dashes).
    /// </summary>
    /// <param name="input">
    /// License plate in any format (e.g., "12-AB-34", "12ab34").
    /// </param>
    /// <returns>
    /// Normalized license plate (e.g., "12AB34").
    /// </returns>
    public string NormalizeInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Remove dashes and spaces, convert to uppercase
        return Regex.Replace(input, @"[\s\-]", "").ToUpperInvariant();
    }

    /// <summary>
    /// Detects which Dutch RDW pattern a normalized license plate matches.
    /// </summary>
    /// <param name="normalizedPlate">
    /// Normalized license plate (uppercase, no dashes, 5-8 characters).
    /// </param>
    /// <returns>
    /// The detected pattern enum value, or null if no pattern matches.
    /// </returns>
    public DutchLicensePlatePattern? DetectPattern(string normalizedPlate)
    {
        if (string.IsNullOrWhiteSpace(normalizedPlate) || normalizedPlate.Length < 5 || normalizedPlate.Length > 8)
        {
            return null;
        }

        // Check modern Sidecode patterns first (1951-2006)
        if (Pattern_XX9999.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX9999;
        if (Pattern_9999XX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num9999XX;
        if (Pattern_99XX99.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num99XX99;
        if (Pattern_XX99XX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX99XX;
        if (Pattern_XXXX99.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XXXX99;
        if (Pattern_99XXXX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num99XXXX;

        // Check historical patterns (pre-1951, still in active use)
        if (Pattern_X999XX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.X999XX;
        if (Pattern_XX999XX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX999XX;
        if (Pattern_X99XX.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.X99XX;
        if (Pattern_XX999X.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XX999X;
        if (Pattern_XXX99X.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.XXX99X;
        if (Pattern_X999X.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.X999X;
        if (Pattern_9XXX99.IsMatch(normalizedPlate)) return DutchLicensePlatePattern.Num9XXX99;

        return null;
    }
}
