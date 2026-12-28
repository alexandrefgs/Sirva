using Sirva.Modules.Acesso.Domain;

namespace Sirva.UnitTests.Acesso;

public class BloqueioLoginTests
{
    private static readonly DateTimeOffset Agora = new(2026, 1, 10, 20, 0, 0, TimeSpan.Zero);

    private readonly Usuario _usuario =
        Usuario.CriarComSenha(Guid.NewGuid(), "Ana", Perfil.Gerente, "ana", "hash");

    [Fact]
    public void RegistrarFalhaLogin_QuatroFalhas_NaoBloqueia()
    {
        Falhar(4);

        Assert.False(_usuario.EstaBloqueado(Agora));
    }

    [Fact]
    public void RegistrarFalhaLogin_CincoFalhas_BloqueiaPorCincoMinutos()
    {
        Falhar(5);

        Assert.True(_usuario.EstaBloqueado(Agora.AddMinutes(4)));
        Assert.False(_usuario.EstaBloqueado(Agora.AddMinutes(5)));
    }

    [Fact]
    public void RegistrarLogin_DepoisDeFalhas_ZeraContagem()
    {
        Falhar(4);

        _usuario.RegistrarLogin();
        Falhar(4);

        Assert.False(_usuario.EstaBloqueado(Agora));
    }

    private void Falhar(int vezes)
    {
        for (var i = 0; i < vezes; i++)
            _usuario.RegistrarFalhaLogin(Agora);
    }
}