
using System;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Entrada;

public interface IGerirBeneficiarios
{
    Beneficiario Adicionar(Guid contaId, string nome, string iban);   // devolve o que criou (como o AbrirConta)
    IReadOnlyList<Beneficiario> Listar(Guid contaId);                 // devolve a lista
}
