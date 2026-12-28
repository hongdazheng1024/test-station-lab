using System.Globalization;

namespace Practice.Core;

public record TestResult(string Name, double Value, bool Pass);

public struct PointS { public double X; }
public class  PointC { public double X; }

public enum TempUnit { C, F, K }

public record ReadingStats(int Count, double Min, double Max, double Mean, double StdDev);

public class ReadingWindow
{
    private readonly Queue<double> _readings = new Queue<double>();
    private double? _latest;
    public int Capacity { get; }
    public int Count => _readings.Count;
    public double Average => _readings.Count > 0 ? _readings.Average() : throw new InvalidOperationException("No readings yet.");
    public double? Latest => _latest;

    public ReadingWindow(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        }
        Capacity = capacity;
    }

    public void Add(double reading)
    {
        if(!double.IsFinite(reading))
        {
            throw new ArgumentException("Reading must be a finite number.", nameof(reading));
        }
        if (_readings.Count == Capacity)
        {
            _readings.Dequeue();
        }
        _readings.Enqueue(reading);
        _latest = reading;
    }
}

public class StationException(int code, string message, Exception? inner = null)
    : Exception(message, inner)
{
    public int Code { get; } = code;
}

public class ConfigException(int code, string message, Exception? inner = null)
    : StationException(code, message, inner);

public class InstrumentException(string instrument, int code, string message, Exception? inner = null)
    : StationException(code, message, inner)
{
    public string Instrument { get; } = instrument;
}

public static class StationErrorCodes
{
    // 5000–5099: limits
    public const int LimitsReversed   = 5001;
    public const int LimitsNotFinite  = 5002;

    // 5100–5199: config
    public const int ConfigFileMissing = 5101;
    public const int ConfigKeyMissing  = 5102;
    public const int ConfigBadValue    = 5103;
    public const int ConfigSyntax      = 5104;

    // 5200–5299: instruments
    public const int InstrumentNoReply  = 5201;
    public const int InstrumentBadReply = 5202;
}

public class Readings
{
    public static bool TryParseReading(string? reply, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(reply))
        {
            return false;
        }

       if(double.TryParse(reply.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) && double.IsFinite(parsed))
        {
            value = parsed;
            return true;
        }

        return false;
    }
}

public class Temp
{
    public static double Convert(double value, TempUnit from, TempUnit to)
    {
        const double absoluteZeroCelsius = -273.15;
        if(!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Temperature value must be finite.");
        }

        if(from == to)
        {
            return value;
        }
        double tempInCelsius = from switch
        {
            TempUnit.C => value,
            TempUnit.F => (value - 32) * 5 / 9,
            TempUnit.K => value + absoluteZeroCelsius,
            _ => throw new ArgumentException("Invalid temperature unit", nameof(from))  
        };

        if(tempInCelsius < absoluteZeroCelsius)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Temperature below absolute zero is not physically meaningful.");
        }

        return to switch
        {
            TempUnit.C => tempInCelsius,
            TempUnit.F => (tempInCelsius * 9 / 5) + 32,
            TempUnit.K => tempInCelsius - absoluteZeroCelsius,
            _ => throw new ArgumentException("Invalid temperature unit", nameof(to))  
        };
    }
}

public class Status
{
    public static ReadingStats Compute(IEnumerable<double> readings)
    {
        var readingList = readings.ToList();
        if (readingList.Count == 0)
        {
            throw new ArgumentException("Readings collection cannot be empty.", nameof(readings));
        }

        if (readingList.Any(r => !double.IsFinite(r)))
            throw new ArgumentException("All readings must be finite numbers.", nameof(readings));

        int count = readingList.Count;
        double min = readingList.Min();
        double max = readingList.Max();
        double mean = readingList.Average();
        double stdDev = count - 1 == 0 ? 0 : Math.Sqrt(readingList.Sum(r => Math.Pow(r - mean, 2)) / (count - 1));

        return new ReadingStats(count, min, max, mean, stdDev);
    }

    
    public static int PassCount(IReadOnlyList<TestResult> results)
    {
        return results.Count(r => r.Pass);
    }
    public static string Summarize(IReadOnlyList<TestResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);

