using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Excecoes;


namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class DesbloquearConta
{
    private readonly IContaRepository _contaRepository;
    private readonly INotificador _notificador;

    public DesbloquearConta(IContaRepository contaRepository, INotificador notificador)
    {
        _contaRepository = contaRepository;
        _notificador = notificador;
    }

    public void Executar(Guid contaId)
    {
        var conta = _contaRepository.ObterPorId(contaId);

        if (conta is null)
            throw new NaoEncontradoException("Conta não encontrada.");
        
        // O domínio já recusa se a conta estiver ativa.
        conta.Desbloquear();
        _contaRepository.Guardar(conta);
        _notificador.Notificar(contaId, "A sua conta foi desbloqueada.");
    }
}
