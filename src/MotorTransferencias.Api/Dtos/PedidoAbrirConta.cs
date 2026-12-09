namespace MotorTransferencias.Api.Dtos;

/* O JSON que o cliente envia:
    {
      "nome": "Ana Silva",
      "nif": "123456789",
      "email": "ana@exemplo.pt",
      "cc": "12345678",
      "iban": "PT50000201231234567890154",
      "saldoInicial": 1000
    }
*/
public record PedidoAbrirConta(string Nome, string Nif, string Email, string Cc, string Iban, decimal SaldoInicial);
