using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

// Confirma que os ports de entrada P2 e P3 ligam aos casos de uso certos.
public class PortsEntradaTests
{
    [Fact]
    public void GerirPendentes_lista_aprova_e_rejeita_atraves_do_port()
    {
        var contas = new ContaRepositoryFake();
        var transferencias = new TransferenciaRepositoryFake();
        var notificador = new NotificadorFake();

        var origem = new Conta("PT50000201231234567890154", 5000m, EstadoConta.Ativa);
        var destino = new Conta("PT23000201231234567890155", 0m, EstadoConta.Ativa);
        contas.Guardar(origem);
        contas.Guardar(destino);

        var data = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);
        var paraAprovar = new Transferencia(2000m, data, origem.Id, destino.Id);
        var paraRejeitar = new Transferencia(1500m, data, origem.Id, destino.Id);
        transferencias.Guardar(paraAprovar);
        transferencias.Guardar(paraRejeitar);

        IGerirPendentes port = new GerirPendentes(
            new ConsultarTransferenciasPendentes(transferencias),
            new AprovarTransferencia(transferencias, contas, notificador),
            new RejeitarTransferencia(transferencias, notificador));

        Assert.Equal(2, port.ListarPendentes().Count);

        port.Aprovar(paraAprovar.Id);
        port.Rejeitar(paraRejeitar.Id);

        Assert.Equal(EstadoTransferencia.Concluida, paraAprovar.Estado);
        Assert.Equal(EstadoTransferencia.Rejeitada, paraRejeitar.Estado);
        Assert.Empty(port.ListarPendentes());
    }

    [Fact]
    public void GerirContas_abre_bloqueia_e_desbloqueia_atraves_do_port()
    {
        var contas = new ContaRepositoryFake();
        var notificador = new NotificadorFake();

        IGerirContas port = new GerirContas(
            new AbrirConta(contas),
            new BloquearConta(contas, notificador),
            new DesbloquearConta(contas, notificador));

        var conta = port.AbrirConta("Ana Silva", "123456789", "ana@mail.pt", "12345678",
            "PT50000201231234567890154", 100m);

        Assert.NotNull(contas.ObterPorId(conta.Id));

        port.Bloquear(conta.Id);
        Assert.Equal(EstadoConta.Bloqueada, conta.Estado);

        port.Desbloquear(conta.Id);
        Assert.Equal(EstadoConta.Ativa, conta.Estado);
    }
}
