using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Cliente
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Nif { get; private set; }
    public string Email { get; private set; }
    public string Cc { get; private set; }

    public Cliente(Guid id, string nome, string nif, string email, string cc)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("O nome do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(nif))
            throw new RegraNegocioException("O NIF do cliente é obrigatório.");

        Id = id;
        Nome = nome;
        Nif = nif;
        Email = email;
        Cc = cc;
    }
}
