using Sirva.Shared;

namespace Sirva.Modules.Acesso.Domain;

public class Unidade : Entity
{
    public string Nome { get; private set; } = string.Empty;
    public bool Ativa { get; private set; } = true;

    private Unidade()
    {
    }

    public Unidade(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome da unidade é obrigatório.");

        Nome = nome.Trim();
    }
}