using Practice.Core;

namespace Practice.Tests;

public class TempConversionTests
{
    [Theory]
    [InlineData(0, TempUnit.C, TempUnit.F, 32)]
    [InlineData(100, TempUnit.C, TempUnit.F, 212)]
    [InlineData(-40, TempUnit.C, TempUnit.F, -40)]
    [InlineData(32, TempUnit.F, TempUnit.C, 0)]
    [InlineData(212, TempUnit.F, TempUnit.C, 100)]
    [InlineData(-40, TempUnit.F, TempUnit.C, -40)]
    [InlineData(0, TempUnit.C, TempUnit.K, 273.15)]
    [InlineData(100, TempUnit.C, TempUnit.K, 373.15)]
    [InlineData(-273.15, TempUnit.C, TempUnit.K, 0)]
    [InlineData(32, TempUnit.F, TempUnit.K, 273.15)]
    [InlineData(373.15, TempUnit.K, TempUnit.F, 212)]
    public void Convert_ValidConversions_ReturnsExpected(double value, TempUnit from, TempUnit to, double expected)
    {
        double result = Temp.Convert(value, from, to);
        Assert.Equal(expected, result, precision: 5);
    }

    [Theory]
    [InlineData(-10000, TempUnit.K, TempUnit.C, typeof(ArgumentOutOfRangeException))]
    public void Convert_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException(double value, TempUnit from, TempUnit to, Type expectedException)
    {
        var exception = Assert.Throws(expectedException, () => Temp.Convert(value, from, to));
        Assert.IsType(expectedException, exception);
    }

    [Theory]
    [InlineData(-459.67, TempUnit.F, TempUnit.C, -273.15)]
    [InlineData(0, TempUnit.K, TempUnit.C, -273.15)]
    public void Convert_ExactlyAbsoluteZero_DoesNotThrow(double value, TempUnit from, TempUnit to, double expected)
    {
        double result = Temp.Convert(value, from, to);
        Assert.Equal(expected, result, precision: 5);
    }
   
    [Theory]
    [InlineData(double.PositiveInfinity, TempUnit.C, TempUnit.F)]
    [InlineData(double.NegativeInfinity, TempUnit.C, TempUnit.F)]
    [InlineData(double.NaN, TempUnit.C, TempUnit.F)]
    public void Convert_NonFiniteValue_ThrowsArgumentException(double value, TempUnit from, TempUnit to)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Temp.Convert(value, from, to));
    }

    [Theory]
    [InlineData(0, TempUnit.C, TempUnit.C)]
    [InlineData(100, TempUnit.F, TempUnit.F)]
    [InlineData(273.15, TempUnit.K, TempUnit.K)]
    public void Convert_SameUnit_ReturnsSameValue(double value, TempUnit from, TempUnit to)
    {
        double result = Temp.Convert(value, from, to);
        Assert.Equal(value, result, precision: 5);
    }

    [Theory]
    [InlineData(100, TempUnit.C, TempUnit.K)]
    [InlineData(-40, TempUnit.C, TempUnit.F)]
    [InlineData(98.6, TempUnit.F, TempUnit.K)]
    [InlineData(0, TempUnit.K, TempUnit.F)]
    public void Convert_RoundTrip_ReturnsOriginalValue(double value, TempUnit from, TempUnit to)
    {
        double converted = Temp.Convert(value, from, to);
        double roundTrip = Temp.Convert(converted, to, from);
        Assert.Equal(value, roundTrip, precision: 5);
    }

    [Fact]
    public void Convert_InvalidUnit_Throws()
    => Assert.ThrowsAny<ArgumentException>(() => Temp.Convert(5, (TempUnit)99, TempUnit.C));
}