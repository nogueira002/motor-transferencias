using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// A5 – Repositório PostgreSQL de transferências. Implementa o port P6.
// Cada método faz a mesma pergunta que o fake, mas o EF transforma o LINQ em SQL.
public class TransferenciaRepositoryPostgres : ITransferenciaRepository
{
    private readonly MotorDbContext _db;

    public TransferenciaRepositoryPostgres(MotorDbContext db)
    {
        _db = db;
    }

    public Transferencia? ObterPorId(Guid id)
    {
        return _db.Transferencias.FirstOrDefault(t => t.Id == id);
    }

    public void Guardar(Transferencia transferencia)
    {
        if (_db.Entry(transferencia).State == EntityState.Detached)
            _db.Transferencias.Add(transferencia);

        _db.SaveChanges();
    }

    public decimal TotalTransferidoHoje(Guid contaOrigemId, DateTime dia)
    {
        // SELECT SUM(valor) FROM transferencias
        // WHERE conta_origem_id = @id AND data >= @inicio AND data < @fim AND estado <> 'Rejeitada'
        var inicio = DateTime.SpecifyKind(dia.Date, DateTimeKind.Utc);
        var fim = inicio.AddDays(1);

        return _db.Transferencias
            .Where(t => t.ContaOrigemId == contaOrigemId
                     && t.DataTransferencia >= inicio
                     && t.DataTransferencia < fim
                     && t.Estado != EstadoTransferencia.Rejeitada)
            .Sum(t => (decimal?)t.Valor) ?? 0m;
    }

    public IReadOnlyList<Transferencia> ListarPendentes()
    {
        // SELECT * FROM transferencias WHERE estado = 'Pendente'
        return _db.Transferencias
            .Where(t => t.Estado == EstadoTransferencia.Pendente)
            .OrderBy(t => t.DataTransferencia)
            .ToList();
    }

    public IReadOnlyList<Transferencia> ListarPorConta(Guid contaId)
    {
        // SELECT * FROM transferencias WHERE conta_origem_id = @id OR conta_destino_id = @id ORDER BY data DESC
        return _db.Transferencias
            .Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId)
            .OrderByDescending(t => t.DataTransferencia)
            .ToList();
    }
}
