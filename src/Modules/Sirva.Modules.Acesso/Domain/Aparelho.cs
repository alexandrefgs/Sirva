using Sirva.Shared;

namespace Sirva.Modules.Acesso.Domain;

public class Aparelho : Entity
{
    public Guid UnidadeId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset RegistradoEm { get; private set; }
    public bool Ativo { get; private set; } = true;

    private Aparelho()
    {
    }

    public Aparelho(Guid unidadeId, string nome, string tokenHash, DateTimeOffset registradoEm)
    {
        UnidadeId = unidadeId;
        Nome = nome;
        TokenHash = tokenHash;
        RegistradoEm = registradoEm;
    }

    public void Revogar() => Ativo = false;
}