        if(results.Any(r => !double.IsFinite(r.Value)))
        {
            throw new ArgumentException("All test result values must be finite numbers.", nameof(results));
        }
        int passCount = PassCount(results);
        return $"{passCount} of {results.Count} passed"; 
    }

    public static double PassRate(IReadOnlyList<TestResult> results)
    {

        ArgumentNullException.ThrowIfNull(results);
        
        if(results.Count == 0) 
        {
            return 0.0; // or throw an exception, depending on how you want to handle this case
        }

        if(results.Any(r => !double.IsFinite(r.Value)))
        {
            throw new ArgumentException("All test result values must be finite numbers.", nameof(results));
        }

        int passCount = PassCount(results);
        return (double)passCount / results.Count;
    }

    public static IEnumerable<string> FailedNames(IReadOnlyList<TestResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);

        if(results.Count == 0)
        {
            throw new ArgumentException("Results collection cannot be empty.", nameof(results));
        }
        if(results.Any(r => !double.IsFinite(r.Value)))
        {
            throw new ArgumentException("All test result values must be finite numbers.", nameof(results));
        }

        return results.Where(r => !r.Pass).Select(r => r.Name);
    }

    public static Dictionary<string, int> FailureCounts(IEnumerable<TestResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);

        var counts = new Dictionary<string, int>();

        foreach (var (name, _, isPass) in results)
        {
            if(!isPass)
            {
                counts[name] = counts.GetValueOrDefault(name) + 1;
            }
        }
        return counts;
    }

    public static Dictionary<string, int> SuccessCounts(IEnumerable<TestResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);

        return results.Where(r => r.Pass).GroupBy(r => r.Name).ToDictionary(g => g.Key, g => g.Count());
                                
    }
}

public class Class1
{
    public static void BumpForStruct(PointS p) => p.X++;   // changes the method's copy only
    public static void BumpForClass(PointC p) => p.X++;

    public static void BumpRef(ref PointS p) => p.X++;  
}



public class LimitTable
{
    private readonly Dictionary<string, (double Low, double High)> _limits =  new(StringComparer.OrdinalIgnoreCase);
    public void Set(string stepName, double low, double high)
    {
        ValidateStepName(stepName);
        if(!double.IsFinite(low) || !double.IsFinite(high))
        {
            throw new StationException(StationErrorCodes.LimitsNotFinite,
                $"Step '{stepName}': limits must be finite numbers (low = {low}, high = {high}).");
        }
        if(low > high)
        {
            throw new StationException(StationErrorCodes.LimitsReversed,
                $"Step '{stepName}': low limit ({low}) is greater than high limit ({high}).");
        }
        _limits[stepName] = (low, high);
    }
    public (double Low, double High) Get(string stepName)
    {
        ValidateStepName(stepName);
        if(!_limits.TryGetValue(stepName, out var limits))
        {
            throw new KeyNotFoundException($"No limits set for step '{stepName}'.");
        }
        return limits;
    }

    public bool Remove(string stepName)
    {
        ValidateStepName(stepName);
        return _limits.Remove(stepName);
    }

    private static void ValidateStepName(string stepName)
    {
        if(string.IsNullOrWhiteSpace(stepName))
        {
            throw new ArgumentException("Step name cannot be null or whitespace.", nameof(stepName));
        }
    }
}

public class MeasurementRunner
{
    public int Attempts { get; private set; }
    public string InstrumentName { get; }

    public MeasurementRunner(string instrumentName)
    {
        if(string.IsNullOrWhiteSpace(instrumentName))
        {
            throw new ArgumentException("Instrument name cannot be null or whitespace.", nameof(instrumentName));
        }

        InstrumentName = instrumentName;
    }

    public bool TryMeasure(Func<double> measure, out double value, out string? error)
    {
        ArgumentNullException.ThrowIfNull(measure);
        value = 0;
        error = null;

        try
        {
            value = measure();
            return true;
        }
         catch (IOException ex)
        {
            error = $"{InstrumentName}: communication error: {ex.Message}";
            return false;
        }
        catch (TimeoutException ex)
        {
            error = $"{InstrumentName}: measurement timed out: {ex.Message}";
            return false;
        }
        catch (InstrumentException ex)
        {
            error = $"Instrument Exception of {ex.Instrument} : {ex.Code} - {ex.Message}";
            return false;
        }
        finally
        {
            Attempts++;
        }

    }
}

public class IniConfig
{
    private readonly Dictionary<string, Dictionary<string, string>> _sections = new(StringComparer.OrdinalIgnoreCase);

    private IniConfig(){}

