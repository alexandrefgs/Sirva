using Microsoft.EntityFrameworkCore;
using Sirva.Modules.Acesso.Domain;
using Sirva.Modules.Acesso.Infrastructure;
using Sirva.Shared;

namespace Sirva.Modules.Acesso.Application;

public record ConviteGerado(string Codigo, DateTimeOffset ExpiraEm);

public record AparelhoRegistrado(Guid Id, string Nome, string Token);

public class AparelhoService(AcessoDbContext contexto, TimeProvider relogio)
{
    private const string CodigoInvalido = "Código inválido ou expirado.";

    public Task<List<Aparelho>> ListarAsync(Guid unidadeId, CancellationToken cancellationToken) =>
        contexto.Aparelhos
            .Where(a => a.UnidadeId == unidadeId && a.Ativo)
            .OrderBy(a => a.Nome)
            .ToListAsync(cancellationToken);

    public async Task<ConviteGerado> ConvidarAsync(
        Guid unidadeId, string nomeAparelho, CancellationToken cancellationToken)
    {
        var codigo = CodigoSeguro.Gerar();
        var convite = new ConviteAparelho(
            unidadeId, nomeAparelho, CodigoSeguro.Hash(codigo), relogio.GetUtcNow());

        contexto.ConvitesAparelho.Add(convite);
        await contexto.SaveChangesAsync(cancellationToken);

        return new ConviteGerado(codigo, convite.ExpiraEm);
    }

    public async Task<AparelhoRegistrado> RegistrarAsync(string codigo, CancellationToken cancellationToken)
    {
        var codigoHash = CodigoSeguro.Hash(codigo);
        var convite = await contexto.ConvitesAparelho
            .FirstOrDefaultAsync(c => c.CodigoHash == codigoHash, cancellationToken)
            ?? throw new DomainException(CodigoInvalido);

        var token = CodigoSeguro.Gerar();
        var aparelho = convite.Usar(CodigoSeguro.Hash(token), relogio.GetUtcNow());
        contexto.Aparelhos.Add(aparelho);

        try
        {
            await contexto.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException(CodigoInvalido);
        }

        return new AparelhoRegistrado(aparelho.Id, aparelho.Nome, token);
    }

    public Task<Aparelho?> IdentificarAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult<Aparelho?>(null);

        var tokenHash = CodigoSeguro.Hash(token);
        return contexto.Aparelhos
            .FirstOrDefaultAsync(a => a.TokenHash == tokenHash && a.Ativo, cancellationToken);
    }

    public async Task<bool> RevogarAsync(Guid unidadeId, Guid id, CancellationToken cancellationToken)
    {
        var aparelho = await contexto.Aparelhos
            .FirstOrDefaultAsync(a => a.Id == id && a.UnidadeId == unidadeId, cancellationToken);

        if (aparelho is null)
            return false;

        aparelho.Revogar();
        await contexto.SaveChangesAsync(cancellationToken);
        return true;
    }
}