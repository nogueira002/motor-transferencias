using System;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Politicas;


public class AprovacaoPorMontante : IPoliticaAprovacao
{
    private readonly decimal _montanteMaximo;


    public AprovacaoPorMontante(decimal montanteMaximo)
    {
        if (montanteMaximo <= 0)
            throw new RegraNegocioException("O montante máximo deve ser positivo.");

        _montanteMaximo = montanteMaximo;
    }

    public bool PrecisaAprovacao(decimal valor)
    {
        return valor > _montanteMaximo;
    }
}
