using System;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class RejeitarTransferencia
{
    private readonly ITransferenciaRepository _transferenciaRepository;
    private readonly INotificador _notificador;

    public RejeitarTransferencia(ITransferenciaRepository transferenciaRepository, INotificador notificador)
    {
        _transferenciaRepository = transferenciaRepository;
  
        _notificador = notificador;
    }

    public void Executar(Guid transferenciaId)
    {
        var transferencia = _transferenciaRepository.ObterPorId(transferenciaId);

        if (transferencia is null)
            throw new RegraNegocioException("Transferência não encontrada.");

        if (transferencia.Estado != EstadoTransferencia.Pendente)
            throw new RegraNegocioException("A transferência não está pendente e não pode ser rejeitada.");

        transferencia.Rejeitar();

        _transferenciaRepository.Guardar(transferencia);

        _notificador.NotificarTransferencia(transferencia.ContaOrigemId, "A sua transferência foi rejeitada.");
        _notificador.NotificarTransferencia(transferencia.ContaDestinoId, "A transferência que estava pendente foi rejeitada.");
    }

}
