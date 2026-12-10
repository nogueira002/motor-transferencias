using System;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Aplicacao.Ports.Saida;

public interface IBeneficiarioRepository
{
    Beneficiario? ObterPorId(Guid Id);

    void Guardar(Beneficiario beneficiario);

    IReadOnlyList<Beneficiario> ListarPorConta(Guid contaId);
}
