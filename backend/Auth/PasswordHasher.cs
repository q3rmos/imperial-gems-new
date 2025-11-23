using System.Security.Cryptography;

namespace ImperialGems.Api.Auth
{
    public static class PasswordHasher
    {
        const int Iterations = 100_000;
        const int SaltSize = 16;
        const int KeySize = 32;

        public static string Hash(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);
            var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public static bool Verify(string password, string hash)
        {
            var parts = hash.Split('.');
            if (parts.Length != 3) return false;
            var iter = int.Parse(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var key = Convert.FromBase64String(parts[2]);
            var attempt = Rfc2898DeriveBytes.Pbkdf2(password, salt, iter, HashAlgorithmName.SHA256, key.Length);
            return CryptographicOperations.FixedTimeEquals(attempt, key);
        }
    }
}