
using System;
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;
using Xunit;

namespace MotorTransferencias.Testes.Aplicacao;

public class DesbloquearContaTests
{
    private readonly ContaRepositoryFake _contaRepository;
    private readonly NotificadorFake _notificador;
    private readonly DesbloquearConta _casoDeUso;

    public DesbloquearContaTests()
    {
        _contaRepository = new ContaRepositoryFake();
        _notificador = new NotificadorFake();

        _casoDeUso = new DesbloquearConta(
            _contaRepository,
            _notificador);
    }

    [Fact]
    public void Executar_ComContaBloqueada_DeveDesbloquearConta()
    {
        var conta = CriarConta(EstadoConta.Bloqueada);
        _contaRepository.Guardar(conta);

        _casoDeUso.Executar(conta.Id);

        Assert.Equal(EstadoConta.Ativa, conta.Estado);
    }

    [Fact]
    public void Executar_ComContaInexistente_DeveLancarExcecao()
    {
        var contaId = Guid.NewGuid();

        var excecao = Assert.Throws<RegraNegocioException>(
            () => _casoDeUso.Executar(contaId));

        Assert.Equal("Conta não encontrada.", excecao.Message);
    }

    [Fact]
    public void Executar_ComContaJaAtiva_DeveLancarExcecao()
    {
        var conta = CriarConta(EstadoConta.Ativa);
        _contaRepository.Guardar(conta);

        var excecao = Assert.Throws<RegraNegocioException>(
            () => _casoDeUso.Executar(conta.Id));

        Assert.Equal("A conta já está ativa.", excecao.Message);
    }

    [Fact]
    public void Executar_ComContaBloqueada_DeveGuardarContaNoRepositorio()
    {
        var conta = CriarConta(EstadoConta.Bloqueada);
        _contaRepository.Guardar(conta);

        _casoDeUso.Executar(conta.Id);

        var contaGuardada = _contaRepository.ObterPorId(conta.Id);

        Assert.NotNull(contaGuardada);
        Assert.Equal(EstadoConta.Ativa, contaGuardada.Estado);
    }

    [Fact]
    public void Executar_ComContaBloqueada_DeveEnviarNotificacao()
    {
        var conta = CriarConta(EstadoConta.Bloqueada);
        _contaRepository.Guardar(conta);

        _casoDeUso.Executar(conta.Id);

        Assert.Contains(
            _notificador.Notificacoes,
            n => n.ContaId == conta.Id &&
                 n.Mensagem == "A sua conta foi desbloqueada.");
    }

    [Fact]
    public void Executar_ComContaInexistente_NaoDeveEnviarNotificacao()
    {
        var contaId = Guid.NewGuid();

        Assert.Throws<RegraNegocioException>(
            () => _casoDeUso.Executar(contaId));

        Assert.Empty(_notificador.Notificacoes);
    }

    [Fact]
    public void Executar_ComContaJaAtiva_NaoDeveEnviarNotificacao()
    {
        var conta = CriarConta(EstadoConta.Ativa);
        _contaRepository.Guardar(conta);

        Assert.Throws<RegraNegocioException>(
            () => _casoDeUso.Executar(conta.Id));

        Assert.Empty(_notificador.Notificacoes);
    }

    private static Conta CriarConta(
        EstadoConta estado = EstadoConta.Bloqueada)
    {
        return new Conta(
            "PT50000201231234567890154",
            500m,
            estado);
    }
}
