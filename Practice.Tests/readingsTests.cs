using System.Globalization;
using Practice.Core;

namespace Practice.Tests;

// Exercise 1 reference tests for:
//     public static bool TryParseReading(string? reply, out double value)
// Change "Readings" below if your method lives in a different class.
public class ReadingsTests
{
    // ---------- Valid replies: should return true and the parsed value ----------

    [Theory]
    [InlineData("+4.98213E+00", 4.98213)]   // typical DMM scientific notation
    [InlineData("4.98213e+00", 4.98213)]    // lowercase exponent
    [InlineData("5.0", 5.0)]                // plain decimal
    [InlineData("5", 5.0)]                  // integer
    [InlineData("-0.0012", -0.0012)]        // negative
    [InlineData("+1.2E-03", 0.0012)]        // small value, negative exponent
    [InlineData("0", 0.0)]                  // zero is a valid reading
    public void TryParseReading_ValidReply_ReturnsTrueAndValue(string reply, double expected)
    {
        bool ok = Readings.TryParseReading(reply, out double value);

        Assert.True(ok);
        Assert.Equal(expected, value, precision: 9);
    }

    // ---------- Whitespace around the number (instruments add \n or \r\n) ----------

    [Theory]
    [InlineData(" 5.0")]
    [InlineData("5.0\n")]
    [InlineData("5.0\r\n")]
    [InlineData("\t 5.0 \n")]
    public void TryParseReading_SurroundingWhitespace_IsIgnored(string reply)
    {
        bool ok = Readings.TryParseReading(reply, out double value);

        Assert.True(ok);
        Assert.Equal(5.0, value, precision: 9);
    }

    // ---------- Invalid replies: should return false and value = 0, never throw ----------

    [Theory]
    [InlineData("ERROR")]                   // instrument error text
    [InlineData("")]                        // empty reply
    [InlineData("   ")]                     // only whitespace
    [InlineData("4.98V")]                   // number with units attached
    [InlineData("4,98")]                    // comma decimal (European format)
    [InlineData("5.0.1")]                   // malformed
    [InlineData("--5")]                     // malformed sign
    public void TryParseReading_InvalidReply_ReturnsFalseAndZero(string reply)
    {
        bool ok = Readings.TryParseReading(reply, out double value);

        Assert.False(ok);
        Assert.Equal(0.0, value);
    }

    [Fact]
    public void TryParseReading_NullReply_ReturnsFalseAndZero()
    {
        bool ok = Readings.TryParseReading(null, out double value);

        Assert.False(ok);
        Assert.Equal(0.0, value);
    }

    // ---------- Works the same on a PC set to a European locale ----------

    [Fact]
    public void TryParseReading_GermanCulture_StillUsesDotAsDecimal()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            // On a German PC, the default decimal separator is a comma.
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");

            bool ok = Readings.TryParseReading("4.98", out double value);

            Assert.True(ok);
            Assert.Equal(4.98, value, precision: 9);   // not 498
        }
        finally
        {
            CultureInfo.CurrentCulture = original;     // always restore for other tests
        }
    }

    // ---------- Stretch: reject values that are not real measurements ----------
    // double.TryParse accepts "NaN" and "Infinity", but neither is a usable reading.
    // To make these pass, check double.IsFinite(value) after parsing,
    // and set value back to 0 when you return false.

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void TryParseReading_NonFiniteValue_ReturnsFalse(string reply)
    {
        bool ok = Readings.TryParseReading(reply, out double value);

        Assert.False(ok);
        Assert.Equal(0.0, value);
    }
}