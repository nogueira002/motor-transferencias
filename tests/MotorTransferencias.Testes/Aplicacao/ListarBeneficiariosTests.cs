using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class ListarBeneficiariosTests
{
    private readonly BeneficiarioRepositoryFake _beneficiarioRepository;
    private readonly ListarBeneficiarios _casoDeUso;

    // Duas contas com IBANs diferentes dos beneficiários usados.
    private readonly Conta _conta1 = new("PT50000201231234567890154", 100m, EstadoConta.Ativa);
    private readonly Conta _conta2 = new("PT63003500001234567890123", 100m, EstadoConta.Ativa);

    public ListarBeneficiariosTests()
    {
        _beneficiarioRepository = new BeneficiarioRepositoryFake();
        _casoDeUso = new ListarBeneficiarios(_beneficiarioRepository);
    }

    [Fact]
    public void Executar_ComBeneficiariosExistentes_DeveDevolverListaOrdenadaPorNome()
    {
        _beneficiarioRepository.Guardar(new Beneficiario(_conta1, "Pedro Costa", "PT93000201231234567890156"));
        _beneficiarioRepository.Guardar(new Beneficiario(_conta1, "Maria Silva", "PT23000201231234567890155"));

        var resultado = _casoDeUso.Executar(_conta1.Id);

        Assert.Equal(new[] { "Maria Silva", "Pedro Costa" }, resultado.Select(b => b.Nome));
    }

    [Fact]
    public void Executar_SemBeneficiarios_DeveDevolverListaVazia()
    {
        var resultado = _casoDeUso.Executar(_conta1.Id);

        Assert.Empty(resultado);
    }

    [Fact]
    public void Executar_ComBeneficiariosDeOutrasContas_DeveDevolverApenasDaContaPretendida()
    {
        _beneficiarioRepository.Guardar(new Beneficiario(_conta1, "Maria Silva", "PT23000201231234567890155"));
        _beneficiarioRepository.Guardar(new Beneficiario(_conta2, "Pedro Costa", "PT93000201231234567890156"));

        var resultado = _casoDeUso.Executar(_conta1.Id);

        Assert.Single(resultado);
        Assert.Equal("Maria Silva", resultado[0].Nome);
        Assert.Equal(_conta1.Id, resultado[0].ContaId);
    }
}
