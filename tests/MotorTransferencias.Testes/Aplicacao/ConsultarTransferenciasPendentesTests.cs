using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class ConsultarTransferenciasPendentesTests
{
    private readonly TransferenciaRepositoryFake _transferenciaRepository;
    private readonly ConsultarTransferenciasPendentes _casoDeUso;

    public ConsultarTransferenciasPendentesTests()
    {
        _transferenciaRepository = new TransferenciaRepositoryFake();

        _casoDeUso = new ConsultarTransferenciasPendentes(
            _transferenciaRepository);
    }

    [Fact]
    public void Executar_DeveRetornarTransferenciasPendentes()
    {
        // Arrange
        var contaOrigemId = Guid.NewGuid();
        var contaDestinoId = Guid.NewGuid();

        var transferencia1 = CriarTransferencia(
            100m, contaOrigemId, contaDestinoId);

        var transferencia2 = CriarTransferencia(
            200m, contaOrigemId, contaDestinoId);

        _transferenciaRepository.Guardar(transferencia1);
        _transferenciaRepository.Guardar(transferencia2);

        // Act
        var resultado = _casoDeUso.Executar();

        // Assert
        Assert.Equal(2, resultado.Count);
        Assert.Contains(resultado, t => t.Id == transferencia1.Id);
        Assert.Contains(resultado, t => t.Id == transferencia2.Id);
        Assert.All(resultado, t =>
            Assert.Equal(EstadoTransferencia.Pendente, t.Estado));
    }

    [Fact]
    public void Executar_SemTransferenciasPendentes_DeveRetornarListaVazia()
    {
        // Act
        var resultado = _casoDeUso.Executar();

        // Assert
        Assert.Empty(resultado);
    }

    [Fact]
    public void Executar_DeveIgnorarTransferenciasConcluidas()
    {
        // Arrange
        var contaOrigemId = Guid.NewGuid();
        var contaDestinoId = Guid.NewGuid();

        var transferenciaPendente = CriarTransferencia(
            100m, contaOrigemId, contaDestinoId);

        var transferenciaConcluida = CriarTransferencia(
            200m, contaOrigemId, contaDestinoId);

        transferenciaConcluida.Concluir();

        _transferenciaRepository.Guardar(transferenciaPendente);
        _transferenciaRepository.Guardar(transferenciaConcluida);

        // Act
        var resultado = _casoDeUso.Executar();

        // Assert
        Assert.Single(resultado);
        Assert.Equal(
            transferenciaPendente.Id,
            resultado[0].Id);
    }

    [Fact]
    public void Executar_DeveIgnorarTransferenciasRejeitadas()
    {
        // Arrange
        var contaOrigemId = Guid.NewGuid();
        var contaDestinoId = Guid.NewGuid();

        var transferenciaPendente = CriarTransferencia(
            100m, contaOrigemId, contaDestinoId);

        var transferenciaRejeitada = CriarTransferencia(
            200m, contaOrigemId, contaDestinoId);

        transferenciaRejeitada.Rejeitar();

        _transferenciaRepository.Guardar(transferenciaPendente);
        _transferenciaRepository.Guardar(transferenciaRejeitada);

        // Act
        var resultado = _casoDeUso.Executar();

        // Assert
        Assert.Single(resultado);
        Assert.Equal(
            transferenciaPendente.Id,
            resultado[0].Id);
    }

    private static Transferencia CriarTransferencia(
        decimal valor,
        Guid contaOrigemId,
        Guid contaDestinoId)
    {
        return new Transferencia(
            valor,
            new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
            contaOrigemId,
            contaDestinoId);
    }
}
