using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Extra – Remover um beneficiário favorito de uma conta.
public class RemoverBeneficiario
{
    private readonly IBeneficiarioRepository _beneficiarioRepository;

    public RemoverBeneficiario(IBeneficiarioRepository beneficiarioRepository)
    {
        _beneficiarioRepository = beneficiarioRepository;
    }

    public void Executar(Guid contaId, Guid beneficiarioId)
    {
        var beneficiario = _beneficiarioRepository.ObterPorId(beneficiarioId);

        // Também é "não encontrado" se for de OUTRA conta: uma conta não mexe nos favoritos de outra.
        if (beneficiario is null || beneficiario.ContaId != contaId)
            throw new NaoEncontradoException("Beneficiário não encontrado.");

        _beneficiarioRepository.Remover(beneficiario);
    }
}
