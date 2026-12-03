using System;

namespace MotorTransferencias.Dominio.Politicas;

public interface IPoliticaLimiteDiario
{
    bool Permite(decimal totalJaTransferidoHoje, decimal valor);
}
