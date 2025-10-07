using Openix.Models;
using Openix.Services;
using Xunit;

namespace Openix.Tests.Services;

public sealed class FexToCfgConverterTests
{
    [Fact]
    public async Task SaveAsync_GeneratesCfgFile()
    {
        using var temp = new TemporaryDirectory();
        var fexContent = string.Join(Environment.NewLine, new[]
        {
            "; comment",
            "[partition_start]",
            "[partition]",
            "name = bootloader",
            "size = 0x8000",
            "downloadfile = \"bootloader.fex\"",
            "",
            "[partition]",
            "name = rootfs",
            "size = 0x100000",
            "downloadfile = \"rootfs.fex\"",
            "[partition_end]"
        });

        var fexPath = Path.Combine(temp.Path, "sys_partition.fex");
        File.WriteAllText(fexPath, fexContent);

        var converter = new FexToCfgConverter();
        var context = new UnpackContext
        {
            InputImagePath = "test.img",
            OutputDirectory = temp.Path,
            InputPathIsAbsolute = false
        };

        var cfgPath = await converter.SaveAsync(context, CancellationToken.None);

        Assert.True(File.Exists(cfgPath));
        var cfg = File.ReadAllText(cfgPath);
        Assert.Contains("image", cfg, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("bootloader", cfg);
        Assert.Contains("rootfs", cfg);
    }

    [Fact]
    public async Task CalculateSizeAsync_ComputesTotalSize()
    {
        using var temp = new TemporaryDirectory();
        var fexContent = string.Join(Environment.NewLine, new[]
        {
            "[partition_start]",
            "[partition]",
            "name = boot",
            "size = 0x800",
            "downloadfile = \"boot.fex\"",
            "[partition]",
            "name = system",
            "size = 0x1000",
            "downloadfile = \"system.fex\"",
            "[partition_end]"
        });

        File.WriteAllText(Path.Combine(temp.Path, "sys_partition.fex"), fexContent);

        var converter = new FexToCfgConverter();
        var context = new UnpackContext
        {
            InputImagePath = "test.img",
            OutputDirectory = temp.Path,
            InputPathIsAbsolute = false
        };

        var info = await converter.CalculateSizeAsync(context, CancellationToken.None);

        // size fields represent 512-byte sectors; converter divides by 2 to get KB.
        var expectedSizeKb = (0x800 / 2) + (0x1000 / 2) + LinuxPartitionDefaults.CommonCompensationInKilobytes;
        Assert.Equal(expectedSizeKb, info.SizeInKilobytes);
        Assert.Equal(2, info.Partitions.Count);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"openix-test-{Guid.NewGuid():N}");

        public TemporaryDirectory()
        {
            Directory.CreateDirectory(Path);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                {
                    Directory.Delete(Path, true);
                }
            }
            catch
            {
                // ignore cleanup issues
            }
        }
    }
}
