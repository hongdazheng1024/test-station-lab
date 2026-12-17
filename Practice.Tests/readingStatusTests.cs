using Practice.Core;

namespace Practice.Tests;

public class ReadingStatusTests
{
    [Theory]
    [InlineData(new double[] {1, 2, 3, 4, 5}, 5, 1, 5, 3, 1.5811)]
    [InlineData(new double[] {5, 5, 5}, 3, 5, 5, 5, 0)]
    [InlineData(new double[] {-1, 1}, 2, -1, 1, 0, 1.4142)]
    [InlineData(new double[] { 4.98 },          1, 4.98, 4.98, 4.98, 0)]

    public void ComputeReadingStats_ValidReadings_ReturnsCorrectStats(double[] readings, int expectedCount, double expectedMin, double expectedMax, double expectedMean, double expectedStdDev)
    {
        var stats = Class1.Compute(readings);

        Assert.Equal(expectedCount, stats.Count);
        Assert.Equal(expectedMin, stats.Min, precision: 4);
        Assert.Equal(expectedMax, stats.Max, precision: 4);
        Assert.Equal(expectedMean, stats.Mean, precision: 4);
        Assert.Equal(expectedStdDev, stats.StdDev, precision: 4);
    }
}