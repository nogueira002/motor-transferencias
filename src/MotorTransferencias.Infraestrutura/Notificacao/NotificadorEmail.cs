using Microsoft.Extensions.Logging;
using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Infraestrutura.Notificacao;

// A6 – Notificação por email. Implementa o mesmo port P7 que o A7 (consola).
// Envio SIMULADO, como o enunciado permite: o projeto não comunica com servidores reais.
// O email é montado (remetente, assunto, corpo) e, em vez de seguir por SMTP, fica registado no log.
// Para enviar a sério bastava trocar o registo no log por um cliente SMTP, sem mexer no núcleo.
public class NotificadorEmail : INotificador
{
    private const string Remetente = "notificacoes@motor-transferencias.pt";

    private readonly ILogger<NotificadorEmail> _logger;

    public NotificadorEmail(ILogger<NotificadorEmail> logger)
    {
        _logger = logger;
    }

    public void Notificar(Guid contaId, string mensagem)
    {
        var assunto = "Motor de Transferências – aviso da sua conta";

        _logger.LogInformation(
            "[Email simulado] De: {Remetente} | Para: titulares da conta {ContaId} | Assunto: {Assunto} | {Mensagem}",
            Remetente, contaId, assunto, mensagem);
    }
}
