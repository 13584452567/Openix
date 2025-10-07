using System.Linq;
using Openix.Cli;
using Xunit;

namespace Openix.Tests.Cli;

public sealed class CommandLineParserTests
{
    [Fact]
    public void TryParse_UnpackWithCfg_Succeeds()
    {
        var args = new[] {"-u", "-c", "input.img"};
        var result = CommandLineParser.TryParse(args, out var options, out var error);

        Assert.True(result);
        Assert.Null(error);
        Assert.True(options.Unpack);
        Assert.True(options.GenerateCfg);
        Assert.False(options.Pack);
        Assert.False(options.Dump);
        Assert.Single(options.Inputs);
        Assert.Equal("input.img", options.Inputs[0]);
    }

    [Fact]
    public void TryParse_CombinedShortOptions_Succeeds()
    {
        var args = new[] {"-uc", "firmware.img"};
        var result = CommandLineParser.TryParse(args, out var options, out var error);

        Assert.True(result);
        Assert.Null(error);
        Assert.True(options.Unpack);
        Assert.True(options.GenerateCfg);
        Assert.Single(options.Inputs);
        Assert.Equal("firmware.img", options.Inputs[0]);
    }

    [Fact]
    public void TryParse_PackWithDirectory_Succeeds()
    {
        var args = new[] {"--pack", "output"};
        var result = CommandLineParser.TryParse(args, out var options, out var error);

        Assert.True(result);
        Assert.Null(error);
        Assert.True(options.Pack);
        Assert.False(options.Unpack);
        Assert.Equal("output", options.Inputs.Single());
    }

    [Fact]
    public void TryParse_NoMode_ReturnsHelp()
    {
        var args = new[] {"image.img"};
        var result = CommandLineParser.TryParse(args, out _, out var error);

        Assert.False(result);
        Assert.NotNull(error);
        Assert.Contains("必须指定至少一个操作参数", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParse_Help_ShowsHelp()
    {
        var args = new[] {"--help"};
        var result = CommandLineParser.TryParse(args, out _, out var error);

        Assert.False(result);
        Assert.NotNull(error);
        Assert.Contains("OpenixCard", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TryParse_InvalidBundledOption_ReturnsError()
    {
        var args = new[] {"-uz", "file.img"};
        var result = CommandLineParser.TryParse(args, out _, out var error);

        Assert.False(result);
        Assert.NotNull(error);
        Assert.Contains("-z", error, StringComparison.Ordinal);
    }
}
