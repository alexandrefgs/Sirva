using Sirva.Shared;

namespace Sirva.Modules.Acesso.Domain;

public class ConviteAparelho : Entity
{
    public static readonly TimeSpan Validade = TimeSpan.FromMinutes(10);

    public Guid UnidadeId { get; private set; }
    public string NomeAparelho { get; private set; } = string.Empty;
    public string CodigoHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiraEm { get; private set; }
    public DateTimeOffset? UsadoEm { get; private set; }

    private ConviteAparelho()
    {
    }

    public ConviteAparelho(Guid unidadeId, string nomeAparelho, string codigoHash, DateTimeOffset agora)
    {
        if (string.IsNullOrWhiteSpace(nomeAparelho))
            throw new DomainException("O nome do aparelho é obrigatório.");

        UnidadeId = unidadeId;
        NomeAparelho = nomeAparelho.Trim();
        CodigoHash = codigoHash;
        ExpiraEm = agora.Add(Validade);
    }

    public Aparelho Usar(string tokenHash, DateTimeOffset agora)
    {
        if (UsadoEm is not null || agora >= ExpiraEm)
            throw new DomainException("Código inválido ou expirado.");

        UsadoEm = agora;
        return new Aparelho(UnidadeId, NomeAparelho, tokenHash, agora);
    }
}