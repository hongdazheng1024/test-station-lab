using Practice.Core;

namespace Practice.Tests;

public class LimitTableTests
{
    [Fact]
    public void Set_And_Get_Limits_WorksCorrectly()
    {
        var limitTable = new LimitTable();
        limitTable.Set("5V Rail", 4.75, 5.25);

        Assert.Equal((4.75, 5.25), limitTable.Get("5V Rail"));
    }

    [Fact]
    public void Get_Limits_With_DifferentCase_WorksCorrectly()
    {
        var limitTable = new LimitTable();
        limitTable.Set("5V Rail", 4.75, 5.25);

        var (low2, high2) = limitTable.Get("5v rail");
        Assert.Equal((4.75, 5.25), (low2, high2));

        var (low3, high3) = limitTable.Get("5V RAIL");
        Assert.Equal((4.75, 5.25), (low3, high3));
    }

    [Fact]
    public void Return_Latest_Limits_For_StepName()
    {
        var limitTable = new LimitTable();
        limitTable.Set("5V Rail", 4.75, 5.25);
        limitTable.Set("5V Rail", 4.80, 5.20); // Update limits

        Assert.Equal((4.80, 5.20), limitTable.Get("5V Rail"));
    }

    [Fact]
    public void Set_InvalidLimits_KeepsPreviousLimits()
    {
        var table = new LimitTable();
        table.Set("5V Rail", 4.75, 5.25);

        var ex = Assert.Throws<StationException>(() => table.Set("5V Rail", 5.25, 4.75));

        Assert.Equal(5001, ex.Code);

        Assert.Equal((4.75, 5.25), table.Get("5V Rail"));   // still the old limits
    }

    [Fact]
    public void Remove_Limits_WorksCorrectly()
    {
        var limitTable = new LimitTable();
        limitTable.Set("5V Rail", 4.75, 5.25);
    
        var result = limitTable.Remove("5V Rail");
        Assert.True(result);

        Assert.Throws<KeyNotFoundException>(() => limitTable.Get("5V Rail"));

        Assert.False(limitTable.Remove("5V Rail")); // Already removed
    }

    [Theory]
    [InlineData("5V Rail", double.PositiveInfinity, 5.25)]
    [InlineData("5V Rail", 4.75, double.NaN)]
    public void Invalid_Limits_Throws_Exception(string stepName, double low, double high)
    {
        var ex = Assert.Throws<Practice.Core.StationException>(() => new LimitTable().Set(stepName, low, high));
        Assert.Equal(5002, ex.Code);
    }

    [Fact]
    public void Get_Nonexistent_StepName_Throws_Exception()
    {
        var limitTable = new LimitTable();
        var ex = Assert.Throws<KeyNotFoundException>(() => limitTable.Get("12V Rail"));
        Assert.Contains("12V Rail", ex.Message);
        
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Get_InvalidStepName_Throws(string? stepName)
        => Assert.Throws<ArgumentException>(() => new LimitTable().Get(stepName));

    [Fact]
    public void Two_LimitTables_Are_Independent()
    {
        var limitTable1 = new LimitTable();
        var limitTable2 = new LimitTable();

        limitTable1.Set("5V Rail", 4.75, 5.25);
        limitTable2.Set("5V Rail", 4.80, 5.20);

        Assert.Equal((4.75, 5.25), limitTable1.Get("5V Rail"));
        Assert.Equal((4.80, 5.20), limitTable2.Get("5V Rail"));

    }

}