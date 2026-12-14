using System;
using System.Security.Cryptography;

namespace Week3_Prototype
{
    public static class PasswordHasher
    {
        public static (byte[] Salt, byte[] Hash) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32);
            return (salt, hash);
        }

        public static bool VerifyPassword(string password, byte[] salt, byte[] expectedHash)
        {
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
