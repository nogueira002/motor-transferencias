using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

// P2 – Aprovar/rejeitar pendentes (port de entrada).
// Agrupa os casos de uso UC04, UC05 e UC06, usados pela Consola de Administração.
public interface IGerirPendentes
{
    IReadOnlyList<Transferencia> ListarPendentes();   // UC04
    void Aprovar(Guid transferenciaId);               // UC05
    void Rejeitar(Guid transferenciaId);              // UC06
}
