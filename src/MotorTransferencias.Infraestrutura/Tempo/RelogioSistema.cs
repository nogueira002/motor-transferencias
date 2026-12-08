using MotorTransferencias.Aplicacao.Ports.Saida;

namespace MotorTransferencias.Infraestrutura.Tempo;

// A8 – Relógio do sistema. Implementa o port P8.
// Devolve a hora em UTC (o PostgreSQL guarda as datas em UTC).
public class RelogioSistema : IRelogio
{
    public DateTime Agora() => DateTime.UtcNow;
}
