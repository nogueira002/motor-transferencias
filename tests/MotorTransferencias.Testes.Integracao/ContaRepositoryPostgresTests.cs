using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Infraestrutura.Persistencia;

namespace MotorTransferencias.Testes.Integracao;

// A3 – testa o repositório de contas contra o PostgreSQL a sério.
[Collection("BaseDeDados")]
public class ContaRepositoryPostgresTests : TesteComBaseDeDados
{
    private readonly ContaRepositoryPostgres _repositorio;

    public ContaRepositoryPostgresTests(BaseDeDadosFixture fixture) : base(fixture)
    {
        _repositorio = new ContaRepositoryPostgres(Db);
    }

    private static Conta CriarConta(string iban, decimal saldo, Cliente titular)
    {
        var conta = new Conta(iban, saldo, EstadoConta.Ativa);
        conta.AdicionarTitular(titular, TipoTitular.Principal);
        return conta;
    }

    [Fact]
    public void Guardar_e_ObterPorId_traz_a_conta_com_os_titulares()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        var conta = CriarConta("PT50000201231234567890154", 300m, ana);

        _repositorio.Guardar(conta);
        LimparMemoriaDoEf();

        var lida = _repositorio.ObterPorId(conta.Id);

        Assert.NotNull(lida);
        Assert.Equal(300m, lida.Saldo);
        Assert.Equal("Ana", Assert.Single(lida.Titulares).Cliente.Nome);
    }

    [Fact]
    public void ObterPorId_de_conta_inexistente_devolve_null()
    {
        Assert.Null(_repositorio.ObterPorId(Guid.NewGuid()));
    }

    [Fact]
    public void Guardar_conta_existente_atualiza_o_saldo()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        var conta = CriarConta("PT50000201231234567890154", 300m, ana);
        _repositorio.Guardar(conta);

        conta.Debitar(100m);
        _repositorio.Guardar(conta);
        LimparMemoriaDoEf();

        Assert.Equal(200m, _repositorio.ObterPorId(conta.Id)!.Saldo);
    }

    [Fact]
    public void ListarPorCliente_devolve_so_as_contas_onde_o_cliente_e_titular()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        var rui = new Cliente(Guid.NewGuid(), "Rui", "245678905", "rui@x.pt", "2");
        var contaAna1 = CriarConta("PT50000201231234567890154", 10m, ana);
        var contaAna2 = CriarConta("PT23000201231234567890155", 20m, ana);
        var contaRui = CriarConta("PT93000201231234567890156", 30m, rui);

        _repositorio.Guardar(contaAna1);
        _repositorio.Guardar(contaAna2);
        _repositorio.Guardar(contaRui);
        LimparMemoriaDoEf();

        var contas = _repositorio.ListarPorCliente(ana.Id);

        Assert.Equal(2, contas.Count);
        Assert.DoesNotContain(contas, c => c.Id == contaRui.Id);
    }

    [Fact]
    public void ExisteIban_e_ObterClientePorNif_procuram_na_base_de_dados()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        _repositorio.Guardar(CriarConta("PT50000201231234567890154", 10m, ana));
        LimparMemoriaDoEf();

        Assert.True(_repositorio.ExisteIban("PT50000201231234567890154"));
        Assert.False(_repositorio.ExisteIban("PT23000201231234567890155"));
        Assert.Equal(ana.Id, _repositorio.ObterClientePorNif("123456789")?.Id);
        Assert.Null(_repositorio.ObterClientePorNif("245678905"));
    }

    [Fact]
    public void Segunda_conta_do_mesmo_cliente_e_guardada_sem_duplicar_o_cliente()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        _repositorio.Guardar(CriarConta("PT50000201231234567890154", 10m, ana));
        LimparMemoriaDoEf();

        // Como no UC07: vai buscar o cliente já existente e abre-lhe outra conta.
        var mesmaAna = _repositorio.ObterClientePorNif("123456789")!;
        _repositorio.Guardar(CriarConta("PT23000201231234567890155", 20m, mesmaAna));
        LimparMemoriaDoEf();

        Assert.Equal(2, _repositorio.ListarPorCliente(ana.Id).Count);
        Assert.Equal(1, Db.Clientes.Count(c => c.Nif == "123456789"));
    }

    [Fact]
    public void ListarTodas_devolve_as_contas_com_os_titulares()
    {
        var ana = new Cliente(Guid.NewGuid(), "Ana", "123456789", "ana@x.pt", "1");
        var rui = new Cliente(Guid.NewGuid(), "Rui", "245678905", "rui@x.pt", "2");
        _repositorio.Guardar(CriarConta("PT50000201231234567890154", 10m, ana));
        _repositorio.Guardar(CriarConta("PT23000201231234567890155", 20m, rui));
        LimparMemoriaDoEf();

        var contas = _repositorio.ListarTodas();

        Assert.Equal(2, contas.Count);
        Assert.All(contas, c => Assert.Single(c.Titulares));
    }
}
