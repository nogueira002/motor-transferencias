
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Testes.Fakes;

public class ContaRepositoryFake : IContaRepository
{
    private readonly List<Conta> _contas = new();

    public Conta? ObterPorId(Guid id)
    {
        return _contas.FirstOrDefault(c => c.Id == id);
    }

    public void Guardar(Conta conta)
    {
        var existente = _contas.FindIndex(c => c.Id == conta.Id);

        if (existente >= 0)
            _contas[existente] = conta;
        else
            _contas.Add(conta);
    }

    public IReadOnlyList<Conta> ListarPorCliente(Guid clienteId)
    {
        return _contas.Where(c => c.Titulares.Any(t => t.Cliente.Id == clienteId)).ToList();
    }

    public IReadOnlyList<Conta> ListarTodas()
    {
        return _contas.OrderBy(c => c.DataCriacao).ToList();
    }

    public bool ExisteIban(string iban)
    {
        return _contas.Any(c => c.Iban == iban);
    }

    public Cliente? ObterClientePorNif(string nif)
    {
        return _contas.SelectMany(c => c.Titulares).Select(t => t.Cliente).FirstOrDefault(c => c.Nif == nif);
    }
}
