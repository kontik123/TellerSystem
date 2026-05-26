using System.Text.Json;
using TellerDisplay;

namespace TellerDisplayTests;

public class DisplayConfigTests
{
    [Fact]
    public void DefaultSocketPort_Is9000()
    {
        var config = new DisplayConfig();
        Assert.Equal(9000, config.SocketPort);
    }

    [Fact]
    public void DefaultDisplayId_Is1()
    {
        var config = new DisplayConfig();
        Assert.Equal(1, config.DisplayId);
    }

    [Fact]
    public void JsonDeserialization_ParsesSocketPort()
    {
        var json = """{"SocketPort": 9999, "DisplayId": 1}""";
        var config = JsonSerializer.Deserialize<DisplayConfig>(json);
        Assert.NotNull(config);
        Assert.Equal(9999, config.SocketPort);
    }

    [Fact]
    public void JsonDeserialization_ParsesDisplayId()
    {
        var json = """{"SocketPort": 9000, "DisplayId": 5}""";
        var config = JsonSerializer.Deserialize<DisplayConfig>(json);
        Assert.NotNull(config);
        Assert.Equal(5, config.DisplayId);
    }

    [Fact]
    public void JsonSerialization_RoundTrip_PreservesValues()
    {
        var original = new DisplayConfig { SocketPort = 8000, DisplayId = 3 };
        var json = JsonSerializer.Serialize(original, new JsonSerializerOptions { WriteIndented = true });
        var restored = JsonSerializer.Deserialize<DisplayConfig>(json);

        Assert.NotNull(restored);
        Assert.Equal(8000, restored.SocketPort);
        Assert.Equal(3, restored.DisplayId);
    }

    [Fact]
    public void JsonDeserialization_MissingSocketPort_UsesDefault()
    {
        var json = """{"DisplayId": 2}""";
        var config = JsonSerializer.Deserialize<DisplayConfig>(json);
        Assert.NotNull(config);
        Assert.Equal(9000, config.SocketPort);
    }

    [Fact]
    public void JsonDeserialization_MissingDisplayId_UsesDefault()
    {
        var json = """{"SocketPort": 9000}""";
        var config = JsonSerializer.Deserialize<DisplayConfig>(json);
        Assert.NotNull(config);
        Assert.Equal(1, config.DisplayId);
    }

    [Fact]
    public void JsonDeserialization_EmptyObject_UsesAllDefaults()
    {
        var json = "{}";
        var config = JsonSerializer.Deserialize<DisplayConfig>(json);
        Assert.NotNull(config);
        Assert.Equal(9000, config.SocketPort);
        Assert.Equal(1, config.DisplayId);
    }

    [Fact]
    public void JsonDeserialization_NullJson_ReturnsNull()
    {
        var config = JsonSerializer.Deserialize<DisplayConfig>("null");
        Assert.Null(config);
    }
}
