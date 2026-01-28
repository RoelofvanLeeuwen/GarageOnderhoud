using System.Text.RegularExpressions;

namespace GarageOnderhoud.Domain.ValueObjects;

/// <summary>
/// Represents a validated Dutch license plate with storage and display formats.
/// Supports both modern Sidecode patterns (1951-2006) and historical patterns (pre-1951).
/// </summary>
public sealed class DutchLicensePlate : IEquatable<DutchLicensePlate>
{
    // Pattern regex compiled for performance (modern Sidecode patterns)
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
    /// Normalized storage format (uppercase, no dashes, e.g., "12AB34").
    /// </summary>
    public string StorageValue { get; }

    /// <summary>
    /// Human-readable display format with dashes (e.g., "12-AB-34").
    /// </summary>
    public string DisplayValue { get; }

    /// <summary>
    /// The Dutch RDW pattern type this license plate follows.
    /// </summary>
    public DutchLicensePlatePattern Pattern { get; }

    /// <summary>
    /// Private constructor to enforce factory method usage.
    /// </summary>
    private DutchLicensePlate(string storageValue, string displayValue, DutchLicensePlatePattern pattern)
    {
        StorageValue = storageValue;
        DisplayValue = displayValue;
        Pattern = pattern;
    }

    /// <summary>
    /// Creates a validated Dutch license plate from input.
    /// </summary>
    /// <param name="input">License plate in any format (e.g., "12-AB-34", "12ab34").</param>
    /// <returns>A validated DutchLicensePlate instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown if input is null or whitespace.</exception>
    /// <exception cref="ArgumentException">Thrown if input is invalid.</exception>
    public static DutchLicensePlate Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentNullException(nameof(input), "License plate cannot be empty");
        }

        // Normalize input
        var normalized = NormalizeInternal(input);

        // Validate length (modern plates: 6 chars, historical: 5-8 chars)
        if (normalized.Length < 5 || normalized.Length > 8)
        {
            throw new ArgumentException(
                "License plate must be 5-8 characters (after removing spaces and dashes)",
                nameof(input));
        }

        // Detect pattern
        var pattern = DetectPatternInternal(normalized);
        if (!pattern.HasValue)
        {
            throw new ArgumentException(
                "Invalid license plate format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX, X-999-XX, XX-999-XX, X-99-XX, XX-999-X, XXX-99-X, X-999-X, 9-XXX-99 (X=letter, 9=digit)",
                nameof(input));
        }

        // Format for display
        var displayValue = FormatForDisplayInternal(normalized, pattern.Value);

        return new DutchLicensePlate(normalized, displayValue, pattern.Value);
    }

    /// <summary>
    /// Attempts to create a validated Dutch license plate from input.
    /// </summary>
    /// <param name="input">License plate in any format.</param>
    /// <param name="result">Output parameter containing the created instance if successful.</param>
    /// <returns>True if creation succeeded, false if input is invalid.</returns>
    public static bool TryCreate(string input, out DutchLicensePlate? result)
    {
        try
        {
            result = Create(input);
            return true;
        }
        catch
        {
            result = null;
            return false;
        }
    }

    /// <summary>
    /// Returns the display value for string representation.
    /// </summary>
    public override string ToString() => DisplayValue;

    /// <summary>
    /// Determines equality based on storage value (case-insensitive).
    /// </summary>
    public bool Equals(DutchLicensePlate? other)
    {
        if (other is null) return false;
        return StorageValue.Equals(other.StorageValue, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines equality based on storage value.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return Equals(obj as DutchLicensePlate);
    }

    /// <summary>
    /// Generates hash code based on storage value.
    /// </summary>
    public override int GetHashCode()
    {
        return StorageValue.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Equality operator.
    /// </summary>
    public static bool operator ==(DutchLicensePlate? left, DutchLicensePlate? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    /// <summary>
    /// Inequality operator.
    /// </summary>
    public static bool operator !=(DutchLicensePlate? left, DutchLicensePlate? right)
    {
        return !(left == right);
    }

    // Internal helper methods
    private static string NormalizeInternal(string input)
    {
        return Regex.Replace(input, @"[\s\-]", "").ToUpperInvariant();
    }

    private static DutchLicensePlatePattern? DetectPatternInternal(string normalized)
    {
        // Modern Sidecode patterns (1951-2006)
        if (Pattern_XX9999.IsMatch(normalized)) return DutchLicensePlatePattern.XX9999;
        if (Pattern_9999XX.IsMatch(normalized)) return DutchLicensePlatePattern.Num9999XX;
        if (Pattern_99XX99.IsMatch(normalized)) return DutchLicensePlatePattern.Num99XX99;
        if (Pattern_XX99XX.IsMatch(normalized)) return DutchLicensePlatePattern.XX99XX;
        if (Pattern_XXXX99.IsMatch(normalized)) return DutchLicensePlatePattern.XXXX99;
        if (Pattern_99XXXX.IsMatch(normalized)) return DutchLicensePlatePattern.Num99XXXX;

        // Historical patterns (pre-1951, still in active use)
        if (Pattern_X999XX.IsMatch(normalized)) return DutchLicensePlatePattern.X999XX;
        if (Pattern_XX999XX.IsMatch(normalized)) return DutchLicensePlatePattern.XX999XX;
        if (Pattern_X99XX.IsMatch(normalized)) return DutchLicensePlatePattern.X99XX;
        if (Pattern_XX999X.IsMatch(normalized)) return DutchLicensePlatePattern.XX999X;
        if (Pattern_XXX99X.IsMatch(normalized)) return DutchLicensePlatePattern.XXX99X;
        if (Pattern_X999X.IsMatch(normalized)) return DutchLicensePlatePattern.X999X;
        if (Pattern_9XXX99.IsMatch(normalized)) return DutchLicensePlatePattern.Num9XXX99;

        return null;
    }

    private static string FormatForDisplayInternal(string normalized, DutchLicensePlatePattern pattern)
    {
        return pattern switch
        {
            // Modern Sidecode patterns (all 6 chars, 2-2-2 format)
            DutchLicensePlatePattern.XX9999 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
            DutchLicensePlatePattern.Num9999XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
            DutchLicensePlatePattern.Num99XX99 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
            DutchLicensePlatePattern.XX99XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
            DutchLicensePlatePattern.XXXX99 => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",
            DutchLicensePlatePattern.Num99XXXX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 2)}-{normalized.Substring(4, 2)}",

            // Historical patterns (variable length, pattern-specific segments)
            DutchLicensePlatePattern.X999XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}",   // 1-3-2 (7 chars)
            DutchLicensePlatePattern.XX999XX => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 2)}",  // 2-3-2 (8 chars)
            DutchLicensePlatePattern.X99XX => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 2)}-{normalized.Substring(3, 2)}",    // 1-2-2 (5 chars)
            DutchLicensePlatePattern.XX999X => $"{normalized.Substring(0, 2)}-{normalized.Substring(2, 3)}-{normalized.Substring(5, 1)}",   // 2-3-1 (7 chars)
            DutchLicensePlatePattern.XXX99X => $"{normalized.Substring(0, 3)}-{normalized.Substring(3, 2)}-{normalized.Substring(5, 1)}",   // 3-2-1 (7 chars)
            DutchLicensePlatePattern.X999X => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 1)}",    // 1-3-1 (6 chars)
            DutchLicensePlatePattern.Num9XXX99 => $"{normalized.Substring(0, 1)}-{normalized.Substring(1, 3)}-{normalized.Substring(4, 2)}", // 1-3-2 (7 chars)

            _ => normalized
        };
    }
}
