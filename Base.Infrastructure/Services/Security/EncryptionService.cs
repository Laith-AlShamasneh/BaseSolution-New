using System.Security.Cryptography;
using System.Text;
using Base.Application.Contracts.Security;
using Base.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Base.Infrastructure.Services.Security;

internal class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public EncryptionService(IOptions<EncryptionOption> encryptionOption)
    {
        _key = Convert.FromBase64String(encryptionOption.Value.Key);

        if (_key.Length != 16 && _key.Length != 24 && _key.Length != 32)
            throw new InvalidOperationException("Invalid AES key size.");
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText))
            return string.Empty;

        Span<byte> nonce = stackalloc byte[12];
        RandomNumberGenerator.Fill(nonce);

        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] cipherBytes = new byte[plainBytes.Length];
        byte[] tag = new byte[16];

        using var aes = new AesGcm(_key, 16);
        aes.Encrypt(
            nonce,
            plainBytes,
            cipherBytes,
            tag);

        return $"{Convert.ToBase64String(nonce)}." +
               $"{Convert.ToBase64String(cipherBytes)}." +
               $"{Convert.ToBase64String(tag)}";
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrWhiteSpace(cipherText))
            return string.Empty;

        var parts = cipherText.Split('.');
        if (parts.Length != 3)
            throw new InvalidOperationException("Invalid cipher format.");

        Span<byte> nonce = Convert.FromBase64String(parts[0]);
        byte[] cipherBytes = Convert.FromBase64String(parts[1]);
        byte[] tag = Convert.FromBase64String(parts[2]);

        byte[] plainBytes = new byte[cipherBytes.Length];

        using var aes = new AesGcm(_key, 16);
        aes.Decrypt(
            nonce,
            cipherBytes,
            tag,
            plainBytes);
        

        return Encoding.UTF8.GetString(plainBytes);
    }
}