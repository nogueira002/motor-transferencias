using MotorTransferencias.Aplicacao.CasosDeUso;

namespace MotorTransferencias.Api.Dtos;

// O JSON que a API devolve no UC02 (saldo e movimentos de uma conta).
public record RespostaSaldoMovimentos(
    Guid ContaId,
    string Iban,
    decimal Saldo,
    IReadOnlyList<RespostaTransferencia> Movimentos)
{
    public static RespostaSaldoMovimentos De(SaldoMovimentos s) =>
        new(s.ContaId, s.Iban, s.Saldo, s.Movimentos.Select(RespostaTransferencia.De).ToList());
}
