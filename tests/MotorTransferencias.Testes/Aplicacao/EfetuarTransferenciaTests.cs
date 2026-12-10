
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Politicas;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class EfetuarTransferenciaTests
{
    [Fact]
    public void Efetuar_transferencia_com_valor_pequeno_conclui_transferencia_e_atualiza_saldos()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var transferencia = casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 100m);

        Assert.Equal(EstadoTransferencia.Concluida, transferencia.Estado);
        Assert.Equal(900m, SaldoDe(contas, contaOrigem.Id));
        Assert.Equal(600m, SaldoDe(contas, contaDestino.Id));
    }

    [Fact]
    public void Efetuar_transferencia_acima_do_montante_de_aprovacao_mantem_pendente_e_nao_altera_saldos()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 10000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(
            contas,
            transferencias,
            notificador,
            montanteAprovacao: 1000m);

        var transferencia = casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 5000m);

        Assert.Equal(EstadoTransferencia.Pendente, transferencia.Estado);
        Assert.Equal(10000m, SaldoDe(contas, contaOrigem.Id));
        Assert.Equal(500m, SaldoDe(contas, contaDestino.Id));
    }

    [Fact]
    public void Efetuar_transferencia_com_limite_diario_excedido_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 5000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var data = new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);

        var transferenciaAnterior = new Transferencia(
            900m,
            data,
            contaOrigem.Id,
            contaDestino.Id);

        transferencias.Guardar(transferenciaAnterior);

        var casoDeUso = CriarCasoDeUso(
            contas,
            transferencias,
            notificador,
            data: data,
            limiteDiario: 1000m);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 200m));

        Assert.Equal("Limite diário de transferências excedido.", exception.Message);
    }

    [Fact]
    public void Efetuar_transferencia_com_conta_origem_inexistente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaDestino);

        var contaOrigemId = Guid.NewGuid();

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<NaoEncontradoException>(() =>
            casoDeUso.Executar(contaOrigemId, contaDestino.Id, 100m));

        Assert.Equal("Conta de origem não encontrada.", exception.Message);
    }

    [Fact]
    public void Efetuar_transferencia_com_saldo_insuficiente_lanca_excecao()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 50m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 100m));

        Assert.Equal("Saldo insuficiente para debitar o valor especificado.", exception.Message);
    }
    

    [Fact]
    public void Efetuar_transferencia_concluida_notifica_as_duas_contas()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 100m);

        Assert.Equal(2, notificador.Notificacoes.Count);

        Assert.Equal(contaOrigem.Id, notificador.Notificacoes[0].ContaId);
        Assert.Equal("Transferência concluída com sucesso.", notificador.Notificacoes[0].Mensagem);

        Assert.Equal(contaDestino.Id, notificador.Notificacoes[1].ContaId);
        Assert.Equal("Recebimento de transferência concluído com sucesso.", notificador.Notificacoes[1].Mensagem);
    }

    // RN04 de ponta a ponta: o UC08 (bloquear) tem efeito real no UC01 (transferir).
    [Fact]
    public void Efetuar_transferencia_com_conta_origem_bloqueada_lanca_excecao_e_nao_altera_saldos()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        // O administrador bloqueia a conta de origem (UC08)
        new BloquearConta(contas, notificador).Executar(contaOrigem.Id);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 100m));

        Assert.Equal("A conta está bloqueada e não pode ser debitada.", exception.Message);
        Assert.Equal(1000m, SaldoDe(contas, contaOrigem.Id));
        Assert.Equal(500m, SaldoDe(contas, contaDestino.Id));
    }

    // RNF03: se o destino estiver bloqueado, a origem NÃO pode ficar debitada.
    [Fact]
    public void Efetuar_transferencia_para_conta_bloqueada_lanca_excecao_e_nao_debita_a_origem()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);
        contaDestino.Bloquear();

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 100m));

        Assert.Equal("A conta está bloqueada e não pode ser creditada.", exception.Message);
        Assert.Equal(1000m, SaldoDe(contas, contaOrigem.Id));
        Assert.Equal(500m, SaldoDe(contas, contaDestino.Id));
    }

    // RN04: uma conta bloqueada também não pode criar uma transferência pendente.
    [Fact]
    public void Efetuar_transferencia_pendente_com_conta_origem_bloqueada_lanca_excecao_e_nao_guarda()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var contaOrigem = new Conta("PT50000201231234567890154", 10000m, EstadoConta.Ativa);
        var contaDestino = new Conta("PT23000201231234567890155", 500m, EstadoConta.Ativa);
        contaOrigem.Bloquear();

        contas.Guardar(contaOrigem);
        contas.Guardar(contaDestino);

        var casoDeUso = CriarCasoDeUso(contas, transferencias, notificador, montanteAprovacao: 1000m);

        var exception = Assert.Throws<RegraNegocioException>(() =>
            casoDeUso.Executar(contaOrigem.Id, contaDestino.Id, 5000m));

        Assert.Equal("A conta está bloqueada e não pode ser debitada.", exception.Message);
        Assert.Empty(transferencias.ListarPendentes());
    }

    // Vai buscar a conta ao repositório e confirma que existe (evita o "!").
    private static decimal SaldoDe(ContaRepositoryFake contas, Guid contaId)
    {
        var conta = contas.ObterPorId(contaId);
        Assert.NotNull(conta);
        return conta.Saldo;
    }

    private static EfetuarTransferencia CriarCasoDeUso(
        ContaRepositoryFake contas,
        TransferenciaRepositoryFake transferencias,
        NotificadorFake notificador,
        DateTime? data = null,
        decimal montanteAprovacao = 1000m,
        decimal limiteDiario = 10000m)
    {
        return new EfetuarTransferencia(
            contas,
            transferencias,
            notificador,
            new RelogioFake(data ?? new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc)),
            new AprovacaoPorMontante(montanteAprovacao),
            new LimiteDiarioFixo(limiteDiario));
    }
}
