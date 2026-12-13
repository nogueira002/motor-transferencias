using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Infraestrutura.Persistencia;

namespace MotorTransferencias.Testes.Integracao;

// Extra – testa o repositório de beneficiários contra o PostgreSQL a sério.
[Collection("BaseDeDados")]
public class BeneficiarioRepositoryPostgresTests : TesteComBaseDeDados
{
    private readonly BeneficiarioRepositoryPostgres _repositorio;
    private readonly Conta _conta;

    public BeneficiarioRepositoryPostgresTests(BaseDeDadosFixture fixture) : base(fixture)
    {
        _repositorio = new BeneficiarioRepositoryPostgres(Db);

        // Cada beneficiário aponta para uma conta (chave estrangeira): a conta tem de existir.
        _conta = new Conta("PT50000201231234567890154", 100m, EstadoConta.Ativa);
        new ContaRepositoryPostgres(Db).Guardar(_conta);
    }

    [Fact]
    public void Guardar_e_ListarPorConta_devolve_ordenado_por_nome()
    {
        _repositorio.Guardar(new Beneficiario(_conta, "Senhorio", "PT93000201231234567890156"));
        _repositorio.Guardar(new Beneficiario(_conta, "Mãe", "PT23000201231234567890155"));
        LimparMemoriaDoEf();

        var lista = _repositorio.ListarPorConta(_conta.Id);

        Assert.Equal(new[] { "Mãe", "Senhorio" }, lista.Select(b => b.Nome));
    }

    [Fact]
    public void Remover_apaga_da_base_de_dados()
    {
        var mae = new Beneficiario(_conta, "Mãe", "PT23000201231234567890155");
        _repositorio.Guardar(mae);

        _repositorio.Remover(mae);
        LimparMemoriaDoEf();

        Assert.Null(_repositorio.ObterPorId(mae.Id));
    }

    [Fact]
    public void Base_de_dados_recusa_o_mesmo_iban_duas_vezes_na_mesma_conta()
    {
        // Proteção extra além do caso de uso: o índice único (ContaId, Iban).
        _repositorio.Guardar(new Beneficiario(_conta, "Mãe", "PT23000201231234567890155"));

        Assert.Throws<DbUpdateException>(() =>
            _repositorio.Guardar(new Beneficiario(_conta, "Mamã", "PT23000201231234567890155")));
    }
}
