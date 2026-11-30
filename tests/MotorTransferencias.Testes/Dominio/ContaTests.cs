using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Testes.Dominio;

public class ContaTests
{
    private static Conta NovaConta(decimal saldo = 100m, EstadoConta estado = EstadoConta.Ativa) =>
        new("PT50000000000000000000001", saldo, estado);

    private static Cliente NovoCliente(string nome = "Ana Silva") =>
        new(Guid.NewGuid(), nome, "123456789", "ana@exemplo.pt", "12345678");

    [Fact]
    public void Debitar_com_saldo_suficiente_baixa_o_saldo()
    {
        var conta = NovaConta();

        conta.Debitar(30m);

        Assert.Equal(70m, conta.Saldo);
    }

    [Fact]
    public void Debitar_mais_do_que_o_saldo_e_recusado()
    {
        var conta = NovaConta();

        var exception = Assert.Throws<RegraNegocioException>(() => conta.Debitar(150m));

        Assert.Equal("Saldo insuficiente para debitar o valor especificado.", exception.Message);
        Assert.Equal(100m, conta.Saldo);
    }

    [Fact]
    public void Debitar_de_conta_bloqueada_e_recusado()
    {
        var conta = NovaConta(estado: EstadoConta.Bloqueada);

        var exception = Assert.Throws<RegraNegocioException>(() => conta.Debitar(50m));

        Assert.Equal("A conta está bloqueada e não pode ser debitada.", exception.Message);
        Assert.Equal(100m, conta.Saldo);
    }

    [Fact]
    public void Debitar_valor_negativo_e_recusado()
    {
        var conta = NovaConta();

        Assert.Throws<RegraNegocioException>(() => conta.Debitar(-100m));
        Assert.Equal(100m, conta.Saldo);
    }

    [Fact]
    public void Creditar_aumenta_o_saldo()
    {
        var conta = NovaConta();

        conta.Creditar(25m);

        Assert.Equal(125m, conta.Saldo);
    }

    [Fact]
    public void Creditar_em_conta_bloqueada_e_recusado()
    {
        var conta = NovaConta(estado: EstadoConta.Bloqueada);

        var exception = Assert.Throws<RegraNegocioException>(() => conta.Creditar(50m));

        Assert.Equal("A conta está bloqueada e não pode ser creditada.", exception.Message);
        Assert.Equal(100m, conta.Saldo);
    }

    [Fact]
    public void Bloquear_impede_debitos_seguintes()
    {
        var conta = NovaConta();

        conta.Bloquear();

        Assert.Equal(EstadoConta.Bloqueada, conta.Estado);
        Assert.Throws<RegraNegocioException>(() => conta.Debitar(10m));
    }

    [Fact]
    public void Adicionar_segundo_titular_principal_e_recusado()
    {
        var conta = NovaConta();
        conta.AdicionarTitular(NovoCliente("Ana"), ClientePapel.Principal);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            conta.AdicionarTitular(NovoCliente("Rui"), ClientePapel.Principal));

        Assert.Equal("A conta já tem um titular principal.", exception.Message);
        Assert.Single(conta.Titulares);
    }

    [Fact]
    public void Conta_pode_ter_um_principal_e_um_secundario()
    {
        var conta = NovaConta();

        conta.AdicionarTitular(NovoCliente("Ana"), ClientePapel.Principal);
        conta.AdicionarTitular(NovoCliente("Rui"), ClientePapel.Secundario);

        Assert.Equal(2, conta.Titulares.Count);
    }

    [Fact]
    public void Adicionar_o_mesmo_cliente_duas_vezes_e_recusado()
    {
        var conta = NovaConta();
        var cliente = NovoCliente();
        conta.AdicionarTitular(cliente, ClientePapel.Principal);

        Assert.Throws<RegraNegocioException>(() => conta.AdicionarTitular(cliente, ClientePapel.Secundario));
    }
}
