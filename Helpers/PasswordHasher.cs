using System.Security.Cryptography;
using System.Text;

namespace PortalMelhorias.Helpers;

/// <summary>
/// Hash de senha simples (SHA-256) para fins de demonstração.
/// Em produção use ASP.NET Core Identity ou algo como BCrypt/Argon2.
/// </summary>
public static class PasswordHasher
{
    public static string Hash(string senha)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
        return Convert.ToBase64String(bytes);
    }

    public static bool Verify(string senha, string hash)
        => Hash(senha) == hash;
}
