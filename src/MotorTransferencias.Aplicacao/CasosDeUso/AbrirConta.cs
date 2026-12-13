using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// UC07 – Abrir conta.
// As validações estão no domínio: o Cliente valida nome e NIF, a Conta valida IBAN e saldo.
// O caso de uso junta as regras que precisam do repositório:
//  - o IBAN não pode estar já em uso;
//  - se já existe um cliente com este NIF, a conta nova fica dele (um cliente pode ter várias contas).
public class AbrirConta
{
    private readonly IContaRepository _contaRepository;

    public AbrirConta(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public Conta Executar(string nome, string nif, string email, string cc, string iban, decimal saldoInicial)
    {
        var novoCliente = new Cliente(Guid.NewGuid(), nome, nif, email, cc);

        var conta = new Conta(iban, saldoInicial, EstadoConta.Ativa);

        if (_contaRepository.ExisteIban(conta.Iban))
            throw new RegraNegocioException("Já existe uma conta com este IBAN.");

        // Cliente já conhecido → reutiliza-o (mantém os dados que já tinha); senão, é um cliente novo.
        var cliente = _contaRepository.ObterClientePorNif(novoCliente.Nif) ?? novoCliente;

        conta.AdicionarTitular(cliente, TipoTitular.Principal);

        _contaRepository.Guardar(conta);

        return conta;
    }
}
