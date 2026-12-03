using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace BankIsra.Utilities
{
    public static class HashUtil
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string inputPassword, string hashedPasswordFromDatabase)
        {
            // FIX: if the stored value is not a valid BCrypt hash (e.g. a plain-text password typed manually into the
            // database) BCrypt throws an exception and the login crashed. Now it simply returns false.
            if (string.IsNullOrEmpty(inputPassword) || string.IsNullOrEmpty(hashedPasswordFromDatabase))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(inputPassword, hashedPasswordFromDatabase);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
