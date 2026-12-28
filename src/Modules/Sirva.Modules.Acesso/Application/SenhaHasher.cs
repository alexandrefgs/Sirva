using Microsoft.AspNetCore.Identity;
using Sirva.Shared;

namespace Sirva.Modules.Acesso.Application;

public class SenhaHasher
{
    public const int TamanhoMinimo = 8;
    public const int TamanhoPin = 4;

    private static readonly object Contexto = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Gerar(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < TamanhoMinimo)
            throw new DomainException($"A senha deve ter pelo menos {TamanhoMinimo} caracteres.");

        return _hasher.HashPassword(Contexto, senha);
    }

    public string GerarPin(string pin)
    {
        if (pin is not { Length: TamanhoPin } || !pin.All(char.IsAsciiDigit))
            throw new DomainException($"O PIN deve ter {TamanhoPin} dígitos.");

        return _hasher.HashPassword(Contexto, pin);
    }

    public bool Conferir(string hash, string senha) =>
        _hasher.VerifyHashedPassword(Contexto, hash, senha) != PasswordVerificationResult.Failed;
}