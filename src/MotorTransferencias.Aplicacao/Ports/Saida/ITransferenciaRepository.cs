using System;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Saida;

public interface ITransferenciaRepository
{
    Transferencia? ObterPorId(Guid id);

    void Guardar(Transferencia transferencia);

    decimal TotalTransferidoHoje(Guid contaOrigemId, DateTime dia);
    
    IReadOnlyList<Transferencia> ListarPendentes();

    IReadOnlyList<Transferencia> ListarPorConta(Guid contaId);
} 