using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// O "pacote" que o UC02 devolve: o saldo e os movimentos juntos.
// É um record: uma classe só para transportar dados, sem lógica.
public record SaldoMovimentos(
    Guid ContaId,
    string Iban,
    decimal Saldo,
    IReadOnlyList<Transferencia> Movimentos);
