using System;

namespace MotorTransferencias.Dominio.Politicas;

public interface IPoliticaAprovacao
{
    bool PrecisaAprovacao(decimal valor);
}