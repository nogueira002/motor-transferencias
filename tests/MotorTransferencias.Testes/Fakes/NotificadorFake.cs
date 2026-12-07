
using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Testes.Fakes;

public class NotificadorFake : INotificador
{
    public List<(Guid ContaId, string Mensagem)> Notificacoes { get; } = new();

    public void NotificarTransferencia(Guid contaId, string mensagem)
    {
        Notificacoes.Add((contaId, mensagem));
    }
}
