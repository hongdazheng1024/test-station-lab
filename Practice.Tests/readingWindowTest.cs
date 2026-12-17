using Practice.Core;

namespace Practice.Tests;

public class ReadingWindowTests
{
    [Fact]
    public void Add_WhenFull_DropsOldestReading()
    {
        var window = new ReadingWindow(3);
        window.Add(1.0);
        window.Add(2.0);
        window.Add(3.0);

        Assert.Equal(3, window.Count);
        Assert.Equal(2.0, window.Average, precision: 5);

        window.Add(4.0); // This should remove the oldest reading (1.0)

        Assert.Equal(3, window.Count);
        Assert.Equal(3.0, window.Average, precision: 5);
    }

    [Fact]
    public void Latest_Returns_Most_Recent_Reading()
    {
        var window = new ReadingWindow(2);
        window.Add(5.0);
        Assert.Equal(5.0, window.Latest);

        window.Add(10.0);
        Assert.Equal(10.0, window.Latest);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Add_NonFinite_Reading_Throws_Exception(double bad)
    {
        var window = new ReadingWindow(2);
        window.Add(1.0); // Add a valid reading first
        Assert.Throws<ArgumentException>(() => window.Add(bad));

        Assert.Equal(1, window.Count); // Ensure the count hasn't changed
        Assert.Equal(1.0, window.Latest); // Ensure the latest reading is still
    }

    [Fact]
    public void Average_NotYetFull_UsesOnlyAddedReadings()
    {
        var window = new ReadingWindow(3);
        window.Add(5.0);

        Assert.Equal(5.0, window.Average, precision: 5);
    }

    [Fact]
    public void Constructor_NonPositiveCapacity_Throws_Exception()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReadingWindow(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReadingWindow(-1));
    }

    [Fact]
    public void NewWindow_IsEmpty()
    {
        var window = new ReadingWindow(5);
        Assert.Equal(0, window.Count);
        Assert.Throws<InvalidOperationException>(() => _ = window.Average );
        Assert.Null(window.Latest);
    }

    [Fact]
    public void Reading_Not_Shared_Between_Windows()
    {
        var window1 = new ReadingWindow(2);
        var window2 = new ReadingWindow(2);

        window1.Add(1.0);

        Assert.Equal(1, window1.Count);
        Assert.Equal(1.0, window1.Latest);

        Assert.Equal(0, window2.Count);
        Assert.Null(window2.Latest);

    }


}