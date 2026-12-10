
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class AprovarTransferenciaTests
{
    [Fact]
    public void Aprovar_transferencia_pendente_conclui_transferencia_e_atualiza_saldos()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(contaOrigem.Id, contaDestino.Id, 200m);
        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        casoDeUso.Executar(transferencia.Id);

        Assert.Equal(EstadoTransferencia.Concluida, transferencia.Estado);
        Assert.Equal(800m, contas.ObterPorId(contaOrigem.Id)!.Saldo);
        Assert.Equal(700m, contas.ObterPorId(contaDestino.Id)!.Saldo);
    }

    [Fact]
    public void Aprovar_transferencia_inexistente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<NaoEncontradoException>(() =>
            casoDeUso.Executar(Guid.NewGuid()));

        Assert.Equal("Transferência não encontrada.", exception.Message);
    }

    [Fact]
    public void Aprovar_transferencia_ja_concluida_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(contaOrigem.Id, contaDestino.Id, 200m);
        transferencia.Concluir();

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "A transferência não está pendente e não pode ser aprovada.",
            exception.Message);

        Assert.Equal(1000m, contas.ObterPorId(contaOrigem.Id)!.Saldo);
        Assert.Equal(500m, contas.ObterPorId(contaDestino.Id)!.Saldo);
    }

    [Fact]
    public void Aprovar_transferencia_com_conta_origem_inexistente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(
            Guid.NewGuid(),
            contaDestino.Id,
            200m);

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "Contas envolvidas na transferência não encontradas.",
            exception.Message);
    }

    [Fact]
    public void Aprovar_transferencia_com_conta_destino_inexistente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);

        var transferencia = CriarTransferencia(
            contaOrigem.Id,
            Guid.NewGuid(),
            200m);

        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "Contas envolvidas na transferência não encontradas.",
            exception.Message);
    }

    [Fact]
    public void Aprovar_transferencia_com_saldo_insuficiente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 50m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(contaOrigem.Id, contaDestino.Id, 200m);
        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal(
            "Saldo insuficiente para debitar o valor especificado.",
            exception.Message);

        Assert.Equal(50m, contas.ObterPorId(contaOrigem.Id)!.Saldo);
        Assert.Equal(500m, contas.ObterPorId(contaDestino.Id)!.Saldo);
    }

    [Fact]
    public void Aprovar_transferencia_concluida_notifica_as_duas_contas()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(contaOrigem.Id, contaDestino.Id, 200m);
        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        casoDeUso.Executar(transferencia.Id);

        Assert.Equal(2, notificador.Notificacoes.Count);

        Assert.Equal(contaOrigem.Id, notificador.Notificacoes[0].ContaId);
        Assert.Equal(
            "A sua transferência foi aprovada e concluída com sucesso.",
            notificador.Notificacoes[0].Mensagem);

        Assert.Equal(contaDestino.Id, notificador.Notificacoes[1].ContaId);
        Assert.Equal(
            "Recebeu uma transferência com sucesso.",
            notificador.Notificacoes[1].Mensagem);
    }

    // RNF03: se o destino foi bloqueado entretanto, a origem NÃO pode ficar debitada.
    [Fact]
    public void Aprovar_com_conta_destino_bloqueada_lanca_excecao_e_nao_altera_saldos()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);
        contaDestino.Bloquear();

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var transferencia = CriarTransferencia(contaOrigem.Id, contaDestino.Id, 200m);
        transferencias.Guardar(transferencia);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(transferencia.Id));

        Assert.Equal("A conta está bloqueada e não pode ser creditada.", exception.Message);
        Assert.Equal(1000m, contas.ObterPorId(contaOrigem.Id)!.Saldo);
        Assert.Equal(500m, contas.ObterPorId(contaDestino.Id)!.Saldo);
        Assert.Equal(EstadoTransferencia.Pendente, transferencia.Estado);
    }

    private static Transferencia CriarTransferencia( Guid contaOrigemId, Guid contaDestinoId, decimal valor)
    {
        return new Transferencia(
            valor,
            new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
            contaOrigemId,
            contaDestinoId);
    }

    private static AprovarTransferencia CriarCasoDeUso( ContaRepositoryFake contas,TransferenciaRepositoryFake transferencias,NotificadorFake notificador)
    {
        return new AprovarTransferencia(
            transferencias,
            contas,
            notificador);
    }
}
