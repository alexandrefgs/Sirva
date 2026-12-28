using Sirva.Modules.Acesso.Application;
using Sirva.Shared;

namespace Sirva.UnitTests.Acesso;

public class PinTests
{
    private readonly SenhaHasher _hasher = new();

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("12a4")]
    public void GerarPin_FormatoInvalido_LancaErro(string pin)
    {
        Assert.Throws<DomainException>(() => _hasher.GerarPin(pin));
    }

    [Fact]
    public void GerarPin_QuatroDigitos_PodeSerConferido()
    {
        var hash = _hasher.GerarPin("0412");

        Assert.True(_hasher.Conferir(hash, "0412"));
        Assert.False(_hasher.Conferir(hash, "0413"));
    }
}