
using System;
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class AbrirContaTests
{
    private readonly ContaRepositoryFake _contaRepository;
    private readonly AbrirConta _casoDeUso;

    public AbrirContaTests()
    {
        _contaRepository = new ContaRepositoryFake();
        _casoDeUso = new AbrirConta(_contaRepository);
    }

    [Fact]
    public void Executar_ComDadosValidos_DeveCriarContaAtiva()
    {
        var nome = "João Silva";
        var nif = "123456789";
        var email = "joao@email.com";
        var cc = "12345678";
        var iban = "PT50000201231234567890154";
        var saldoInicial = 500m;

        var conta = _casoDeUso.Executar(
            nome, nif, email, cc, iban, saldoInicial);

        Assert.NotNull(conta);
        Assert.NotEqual(Guid.Empty, conta.Id);
        Assert.Equal(iban, conta.Iban);
        Assert.Equal(saldoInicial, conta.Saldo);
        Assert.Equal(EstadoConta.Ativa, conta.Estado);
    }

    [Fact]
    public void Executar_ComNomeVazio_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "", "123456789", "joao@email.com",
                "12345678", "PT50000201231234567890154", 500m));

        Assert.Equal("O nome do cliente é obrigatório.", excecao.Message);
    }

    [Fact]
    public void Executar_ComNifVazio_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "João Silva", "", "joao@email.com",
                "12345678", "PT50000201231234567890154", 500m));

        Assert.Equal("O NIF do cliente é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComNifInvalido_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "João Silva", "123456788", "joao@email.com",
                "12345678", "PT50000201231234567890154", 500m));

        Assert.Equal("O NIF do cliente é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComIbanVazio_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "João Silva", "123456789", "joao@email.com",
                "12345678", "", 500m));

        Assert.Equal("O IBAN é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComIbanInvalido_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "João Silva", "123456789", "joao@email.com",
                "12345678", "PT50000201231234567890155", 500m));

        Assert.Equal("O IBAN é inválido.", excecao.Message);
    }

    [Fact]
    public void Executar_ComSaldoNegativo_DeveLancarExcecao()
    {
        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar(
                "João Silva", "123456789", "joao@email.com",
                "12345678", "PT50000201231234567890154", -10m));

        Assert.Equal("O saldo não pode ser negativo.", excecao.Message);
    }

    [Fact]
    public void Executar_DeveGuardarContaNoRepositorio()
    {
        var conta = _casoDeUso.Executar(
            "João Silva",
            "123456789",
            "joao@email.com",
            "12345678",
            "PT50000201231234567890154",
            500m);

        var contaGuardada = _contaRepository.ObterPorId(conta.Id);

        Assert.NotNull(contaGuardada);
        Assert.Equal(conta.Id, contaGuardada.Id);
    }

    [Fact]
    public void Executar_DeveAdicionarClienteComoTitularPrincipal()
    {
        var conta = _casoDeUso.Executar(
            "João Silva",
            "123456789",
            "joao@email.com",
            "12345678",
            "PT50000201231234567890154",
            500m);

        Assert.Single(conta.Titulares);

        var titular = conta.Titulares.Single();

        Assert.Equal(TipoTitular.Principal, titular.Tipo);
        Assert.Equal("João Silva", titular.Cliente.Nome);
        Assert.Equal("123456789", titular.Cliente.Nif);
    }

    [Fact]
    public void Executar_ComIbanJaUsado_DeveLancarExcecao()
    {
        _casoDeUso.Executar("Ana", "123456789", "ana@x.pt", "1", "PT50000201231234567890154", 10m);

        var excecao = Assert.Throws<RegraNegocioException>(() =>
            _casoDeUso.Executar("Rui", "245678905", "rui@x.pt", "2", "PT50000201231234567890154", 10m));

        Assert.Equal("Já existe uma conta com este IBAN.", excecao.Message);
    }

    [Fact]
    public void Executar_ComNifJaConhecido_DeveAbrirContaParaOMesmoCliente()
    {
        var primeira = _casoDeUso.Executar("Ana", "123456789", "ana@x.pt", "1", "PT50000201231234567890154", 10m);
        var segunda = _casoDeUso.Executar("Ana", "123456789", "ana@x.pt", "1", "PT23000201231234567890155", 20m);

        var clienteId = primeira.Titulares.First().Cliente.Id;
        Assert.Equal(clienteId, segunda.Titulares.First().Cliente.Id);
        Assert.Equal(2, _contaRepository.ListarPorCliente(clienteId).Count);
    }

    [Fact]
    public void ListarContas_DevolveTodasAsContasAbertas()
    {
        _casoDeUso.Executar("Ana", "123456789", "ana@x.pt", "1", "PT50000201231234567890154", 10m);
        _casoDeUso.Executar("Rui", "245678905", "rui@x.pt", "2", "PT23000201231234567890155", 20m);

        var contas = new ListarContas(_contaRepository).Executar();

        Assert.Equal(2, contas.Count);
    }
}
