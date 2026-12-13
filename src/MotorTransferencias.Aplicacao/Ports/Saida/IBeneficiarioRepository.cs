using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Saida;

// P9 – Repositório de beneficiários (port de saída). Extra: não faz parte do relatório.
public interface IBeneficiarioRepository
{
    // Devolve o beneficiário, ou null se não existir.
    Beneficiario? ObterPorId(Guid id);

    // Beneficiários de uma conta, ordenados pelo nome.
    IReadOnlyList<Beneficiario> ListarPorConta(Guid contaId);

    void Guardar(Beneficiario beneficiario);

    void Remover(Beneficiario beneficiario);
}
