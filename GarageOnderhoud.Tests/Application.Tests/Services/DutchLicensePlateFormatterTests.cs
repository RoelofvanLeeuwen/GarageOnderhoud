using GarageOnderhoud.Application.Services;
using GarageOnderhoud.Domain.ValueObjects;

namespace GarageOnderhoud.Tests.Application.Tests.Services;

/// <summary>
/// Unit tests for DutchLicensePlateFormatter service.
/// </summary>
public class DutchLicensePlateFormatterTests
{
    private readonly DutchLicensePlateFormatter _formatter;

    public DutchLicensePlateFormatterTests()
    {
        _formatter = new DutchLicensePlateFormatter();
    }

    #region FormatForDisplay Tests

    [Theory]
    [InlineData("AB1234", "AB-12-34", DutchLicensePlatePattern.XX9999)]
    [InlineData("1234AB", "12-34-AB", DutchLicensePlatePattern.Num9999XX)]
    [InlineData("12AB34", "12-AB-34", DutchLicensePlatePattern.Num99XX99)]
    [InlineData("AB12CD", "AB-12-CD", DutchLicensePlatePattern.XX99XX)]
    [InlineData("ABCD12", "AB-CD-12", DutchLicensePlatePattern.XXXX99)]
    [InlineData("12ABCD", "12-AB-CD", DutchLicensePlatePattern.Num99XXXX)]
    public void FormatForDisplay_AllPatterns_FormatsCorrectly(
        string input, 
        string expected, 
        DutchLicensePlatePattern pattern)
    {
        // Act
        var result = _formatter.FormatForDisplay(input);

        // Assert
        Assert.Equal(expected, result);
        
        // Also verify pattern detection
        var detectedPattern = _formatter.DetectPattern(input);
        Assert.Equal(pattern, detectedPattern);
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("123456")]
    [InlineData("ABCDEF")]
    public void FormatForDisplay_InvalidPattern_ReturnsUnchanged(string input)
    {
        // Act
        var result = _formatter.FormatForDisplay(input);

        // Assert
        Assert.Equal(input, result); // Graceful degradation
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("   ", "   ")]
    public void FormatForDisplay_NullOrEmpty_ReturnsEmptyOrInput(string? input, string expected)
    {
        // Act
        var result = _formatter.FormatForDisplay(input!);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region TryValidate Tests

    [Theory]
    [InlineData("12-AB-34")]
    [InlineData("12AB34")]
    [InlineData("12ab34")]
    [InlineData("AB-12-CD")]
    [InlineData("AB 12 CD")]
    [InlineData("ab-12-cd")]
    public void TryValidate_ValidInput_ReturnsTrue(string input)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.True(result);
        Assert.Null(errorMessage);
    }

    [Theory]
    [InlineData(null, "License plate cannot be empty")]
    [InlineData("", "License plate cannot be empty")]
    [InlineData("   ", "License plate cannot be empty")]
    public void TryValidate_NullOrEmpty_ReturnsFalseWithError(string? input, string expectedError)
    {
        // Act
        var result = _formatter.TryValidate(input!, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains(expectedError, errorMessage);
    }

    [Theory]
    [InlineData("AB")]       // Too short
    [InlineData("ABCDEFGHI")] // Too long (9 chars)
    public void TryValidate_WrongLength_ReturnsFalseWithError(string input)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains("5-8 characters", errorMessage);
    }

