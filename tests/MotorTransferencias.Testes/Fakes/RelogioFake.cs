
using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Testes.Fakes;

public class RelogioFake : IRelogio
{
    private readonly DateTime _agora;

    public RelogioFake(DateTime agora)
    {
        _agora = agora;
    }

    public DateTime Agora()
    {
        return _agora;
    }
}
