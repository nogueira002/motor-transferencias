using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Listar todas as contas (visão da Consola Backoffice): o backoffice vê as contas sem ter de saber os IDs.
public class ListarContas
{
    private readonly IContaRepository _contaRepository;

    public ListarContas(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public IReadOnlyList<Conta> Executar()
    {
        return _contaRepository.ListarTodas();
    }
}
