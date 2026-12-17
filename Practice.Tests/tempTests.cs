using Practice.Core;

namespace Practice.Tests;

public class TempConversionTests
{
    [Theory]
    [InlineData(0, Class1.TempUnit.C, Class1.TempUnit.F, 32)]
    [InlineData(100, Class1.TempUnit.C, Class1.TempUnit.F, 212)]
    [InlineData(-40, Class1.TempUnit.C, Class1.TempUnit.F, -40)]
    [InlineData(32, Class1.TempUnit.F, Class1.TempUnit.C, 0)]
    [InlineData(212, Class1.TempUnit.F, Class1.TempUnit.C, 100)]
    [InlineData(-40, Class1.TempUnit.F, Class1.TempUnit.C, -40)]
    [InlineData(0, Class1.TempUnit.C, Class1.TempUnit.K, 273.15)]
    [InlineData(100, Class1.TempUnit.C, Class1.TempUnit.K, 373.15)]
    [InlineData(-273.15, Class1.TempUnit.C, Class1.TempUnit.K, 0)]
    [InlineData(32, Class1.TempUnit.F, Class1.TempUnit.K, 273.15)]
    [InlineData(373.15, Class1.TempUnit.K, Class1.TempUnit.F, 212)]
    public void Convert_ValidConversions_ReturnsExpected(double value, Class1.TempUnit from, Class1.TempUnit to, double expected)
    {
        double result = Class1.Convert(value, from, to);
        Assert.Equal(expected, result, precision: 5);
    }

    [Theory]
    [InlineData(-10000, Class1.TempUnit.K, Class1.TempUnit.C, typeof(ArgumentOutOfRangeException))]
    public void Convert_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException(double value, Class1.TempUnit from, Class1.TempUnit to, Type expectedException)
    {
        var exception = Assert.Throws(expectedException, () => Class1.Convert(value, from, to));
        Assert.IsType(expectedException, exception);
    }

    [Theory]
    [InlineData(-459.67, Class1.TempUnit.F, Class1.TempUnit.C, -273.15)]
    [InlineData(0, Class1.TempUnit.K, Class1.TempUnit.C, -273.15)]
    public void Convert_ExactlyAbsoluteZero_DoesNotThrow(double value, Class1.TempUnit from, Class1.TempUnit to, double expected)
    {
        double result = Class1.Convert(value, from, to);
        Assert.Equal(expected, result, precision: 5);
    }
   
    [Theory]
    [InlineData(double.PositiveInfinity, Class1.TempUnit.C, Class1.TempUnit.F)]
    [InlineData(double.NegativeInfinity, Class1.TempUnit.C, Class1.TempUnit.F)]
    [InlineData(double.NaN, Class1.TempUnit.C, Class1.TempUnit.F)]
    public void Convert_NonFiniteValue_ThrowsArgumentException(double value, Class1.TempUnit from, Class1.TempUnit to)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Class1.Convert(value, from, to));
    }

    [Theory]
    [InlineData(0, Class1.TempUnit.C, Class1.TempUnit.C)]
    [InlineData(100, Class1.TempUnit.F, Class1.TempUnit.F)]
    [InlineData(273.15, Class1.TempUnit.K, Class1.TempUnit.K)]
    public void Convert_SameUnit_ReturnsSameValue(double value, Class1.TempUnit from, Class1.TempUnit to)
    {
        double result = Class1.Convert(value, from, to);
        Assert.Equal(value, result, precision: 5);
    }

    [Theory]
    [InlineData(100, Class1.TempUnit.C, Class1.TempUnit.K)]
    [InlineData(-40, Class1.TempUnit.C, Class1.TempUnit.F)]
    [InlineData(98.6, Class1.TempUnit.F, Class1.TempUnit.K)]
    [InlineData(0, Class1.TempUnit.K, Class1.TempUnit.F)]
    public void Convert_RoundTrip_ReturnsOriginalValue(double value, Class1.TempUnit from, Class1.TempUnit to)
    {
        double converted = Class1.Convert(value, from, to);
        double roundTrip = Class1.Convert(converted, to, from);
        Assert.Equal(value, roundTrip, precision: 5);
    }

    [Fact]
    public void Convert_InvalidUnit_Throws()
    => Assert.ThrowsAny<ArgumentException>(() => Class1.Convert(5, (Class1.TempUnit)99, Class1.TempUnit.C));
}