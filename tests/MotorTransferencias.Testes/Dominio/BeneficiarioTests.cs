using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Testes.Dominio;

public class BeneficiarioTests
{
    private const string IbanConta = "PT50000201231234567890154";
    private const string IbanBeneficiario = "PT23000201231234567890155";

    private static Conta CriarConta() => new(IbanConta, 100m, EstadoConta.Ativa);

    [Fact]
    public void Criar_beneficiario_valido_guarda_os_dados_da_conta()
    {
        var conta = CriarConta();

        var beneficiario = new Beneficiario(conta, "  Mãe  ", IbanBeneficiario);

        Assert.Equal(conta.Id, beneficiario.ContaId);
        Assert.Equal("Mãe", beneficiario.Nome);   // espaços à volta são retirados
        Assert.Equal(IbanBeneficiario, beneficiario.Iban);
    }

    [Fact]
    public void Criar_beneficiario_normaliza_o_iban()
    {
        var beneficiario = new Beneficiario(CriarConta(), "Mãe", "pt23 0002 0123 1234 5678 9015 5");

        Assert.Equal(IbanBeneficiario, beneficiario.Iban);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_beneficiario_sem_nome_lanca_excecao(string nome)
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            new Beneficiario(CriarConta(), nome, IbanBeneficiario));

        Assert.Equal("O nome do beneficiário é obrigatório.", excecao.Message);
    }

    [Fact]
    public void Criar_beneficiario_com_nome_demasiado_longo_lanca_excecao()
    {
        var nome = new string('a', Beneficiario.TamanhoMaximoNome + 1);

        Assert.Throws<RegraNegocioException>(() =>
            new Beneficiario(CriarConta(), nome, IbanBeneficiario));
    }

    [Fact]
    public void Criar_beneficiario_com_iban_invalido_lanca_excecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            new Beneficiario(CriarConta(), "Mãe", "PT50000201231234567890155"));

        Assert.Equal("O IBAN do beneficiário é inválido.", excecao.Message);
    }

    [Fact]
    public void Criar_beneficiario_com_o_iban_da_propria_conta_lanca_excecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            new Beneficiario(CriarConta(), "Eu", IbanConta));

        Assert.Equal("Não pode adicionar a própria conta como beneficiário.", excecao.Message);
    }
}
