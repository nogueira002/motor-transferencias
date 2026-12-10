using System.Collections.Concurrent;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// Repositório de transferências em memória (port P6). Acompanha o A4: quando as contas estão em
// memória, as transferências também têm de estar, porque na base de dados cada transferência
// aponta (chave estrangeira) para uma conta que existe na tabela "contas".
// Mesmas regras de consulta que o A5 (PostgreSQL).
public class TransferenciaRepositoryMemoria : ITransferenciaRepository
{
    private readonly ConcurrentDictionary<Guid, Transferencia> _transferencias = new();

    public Transferencia? ObterPorId(Guid id)
    {
        return _transferencias.TryGetValue(id, out var transferencia) ? transferencia : null;
    }

    public void Guardar(Transferencia transferencia)
    {
        _transferencias[transferencia.Id] = transferencia;
    }

    public decimal TotalTransferidoHoje(Guid contaOrigemId, DateTime dia)
    {
        var inicio = DateTime.SpecifyKind(dia.Date, DateTimeKind.Utc);
        var fim = inicio.AddDays(1);

        return _transferencias.Values
            .Where(t => t.ContaOrigemId == contaOrigemId
                     && t.DataTransferencia >= inicio
                     && t.DataTransferencia < fim
                     && t.Estado != EstadoTransferencia.Rejeitada)
            .Sum(t => t.Valor);
    }

    public IReadOnlyList<Transferencia> ListarPendentes()
    {
        return _transferencias.Values
            .Where(t => t.Estado == EstadoTransferencia.Pendente)
            .OrderBy(t => t.DataTransferencia)
            .ToList();
    }

    public IReadOnlyList<Transferencia> ListarPorConta(Guid contaId)
    {
        return _transferencias.Values
            .Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId)
            .OrderByDescending(t => t.DataTransferencia)
            .ToList();
    }
}
