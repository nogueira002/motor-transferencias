using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class AdicionarBeneficiarioTests
{
    // IBAN da conta e IBANs dos beneficiários são DIFERENTES (a própria conta não pode ser beneficiária).
    private const string IbanDaConta = "PT50000201231234567890154";
    private const string IbanMaria = "PT23000201231234567890155";
    private const string IbanPedro = "PT93000201231234567890156";

    private readonly ContaRepositoryFake _contaRepository;
    private readonly BeneficiarioRepositoryFake _beneficiarioRepository;
    private readonly AdicionarBeneficiario _casoDeUso;

    public AdicionarBeneficiarioTests()
    {
        _contaRepository = new ContaRepositoryFake();
        _beneficiarioRepository = new BeneficiarioRepositoryFake();

        _casoDeUso = new AdicionarBeneficiario(
            _contaRepository,
            _beneficiarioRepository);
    }

    [Fact]
    public void Executar_ComDadosValidos_DeveCriarBeneficiario()
    {
        var conta = CriarConta();

        var beneficiario = _casoDeUso.Executar(conta.Id, "Maria Silva", IbanMaria);

        Assert.NotEqual(Guid.Empty, beneficiario.Id);
        Assert.Equal(conta.Id, beneficiario.ContaId);
        Assert.Equal("Maria Silva", beneficiario.Nome);
        Assert.Equal(IbanMaria, beneficiario.Iban);
    }

    [Fact]
    public void Executar_DeveGuardarBeneficiarioNoRepositorio()
    {
        var conta = CriarConta();

        var beneficiario = _casoDeUso.Executar(conta.Id, "Maria Silva", IbanMaria);

        var guardado = _beneficiarioRepository.ObterPorId(beneficiario.Id);

        Assert.NotNull(guardado);
        Assert.Equal(beneficiario.Id, guardado.Id);
    }

    [Fact]
    public void Executar_ComContaInexistente_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<NaoEncontradoException>(() =>
            _casoDeUso.Executar(Guid.NewGuid(), "Maria Silva", IbanMaria));

        Assert.Equal("Conta não encontrada.", excecao.Message);
    }

    [Fact]
    public void Executar_ComContaIdVazio_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<NaoEncontradoException>(() =>
            _casoDeUso.Executar(Guid.Empty, "Maria Silva", IbanMaria));

        Assert.Equal("Conta não encontrada.", excecao.Message);
    }

    [Fact]
    public void Executar_ComNomeVazio_DeveLancarExcecao()
    {
        var conta = CriarConta();

        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(conta.Id, "", IbanMaria));

        Assert.Equal("O nome do beneficiário é obrigatório.", excecao.Message);
    }

    [Fact]
    public void Executar_ComIbanVazio_DeveLancarExcecao()
    {
        var conta = CriarConta();

        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(conta.Id, "Maria Silva", ""));

        Assert.Equal("O IBAN do beneficiário é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComIbanInvalido_DeveLancarExcecao()
    {
        var conta = CriarConta();

        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(conta.Id, "Maria Silva", "PT50000201231234567890155"));

        Assert.Equal("O IBAN do beneficiário é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComOIbanDaPropriaConta_DeveLancarExcecao()
    {
        var conta = CriarConta();

        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(conta.Id, "Eu", IbanDaConta));

        Assert.Equal("Não pode adicionar a própria conta como beneficiário.", excecao.Message);
    }

    [Fact]
    public void Executar_ComIbanRepetido_DeveLancarExcecaoENaoDuplicar()
    {
        var conta = CriarConta();
        _casoDeUso.Executar(conta.Id, "Maria Silva", IbanMaria);

        // O mesmo IBAN escrito com espaços e minúsculas continua a ser o mesmo.
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(conta.Id, "Mãe", "pt23 0002 0123 1234 5678 9015 5"));

        Assert.Equal("Este IBAN já está na lista de beneficiários.", excecao.Message);
        Assert.Single(_beneficiarioRepository.ListarPorConta(conta.Id));
    }

    [Fact]
    public void Executar_MesmoIbanEmContasDiferentes_DevePermitir()
    {
        var conta1 = CriarConta();
        var conta2 = CriarConta("Pedro Costa", "245678905", "pedro@email.com", "87654321", "PT63003500001234567890123");

        _casoDeUso.Executar(conta1.Id, "Maria Silva", IbanPedro);
        _casoDeUso.Executar(conta2.Id, "Maria Silva", IbanPedro);

        Assert.Single(_beneficiarioRepository.ListarPorConta(conta1.Id));
        Assert.Single(_beneficiarioRepository.ListarPorConta(conta2.Id));
    }

    private Conta CriarConta(
        string nome = "João Silva",
        string nif = "123456789",
        string email = "joao@email.com",
        string cc = "12345678",
        string iban = IbanDaConta)
    {
        return new AbrirConta(_contaRepository).Executar(nome, nif, email, cc, iban, 500m);
    }
}
