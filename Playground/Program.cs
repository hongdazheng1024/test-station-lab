using Practice.Core;

Console.WriteLine("Hello, World!");

var dmm = new SimulatedDmm(5.0, 0.1, failEveryN: 0);

for (int i = 0; i < 5; i++)
{
    double v = await dmm.MeasureVoltageAsync(CancellationToken.None);
    Console.WriteLine($"Reading {i}: {v}");
}