using System;

namespace MotorTransferencias.Aplicacao.Ports.Saida;

public interface INotificador
{
    void NotificarTransferencia(Guid contaId, string mensagem);    
}
