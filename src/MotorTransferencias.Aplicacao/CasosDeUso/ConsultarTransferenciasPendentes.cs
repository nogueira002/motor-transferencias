using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class ConsultarTransferenciasPendentes
{
    private readonly ITransferenciaRepository _transferenciaRepository;

    public ConsultarTransferenciasPendentes(
        ITransferenciaRepository transferenciaRepository)
    {
        _transferenciaRepository = transferenciaRepository;
    }

    public IReadOnlyList<Transferencia> Executar()
    {
        return _transferenciaRepository.ListarPendentes();
    }
}
