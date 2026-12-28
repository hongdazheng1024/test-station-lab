using Practice.Core;

namespace Practice.Tests;

public class CheckLimitTests
{
    [Theory]
    [InlineData(5, 0, 10)]
    [InlineData(0, 0, 10)]
    [InlineData(10, 0, 10)]
    [InlineData(10, 10, 10)]
    public void CheckLimits_WithinRange_ReturnsTrue(double value, double low, double high)
    {
        bool result = Limits.CheckLimits(value, low, high);
        Assert.True(result);
    }

    [Theory]
    [InlineData(-0.001, 0, 10)]
    [InlineData(10.001, 0, 10)]
    public void CheckLimits_OutOfRange_ReturnsFalse(double value, double low, double high)
    {
        bool result = Limits.CheckLimits(value, low, high);
        Assert.False(result);
    }

    [Theory]
    [InlineData(double.NaN, 0, 10)]
    [InlineData(double.PositiveInfinity, 0, 10)]
    [InlineData(double.NegativeInfinity, 0, 10)]
    public void CheckLimits_NaNOrInfiniteValue_ReturnsFalse(double value, double low, double high)
    {
        bool result = Limits.CheckLimits(value, low, high);
        Assert.False(result);
    }

    [Theory]
    [InlineData(5, 10, 0, 5001, "greater than")]
    [InlineData(5, double.NaN, 10, 5002, "finite numbers")]
    public void CheckLimits_ReversedOrNonFiniteLimits_ThrowsStationException(double value, double low, double high, int expectedCode, string expectedMessagePart)
    {

        var ex = Assert.Throws<StationException>(() => Limits.CheckLimits(value, low, high));

        Assert.Equal(expectedCode, ex.Code);
        Assert.Contains(expectedMessagePart, ex.Message);
    }

    [Fact]
    public void Validate_WithStepName_MessageStartsWithStepName()
    {
        var ex = Assert.Throws<StationException>(() => Limits.Validate(10, 0, "Vcc5"));
        Assert.StartsWith("Step Vcc5: ", ex.Message);
    }
}