using Sirva.Modules.Acesso.Domain;
using Sirva.Shared;

namespace Sirva.UnitTests.Acesso;

public class ConviteAparelhoTests
{
    private static readonly DateTimeOffset Agora = new(2026, 1, 10, 20, 0, 0, TimeSpan.Zero);

    private readonly ConviteAparelho _convite = new(Guid.NewGuid(), " Celular 1 ", "codigo-hash", Agora);

    [Fact]
    public void Usar_DentroDoPrazo_CriaAparelhoAtivo()
    {
        var aparelho = _convite.Usar("token-hash", Agora.AddMinutes(9));

        Assert.Equal("Celular 1", aparelho.Nome);
        Assert.Equal(_convite.UnidadeId, aparelho.UnidadeId);
        Assert.True(aparelho.Ativo);
    }

    [Fact]
    public void Usar_DepoisDeDezMinutos_LancaErro()
    {
        Assert.Throws<DomainException>(() => _convite.Usar("token-hash", Agora.AddMinutes(10)));
    }

    [Fact]
    public void Usar_SegundaVez_LancaErro()
    {
        _convite.Usar("token-hash", Agora);

        Assert.Throws<DomainException>(() => _convite.Usar("outro-hash", Agora));
    }
}