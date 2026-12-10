namespace MotorTransferencias.Api.Dtos;

/* O JSON que o cliente envia:
    {
      "nome": "Mãe",
      "iban": "PT68003500009876543210987"
    }
*/
public record PedidoBeneficiario(string Nome, string Iban);
