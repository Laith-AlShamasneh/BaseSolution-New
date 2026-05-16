using Base.Application.Contracts.Security;
using global::System.Security.Cryptography;

namespace Base.Infrastructure.Services.Security;

internal class HashingService : IHashingService
{
    private const int SaltSize = 16; // 128-bit
    private const int KeySize = 32;  // 256-bit
    private const int Iterations = 100_000; // modern secure default

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    // -------------------------
    // HASH PASSWORD
    // -------------------------
    public string Hash(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Password cannot be empty.");

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password: input,
            salt: salt,
            iterations: Iterations,
            hashAlgorithm: Algorithm,
            outputLength: KeySize
        );

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    // -------------------------
    // VERIFY PASSWORD
    // -------------------------
    public bool Verify(string input, string hash)
    {
        if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(hash))
            return false;

        var parts = hash.Split('.');
        if (parts.Length != 3)
            return false;

        int iterations = int.Parse(parts[0]);
        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] expectedHash = Convert.FromBase64String(parts[2]);

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password: input,
            salt: salt,
            iterations: iterations,
            hashAlgorithm: Algorithm,
            outputLength: KeySize
        );

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
