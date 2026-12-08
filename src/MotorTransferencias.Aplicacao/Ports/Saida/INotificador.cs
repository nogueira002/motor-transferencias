namespace MotorTransferencias.Aplicacao.Ports.Saida;

// P7 – Notificação (port de saída).
// Um só método: serve para avisos de transferências e de contas.
// Os adapters (email A6, consola A7) só têm de implementar isto.
public interface INotificador
{
    void Notificar(Guid contaId, string mensagem);
}
