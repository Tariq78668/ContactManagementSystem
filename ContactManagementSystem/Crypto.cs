using System;
using System.Security.Cryptography;
using System.Text;

namespace ContactManagementSystem
{
    /// <summary>
    /// Stores passwords as salted PBKDF2 hashes: "PBKDF2$iterations$salt$hash".
    /// Accounts from before this format have a plain SHA-256 hash. Those still work,
    /// and <see cref="NeedsUpgrade"/> tells the login page to replace them.
    /// </summary>
    public static class Crypto
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            var salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            var hash = Derive(password, salt, Iterations);
            return string.Join("$", Prefix, Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            if (NeedsUpgrade(storedHash))
            {
                return AreEqual(Encoding.UTF8.GetBytes(LegacyHash(password)), Encoding.UTF8.GetBytes(storedHash));
            }

            var parts = storedHash.Split('$');
            int iterations;
            if (parts.Length != 4 || !int.TryParse(parts[1], out iterations))
            {
                return false;
            }

            return AreEqual(Derive(password, Convert.FromBase64String(parts[2]), iterations), Convert.FromBase64String(parts[3]));
        }

        public static bool NeedsUpgrade(string storedHash)
        {
            return !storedHash.StartsWith(Prefix + "$", StringComparison.Ordinal);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA512))
            {
                return derive.GetBytes(HashSize);
            }
        }

        private static string LegacyHash(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                return Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(password)));
            }
        }

        // Always looks at every byte, so the time it takes says nothing about where the difference is.
        private static bool AreEqual(byte[] left, byte[] right)
        {
            int difference = left.Length ^ right.Length;
            for (int i = 0; i < left.Length && i < right.Length; i++)
            {
                difference |= left[i] ^ right[i];
            }

            return difference == 0;
        }
    }
}
