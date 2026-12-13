using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

// P4 – Consultar contas (port de entrada).
// Agrupa os casos de uso UC02 e UC03, usados pelo Portal Cliente.
// Consultas DEVOLVEM sempre o resultado (nunca void).
public interface IConsultarContas
{
    SaldoMovimentos ConsultarSaldoMovimentos(Guid contaId);   // UC02
    IReadOnlyList<Conta> ListarContasDoCliente(Guid clienteId); // UC03
    IReadOnlyList<Conta> ListarTodasAsContas();                 // extra (Consola Backoffice)
}
