using Sirva.Modules.Acesso.Application;
using Sirva.Shared;

namespace Sirva.UnitTests.Acesso;

public class SenhaHasherTests
{
    private readonly SenhaHasher _hasher = new();

    [Fact]
    public void Gerar_SenhaCurta_LancaErro()
    {
        Assert.Throws<DomainException>(() => _hasher.Gerar("1234567"));
    }

    [Fact]
    public void Conferir_SenhaCorreta_RetornaVerdadeiro()
    {
        var hash = _hasher.Gerar("senha-segura");

        Assert.NotEqual("senha-segura", hash);
        Assert.True(_hasher.Conferir(hash, "senha-segura"));
    }

    [Fact]
    public void Conferir_SenhaErrada_RetornaFalso()
    {
        var hash = _hasher.Gerar("senha-segura");

        Assert.False(_hasher.Conferir(hash, "senha-errada"));
    }
}