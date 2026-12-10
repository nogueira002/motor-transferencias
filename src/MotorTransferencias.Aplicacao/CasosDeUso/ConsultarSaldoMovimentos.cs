using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// UC02 – Consultar saldo e movimentos.
// Só lê: não altera nada, por isso não guarda nem notifica.
public class ConsultarSaldoMovimentos
{
    private readonly IContaRepository _contaRepository;
    private readonly ITransferenciaRepository _transferenciaRepository;

    public ConsultarSaldoMovimentos(
        IContaRepository contaRepository,
        ITransferenciaRepository transferenciaRepository)
    {
        _contaRepository = contaRepository;
        _transferenciaRepository = transferenciaRepository;
    }

    public SaldoMovimentos Executar(Guid contaId)
    {
        // 1. Ir buscar a conta (P5) – se não existir, erro
        var conta = _contaRepository.ObterPorId(contaId);

        if (conta is null)
            throw new NaoEncontradoException("Conta não encontrada.");

        // 2. Ir buscar os movimentos da conta (P6) – quem filtra é o adapter
        var movimentos = _transferenciaRepository.ListarPorConta(contaId);

        // 3. Juntar tudo no "pacote" e devolver
        return new SaldoMovimentos(conta.Id, conta.Iban, conta.Saldo, movimentos);
    }
}
