using Practice.Core;

namespace Practice.Tests;

public class ResultSummaryTests
{
    private static List<TestResult> MakeResults(params bool[] passes) =>
    passes.Select((pass, i) => new TestResult($"Test{i + 1}", 0.0, pass)).ToList();
    
    [Theory]
    [InlineData(new[] {true, true, true, true, true, true, false, false, false, false}, "6 of 10 passed", 0.6)]
    [InlineData(new[] { true, true, true },    "3 of 3 passed", 1.0)]
    [InlineData(new[] { false, false, false }, "0 of 3 passed", 0.0)]
    [InlineData(new bool[] { },                "0 of 0 passed", 0.0)]
    public void Summary_And_PassRate(bool[] passes, string expectedSummary, double expectedPassRate)
    {
        var results = MakeResults(passes);
        var summary = Status.Summarize(results);
        var passRate = Status.PassRate(results);

        Assert.Equal(expectedSummary, summary);
        Assert.Equal(expectedPassRate, passRate, precision: 5);
    }

    [Fact]
    public void Summarize_NullResults_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Status.Summarize(null!));
    }

    [Fact]
    public void PassRate_NullResults_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Status.PassRate(null!));
    }

    [Fact]
    public void PassRate_EmptyResults_ReturnsZero()
    {
        var passRate = Status.PassRate(new List<TestResult>());
        Assert.Equal(0.0, passRate);
    }

    [Theory]
    [InlineData(new[] { true, false, false, false, false }, new[] { "Test2", "Test3", "Test4", "Test5" })]
    [InlineData(new[] { false, true, false, true, false },  new[] { "Test1", "Test3", "Test5" })]   // order preserved
    [InlineData(new[] { true, true, true },                 new string[] { })]                     // none fail
    [InlineData(new[] { false, false },                     new[] { "Test1", "Test2" })]           // all fail 
    public void FailedNames_ReturnsFailuresInOriginalOrder(bool[] results, string[] expectedFailedNames)
    {
        var failedNames = Status.FailedNames(MakeResults(results));
        Assert.Equal(expectedFailedNames, failedNames);
    }

    [Fact]
    public void FailedNames_NullResults_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => Status.FailedNames(null!));
    }

    [Fact]
    public void FailedNames_EmptyResults_ReturnsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Status.FailedNames(new List<TestResult>()));
    }
}