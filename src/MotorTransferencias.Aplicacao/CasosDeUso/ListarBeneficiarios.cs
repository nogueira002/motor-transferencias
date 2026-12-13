using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Extra – Listar os beneficiários favoritos de uma conta.
// Lista vazia não é erro (a conta pode não ter favoritos, ou nem existir: o resultado é o mesmo, nada).
public class ListarBeneficiarios
{
    private readonly IBeneficiarioRepository _beneficiarioRepository;

    public ListarBeneficiarios(IBeneficiarioRepository beneficiarioRepository)
    {
        _beneficiarioRepository = beneficiarioRepository;
    }

    public IReadOnlyList<Beneficiario> Executar(Guid contaId)
    {
        return _beneficiarioRepository.ListarPorConta(contaId);
    }
}
