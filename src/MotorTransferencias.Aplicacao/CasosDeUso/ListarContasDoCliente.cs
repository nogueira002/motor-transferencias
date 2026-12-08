using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// UC03 – Listar contas do cliente.
// Lista vazia não é erro: o cliente pode simplesmente não ter contas.
public class ListarContasDoCliente
{
    private readonly IContaRepository _contaRepository;

    public ListarContasDoCliente(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public IReadOnlyList<Conta> Executar(Guid clienteId)
    {
        return _contaRepository.ListarPorCliente(clienteId);
    }
}
