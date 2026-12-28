using System.Text.Json.Serialization;

namespace Sirva.Modules.Acesso.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Perfil>))]
public enum Perfil
{
    Gerente = 1,
    Caixa = 2,
    Garcom = 3,
    Cozinha = 4
}