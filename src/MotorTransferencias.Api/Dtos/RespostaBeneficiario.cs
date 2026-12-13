using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Api.Dtos;

// O JSON que a API devolve para um beneficiário favorito.
public record RespostaBeneficiario(
    Guid Id,
    Guid ContaId,
    string Nome,
    string Iban,
    DateTime DataCriacao)
{
    public static RespostaBeneficiario De(Beneficiario b) =>
        new(b.Id, b.ContaId, b.Nome, b.Iban, b.DataCriacao);
}
