using System.Collections.Concurrent;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// A4 – Repositório de contas em memória. Implementa o mesmo port P5 que o A3 (PostgreSQL).
// Serve para demonstrar a substituição de adapters (RNF05). Os dados perdem-se ao reiniciar a API.
// ConcurrentDictionary (e não List) porque vários pedidos HTTP podem chegar ao mesmo tempo.
public class ContaRepositoryMemoria : IContaRepository
{
    private readonly ConcurrentDictionary<Guid, Conta> _contas = new();

    public Conta? ObterPorId(Guid id)
    {
        return _contas.TryGetValue(id, out var conta) ? conta : null;
    }

    public void Guardar(Conta conta)
    {
        // Se não existe, cria; se já existe, substitui.
        _contas[conta.Id] = conta;
    }

    public IReadOnlyList<Conta> ListarPorCliente(Guid clienteId)
    {
        // O mesmo Where do A3 (PostgreSQL); aqui procura na memória em vez da base de dados.
        return _contas.Values
            .Where(c => c.Titulares.Any(t => t.Cliente.Id == clienteId))
            .ToList();
    }

    public IReadOnlyList<Conta> ListarTodas()
    {
        return _contas.Values.OrderBy(c => c.DataCriacao).ToList();
    }

    public bool ExisteIban(string iban)
    {
        return _contas.Values.Any(c => c.Iban == iban);
    }

    public Cliente? ObterClientePorNif(string nif)
    {
        // Os clientes só existem como titulares das contas: procura-se nelas.
        return _contas.Values
            .SelectMany(c => c.Titulares)
            .Select(t => t.Cliente)
            .FirstOrDefault(c => c.Nif == nif);
    }
}
