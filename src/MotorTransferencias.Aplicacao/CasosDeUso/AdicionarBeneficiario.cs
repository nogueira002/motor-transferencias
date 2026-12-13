using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

// Extra – Adicionar beneficiário favorito a uma conta.
// As regras do beneficiário (nome, IBAN válido, não ser a própria conta) estão no domínio.
// Aqui fica só o que precisa de ir à base de dados: a conta existe? o IBAN já está na lista?
public class AdicionarBeneficiario
{
    private readonly IContaRepository _contaRepository;
    private readonly IBeneficiarioRepository _beneficiarioRepository;

    public AdicionarBeneficiario(IContaRepository contaRepository, IBeneficiarioRepository beneficiarioRepository)
    {
        _contaRepository = contaRepository;
        _beneficiarioRepository = beneficiarioRepository;
    }

    public Beneficiario Executar(Guid contaId, string nome, string iban)
    {
        var conta = _contaRepository.ObterPorId(contaId);

        if (conta is null)
            throw new NaoEncontradoException("Conta não encontrada.");

        // O domínio valida as regras do beneficiário.
        var beneficiario = new Beneficiario(conta, nome, iban);

        // Não pode haver o mesmo IBAN duas vezes na lista desta conta.
        var jaExiste = _beneficiarioRepository
            .ListarPorConta(contaId)
            .Any(b => b.Iban == beneficiario.Iban);   // o domínio já normalizou o IBAN

        if (jaExiste)
            throw new RegraNegocioException("Este IBAN já está na lista de beneficiários.");

        _beneficiarioRepository.Guardar(beneficiario);

        return beneficiario;
    }
}
