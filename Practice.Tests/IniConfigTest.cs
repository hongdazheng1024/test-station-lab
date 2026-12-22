using Practice.Core;

namespace Practice.Tests;

public class IniConfigTests
{
    private const string ConfigText = """
    [Limits]
    Low Limit = 4.75
    High Limit = 5.25

    [DMM]
    Address = 192.168.1.50
    Timeout ms = 2000
    """;

    [Theory]
    [InlineData("DMM", "Address")]
    [InlineData("dmm", "address")]
    [InlineData("Dmm", "ADDRESS")]
    public void GetString_AnyCase_FindsValue(string section, string key)
        => Assert.Equal("192.168.1.50", IniConfig.Parse(ConfigText).GetString(section, key));

    [Theory]
    [InlineData("Limits", "Low Limit", 4.75)]
    [InlineData("Limits", "High Limit", 5.25)]
    [InlineData("DMM", "Timeout ms", 2000)]
    public void GetDouble_WithValidKey_ReturnDoubleValue(string sectionName, string key, double value)
    {
        var config = IniConfig.Parse(ConfigText);
        Assert.Equal(value, config.GetDouble(sectionName, key, 0));
    }

    [Fact]
    public void GetDouble_WithMissingKeyAndSection_ReturnDefaultValue()
    {
        var config = IniConfig.Parse(ConfigText);
        Assert.Equal(-1, config.GetDouble("Instruments", "name", -1));
    }

    [Theory]
    [InlineData("Instruments", "Name")]   // missing section
    [InlineData("Limits", "Missing")]     // existing section, missing key
    public void GetString_Missing_ReturnsNull(string section, string key)
        => Assert.Null(IniConfig.Parse(ConfigText).GetString(section, key));

    public static TheoryData<string, int, string> SyntaxErrors => new()
    {
        // text                                         line  expected message piece
        { "Low Limit = 4.75",                           1,    "before any [Section]" },
        { "[Limits]\nLow Limit 4.75",                   2,    "expected 'key = value'" },
        { "[Limits]\n= 4.75",                           2,    "missing key name" },
        { "[]\nLow Limit = 4.75",                       1,    "empty section name" },
        { "[Limits]\nLow Limit = 1\nLow Limit = 2",     3,    "duplicate key 'Low Limit'" },
        { "; comment\n\n[Limits]\nbad line",            4,    "expected 'key = value'" },   // comments and blank lines still count as lines
    };

    [Theory]
    [MemberData(nameof(SyntaxErrors))]
    public void Parse_SyntaxError_ThrowsConfigExceptionWithLine(string text, int expectedLine, string expectedText)
    {
        var ex = Assert.Throws<ConfigException>(() => IniConfig.Parse(text));

        Assert.Equal(StationErrorCodes.ConfigSyntax, ex.Code);
        Assert.Contains($"Line {expectedLine}:", ex.Message);
        Assert.Contains(expectedText, ex.Message);
    }

    [Fact]
    public void Parse_WithDuplicate_ThrowsConfigExceptionWithSectionName()
    {
        string text = "[Limits]\nLow Limit = 4.75\nLow Limit = 0.475";

        var ex = Assert.Throws<ConfigException>(() => IniConfig.Parse(text));

        Assert.Equal(StationErrorCodes.ConfigSyntax, ex.Code);
        Assert.Contains($"duplicate key", ex.Message);
    }

    public static TheoryData<string, string, string> InvalidType => new()
    {
        // text                                         value  expected message piece
        { "[Limits]\nLow Limit = abc",                   "abc","is not a valid number." },
        { "[Limits]\nLow Limit = NaN",                   "NaN","is not a valid number." },
    };

    [Theory]
    [MemberData(nameof(InvalidType))]
    public void GetValue_WithInvalidValueType_ThrowsConfigException(string text, string value, string expectedText )
    {
        var config = IniConfig.Parse(text);

        var ex = Assert.Throws<ConfigException>(() => config.GetDouble("Limits", "Low Limit", -1));

        Assert.Equal(StationErrorCodes.ConfigBadValue, ex.Code);
        Assert.Contains(expectedText, ex.Message);
        Assert.Contains(value, ex.Message);
    }

    [Fact]
    public void GetValue_FromEmptyString_ReturnDefaultOrNull()
    {
        var config = IniConfig.Parse("");

        Assert.Equal(-1, config.GetDouble("Limits", "Low Limit", -1));
        Assert.Null(config.GetString("DMM", "Address"));
    }

}