using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Serviço de aplicação: implementa o port P10 juntando os 3 casos de uso dos beneficiários. Só reencaminha.
public class GerirBeneficiarios : IGerirBeneficiarios
{
    private readonly AdicionarBeneficiario _adicionar;
    private readonly ListarBeneficiarios _listar;
    private readonly RemoverBeneficiario _remover;

    public GerirBeneficiarios(AdicionarBeneficiario adicionar, ListarBeneficiarios listar, RemoverBeneficiario remover)
    {
        _adicionar = adicionar;
        _listar = listar;
        _remover = remover;
    }

    public Beneficiario Adicionar(Guid contaId, string nome, string iban)
        => _adicionar.Executar(contaId, nome, iban);

    public IReadOnlyList<Beneficiario> Listar(Guid contaId)
        => _listar.Executar(contaId);

    public void Remover(Guid contaId, Guid beneficiarioId)
        => _remover.Executar(contaId, beneficiarioId);
}
