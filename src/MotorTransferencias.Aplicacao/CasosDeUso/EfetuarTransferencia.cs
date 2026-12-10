using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Politicas;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class EfetuarTransferencia : IEfetuarTransferencia
{
    private readonly IContaRepository _contas;
    private readonly ITransferenciaRepository _transferenciaRepository;
    private readonly INotificador _notificador;
    private readonly IRelogio _relogio;
    private readonly IPoliticaAprovacao _politicaAprovacao;
    private readonly IPoliticaLimiteDiario _politicaLimite;

    public EfetuarTransferencia( IContaRepository contas, ITransferenciaRepository transferenciaRepository, INotificador notificador, IRelogio relogio, IPoliticaAprovacao politicaAprovacao, IPoliticaLimiteDiario politicaLimite)
    {
        _contas = contas;
        _transferenciaRepository = transferenciaRepository;
        _notificador = notificador;
        _relogio = relogio;
        _politicaAprovacao = politicaAprovacao;
        _politicaLimite = politicaLimite;
    }

    public Transferencia Executar(Guid contaOrigemId, Guid contaDestinoId, decimal valor)
    {
        var contaOrigem = _contas.ObterPorId(contaOrigemId);
        var contaDestino = _contas.ObterPorId(contaDestinoId);

        if (contaOrigem is null)
            throw new NaoEncontradoException("Conta de origem não encontrada.");
        if (contaDestino is null)
            throw new NaoEncontradoException("Conta de destino não encontrada.");

        var agora = _relogio.Agora();

        var transferencia = new Transferencia(valor, agora, contaOrigemId, contaDestinoId);

        var totalHoje = _transferenciaRepository.TotalTransferidoHoje(contaOrigemId, agora);

        if (!_politicaLimite.Permite(totalHoje, valor))
            throw new RegraNegocioException("Limite diário de transferências excedido.");

        // Valida as duas pontas antes de decidir ou mexer em saldos (RN02, RN04, RNF03).
        // Também trava logo uma conta bloqueada que tente criar uma transferência pendente.
        contaOrigem.ValidarDebito(valor);
        contaDestino.ValidarCredito(valor);

        if (_politicaAprovacao.PrecisaAprovacao(valor))
        {
            // Fica Pendente: não mexe nos saldos.
            _transferenciaRepository.Guardar(transferencia);
            _notificador.Notificar(contaOrigemId, "Transferência pendente de aprovação.");
            return transferencia;
        }

        contaOrigem.Debitar(valor);
        contaDestino.Creditar(valor);
        transferencia.Concluir();
        
        _contas.Guardar(contaOrigem);
        _contas.Guardar(contaDestino);

        
        _transferenciaRepository.Guardar(transferencia);
        _notificador.Notificar(contaOrigemId, "Transferência concluída com sucesso.");
        _notificador.Notificar(contaDestinoId, "Recebimento de transferência concluído com sucesso.");

        return transferencia;
    }
}
