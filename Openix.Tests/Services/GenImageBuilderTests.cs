using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Openix.Services.GenImage;
using Xunit;

namespace Openix.Tests.Services;

public sealed class GenImageBuilderTests
{
    [Fact]
    public async Task BuildAsync_CreatesImageWithExpectedPartitions()
    {
        using var fixture = new GenImageFixture();

        var builder = new GenImageBuilder();
        var imagePath = await builder.BuildAsync(
            fixture.ConfigPath,
            fixture.WorkingDirectory,
            fixture.OutputDirectory,
            CancellationToken.None);

        Assert.True(File.Exists(imagePath));

        using var stream = File.OpenRead(imagePath);
        Assert.True(stream.Length > fixture.SystemPartitionOffset + fixture.SystemPartitionSize);

        var boot0Data = new byte[fixture.Boot0Content.Length];
        stream.Position = fixture.Boot0Offset;
        _ = stream.Read(boot0Data, 0, boot0Data.Length);
        Assert.Equal(fixture.Boot0Content, boot0Data);

        var systemData = new byte[fixture.SystemPartitionContent.Length];
        stream.Position = fixture.SystemPartitionOffset;
        _ = stream.Read(systemData, 0, systemData.Length);
        Assert.Equal(fixture.SystemPartitionContent, systemData);

        stream.Position = 512;
        var headerSignature = new byte[8];
        _ = stream.Read(headerSignature, 0, headerSignature.Length);
        Assert.Equal("EFI PART"u8.ToArray(), headerSignature);
    }

    private sealed class GenImageFixture : IDisposable
    {
        private const string ConfigTemplate = """
image test.img {
    hdimage{
        partition-table-type = "gpt"
        gpt-location = 1M
    }

    partition boot0 {
        in-partition-table = "no"
        image = "boot0_sdcard.fex"
        offset = 8K
    }

    partition system {
        image = "system.fex"
        size = 1024K
    }
}
""";

        public string WorkingDirectory { get; } = Path.Combine(Path.GetTempPath(), $"openix-test-{Guid.NewGuid():N}");
        public string OutputDirectory => Path.Combine(WorkingDirectory, "out");
        public string ConfigPath => Path.Combine(WorkingDirectory, "sys_partition.cfg");
        public byte[] Boot0Content { get; } = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray();
        public byte[] SystemPartitionContent { get; } = Enumerable.Repeat((byte)0x5A, 2048).ToArray();
    public long Boot0Offset => 8L * 1024;
    public long SystemPartitionOffset => (1L << 20) + (33L * 512L);
        public long SystemPartitionSize => 1024L * 1024;

        public GenImageFixture()
        {
            Directory.CreateDirectory(WorkingDirectory);
            Directory.CreateDirectory(OutputDirectory);

            File.WriteAllText(ConfigPath, ConfigTemplate);

            File.WriteAllText(Path.Combine(WorkingDirectory, "blank.fex"), "blank.fex");
            File.WriteAllBytes(Path.Combine(WorkingDirectory, "boot0_sdcard.fex"), Boot0Content);
            File.WriteAllBytes(Path.Combine(WorkingDirectory, "system.fex"), SystemPartitionContent);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(WorkingDirectory))
                {
                    Directory.Delete(WorkingDirectory, true);
                }
            }
            catch
            {
                // ignore cleanup errors
            }
        }
    }
}
