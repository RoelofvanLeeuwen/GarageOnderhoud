using GarageOnderhoud.Domain.ValueObjects;

namespace GarageOnderhoud.Tests.Domain.Tests.ValueObjects;

/// <summary>
/// Unit tests for DutchLicensePlate value object.
/// </summary>
public class DutchLicensePlateTests
{
    #region Happy Path Tests - All 6 Patterns

    [Theory]
    [InlineData("AB-12-34", "AB1234", "AB-12-34", DutchLicensePlatePattern.XX9999)]
    [InlineData("12-34-AB", "1234AB", "12-34-AB", DutchLicensePlatePattern.Num9999XX)]
    [InlineData("12-AB-34", "12AB34", "12-AB-34", DutchLicensePlatePattern.Num99XX99)]
    [InlineData("AB-12-CD", "AB12CD", "AB-12-CD", DutchLicensePlatePattern.XX99XX)]
    [InlineData("AB-CD-12", "ABCD12", "AB-CD-12", DutchLicensePlatePattern.XXXX99)]
    [InlineData("12-AB-CD", "12ABCD", "12-AB-CD", DutchLicensePlatePattern.Num99XXXX)]
    public void Create_ValidInputAllPatterns_ReturnsCorrectValues(
        string input, 
        string expectedStorage, 
        string expectedDisplay, 
        DutchLicensePlatePattern expectedPattern)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal(expectedStorage, plate.StorageValue);
        Assert.Equal(expectedDisplay, plate.DisplayValue);
        Assert.Equal(expectedPattern, plate.Pattern);
    }

    #endregion

    #region Edge Cases - Flexible Input

    [Theory]
    [InlineData("12-AB-34", "12AB34", "12-AB-34")] // With dashes
    [InlineData("12AB34", "12AB34", "12-AB-34")]   // Without dashes
    [InlineData("12ab34", "12AB34", "12-AB-34")]   // Lowercase
    [InlineData("12-ab-34", "12AB34", "12-AB-34")] // Lowercase with dashes
    [InlineData("12 AB 34", "12AB34", "12-AB-34")] // With spaces
    [InlineData("Ab-12-Cd", "AB12CD", "AB-12-CD")] // Mixed case
    public void Create_FlexibleInput_NormalizesCorrectly(
        string input, 
        string expectedStorage, 
        string expectedDisplay)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal(expectedStorage, plate.StorageValue);
        Assert.Equal(expectedDisplay, plate.DisplayValue);
    }

    #endregion

    #region Error Cases - Invalid Input

    [Fact]
    public void Create_NullInput_ThrowsArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => DutchLicensePlate.Create(null!));
        Assert.Contains("License plate cannot be empty", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_EmptyOrWhitespace_ThrowsArgumentNullException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => DutchLicensePlate.Create(input));
        Assert.Contains("License plate cannot be empty", exception.Message);
    }

    [Theory]
    [InlineData("AB")]       // Too short (2 chars)
    [InlineData("ABCDEFGHI")]  // Too long (9 chars)
    public void Create_WrongLength_ThrowsArgumentException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => DutchLicensePlate.Create(input));
        Assert.Contains("5-8 characters", exception.Message);
    }

    [Theory]
    [InlineData("123456")]   // All digits
    [InlineData("ABCDEF")]   // All letters
    [InlineData("1A2B3C")]   // Invalid pattern (mixed single chars)
    public void Create_InvalidPattern_ThrowsArgumentException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => DutchLicensePlate.Create(input));
        Assert.Contains("Invalid license plate format", exception.Message);
    }

    #endregion

    #region TryCreate Tests

    [Theory]
    [InlineData("12-AB-34")]
    [InlineData("AB-12-34")]
    [InlineData("12ab34")]
    public void TryCreate_ValidInput_ReturnsTrue(string input)
    {
        // Act
        var result = DutchLicensePlate.TryCreate(input, out var plate);

        // Assert
        Assert.True(result);
        Assert.NotNull(plate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("123456")]
    [InlineData("ABCDEF")]
    [InlineData("12AB3")]
    public void TryCreate_InvalidInput_ReturnsFalse(string? input)
    {
        // Act
        var result = DutchLicensePlate.TryCreate(input!, out var plate);

        // Assert
        Assert.False(result);
        Assert.Null(plate);
    }

    #endregion

    #region Equality Tests

    [Fact]
    public void Equals_SameStorageValue_ReturnsTrue()
    {
        // Arrange
        var plate1 = DutchLicensePlate.Create("12-AB-34");
        var plate2 = DutchLicensePlate.Create("12ab34"); // Different input, same storage

        // Act & Assert
        Assert.True(plate1.Equals(plate2));
        Assert.True(plate1 == plate2);
    }

    [Fact]
    public void Equals_DifferentStorageValue_ReturnsFalse()
    {
        // Arrange
        var plate1 = DutchLicensePlate.Create("12-AB-34");
        var plate2 = DutchLicensePlate.Create("AB-12-34"); // Different pattern

        // Act & Assert
        Assert.False(plate1.Equals(plate2));
        Assert.True(plate1 != plate2);
    }

    [Fact]
    public void Equals_NullComparison_ReturnsFalse()
    {
        // Arrange
        var plate = DutchLicensePlate.Create("12-AB-34");

        // Act & Assert
        Assert.False(plate.Equals(null));
        Assert.True(plate != null);
    }

    [Fact]
    public void GetHashCode_EqualPlates_ReturnsSameHashCode()
    {
        // Arrange
        var plate1 = DutchLicensePlate.Create("12-AB-34");
        var plate2 = DutchLicensePlate.Create("12ab34");

        // Act & Assert
        Assert.Equal(plate1.GetHashCode(), plate2.GetHashCode());
    }

    #endregion

    #region ToString Tests

    [Fact]
    public void ToString_ReturnsDisplayValue()
    {
        // Arrange
        var plate = DutchLicensePlate.Create("12-AB-34");

        // Act
        var result = plate.ToString();

        // Assert
        Assert.Equal("12-AB-34", result);
    }

    #endregion

    #region Immutability Tests

    [Fact]
    public void ValueObject_ShouldBeImmutable()
    {
        // Arrange
        var plate = DutchLicensePlate.Create("12-AB-34");
        var originalStorage = plate.StorageValue;
        var originalDisplay = plate.DisplayValue;
        var originalPattern = plate.Pattern;

        // Act - Try to access properties multiple times
        _ = plate.StorageValue;
        _ = plate.DisplayValue;
        _ = plate.Pattern;

        // Assert - Values should remain unchanged
        Assert.Equal(originalStorage, plate.StorageValue);
        Assert.Equal(originalDisplay, plate.DisplayValue);
        Assert.Equal(originalPattern, plate.Pattern);
    }

    #endregion

    #region Historical Pattern Tests (User Story 1)

    [Theory]
    [InlineData("K-445-PD", "K445PD", "K-445-PD", DutchLicensePlatePattern.X999XX)]
    [InlineData("AB-445-CD", "AB445CD", "AB-445-CD", DutchLicensePlatePattern.XX999XX)]
    [InlineData("K-44-PD", "K44PD", "K-44-PD", DutchLicensePlatePattern.X99XX)]
    [InlineData("AB-445-C", "AB445C", "AB-445-C", DutchLicensePlatePattern.XX999X)]
    [InlineData("ABC-44-D", "ABC44D", "ABC-44-D", DutchLicensePlatePattern.XXX99X)]
    [InlineData("K-445-C", "K445C", "K-445-C", DutchLicensePlatePattern.X999X)]
    [InlineData("1-ABC-44", "1ABC44", "1-ABC-44", DutchLicensePlatePattern.Num9XXX99)]
    public void Create_ValidHistoricalPlate_Success(
        string input, 
        string expectedStorage, 
        string expectedDisplay, 
        DutchLicensePlatePattern expectedPattern)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal(expectedStorage, plate.StorageValue);
        Assert.Equal(expectedDisplay, plate.DisplayValue);
        Assert.Equal(expectedPattern, plate.Pattern);
    }

    [Theory]
    [InlineData("k-445-pd")]
    [InlineData("K445PD")]
    [InlineData("k 445 pd")]
    [InlineData("  K-445-PD  ")]
    public void Create_HistoricalPlateVariations_NormalizesCorrectly(string input)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal("K445PD", plate.StorageValue);
        Assert.Equal("K-445-PD", plate.DisplayValue);
    }

    [Fact]
    public void Create_HistoricalPlate_CorrectPattern()
    {
        // Arrange & Act
        var plate = DutchLicensePlate.Create("K-445-PD");

        // Assert
        Assert.Equal(DutchLicensePlatePattern.X999XX, plate.Pattern);
    }

    [Theory]
    [InlineData("K-445-PD", "K-445-PD")]   // X-999-XX: 1-3-2
    [InlineData("AB-445-CD", "AB-445-CD")] // XX-999-XX: 2-3-2
    [InlineData("K-44-PD", "K-44-PD")]     // X-99-XX: 1-2-2
    [InlineData("AB-445-C", "AB-445-C")]   // XX-999-X: 2-3-1
    [InlineData("ABC-44-D", "ABC-44-D")]   // XXX-99-X: 3-2-1
    [InlineData("K-445-C", "K-445-C")]     // X-999-X: 1-3-1
    [InlineData("1-ABC-44", "1-ABC-44")]   // 9-XXX-99: 1-3-2
    public void Create_HistoricalPlate_CorrectDisplayFormat(string input, string expectedDisplay)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal(expectedDisplay, plate.DisplayValue);
    }

    #endregion

    #region User Story 3: Edge Case Tests

    [Fact]
    public void Create_ShortestHistoricalPlate_Success()
    {
        // Arrange - X-99-XX pattern (5 characters)
        var input = "K-44-PD";

        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal("K44PD", plate.StorageValue);
        Assert.Equal("K-44-PD", plate.DisplayValue);
        Assert.Equal(DutchLicensePlatePattern.X99XX, plate.Pattern);
        Assert.Equal(5, plate.StorageValue.Length);
    }

    [Fact]
    public void Create_LongestHistoricalPlate_Success()
    {
        // Arrange - XX-999-XX pattern (8 characters)
        var input = "AB-445-CD";

        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal("AB445CD", plate.StorageValue);
        Assert.Equal("AB-445-CD", plate.DisplayValue);
        Assert.Equal(DutchLicensePlatePattern.XX999XX, plate.Pattern);
        Assert.Equal(7, plate.StorageValue.Length);
    }

    [Theory]
    [InlineData("K-AAA-PD")]      // Invalid: should be K-999-PD (digits not letters)
    [InlineData("123-45-67")]     // Invalid: no pattern starts with 3 digits
    [InlineData("XXXXXX")]        // Invalid: 6 letters only
    [InlineData("K-4445-PD")]     // Invalid: too many digits (4 instead of 3)
    public void Create_InvalidHistoricalPattern_ThrowsException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => DutchLicensePlate.Create(input));
        Assert.Contains("Invalid license plate format", exception.Message);
    }

    [Theory]
    [InlineData("ABCDEFGHI")]     // Invalid: 9 chars - too long
    [InlineData("ABCD")]          // Invalid: 4 chars - too short
    public void Create_InvalidLength_ThrowsException(string input)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => DutchLicensePlate.Create(input));
        Assert.Contains("5-8 characters", exception.Message);
    }

    #endregion

    #region Regression Tests - Modern Plates Still Work

    [Theory]
    [InlineData("AB-12-34", DutchLicensePlatePattern.XX9999)]
    [InlineData("12-34-AB", DutchLicensePlatePattern.Num9999XX)]
    [InlineData("12-AB-34", DutchLicensePlatePattern.Num99XX99)]
    [InlineData("AB-12-CD", DutchLicensePlatePattern.XX99XX)]
    [InlineData("AB-CD-12", DutchLicensePlatePattern.XXXX99)]
    [InlineData("12-AB-CD", DutchLicensePlatePattern.Num99XXXX)]
    public void Create_ExistingModernPlates_StillWork(string input, DutchLicensePlatePattern expectedPattern)
    {
        // Act
        var plate = DutchLicensePlate.Create(input);

        // Assert
        Assert.Equal(expectedPattern, plate.Pattern);
    }

    #endregion
}
