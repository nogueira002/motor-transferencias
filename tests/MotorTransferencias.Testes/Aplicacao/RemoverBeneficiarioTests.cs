using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class RemoverBeneficiarioTests
{
    private readonly BeneficiarioRepositoryFake _beneficiarioRepository = new();
    private readonly RemoverBeneficiario _casoDeUso;

    private readonly Conta _conta1 = new("PT50000201231234567890154", 100m, EstadoConta.Ativa);
    private readonly Conta _conta2 = new("PT63003500001234567890123", 100m, EstadoConta.Ativa);

    public RemoverBeneficiarioTests()
    {
        _casoDeUso = new RemoverBeneficiario(_beneficiarioRepository);
    }

    [Fact]
    public void Executar_ComBeneficiarioDaConta_DeveRemover()
    {
        var beneficiario = new Beneficiario(_conta1, "Maria Silva", "PT23000201231234567890155");
        _beneficiarioRepository.Guardar(beneficiario);

        _casoDeUso.Executar(_conta1.Id, beneficiario.Id);

        Assert.Empty(_beneficiarioRepository.ListarPorConta(_conta1.Id));
    }

    [Fact]
    public void Executar_ComBeneficiarioInexistente_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<NaoEncontradoException>(() =>
            _casoDeUso.Executar(_conta1.Id, Guid.NewGuid()));

        Assert.Equal("Beneficiário não encontrado.", excecao.Message);
    }

    [Fact]
    public void Executar_ComBeneficiarioDeOutraConta_DeveLancarExcecaoENaoRemover()
    {
        var beneficiarioDaConta2 = new Beneficiario(_conta2, "Pedro Costa", "PT93000201231234567890156");
        _beneficiarioRepository.Guardar(beneficiarioDaConta2);

        // A conta 1 não pode apagar os favoritos da conta 2.
        var excecao = Assert.Throws<NaoEncontradoException>(() =>
            _casoDeUso.Executar(_conta1.Id, beneficiarioDaConta2.Id));

        Assert.Equal("Beneficiário não encontrado.", excecao.Message);
        Assert.Single(_beneficiarioRepository.ListarPorConta(_conta2.Id));
    }
}
