using System.Security.Cryptography;
using System.Text;

namespace ConsoleApp3
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        // Проверка, выглядит ли строка как MD5-хеш (32 hex символа)
        public static bool IsMd5Hash(string str)
        {
            return str.Length == 32 && System.Text.RegularExpressions.Regex.IsMatch(str, "^[0-9a-fA-F]{32}$");
        }
    }
}