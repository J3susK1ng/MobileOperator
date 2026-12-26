using System;
using System.Security.Cryptography;
using Operator.BLL.Validation;

namespace Operator.BLL.Security
{
    internal static class PasswordHasher
    {
        private static byte[] Key(string password, byte[] salt)
        {
            using (var k = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
                return k.GetBytes(32);
        }

        public static string Hash(string password)
        {
            Guard.Check(!string.IsNullOrWhiteSpace(password) && password.Length >= 10 && password.Length <= 128,
                "Введите пароль длиной от 10 до 128 символов.");
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return "v1:" + Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(Key(password, salt));
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || password.Length > 128) return false;
            var parts = stored.Split(':');
            if (parts.Length != 3 || parts[0] != "v1") return false;
            try
            {
                var salt = Convert.FromBase64String(parts[1]);
                var expected = Convert.FromBase64String(parts[2]);
                if (salt.Length != 16 || expected.Length != 32) return false;
                var actual = Key(password, salt);
                int diff = 0;
                for (int i = 0; i < actual.Length; i++) diff |= actual[i] ^ expected[i];
                return diff == 0;
            }
            catch (FormatException) { return false; }
        }
    }
}
