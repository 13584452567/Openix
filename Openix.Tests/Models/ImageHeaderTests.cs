using System.Buffers.Binary;
using System.Text;
using Openix.Models;
using Xunit;

namespace Openix.Tests.Models;

public sealed class ImageHeaderTests
{
    [Fact]
    public void Parse_V1Header_ReturnsExpectedFields()
    {
        var buffer = new byte[1024];
        PopulateCommonHeader(buffer, headerVersion: 0x0100, headerSize: 0x48, formatVersion: 0x010203, imageSize: 0x0010_0000, imageHeaderSize: 1024);

        var baseOffset = 32;
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 0, 4), 0x1000_0001);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 4, 4), 0x2000_0002);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 8, 4), 0x3000_0003);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 12, 4), 0x4000_0004);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 24, 4), 5);

        var header = ImageHeader.Parse(buffer);

        Assert.Equal(0x0100u, header.HeaderVersion);
        Assert.Equal(0x48u, header.HeaderSize);
        Assert.Equal(0x0010_0000u, header.ImageSize);
        Assert.Equal(1024u, header.ImageHeaderSize);
        Assert.Equal(5u, header.NumFiles);
        Assert.Equal(0x3000_0003u, header.HardwareId);
        Assert.Equal(0x4000_0004u, header.FirmwareId);
        Assert.Equal(0x1000_0001u, header.ProductId);
        Assert.Equal(0x2000_0002u, header.VendorId);
        Assert.Equal(0x010203u, header.FormatVersion);
    }

    [Fact]
    public void Parse_V3Header_ReturnsExpectedFields()
    {
        var buffer = new byte[1024];
        PopulateCommonHeader(buffer, headerVersion: 0x0300, headerSize: 0x60, formatVersion: 0x000102, imageSize: 0x0020_0000, imageHeaderSize: 1024);

        var baseOffset = 32;
        // skip unknown field at baseOffset + 0
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 4, 4), 0x1111_0001);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 8, 4), 0x2222_0002);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 12, 4), 0x3333_0003);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 16, 4), 0x4444_0004);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(baseOffset + 28, 4), 7);

        var header = ImageHeader.Parse(buffer);

        Assert.Equal(0x0300u, header.HeaderVersion);
        Assert.Equal(0x60u, header.HeaderSize);
        Assert.Equal(0x0020_0000u, header.ImageSize);
        Assert.Equal(1024u, header.ImageHeaderSize);
        Assert.Equal(7u, header.NumFiles);
        Assert.Equal(0x3333_0003u, header.HardwareId);
        Assert.Equal(0x4444_0004u, header.FirmwareId);
        Assert.Equal(0x1111_0001u, header.ProductId);
        Assert.Equal(0x2222_0002u, header.VendorId);
        Assert.Equal(0x000102u, header.FormatVersion);
    }

    [Theory]
    [InlineData("IMAGEWTY", true)]
    [InlineData("XXXXXXXX", false)]
    public void HasPlainMagic_DetectsPlaintextHeader(string magic, bool expected)
    {
        var buffer = new byte[16];
        Encoding.ASCII.GetBytes(magic).CopyTo(buffer, 0);
        Assert.Equal(expected, ImageHeader.HasPlainMagic(buffer));
    }

    private static void PopulateCommonHeader(byte[] buffer, uint headerVersion, uint headerSize, uint formatVersion, uint imageSize, uint imageHeaderSize)
    {
        Encoding.ASCII.GetBytes("IMAGEWTY").CopyTo(buffer, 0);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(8, 4), headerVersion);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(12, 4), headerSize);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(20, 4), formatVersion);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(24, 4), imageSize);
        BinaryPrimitives.WriteUInt32LittleEndian(buffer.AsSpan(28, 4), imageHeaderSize);
    }
}
