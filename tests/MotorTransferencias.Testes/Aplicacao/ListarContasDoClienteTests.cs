using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

// UC03 – Listar contas do cliente.
public class ListarContasDoClienteTests
{
    [Fact]
    public void Listar_contas_devolve_so_as_contas_do_cliente()
    {
        var contas = new ContaRepositoryFake();
        var abrir = new AbrirConta(contas);

        // Ana abre a 1ª conta (o AbrirConta cria a cliente e põe-na como titular)
        var conta1 = abrir.Executar("Ana", "123456789", "ana@x.pt", "111", "PT50000201231234567890154", 100m);
        var ana = conta1.Titulares.First().Cliente;

        // 2ª conta da Ana (mesmo cliente, por isso não dá para usar o AbrirConta)
        var conta2 = new Conta("PT23000201231234567890155", 50m, EstadoConta.Ativa);
        conta2.AdicionarTitular(ana, TipoTitular.Principal);
        contas.Guardar(conta2);

        // Conta de outra pessoa – não pode aparecer
        var contaRui = abrir.Executar("Rui", "245678905", "rui@x.pt", "222", "PT93000201231234567890156", 0m);

        var resultado = new ListarContasDoCliente(contas).Executar(ana.Id);

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.Id == conta1.Id);
        Assert.Contains(resultado, c => c.Id == conta2.Id);
        Assert.DoesNotContain(resultado, c => c.Id == contaRui.Id);
    }

    [Fact]
    public void Listar_contas_inclui_contas_onde_o_cliente_e_secundario()
    {
        var contas = new ContaRepositoryFake();
        var abrir = new AbrirConta(contas);

        var contaRui = abrir.Executar("Rui", "245678905", "rui@x.pt", "222", "PT93000201231234567890156", 0m);
        var contaAna = abrir.Executar("Ana", "123456789", "ana@x.pt", "111", "PT50000201231234567890154", 100m);
        var ana = contaAna.Titulares.First().Cliente;

        // A Ana passa a ser titular secundária da conta do Rui
        contaRui.AdicionarTitular(ana, TipoTitular.Secundario);
        contas.Guardar(contaRui);

        var resultado = new ListarContasDoCliente(contas).Executar(ana.Id);

        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, c => c.Id == contaRui.Id);
    }

    [Fact]
    public void Listar_contas_de_cliente_sem_contas_devolve_lista_vazia()
    {
        var contas = new ContaRepositoryFake();
        new AbrirConta(contas).Executar("Ana", "123456789", "ana@x.pt", "111", "PT50000201231234567890154", 100m);

        var resultado = new ListarContasDoCliente(contas).Executar(Guid.NewGuid());

        Assert.Empty(resultado);
    }
}
