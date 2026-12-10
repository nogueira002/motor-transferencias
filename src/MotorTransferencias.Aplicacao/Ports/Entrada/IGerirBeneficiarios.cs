using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

// P10 – Gerir beneficiários favoritos (port de entrada). Extra: não faz parte do relatório.
public interface IGerirBeneficiarios
{
    Beneficiario Adicionar(Guid contaId, string nome, string iban);   // devolve o que criou
    IReadOnlyList<Beneficiario> Listar(Guid contaId);                 // devolve a lista
    void Remover(Guid contaId, Guid beneficiarioId);
}
