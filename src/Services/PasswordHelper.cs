using System.Security.Cryptography;
using System.Text;

namespace PlazaManagementSystem.Services
{
    // Handles password hashing using SHA-256 with a unique random salt per user.
    // Format stored in SQL Server: SALT:HASH (never stores plain text passwords).
    public static class PasswordHelper
    {
        public static string HashPassword(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
                throw new ArgumentException("Password cannot be empty.");

            byte[] saltBytes = RandomNumberGenerator.GetBytes(8);
            string salt = Convert.ToHexString(saltBytes);
            string hash = ComputeSha256(salt + ":" + plainPassword);
            return salt + ":" + hash;
        }

        public static bool VerifyPassword(string plainPassword, string storedHash)
        {
            if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            string salt = parts[0];
            string expectedHash = parts[1];
            string actualHash = ComputeSha256(salt + ":" + plainPassword);

            return string.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase);
        }

        private static string ComputeSha256(string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = SHA256.HashData(inputBytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
