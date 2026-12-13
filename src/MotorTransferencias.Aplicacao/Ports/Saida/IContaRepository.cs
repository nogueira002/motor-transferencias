using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Saida;

// P5 – Repositório de contas (port de saída).
// O caso de uso só conhece este contrato. Quem o implementa (PostgreSQL ou memória)
// fica na Infraestrutura, e pode ser trocado sem mexer no caso de uso (RNF05).
public interface IContaRepository
{
    // Devolve a conta, ou null se não existir.
    Conta? ObterPorId(Guid id);

    void Guardar(Conta conta);

    // Devolve as contas onde o cliente é titular (principal ou secundário).
    IReadOnlyList<Conta> ListarPorCliente(Guid clienteId);

    // Todas as contas, das mais antigas para as mais recentes (usado pela Consola Backoffice).
    IReadOnlyList<Conta> ListarTodas();

    // Usados ao abrir conta (UC07): o IBAN não se repete e um NIF corresponde a um só cliente.
    bool ExisteIban(string iban);
    Cliente? ObterClientePorNif(string nif);
}
