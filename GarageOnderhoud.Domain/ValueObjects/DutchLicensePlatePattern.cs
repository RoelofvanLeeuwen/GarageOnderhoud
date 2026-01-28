namespace GarageOnderhoud.Domain.ValueObjects;

/// <summary>
/// Represents all valid Dutch RDW license plate patterns (Sidecode 1-6 plus historical).
/// </summary>
/// <remarks>
/// Dutch license plates follow specific patterns based on the era they were issued.
/// Modern patterns (Sidecode 1-6) use 6 characters with specific letter (X) and digit (9) positions.
/// Historical patterns (pre-1951) use 5-8 characters and are still in active use.
/// </remarks>
public enum DutchLicensePlatePattern
{
    /// <summary>
    /// Pattern XX-99-99: Two letters followed by four digits (e.g., "AB-12-34").
    /// Sidecode 1, used from 1951-1965.
    /// </summary>
    XX9999,

    /// <summary>
    /// Pattern 99-99-XX: Four digits followed by two letters (e.g., "12-34-AB").
    /// Sidecode 2, used from 1965-1973.
    /// </summary>
    Num9999XX,

    /// <summary>
    /// Pattern 99-XX-99: Two digits, two letters, two digits (e.g., "12-AB-34").
    /// Sidecode 3, used from 1973-1978.
    /// </summary>
    Num99XX99,

    /// <summary>
    /// Pattern XX-99-XX: Two letters, two digits, two letters (e.g., "AB-12-CD").
    /// Sidecode 4, used from 1978-1991.
    /// </summary>
    XX99XX,

    /// <summary>
    /// Pattern XX-XX-99: Four letters followed by two digits (e.g., "AB-CD-12").
    /// Sidecode 5, used from 1991-1999.
    /// </summary>
    XXXX99,

    /// <summary>
    /// Pattern 99-XX-XX: Two digits followed by four letters (e.g., "12-AB-CD").
    /// Sidecode 6, used from 1999-2006.
    /// </summary>
    Num99XXXX,

    /// <summary>
    /// Pattern X-999-XX: One letter, three digits, two letters (e.g., "K-445-PD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X999XX,

    /// <summary>
    /// Pattern XX-999-XX: Two letters, three digits, two letters (e.g., "AB-445-CD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XX999XX,

    /// <summary>
    /// Pattern X-99-XX: One letter, two digits, two letters (e.g., "K-44-PD").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X99XX,

    /// <summary>
    /// Pattern XX-999-X: Two letters, three digits, one letter (e.g., "AB-445-C").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XX999X,

    /// <summary>
    /// Pattern XXX-99-X: Three letters, two digits, one letter (e.g., "ABC-44-D").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    XXX99X,

    /// <summary>
    /// Pattern X-999-X: One letter, three digits, one letter (e.g., "K-445-C").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    X999X,

    /// <summary>
    /// Pattern 9-XXX-99: One digit, three letters, two digits (e.g., "1-ABC-44").
    /// Historical format, pre-1951 era, still in active use.
    /// </summary>
    Num9XXX99
}
