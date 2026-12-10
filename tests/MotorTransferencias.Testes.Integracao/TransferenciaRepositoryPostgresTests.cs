using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Infraestrutura.Persistencia;

namespace MotorTransferencias.Testes.Integracao;

// A5 – testa o repositório de transferências contra o PostgreSQL a sério.
[Collection("BaseDeDados")]
public class TransferenciaRepositoryPostgresTests : TesteComBaseDeDados
{
    private static readonly DateTime Hoje = new(2026, 12, 10, 10, 0, 0, DateTimeKind.Utc);

    private readonly TransferenciaRepositoryPostgres _repositorio;
    private readonly Conta _contaA;
    private readonly Conta _contaB;

    public TransferenciaRepositoryPostgresTests(BaseDeDadosFixture fixture) : base(fixture)
    {
        _repositorio = new TransferenciaRepositoryPostgres(Db);

        // As transferências apontam para contas (chave estrangeira): as contas têm de existir.
        _contaA = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        _contaB = new Conta("PT23000201231234567890155", 1000m, EstadoConta.Ativa);
        var contas = new ContaRepositoryPostgres(Db);
        contas.Guardar(_contaA);
        contas.Guardar(_contaB);
    }

    private Transferencia Guardar(decimal valor, DateTime data, Guid origem, Guid destino, EstadoTransferencia estado)
    {
        var t = new Transferencia(valor, data, origem, destino);
        if (estado == EstadoTransferencia.Concluida) t.Concluir();
        if (estado == EstadoTransferencia.Rejeitada) t.Rejeitar();
        _repositorio.Guardar(t);
        return t;
    }

    [Fact]
    public void TotalTransferidoHoje_soma_so_as_de_hoje_da_conta_e_ignora_as_rejeitadas()
    {
        Guardar(100m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Concluida);            // conta
        Guardar(200m, Hoje.AddHours(5), _contaA.Id, _contaB.Id, EstadoTransferencia.Pendente);  // conta
        Guardar(400m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Rejeitada);             // rejeitada: não conta
        Guardar(800m, Hoje.AddDays(-1), _contaA.Id, _contaB.Id, EstadoTransferencia.Concluida); // ontem: não conta
        Guardar(1600m, Hoje, _contaB.Id, _contaA.Id, EstadoTransferencia.Concluida);            // outra origem: não conta

        Assert.Equal(300m, _repositorio.TotalTransferidoHoje(_contaA.Id, Hoje));
    }

    [Fact]
    public void TotalTransferidoHoje_sem_transferencias_devolve_zero()
    {
        Assert.Equal(0m, _repositorio.TotalTransferidoHoje(_contaA.Id, Hoje));
    }

    [Fact]
    public void ListarPendentes_devolve_so_as_pendentes_da_mais_antiga_para_a_mais_recente()
    {
        var recente = Guardar(1500m, Hoje.AddHours(2), _contaA.Id, _contaB.Id, EstadoTransferencia.Pendente);
        var antiga = Guardar(1200m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Pendente);
        Guardar(50m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Concluida);
        LimparMemoriaDoEf();

        var pendentes = _repositorio.ListarPendentes();

        Assert.Equal(new[] { antiga.Id, recente.Id }, pendentes.Select(t => t.Id));
    }

    [Fact]
    public void ListarPorConta_devolve_enviadas_e_recebidas_da_mais_recente_para_a_mais_antiga()
    {
        var enviada = Guardar(10m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Concluida);
        var recebida = Guardar(20m, Hoje.AddHours(1), _contaB.Id, _contaA.Id, EstadoTransferencia.Concluida);
        LimparMemoriaDoEf();

        var movimentos = _repositorio.ListarPorConta(_contaA.Id);

        Assert.Equal(new[] { recebida.Id, enviada.Id }, movimentos.Select(t => t.Id));
    }

    [Fact]
    public void Guardar_e_ObterPorId_mantem_o_estado()
    {
        var t = Guardar(1500m, Hoje, _contaA.Id, _contaB.Id, EstadoTransferencia.Pendente);
        LimparMemoriaDoEf();

        var lida = _repositorio.ObterPorId(t.Id);

        Assert.NotNull(lida);
        Assert.Equal(EstadoTransferencia.Pendente, lida.Estado);
        Assert.Equal(1500m, lida.Valor);
    }
}
