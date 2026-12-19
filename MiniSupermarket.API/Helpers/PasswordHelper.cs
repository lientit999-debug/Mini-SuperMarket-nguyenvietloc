using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Helpers
{
    // Băm mật khẩu SHA-256 (khớp với chuỗi băm đã seed sẵn trong bảng Users: 123456 -> 8d969eef...)
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool Verify(string password, string passwordHash)
        {
            return string.Equals(Hash(password), passwordHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
