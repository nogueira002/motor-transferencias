
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Testes.Fakes;

public class TransferenciaRepositoryFake : ITransferenciaRepository
{
    private readonly List<Transferencia> _transferencias = new();

    public Transferencia? ObterPorId(Guid id)
    {
        return _transferencias.FirstOrDefault(t => t.Id == id);
    }

    public void Guardar(Transferencia transferencia)
    {
        var existente = _transferencias.FindIndex(t => t.Id == transferencia.Id);

        if (existente >= 0)
            _transferencias[existente] = transferencia;
        else
            _transferencias.Add(transferencia);
    }

    public decimal TotalTransferidoHoje(Guid contaOrigemId, DateTime dia)
    {
        return _transferencias
            .Where(t => t.ContaOrigemId == contaOrigemId
                && t.DataTransferencia.Date == dia.Date)
            .Sum(t => t.Valor);
    }

    public IReadOnlyList<Transferencia> ListarPendentes()
    {
        return _transferencias.Where(t => t.Estado == EstadoTransferencia.Pendente).ToList();
    }

    public IReadOnlyList<Transferencia> ListarPorConta(Guid contaId)
    {
        return _transferencias.Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId).OrderByDescending(t => t.DataTransferencia).ToList();
    }
}