    public static IniConfig Parse(string text)
    {
        var config = new IniConfig();
 
        using(var reader = new StringReader(text))
        {
            string? line;
            string currentSectionName = "";
            Dictionary<string, string>? currentSection = null;
            int lineNumber = 0;

            ConfigException SyntaxError(string message)
                => new(StationErrorCodes.ConfigSyntax, $"Line {lineNumber}: {message}");

            while((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                string trimmedLine = line.Trim();
                
                if (trimmedLine.Length == 0 || trimmedLine.StartsWith(';'))
                {
                    continue;
                }

                if(trimmedLine.StartsWith('[') && trimmedLine.EndsWith(']'))
                {
                    string sectionName = trimmedLine[1..^1].Trim();
                    if(string.IsNullOrWhiteSpace(sectionName))
                    {
                        throw SyntaxError($"empty section name'{trimmedLine}'.");
                    }
                    
                    if (!config._sections.TryGetValue(sectionName, out currentSection))
                    {
                        currentSection = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        config._sections[sectionName] = currentSection;
                    }
                    currentSectionName = sectionName;
                } 
                else
                {
                    int equals = trimmedLine.IndexOf('=');
                    if (equals < 0)
                        throw SyntaxError($"expected 'key = value' but found '{trimmedLine}'.");

                    string key   = trimmedLine[..equals].Trim();          // everything before the first '='
                    string value = trimmedLine[(equals + 1)..].Trim();
                    

                    if (key.Length == 0)
                        throw SyntaxError("missing key name before '='.");

                    if (currentSection is null)
                        throw SyntaxError($"'{key}' appears before any [Section] header.");

                    if (!currentSection.TryAdd(key, value))
                        throw SyntaxError($"duplicate key '{key}' in section [{currentSectionName}].");

                }
            }
        }

        return config;
    }

    public string? GetString(string section, string key)
    {
        return _sections.TryGetValue(section, out var keys) && keys.TryGetValue(key, out var value)
            ? value
            : null;                                    // missing → null
    }

    public double GetDouble(string section, string key, double defaultValue)
    {
        string? value = GetString(section, key);
        if (value is null)
            return defaultValue;                       // MISSING → default

        if (Readings.TryParseReading(value, out double result))
            return result;

        throw new ConfigException(StationErrorCodes.ConfigBadValue,   // PRESENT but bad → error
            $"[{section}] {key} = '{value}' is not a valid number.");
    }
}

public static class Limits
{
    public static void Validate(double low, double high, string? stepName = null)
    {
        string where = stepName is null ? "" : $"Step {stepName}: ";

        if (!double.IsFinite(low) || !double.IsFinite(high))
        {
            throw new StationException(StationErrorCodes.LimitsNotFinite, $"{where}limits must be finite numbers (low = {low}, high = {high}).");
        }

        if(low > high)
        {
            throw new StationException(StationErrorCodes.LimitsReversed, $"{where}low limit ({low}) is greater than high limit ({high}).");
        }
    }

    public static bool CheckLimits(double value, double low, double high)
    {
        Validate(low, high);

        if (!double.IsFinite(value))
            return false;

        return value >= low && value <= high;
    }
}

public interface IDmm
{
    Task<double> MeasureVoltageAsync(CancellationToken ct);
}

public class SimulatedDmm : IDmm
{
    public int CallCount { get; private set; }
    private readonly Random _rng;
    private readonly double _nominal;
    private readonly double _noise;
    private readonly int _failEveryN;
    private readonly int _delayMs;
    public SimulatedDmm(double nominal, double noise, int failEveryN = 0, int seed = 1, int delayMs = 0)
    {
        IsFinite(nominal, "nominal");
        IsFinite(seed, "seed");
            
        EnsureNonNegative(noise, "noise");
        EnsureNonNegative(failEveryN, "failEveryN");
        EnsureNonNegative(delayMs, "delayMs");

        _nominal = nominal;
        _rng = new Random(seed);
        _noise = noise;
        _failEveryN = failEveryN;
        _delayMs = delayMs;
    }

    public async Task<double> MeasureVoltageAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        await Task.Delay(_delayMs, ct);

        CallCount++;
        
        if (_failEveryN > 0 && CallCount % _failEveryN == 0)
            throw new IOException($"Simulated timeout (call {CallCount}).");

        return  _nominal + (_rng.NextDouble() * 2 - 1) * _noise;
    }

    private static void EnsureNonNegative(double number, string name)
    {
        IsFinite(number, name);
        if(number < 0)
        {
            throw new ArgumentOutOfRangeException(name, number, $"{name} must be zero or greater.");
        }
    }

    private static void IsFinite(double number, string name)
    {
        if(!double.IsFinite(number))
        {
            throw new ArgumentOutOfRangeException(name, number, $"{name} must be finite.");
        }
    }
}