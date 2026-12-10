using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Infraestrutura.Persistencia;

// Os testes partilham a mesma base de dados: não podem correr em paralelo.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace MotorTransferencias.Testes.Integracao;

// Prepara, UMA vez, uma base de dados só para testes (separada da de desenvolvimento):
// apaga-a se existir e cria-a de novo com as migrations do projeto.
public class BaseDeDadosFixture
{
    // Em local usa o PostgreSQL do docker-compose; na pipeline (CI) vem da variável de ambiente.
    public string ConnectionString { get; } =
        Environment.GetEnvironmentVariable("MOTOR_DB_TESTES")
        ?? "Host=localhost;Port=5433;Database=motor_transferencias_testes;Username=motor;Password=motor_dev";

    public BaseDeDadosFixture()
    {
        using var db = CriarContexto();
        db.Database.EnsureDeleted();
        db.Database.Migrate();
    }

    public MotorDbContext CriarContexto() =>
        new(new DbContextOptionsBuilder<MotorDbContext>().UseNpgsql(ConnectionString).Options);
}

[CollectionDefinition("BaseDeDados")]
public class BaseDeDadosColecao : ICollectionFixture<BaseDeDadosFixture> { }

// Base de cada classe de testes: cada teste corre dentro de uma transação que é desfeita no fim.
// Assim os testes não deixam lixo e não interferem uns com os outros.
public abstract class TesteComBaseDeDados : IDisposable
{
    protected readonly MotorDbContext Db;
    private readonly Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction _transacao;

    protected TesteComBaseDeDados(BaseDeDadosFixture fixture)
    {
        Db = fixture.CriarContexto();
        _transacao = Db.Database.BeginTransaction();
    }

    // Esquece o que o EF tem em memória: a leitura seguinte vem mesmo da base de dados.
    protected void LimparMemoriaDoEf() => Db.ChangeTracker.Clear();

    public void Dispose()
    {
        _transacao.Dispose();   // sem Commit → rollback
        Db.Dispose();
    }
}
