using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class ConsultarSaldoMovimentos
{
    private readonly IContaRepository _contaRepository;

    public ConsultarSaldoMovimentos(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }
}
