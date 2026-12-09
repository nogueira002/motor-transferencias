namespace MotorTransferencias.Api.Dtos;

/* O JSON que o cliente envia:
    {
      "contaOrigemId": "...",
      "contaDestinoId": "...",
      "valor": 150
    }
*/
public record PedidoTransferencia(Guid ContaOrigemId, Guid ContaDestinoId, decimal Valor);
