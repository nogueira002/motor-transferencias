using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Implementa o port P2 juntando os 3 casos de uso. Não tem lógica própria: só reencaminha.
public class GerirPendentes : IGerirPendentes
{
    private readonly ConsultarTransferenciasPendentes _consultar;
    private readonly AprovarTransferencia _aprovar;
    private readonly RejeitarTransferencia _rejeitar;

    public GerirPendentes(
        ConsultarTransferenciasPendentes consultar,
        AprovarTransferencia aprovar,
        RejeitarTransferencia rejeitar)
    {
        _consultar = consultar;
        _aprovar = aprovar;
        _rejeitar = rejeitar;
    }

    public IReadOnlyList<Transferencia> ListarPendentes() => _consultar.Executar();

    public void Aprovar(Guid transferenciaId) => _aprovar.Executar(transferenciaId);

    public void Rejeitar(Guid transferenciaId) => _rejeitar.Executar(transferenciaId);
}
