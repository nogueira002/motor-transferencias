using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Api.Dtos;

// O JSON que a API devolve para uma transferência.
// A API nunca devolve a entidade do domínio diretamente: assim o domínio pode mudar
// sem partir quem usa a API, e escolhemos exatamente o que sai (RNF04).
public record RespostaTransferencia(
    Guid Id,
    decimal Valor,
    DateTime DataTransferencia,
    string Estado,
    Guid ContaOrigemId,
    Guid ContaDestinoId)
{
    public static RespostaTransferencia De(Transferencia t) =>
        new(t.Id, t.Valor, t.DataTransferencia, t.Estado.ToString(), t.ContaOrigemId, t.ContaDestinoId);
}
