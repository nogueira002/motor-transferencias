using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Api.Dtos;

// O JSON que a API devolve para uma conta.
// Dos titulares só sai o id, o nome e o tipo: o NIF, o email e o CC ficam fora da resposta.
public record RespostaConta(
    Guid Id,
    string Iban,
    decimal Saldo,
    string Estado,
    DateTime DataCriacao,
    IReadOnlyList<RespostaTitular> Titulares)
{
    public static RespostaConta De(Conta c) =>
        new(c.Id, c.Iban, c.Saldo, c.Estado.ToString(), c.DataCriacao,
            c.Titulares.Select(t => new RespostaTitular(t.Cliente.Id, t.Cliente.Nome, t.Tipo.ToString())).ToList());
}

public record RespostaTitular(Guid ClienteId, string Nome, string Tipo);
