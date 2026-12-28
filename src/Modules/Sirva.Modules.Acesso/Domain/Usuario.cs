using Sirva.Shared;

namespace Sirva.Modules.Acesso.Domain;

public class Usuario : Entity
{
    public const int MaximoTentativas = 5;
    public static readonly TimeSpan TempoBloqueio = TimeSpan.FromMinutes(5);

    public Guid UnidadeId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public Perfil Perfil { get; private set; }
    public string? Login { get; private set; }
    public string? SenhaHash { get; private set; }
    public string? PinHash { get; private set; }
    public bool Ativo { get; private set; } = true;
    public int TentativasFalhas { get; private set; }
    public DateTimeOffset? BloqueadoAte { get; private set; }

    private Usuario()
    {
    }

    private Usuario(Guid unidadeId, string nome, Perfil perfil)
    {
        if (unidadeId == Guid.Empty)
            throw new DomainException("A unidade é obrigatória.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do usuário é obrigatório.");

        UnidadeId = unidadeId;
        Nome = nome.Trim();
        Perfil = perfil;
    }

    public static Usuario CriarComSenha(Guid unidadeId, string nome, Perfil perfil, string login, string senhaHash)
    {
        if (perfil is not (Perfil.Gerente or Perfil.Caixa))
            throw new DomainException("Somente gerente e caixa entram com usuário e senha.");

        if (string.IsNullOrWhiteSpace(login))
            throw new DomainException("O login é obrigatório.");

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("A senha é obrigatória.");

        return new Usuario(unidadeId, nome, perfil)
        {
            Login = login.Trim().ToLowerInvariant(),
            SenhaHash = senhaHash
        };
    }

    public static Usuario CriarComPin(Guid unidadeId, string nome, Perfil perfil, string pinHash)
    {
        if (perfil is not (Perfil.Garcom or Perfil.Cozinha))
            throw new DomainException("Somente garçom e cozinha entram com PIN.");

        var usuario = new Usuario(unidadeId, nome, perfil);
        usuario.DefinirPin(pinHash);
        return usuario;
    }

    public void DefinirPin(string pinHash)
    {
        if (Perfil == Perfil.Caixa)
            throw new DomainException("O caixa não utiliza PIN.");

        if (string.IsNullOrWhiteSpace(pinHash))
            throw new DomainException("O PIN é obrigatório.");

        PinHash = pinHash;
        LimparTentativas();
    }

    public void DefinirSenha(string senhaHash)
    {
        if (SenhaHash is null)
            throw new DomainException("Este usuário não entra com senha.");

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("A senha é obrigatória.");

        SenhaHash = senhaHash;
        LimparTentativas();
    }

    public bool EstaBloqueado(DateTimeOffset agora) => BloqueadoAte > agora;

    public void RegistrarFalhaLogin(DateTimeOffset agora)
    {
        TentativasFalhas++;

        if (TentativasFalhas < MaximoTentativas)
            return;

        TentativasFalhas = 0;
        BloqueadoAte = agora.Add(TempoBloqueio);
    }

    public void RegistrarLogin() => LimparTentativas();

    public void Desativar() => Ativo = false;

    public void Ativar() => Ativo = true;

    private void LimparTentativas()
    {
        TentativasFalhas = 0;
        BloqueadoAte = null;
    }
}