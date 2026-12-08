using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// UC07 – Abrir conta.
// As validações estão no domínio: o Cliente valida nome e NIF, a Conta valida IBAN e saldo.
// O caso de uso só chama as peças pela ordem certa.
public class AbrirConta
{
    private readonly IContaRepository _contaRepository;

    public AbrirConta(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public Conta Executar(string nome, string nif, string email, string cc, string iban, decimal saldoInicial)
    {
        var cliente = new Cliente(Guid.NewGuid(), nome, nif, email, cc);

        var conta = new Conta(iban, saldoInicial, EstadoConta.Ativa);

        conta.AdicionarTitular(cliente, TipoTitular.Principal);

        _contaRepository.Guardar(conta);

        return conta;
    }
}