    [Theory]
    [InlineData("123456")]   // All digits
    [InlineData("ABCDEF")]   // All letters
    [InlineData("1A2B3C")]   // Invalid pattern
    public void TryValidate_InvalidPattern_ReturnsFalseWithError(string input)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains("Invalid license plate format", errorMessage);
    }

    [Theory]
    [InlineData("12@AB34")]  // Special character @
    [InlineData("12-A#-34")] // Special character #
    public void TryValidate_SpecialCharacters_ReturnsFalseWithError(string input)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains("invalid characters", errorMessage);
    }

    #endregion

    #region NormalizeInput Tests

    [Theory]
    [InlineData("12-AB-34", "12AB34")]
    [InlineData("12AB34", "12AB34")]
    [InlineData("12ab34", "12AB34")]
    [InlineData("AB 12 CD", "AB12CD")]
    [InlineData("ab-12-cd", "AB12CD")]
    [InlineData("  AB - 12 - CD  ", "AB12CD")]
    public void NormalizeInput_VariousFormats_NormalizesCorrectly(string input, string expected)
    {
        // Act
        var result = _formatter.NormalizeInput(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    public void NormalizeInput_NullOrEmpty_ReturnsEmpty(string? input, string expected)
    {
        // Act
        var result = _formatter.NormalizeInput(input!);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void NormalizeInput_DoesNotValidate_ReturnsNormalizedInvalidInput()
    {
        // Arrange
        var invalidInput = "invalid123";

        // Act
        var result = _formatter.NormalizeInput(invalidInput);

        // Assert
        Assert.Equal("INVALID123", result); // Normalized but still invalid
    }

    #endregion

    #region DetectPattern Tests

    [Theory]
    [InlineData("AB1234", DutchLicensePlatePattern.XX9999)]
    [InlineData("1234AB", DutchLicensePlatePattern.Num9999XX)]
    [InlineData("12AB34", DutchLicensePlatePattern.Num99XX99)]
    [InlineData("AB12CD", DutchLicensePlatePattern.XX99XX)]
    [InlineData("ABCD12", DutchLicensePlatePattern.XXXX99)]
    [InlineData("12ABCD", DutchLicensePlatePattern.Num99XXXX)]
    public void DetectPattern_AllValidPatterns_ReturnsCorrectPattern(
        string input, 
        DutchLicensePlatePattern expected)
    {
        // Act
        var result = _formatter.DetectPattern(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("123456")]
    [InlineData("ABCDEF")]
    [InlineData("1A2B3C")]
    public void DetectPattern_InvalidPatterns_ReturnsNull(string input)
    {
        // Act
        var result = _formatter.DetectPattern(input);

        // Assert
        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("12AB3")]  // Wrong length
    public void DetectPattern_NullOrWrongLength_ReturnsNull(string? input)
    {
        // Act
        var result = _formatter.DetectPattern(input!);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region Integration Tests

    [Fact]
    public void Integration_ValidateNormalizeFormat_WorksTogether()
    {
        // Arrange
        var input = "12-ab-34";

        // Act
        var isValid = _formatter.TryValidate(input, out var error);
        var normalized = _formatter.NormalizeInput(input);
        var formatted = _formatter.FormatForDisplay(normalized);
        var pattern = _formatter.DetectPattern(normalized);

        // Assert
        Assert.True(isValid);
        Assert.Null(error);
        Assert.Equal("12AB34", normalized);
        Assert.Equal("12-AB-34", formatted);
        Assert.Equal(DutchLicensePlatePattern.Num99XX99, pattern);
    }

    [Fact]
    public void Integration_InvalidInput_HandledGracefully()
    {
        // Arrange
        var input = "invalid";

        // Act
        var isValid = _formatter.TryValidate(input, out var error);
        var normalized = _formatter.NormalizeInput(input);
        var formatted = _formatter.FormatForDisplay(normalized);
        var pattern = _formatter.DetectPattern(normalized);

        // Assert
        Assert.False(isValid);
        Assert.NotNull(error);
        Assert.Equal("INVALID", normalized);
        Assert.Equal("INVALID", formatted); // Graceful degradation
        Assert.Null(pattern);
    }

    #endregion

    #region User Story 2: View and Search Historical Plates

    [Theory]
    [InlineData("k-445-pd", "K445PD")]
    [InlineData("K-445-PD", "K445PD")]
    [InlineData("K445PD", "K445PD")]
    [InlineData("k 445 pd", "K445PD")]
    [InlineData("AB-445-CD", "AB445CD")]
    [InlineData("ab445cd", "AB445CD")]
    public void NormalizeInput_HistoricalPlates_ConsistentStorage(string input, string expectedNormalized)
    {
        // Act
        var normalized = _formatter.NormalizeInput(input);

        // Assert
        Assert.Equal(expectedNormalized, normalized);
        
        // Verify it validates correctly
        var isValid = _formatter.TryValidate(input, out var error);
        Assert.True(isValid);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("AB1234", "AB-12-34")]      // Modern: XX-99-99
    [InlineData("K445PD", "K-445-PD")]      // Historical: X-999-XX
    [InlineData("1234AB", "12-34-AB")]      // Modern: 99-99-XX
    [InlineData("AB445CD", "AB-445-CD")]    // Historical: XX-999-XX
    [InlineData("12AB34", "12-AB-34")]      // Modern: 99-XX-99
    [InlineData("K44PD", "K-44-PD")]        // Historical: X-99-XX
    [InlineData("AB12CD", "AB-12-CD")]      // Modern: XX-99-XX
    [InlineData("ABC44D", "ABC-44-D")]      // Historical: XXX-99-X
    public void FormatForDisplay_MixedPlateTypes_CorrectFormatting(string input, string expected)
    {
        // Act
        var result = _formatter.FormatForDisplay(input);

        // Assert
        Assert.Equal(expected, result);
        
        // Verify the normalized input is valid
        var isValid = _formatter.TryValidate(input, out _);
        Assert.True(isValid);
    }

    #endregion

    #region Performance Tests

    [Fact]
    public void Performance_FormatForDisplay_CompletesWithin5ms()
    {
        // Arrange
        var input = "12AB34";
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Act
        for (int i = 0; i < 100; i++)
        {
            _formatter.FormatForDisplay(input);
        }
        stopwatch.Stop();

        // Assert
        var avgTime = stopwatch.ElapsedMilliseconds / 100.0;
        Assert.True(avgTime < 5, $"Average time: {avgTime}ms (expected <5ms)");
    }

    [Fact]
    public void Performance_TryValidate_CompletesWithin10ms()
    {
        // Arrange
        var input = "12-AB-34";
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Act
        for (int i = 0; i < 100; i++)
        {
            _formatter.TryValidate(input, out _);
        }
        stopwatch.Stop();

        // Assert
        var avgTime = stopwatch.ElapsedMilliseconds / 100.0;
        Assert.True(avgTime < 10, $"Average time: {avgTime}ms (expected <10ms)");
    }

    #endregion

    #region Thread Safety Tests

    [Fact]
    public void ThreadSafety_MultipleThreads_CanUseFormatterConcurrently()
    {
        // Arrange
        var inputs = new[] { "12AB34", "AB1234", "1234AB", "AB12CD", "ABCD12", "12ABCD" };
        var tasks = new List<Task<string>>();

        // Act
        foreach (var input in inputs)
        {
            tasks.Add(Task.Run(() => _formatter.FormatForDisplay(input)));
        }
        Task.WaitAll(tasks.ToArray());

        // Assert
        Assert.All(tasks, task => Assert.NotNull(task.Result));
        Assert.Equal("12-AB-34", tasks[0].Result);
    }

    #endregion

    #region Historical Pattern Tests (User Story 1)

    [Theory]
    [InlineData("K-445-PD")]
    [InlineData("AB-445-CD")]
    [InlineData("K-44-PD")]
    [InlineData("AB-445-C")]
    [InlineData("ABC-44-D")]
    [InlineData("K-445-C")]
    [InlineData("1-ABC-44")]
    public void TryValidate_ValidHistoricalPlate_ReturnsTrue(string input)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.True(result);
        Assert.Null(errorMessage);
    }

    [Theory]
    [InlineData("k-445-pd", "K-445-PD")]
    [InlineData("K445PD", "K-445-PD")]
    [InlineData("k 445 pd", "K-445-PD")]
    public void TryValidate_HistoricalPlate_VariousFormats(string input, string expectedDisplay)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);
        var normalized = _formatter.NormalizeInput(input);
        var formatted = _formatter.FormatForDisplay(normalized);

        // Assert
        Assert.True(result);
        Assert.Null(errorMessage);
        Assert.Equal(expectedDisplay, formatted);
    }

    [Theory]
    [InlineData("K445PD", DutchLicensePlatePattern.X999XX)]
    [InlineData("AB445CD", DutchLicensePlatePattern.XX999XX)]
    [InlineData("K44PD", DutchLicensePlatePattern.X99XX)]
    [InlineData("AB445C", DutchLicensePlatePattern.XX999X)]
    [InlineData("ABC44D", DutchLicensePlatePattern.XXX99X)]
    [InlineData("K445C", DutchLicensePlatePattern.X999X)]
    [InlineData("1ABC44", DutchLicensePlatePattern.Num9XXX99)]
    public void DetectPattern_HistoricalPlates_ReturnsCorrectPattern(string input, DutchLicensePlatePattern expected)
    {
        // Act
        var result = _formatter.DetectPattern(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("K445PD", "K-445-PD")]     // X-999-XX: 1-3-2
    [InlineData("AB445CD", "AB-445-CD")]   // XX-999-XX: 2-3-2
    [InlineData("K44PD", "K-44-PD")]       // X-99-XX: 1-2-2
    [InlineData("AB445C", "AB-445-C")]     // XX-999-X: 2-3-1
    [InlineData("ABC44D", "ABC-44-D")]     // XXX-99-X: 3-2-1
    [InlineData("K445C", "K-445-C")]       // X-999-X: 1-3-1
    [InlineData("1ABC44", "1-ABC-44")]     // 9-XXX-99: 1-3-2
    public void FormatForDisplay_HistoricalPlates_CorrectDashPlacement(string input, string expected)
    {
        // Act
        var result = _formatter.FormatForDisplay(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryValidate_InvalidLength_CorrectErrorMessage()
    {
        // Arrange
        var input = "ABCDEFGHI"; // 9 chars - too long

        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains("5-8 characters", errorMessage);
    }

    #endregion

    #region User Story 3: Batch Import Mixed Formats

    [Fact]
    public void TryValidate_BatchHistoricalPlates_AllValidate()
    {
        // Arrange - All 13 pattern examples
        var plates = new[]
        {
            // Modern patterns (6 Sidecode)
            "AB-12-34",   // XX-99-99
            "12-34-AB",   // 99-99-XX
            "12-AB-34",   // 99-XX-99
            "AB-12-CD",   // XX-99-XX
            "AB-CD-12",   // XX-XX-99
            "12-AB-CD",   // 99-XX-XX
            
            // Historical patterns (7)
            "K-445-PD",   // X-999-XX
            "AB-445-CD",  // XX-999-XX
            "K-44-PD",    // X-99-XX
            "AB-445-C",   // XX-999-X
            "ABC-44-D",   // XXX-99-X
            "K-445-C",    // X-999-X
            "1-ABC-44"    // 9-XXX-99
        };

        // Act & Assert
        foreach (var plate in plates)
        {
            var isValid = _formatter.TryValidate(plate, out var error);
            Assert.True(isValid, $"Plate '{plate}' should be valid but got error: {error}");
            Assert.Null(error);
        }
    }

    [Fact]
    public void TryValidate_MixedModernAndHistorical_AllValidate()
    {
        // Arrange - Mix of modern and historical plates
        var mixedBatch = new[]
        {
            "AB-12-34",   // Modern
            "K-445-PD",   // Historical
            "12-AB-CD",   // Modern
            "ABC-44-D",   // Historical
            "AB-CD-12",   // Modern
            "1-ABC-44",   // Historical
        };

        // Act
        var validCount = 0;
        var invalidCount = 0;

        foreach (var plate in mixedBatch)
        {
            if (_formatter.TryValidate(plate, out _))
                validCount++;
            else
                invalidCount++;
        }

        // Assert
        Assert.Equal(6, validCount);
        Assert.Equal(0, invalidCount);
    }

    [Theory]
    [InlineData("K-AAA-PD", "Invalid license plate format")]
    [InlineData("123-45-67", "Invalid license plate format")]
    [InlineData("ABCDEFGH", "Invalid license plate format")]
    public void TryValidate_InvalidHistoricalPlate_CorrectErrorMessage(string input, string expectedErrorSubstring)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotNull(errorMessage);
        Assert.Contains(expectedErrorSubstring, errorMessage);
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
    public void TryValidate_ModernPlates_StillValidate(string input, DutchLicensePlatePattern expectedPattern)
    {
        // Act
        var result = _formatter.TryValidate(input, out var errorMessage);
        var normalized = _formatter.NormalizeInput(input);
        var pattern = _formatter.DetectPattern(normalized);

        // Assert
        Assert.True(result);
        Assert.Null(errorMessage);
        Assert.Equal(expectedPattern, pattern);
    }

    #endregion
}
