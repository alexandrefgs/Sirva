using System.Security.Cryptography;
using System.Text;

namespace Sirva.Modules.Acesso.Application;

public static class CodigoSeguro
{
    public static string Gerar() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string codigo) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(codigo)));
}