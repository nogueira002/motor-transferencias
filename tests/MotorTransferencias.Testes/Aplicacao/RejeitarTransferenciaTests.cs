
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class RejeitarTransferenciaTests
{
    [Fact]
    public void Rejeitar_transferencia_pendente_altera_estado_para_rejeitada()
    {
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigemId = Guid.NewGuid();
        var contaDestinoId = Guid.NewGuid();

        var transferencia = CriarTransferencia(
            contaOrigemId,
            contaDestinoId,
            500m);

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(transferencias, notificador);

        casoDeUso.Executar(transferencia.Id);

        Assert.Equal(EstadoTransferencia.Rejeitada, transferencia.Estado);
    }

    [Fact]
    public void Rejeitar_transferencia_inexistente_lanca_excecao()
    {
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var casoDeUso = CriarCasoDeUso(transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(Guid.NewGuid()));

        Assert.Equal("Transferência não encontrada.", exception.Message);
    }

    [Fact]
    public void Rejeitar_transferencia_ja_concluida_lanca_excecao()
    {
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var transferencia = CriarTransferencia(
            Guid.NewGuid(),
            Guid.NewGuid(),
            500m);

        transferencia.Concluir();

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "A transferência não está pendente e não pode ser rejeitada.",
            exception.Message);
    }

    [Fact]
    public void Rejeitar_transferencia_ja_rejeitada_lanca_excecao()
    {
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var transferencia = CriarTransferencia(
            Guid.NewGuid(),
            Guid.NewGuid(),
            500m);

        transferencia.Rejeitar();

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "A transferência não está pendente e não pode ser rejeitada.",
            exception.Message);
    }

    [Fact]
    public void Rejeitar_transferencia_notifica_as_duas_contas()
    {
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigemId = Guid.NewGuid();
        var contaDestinoId = Guid.NewGuid();

        var transferencia = CriarTransferencia(
            contaOrigemId,
            contaDestinoId,
            500m);

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(transferencias, notificador);

        casoDeUso.Executar(transferencia.Id);

        Assert.Equal(2, notificador.Notificacoes.Count);

        Assert.Equal(contaOrigemId, notificador.Notificacoes[0].ContaId);
        Assert.Equal(
            "A sua transferência foi rejeitada.",
            notificador.Notificacoes[0].Mensagem);

        Assert.Equal(contaDestinoId, notificador.Notificacoes[1].ContaId);
        Assert.Equal(
            "A transferência que estava pendente foi rejeitada.",
            notificador.Notificacoes[1].Mensagem);
    }

    private static Transferencia CriarTransferencia(
        Guid contaOrigemId,
        Guid contaDestinoId,
        decimal valor)
    {
        return new Transferencia(
            valor,
            new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
            contaOrigemId,
            contaDestinoId);
    }

    private static RejeitarTransferencia CriarCasoDeUso(
        TransferenciaRepositoryFake transferencias,
        NotificadorFake notificador)
    {
        return new RejeitarTransferencia(
            transferencias,
            notificador);
    }
}
