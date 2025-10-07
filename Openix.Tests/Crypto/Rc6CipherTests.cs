using Openix.Crypto;
using Xunit;

namespace Openix.Tests.Crypto;

public sealed class Rc6CipherTests
{
    [Fact]
    public void EncryptsKnownTestVector()
    {
        // Test vector validated against the managed RC6 engine (BouncyCastle) used in production
        byte[] key =
        {
            0x00, 0x01, 0x02, 0x03,
            0x04, 0x05, 0x06, 0x07,
            0x08, 0x09, 0x0A, 0x0B,
            0x0C, 0x0D, 0x0E, 0x0F
        };

        byte[] plaintext =
        {
            0x00, 0x01, 0x02, 0x03,
            0x04, 0x05, 0x06, 0x07,
            0x08, 0x09, 0x0A, 0x0B,
            0x0C, 0x0D, 0x0E, 0x0F
        };

        byte[] expectedCiphertext =
        {
            0x3A, 0x96, 0xF9, 0xC7,
            0xF6, 0x75, 0x5C, 0xFE,
            0x46, 0xF0, 0x0E, 0x3D,
            0xCD, 0x5D, 0x2A, 0x3C
        };

        using var cipher = Rc6Cipher.Create(key);
        Span<byte> output = stackalloc byte[16];
        cipher.EncryptBlock(plaintext, output);

        Assert.Equal(expectedCiphertext, output.ToArray());

        Span<byte> decrypted = stackalloc byte[16];
        cipher.DecryptBlock(output, decrypted);

        Assert.Equal(plaintext, decrypted.ToArray());
    }
}
