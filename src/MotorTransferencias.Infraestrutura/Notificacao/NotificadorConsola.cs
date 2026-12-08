using Microsoft.Extensions.Logging;
using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Infraestrutura.Notificacao;

// A7 – Notificação na consola. Implementa o port P7.
// Para desenvolvimento: em vez de enviar email, escreve a mensagem no terminal da API.
public class NotificadorConsola : INotificador
{
    private readonly ILogger<NotificadorConsola> _logger;

    public NotificadorConsola(ILogger<NotificadorConsola> logger)
    {
        _logger = logger;
    }

    public void Notificar(Guid contaId, string mensagem)
    {
        _logger.LogInformation("[Notificação] Conta {ContaId}: {Mensagem}", contaId, mensagem);
    }
}
