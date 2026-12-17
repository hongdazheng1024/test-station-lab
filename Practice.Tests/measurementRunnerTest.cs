using Practice.Core;

namespace Practice.Tests;
public class MeasurementRunnerTests
{
    [Fact]
    public void TryMeasurement_ReturnsValue()
    {
        var runner = new MeasurementRunner("DMM");
        var result = runner.TryMeasure(() => 4.98, out var v, out var err);

        Assert.True(result);
        Assert.Null(err);
        Assert.Equal(4.98, v, precision: 5);
        Assert.Equal(1, runner.Attempts);
    }

    [Fact]
    public void TryMeasurement_NullMeasure_ThrowArgumentNullException()
    {
        var runner = new MeasurementRunner("DMM");
        var ex = Assert.Throws<ArgumentNullException>(() => runner.TryMeasure(null!, out _, out _));

        Assert.Equal("measure", ex.ParamName);
        Assert.Equal(0, runner.Attempts);
    }

    public static TheoryData<Exception, string> ExpectedFailures => new()
    {
        { new IOException("No reply"),                 "No reply" },
        { new TimeoutException("No response after 2s"), "timed out" },
        { new InstrumentException("PSU", 5201, "Instrument Exception of PSU 5201"), "Instrument Exception"},
        { new TimeoutException(),                      "timed out" },   // default message
    };

    [Theory]
    [MemberData(nameof(ExpectedFailures))]
    public void TryMeasure_ExpectedFailure_ReturnsFalseWithError(Exception thrown, string expectedText)
    {
        var runner = new MeasurementRunner("PSU");

        bool ok = runner.TryMeasure(() => throw thrown, out var value, out var error);

        Assert.False(ok);
        Assert.Equal(0.0, value);
        Assert.NotNull(error);
        Assert.Contains(expectedText, error);
        Assert.Equal(1, runner.Attempts);
    }

    [Fact]
    public void TryMeasure_UnexpectedException_PropagatesAndCountsAttempt()
    {
        var runner = new MeasurementRunner("DMM");

        Assert.Throws<InvalidOperationException>(
            () => runner.TryMeasure(() => throw new InvalidOperationException("bug"), out _, out _));

        Assert.Equal(1, runner.Attempts);
    }

    [Fact]
    public void TryMeasure_MultipleUnexpectedException_ReturnFalse()
    {
        var runner = new MeasurementRunner("DMM");
        runner.TryMeasure(() => 4.98, out _, out _);
        runner.TryMeasure(() => throw new IOException("No reply"), out _, out _);
        runner.TryMeasure(() => 4.98, out _, out _);

        Assert.Equal(3, runner.Attempts);
    }

}