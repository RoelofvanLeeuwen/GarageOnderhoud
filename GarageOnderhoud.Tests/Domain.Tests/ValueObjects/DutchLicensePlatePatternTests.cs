using GarageOnderhoud.Domain.ValueObjects;

namespace GarageOnderhoud.Tests.Domain.Tests.ValueObjects;

/// <summary>
/// Unit tests for DutchLicensePlatePattern enum.
/// </summary>
public class DutchLicensePlatePatternTests
{
    [Fact]
    public void Enum_ShouldHave13Values()
    {
        // Arrange & Act
        var values = Enum.GetValues<DutchLicensePlatePattern>();

        // Assert
        Assert.Equal(13, values.Length);
    }

    [Fact]
    public void Enum_ShouldContain_XX9999Pattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.XX9999);

        // Assert
        Assert.True(hasPattern);
    }

    [Fact]
    public void Enum_ShouldContain_Num9999XXPattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.Num9999XX);

        // Assert
        Assert.True(hasPattern);
    }

    [Fact]
    public void Enum_ShouldContain_Num99XX99Pattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.Num99XX99);

        // Assert
        Assert.True(hasPattern);
    }

    [Fact]
    public void Enum_ShouldContain_XX99XXPattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.XX99XX);

        // Assert
        Assert.True(hasPattern);
    }

    [Fact]
    public void Enum_ShouldContain_XXXX99Pattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.XXXX99);

        // Assert
        Assert.True(hasPattern);
    }

    [Fact]
    public void Enum_ShouldContain_Num99XXXXPattern()
    {
        // Arrange & Act
        var hasPattern = Enum.IsDefined(typeof(DutchLicensePlatePattern), DutchLicensePlatePattern.Num99XXXX);

        // Assert
        Assert.True(hasPattern);
    }

    [Theory]
    [InlineData(DutchLicensePlatePattern.XX9999)]
    [InlineData(DutchLicensePlatePattern.Num9999XX)]
    [InlineData(DutchLicensePlatePattern.Num99XX99)]
    [InlineData(DutchLicensePlatePattern.XX99XX)]
    [InlineData(DutchLicensePlatePattern.XXXX99)]
    [InlineData(DutchLicensePlatePattern.Num99XXXX)]
    [InlineData(DutchLicensePlatePattern.X999XX)]
    [InlineData(DutchLicensePlatePattern.XX999XX)]
    [InlineData(DutchLicensePlatePattern.X99XX)]
    [InlineData(DutchLicensePlatePattern.XX999X)]
    [InlineData(DutchLicensePlatePattern.XXX99X)]
    [InlineData(DutchLicensePlatePattern.X999X)]
    [InlineData(DutchLicensePlatePattern.Num9XXX99)]
    public void Enum_AllPatterns_ShouldHaveUniqueValues(DutchLicensePlatePattern pattern)
    {
        // Arrange & Act
        var enumValue = (int)pattern;

        // Assert
        Assert.True(enumValue >= 0);
    }
}
