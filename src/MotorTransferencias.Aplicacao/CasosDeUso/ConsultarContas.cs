using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Implementa o port P4 juntando os casos de uso UC02 e UC03. Só reencaminha.
public class ConsultarContas : IConsultarContas
{
    private readonly ConsultarSaldoMovimentos _saldoMovimentos;
    private readonly ListarContasDoCliente _listarContas;

    public ConsultarContas(ConsultarSaldoMovimentos saldoMovimentos, ListarContasDoCliente listarContas)
    {
        _saldoMovimentos = saldoMovimentos;
        _listarContas = listarContas;
    }

    public SaldoMovimentos ConsultarSaldoMovimentos(Guid contaId)
        => _saldoMovimentos.Executar(contaId);

    public IReadOnlyList<Conta> ListarContasDoCliente(Guid clienteId)
        => _listarContas.Executar(clienteId);
}
