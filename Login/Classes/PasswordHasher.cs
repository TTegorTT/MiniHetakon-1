using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Login.Classes
{
    internal static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashPassword = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashPassword);
            }  
        }

        public static bool VerifyPassword(string password, string hashPassword)
        {
            var hash = HashPassword(password);
            return hash == hashPassword;
        }
    }
}
