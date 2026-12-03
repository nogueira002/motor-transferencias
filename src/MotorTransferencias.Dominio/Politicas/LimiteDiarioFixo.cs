using System;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Politicas;


public class LimiteDiarioFixo : IPoliticaLimiteDiario
{
    private readonly decimal _limite;

    public LimiteDiarioFixo(decimal limiteDiario)
    {
        if (limiteDiario <= 0)
            throw new RegraNegocioException("O limite diário deve ser positivo.");

        _limite = limiteDiario;
    }

    public bool Permite(decimal totalJaTransferidoHoje, decimal valor)
    {
        return totalJaTransferidoHoje + valor <= _limite;
    }
}
