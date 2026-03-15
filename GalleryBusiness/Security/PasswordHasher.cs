using System.Security.Cryptography;
using System.Text;

namespace GalleryBusiness.Security;

public static class PasswordHasher
{
    public static string Hash(string rawPassword)
    {
        var bytes = Encoding.UTF8.GetBytes(rawPassword);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    public static bool Verify(string rawPassword, string hashedPassword)
    {
        return Hash(rawPassword).Equals(hashedPassword, StringComparison.OrdinalIgnoreCase);
    }
}
