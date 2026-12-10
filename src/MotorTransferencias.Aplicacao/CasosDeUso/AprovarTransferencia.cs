
using System;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class AprovarTransferencia
{
    private readonly ITransferenciaRepository _transferenciaRepository;
    private readonly IContaRepository _contaRepository;
    private readonly INotificador _notificador;

    public AprovarTransferencia( ITransferenciaRepository transferenciaRepository, IContaRepository contaRepository, INotificador notificador)
    {
        _transferenciaRepository = transferenciaRepository;
        _contaRepository = contaRepository;
        _notificador = notificador;
    }

    public void Executar(Guid transferenciaId)
    {
        var transferencia = _transferenciaRepository.ObterPorId(transferenciaId);

        if (transferencia is null)
            throw new NaoEncontradoException("Transferência não encontrada.");

        if (transferencia.Estado != EstadoTransferencia.Pendente)
            throw new RegraNegocioException("A transferência não está pendente e não pode ser aprovada.");

        var contaOrigem = _contaRepository.ObterPorId(transferencia.ContaOrigemId);

        var contaDestino = _contaRepository.ObterPorId(transferencia.ContaDestinoId);

        if (contaOrigem is null || contaDestino is null)
            throw new RegraNegocioException("Contas envolvidas na transferência não encontradas.");

        // Volta a validar as duas pontas antes de mexer em saldos: o saldo ou o estado
        // das contas podem ter mudado desde o pedido (Fluxo 2 do relatório, RNF03).
        contaOrigem.ValidarDebito(transferencia.Valor);
        contaDestino.ValidarCredito(transferencia.Valor);

        contaOrigem.Debitar(transferencia.Valor);
        contaDestino.Creditar(transferencia.Valor);
        transferencia.Concluir();

        _contaRepository.Guardar(contaOrigem);
        _contaRepository.Guardar(contaDestino);
        _transferenciaRepository.Guardar(transferencia);

        _notificador.Notificar(transferencia.ContaOrigemId,"A sua transferência foi aprovada e concluída com sucesso.");
        _notificador.Notificar(transferencia.ContaDestinoId,"Recebeu uma transferência com sucesso.");
    }
}
