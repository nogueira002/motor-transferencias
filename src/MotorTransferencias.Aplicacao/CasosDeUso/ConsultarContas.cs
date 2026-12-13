using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Implementa o port P4 juntando os casos de uso UC02, UC03 e a listagem de todas as contas. Só reencaminha.
public class ConsultarContas : IConsultarContas
{
    private readonly ConsultarSaldoMovimentos _saldoMovimentos;
    private readonly ListarContasDoCliente _listarContas;
    private readonly ListarContas _listarTodas;

    public ConsultarContas(ConsultarSaldoMovimentos saldoMovimentos, ListarContasDoCliente listarContas, ListarContas listarTodas)
    {
        _saldoMovimentos = saldoMovimentos;
        _listarContas = listarContas;
        _listarTodas = listarTodas;
    }

    public SaldoMovimentos ConsultarSaldoMovimentos(Guid contaId)
        => _saldoMovimentos.Executar(contaId);

    public IReadOnlyList<Conta> ListarContasDoCliente(Guid clienteId)
        => _listarContas.Executar(clienteId);

    public IReadOnlyList<Conta> ListarTodasAsContas()
        => _listarTodas.Executar();
}
