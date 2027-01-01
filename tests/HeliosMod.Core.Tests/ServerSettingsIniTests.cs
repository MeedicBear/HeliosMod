using HeliosMod.Core.Ops;
using Xunit;

namespace HeliosMod.Core.Tests;

public sealed class ServerSettingsIniTests
{
    [Fact]
    public void ParseAndUpdate_PreservesCommentsAndUnknownKeys()
    {
        const string input = """
            ; Icarus Dedicated Server settings
            [/Script/Icarus.DedicatedServerSettings]
            SessionName=OldName
            MaxPlayers=8
            CustomUnknownKey=KeepMe
            """;

        var ini = ServerSettingsIni.Parse(input);
        Assert.Equal("OldName", ini.Get("SessionName"));
        Assert.Equal("KeepMe", ini.Get("CustomUnknownKey"));

        ini.Set("SessionName", "HeliosOlympus");
        ini.Set("AdminPassword", "secret123");

        var output = ini.ToString();
        Assert.Contains("; Icarus Dedicated Server settings", output);
        Assert.Contains("SessionName=HeliosOlympus", output);
        Assert.Contains("MaxPlayers=8", output);
        Assert.Contains("CustomUnknownKey=KeepMe", output);
        Assert.Contains("AdminPassword=secret123", output);
    }
}
