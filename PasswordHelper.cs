using System;
using System.Security.Cryptography;

namespace DocAtHome
{
    // Passwords are stored as   v1$<iterations>$<salt, base64>$<hash, base64>
    // (PBKDF2-HMAC-SHA256, 16-byte random salt, 32-byte hash). That is 79 characters,
    // which fits the VARCHAR(100) Password columns.
    //
    // Rows written before hashing existed hold the plain password. Verify() still
    // accepts those so nobody is locked out, and NeedsRehash() tells the caller to
    // replace them with a hash after a successful login.
    public static class PasswordHelper
    {
        private const string Version    = "v1";
        private const int    Iterations = 100000;
        private const int    SaltBytes  = 16;
        private const int    HashBytes  = 32;

        public static string Hash(string password) => Hash(password, Iterations);

        internal static string Hash(string password, int iterations)
        {
            byte[] salt = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Version + "$" + iterations + "$" + Convert.ToBase64String(salt) + "$"
                 + Convert.ToBase64String(Derive(password, salt, iterations));
        }

        public static bool Verify(string password, string stored)
        {
            if (password == null || stored == null) return false;

            if (TryParse(stored, out int iterations, out byte[] salt, out byte[] expected))
                return FixedTimeEquals(Derive(password, salt, iterations), expected);

            // Legacy plain-text row.
            return FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(password),
                                   System.Text.Encoding.UTF8.GetBytes(stored));
        }

        // True for a stored value that is still plain text, or hashed with fewer
        // iterations than today's setting.
        public static bool NeedsRehash(string stored)
        {
            if (!TryParse(stored, out int iterations, out _, out _)) return true;
            return iterations < Iterations;
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(HashBytes);
        }

        private static bool TryParse(string stored, out int iterations, out byte[] salt, out byte[] hash)
        {
            iterations = 0; salt = null; hash = null;
            if (string.IsNullOrEmpty(stored)) return false;
            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != Version) return false;
            if (!int.TryParse(parts[1], out iterations) || iterations < 1) return false;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                hash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException) { return false; }
            return salt.Length == SaltBytes && hash.Length == HashBytes;
        }

        // Compares every byte so the time taken does not reveal where they differ.
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
