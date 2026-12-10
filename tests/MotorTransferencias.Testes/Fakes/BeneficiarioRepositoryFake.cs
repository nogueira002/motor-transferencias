using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Testes.Fakes;

public class BeneficiarioRepositoryFake : IBeneficiarioRepository
{
    private readonly List<Beneficiario> _beneficiarios = new();

    public Beneficiario? ObterPorId(Guid id)
    {
        return _beneficiarios.FirstOrDefault(b => b.Id == id);
    }

    public void Guardar(Beneficiario beneficiario)
    {
        var existente = _beneficiarios.FindIndex(b => b.Id == beneficiario.Id);

        if (existente >= 0)
            _beneficiarios[existente] = beneficiario;
        else
            _beneficiarios.Add(beneficiario);
    }

    public IReadOnlyList<Beneficiario> ListarPorConta(Guid contaId)
    {
        return _beneficiarios
            .Where(b => b.ContaId == contaId)
            .OrderBy(b => b.Nome)
            .ToList();
    }

    public void Remover(Beneficiario beneficiario)
    {
        _beneficiarios.RemoveAll(b => b.Id == beneficiario.Id);
    }
}
