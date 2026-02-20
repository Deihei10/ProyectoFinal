using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Effica.Api.Services
{
    public class PasswordService
    {
        
        private const int SaltSize = 16;
        private const int Iterations = 100_000;

       
        private const int BcryptWorkFactor = 11;

       
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: BcryptWorkFactor);
        }

      
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

           
            if (storedHash.StartsWith("$2a$") || storedHash.StartsWith("$2b$") || storedHash.StartsWith("$2y$"))
            {
                try { return BCrypt.Net.BCrypt.Verify(password, storedHash); }
                catch { return false; }
            }

         
            var parts = storedHash.Split('.');
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out int iters)) return false;

            byte[] salt;
            byte[] storedKey;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                storedKey = Convert.FromBase64String(parts[2]);
            }
            catch
            {
                return false;
            }

            var computed = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: iters,
                numBytesRequested: storedKey.Length
            );

            return CryptographicOperations.FixedTimeEquals(computed, storedKey);
        }

        public string GenerateTemporaryPassword(int length = 10)
        {
            return GenerateRandomPassword(length);
        }

   
        public string GenerateRandomPassword(int length = 10)
        {
            if (length < 8) length = 8;

            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnpqrstuvwxyz";
            const string digits = "23456789";
            const string symbols = "@$!%*#?-_";

            string all = upper + lower + digits + symbols;

        
            var chars = new List<char>
            {
                upper[RandomNumberGenerator.GetInt32(upper.Length)],
                lower[RandomNumberGenerator.GetInt32(lower.Length)],
                digits[RandomNumberGenerator.GetInt32(digits.Length)],
                symbols[RandomNumberGenerator.GetInt32(symbols.Length)]
            };

            for (int i = chars.Count; i < length; i++)
                chars.Add(all[RandomNumberGenerator.GetInt32(all.Length)]);

      
            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = RandomNumberGenerator.GetInt32(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars.ToArray());
        }


        public string HashPasswordLegacyPbkdf2(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] key = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: Iterations,
                numBytesRequested: 32
            );

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }
    }
}