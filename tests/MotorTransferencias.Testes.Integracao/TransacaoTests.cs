using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Infraestrutura.Persistencia;

namespace MotorTransferencias.Testes.Integracao;

// RNF03 – prova o mecanismo usado pelo middleware TransacaoPorPedido:
// vários SaveChanges dentro da mesma transação e uma falha a meio → não fica nada gravado.
[Collection("BaseDeDados")]
public class TransacaoTests
{
    private readonly BaseDeDadosFixture _fixture;

    public TransacaoTests(BaseDeDadosFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void Varios_SaveChanges_sem_Commit_nao_gravam_nada()
    {
        var origem = new Conta("PT50000201231234567890154", 100m, EstadoConta.Ativa);
        var destino = new Conta("PT23000201231234567890155", 100m, EstadoConta.Ativa);

        using (var db = _fixture.CriarContexto())
        using (var transacao = db.Database.BeginTransaction())
        {
            var contas = new ContaRepositoryPostgres(db);
            contas.Guardar(origem);    // 1.º SaveChanges
            contas.Guardar(destino);   // 2.º SaveChanges
            // falha antes do Commit: a transação é descartada ao sair do using
        }

        using var leitura = _fixture.CriarContexto();
        Assert.False(leitura.Contas.Any(c => c.Id == origem.Id || c.Id == destino.Id));
    }

    [Fact]
    public void Varios_SaveChanges_com_Commit_gravam_tudo()
    {
        var origem = new Conta("PT50000201231234567890154", 100m, EstadoConta.Ativa);
        var destino = new Conta("PT23000201231234567890155", 100m, EstadoConta.Ativa);

        try
        {
            using (var db = _fixture.CriarContexto())
            using (var transacao = db.Database.BeginTransaction())
            {
                var contas = new ContaRepositoryPostgres(db);
                contas.Guardar(origem);
                contas.Guardar(destino);
                transacao.Commit();
            }

            using var leitura = _fixture.CriarContexto();
            Assert.Equal(2, leitura.Contas.Count(c => c.Id == origem.Id || c.Id == destino.Id));
        }
        finally
        {
            // Este teste grava a sério: limpa no fim para não afetar os outros.
            using var limpeza = _fixture.CriarContexto();
            limpeza.Contas.RemoveRange(limpeza.Contas.Where(c => c.Id == origem.Id || c.Id == destino.Id));
            limpeza.SaveChanges();
        }
    }
}
