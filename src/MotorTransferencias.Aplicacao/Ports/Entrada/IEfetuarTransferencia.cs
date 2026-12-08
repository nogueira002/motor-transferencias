using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

// P1 – Efetuar transferências (port de entrada).
// O controller da API (A1) só conhece esta interface, nunca a classe do caso de uso.
public interface IEfetuarTransferencia
{
    Transferencia Executar(Guid contaOrigemId, Guid contaDestinoId, decimal valor);
}
