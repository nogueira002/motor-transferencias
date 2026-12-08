using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

// P3 – Gerir contas (port de entrada).
// Agrupa os casos de uso UC07 e UC08, usados pela Consola de Administração.
public interface IGerirContas
{
    Conta AbrirConta(string nome, string nif, string email, string cc, string iban, decimal saldoInicial); // UC07
    void Bloquear(Guid contaId);      // UC08
    void Desbloquear(Guid contaId);   // UC08
}
