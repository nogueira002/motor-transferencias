using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Implementa o port P3 juntando os casos de uso UC07 e UC08. Só reencaminha.
public class GerirContas : IGerirContas
{
    private readonly AbrirConta _abrir;
    private readonly BloquearConta _bloquear;
    private readonly DesbloquearConta _desbloquear;

    public GerirContas(AbrirConta abrir, BloquearConta bloquear, DesbloquearConta desbloquear)
    {
        _abrir = abrir;
        _bloquear = bloquear;
        _desbloquear = desbloquear;
    }

    public Conta AbrirConta(string nome, string nif, string email, string cc, string iban, decimal saldoInicial)
        => _abrir.Executar(nome, nif, email, cc, iban, saldoInicial);

    public void Bloquear(Guid contaId) => _bloquear.Executar(contaId);

    public void Desbloquear(Guid contaId) => _desbloquear.Executar(contaId);
}
