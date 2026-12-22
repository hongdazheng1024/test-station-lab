using Practice.Core;

namespace Practice.Tests;

public class SimulatedDmmTests
{
    [Fact]
    public async Task Measure_ReturnsValueWithinNoise()
    {
        var dmm = new SimulatedDmm(5, 0.1);
        for(int i = 0; i < 100; i++)
        {
            double reading = await dmm.MeasureVoltageAsync(CancellationToken.None);
            Assert.InRange(reading, 4.9, 5.1);
        }
    }

    [Fact]
    public async Task Measure_CancelledToken_Throws()
    {
        var dmm = new SimulatedDmm(5.0, 0.1);
        var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => dmm.MeasureVoltageAsync(cts.Token));
        Assert.Equal(0, dmm.CallCount);
    }

    [Fact]
    public async Task Measure_SameSeed_ReturnsValuesInSequence()
    {
        double nominal = 5.0;
        double noise =   0.1;
        int seed = 5;
        var dmm1 = new SimulatedDmm(nominal, noise, 0, seed);
        var dmm2 = new SimulatedDmm(nominal, noise, 0, seed);

        for(int i = 0; i < 100; i++)
        {
            double v1 = await dmm1.MeasureVoltageAsync(CancellationToken.None);
            double v2 = await dmm2.MeasureVoltageAsync(CancellationToken.None);
            Assert.Equal(v1, v2);
        }
    }

    [Fact]
    public async Task Measure_DifferentSeed_ReturnsDifferentValues()
    {
        double nominal = 5.0;
        double noise =   0.1;
        var dmm1 = new SimulatedDmm(nominal, noise, 0, 3);
        var dmm2 = new SimulatedDmm(nominal, noise, 0, 6);

        var seq1 = new List<double>();
        var seq2 = new List<double>();

        for(int i = 0; i < 20; i++)
        {
            seq1.Add(await dmm1.MeasureVoltageAsync(CancellationToken.None));
            seq2.Add(await dmm2.MeasureVoltageAsync(CancellationToken.None));
        }

        Assert.NotEqual(seq1, seq2);
    }

    [Fact]
    public async Task Measure_FailEveryThird_ThrowsIOException()
    {
        int failEveryN = 3;
        var dmm = new SimulatedDmm(5.0, 0.1, failEveryN);

        for(var call = 1; call <= 30; call++)
        {
            if(call % failEveryN == 0)
            {
                await Assert.ThrowsAsync<IOException>(() => dmm.MeasureVoltageAsync(CancellationToken.None));
            }
            else
            {
                double v = await dmm.MeasureVoltageAsync(CancellationToken.None);
                Assert.InRange(v, 4.9, 5.1);
            }
        }
        
        Assert.Equal(30, dmm.CallCount);
    }

    [Theory]
    [InlineData(5.0, -1, 3, 1, 300, "noise")]
    [InlineData(5.0, double.NaN, 3, 1, 300, "noise")]
    [InlineData(double.NaN, 1, 3, 1, 300, "nominal")]
    [InlineData(5.0, 1, -1, 1, 300, "failEveryN")]
    [InlineData(5.0, 1, 3, 1, -300, "delayMs")]
    public void Construct_InvalidArgument_ThrowArgumentOutOfRangeException(double nominal, double noise, int failEveryN, int seed, int delayMs, string expectedParam)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new SimulatedDmm(nominal, noise, failEveryN, seed, delayMs));
        Assert.Contains(expectedParam, ex.Message);
    }

    [Fact]
    public async Task Measure_CancelledDuringDelay_ThrowsQuickly()
    {
        var cts = new CancellationTokenSource(50);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var dmm = new SimulatedDmm(5.0, 0.1, 3, 1, 1000);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => dmm.MeasureVoltageAsync(cts.Token));
        Assert.True(sw.ElapsedMilliseconds < 500);

    }

    [Fact]
    public async Task Measure_NoiseAsZero_ReturnSameValue()
    {
        var dmm = new SimulatedDmm(5.0, 0);
        
        for(var i = 0; i < 20; i++)
        {
            double v = await dmm.MeasureVoltageAsync(CancellationToken.None);
            Assert.Equal(5.0, v);
        }
    }

    [Fact]
    public async Task Measure_FailEveryZero_NeverThrows()
    {
        var dmm = new SimulatedDmm(5.0, 0.1, failEveryN: 0);

        for (int i = 0; i < 100; i++)
        {
            double v = await dmm.MeasureVoltageAsync(CancellationToken.None);   // throws → test fails here
            Assert.InRange(v, 4.9, 5.1);
        }

        Assert.Equal(100, dmm.CallCount);
    }

    
}