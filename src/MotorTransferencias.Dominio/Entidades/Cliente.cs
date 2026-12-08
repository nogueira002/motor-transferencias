using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Cliente
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Nif { get; private set; }
    public string Email { get; private set; }
    public string Cc { get; private set; }

    // Só para o EF Core (reconstruir o objeto a partir da base de dados).
    // É private: ninguém de fora o consegue usar, por isso as regras continuam protegidas.
    private Cliente()
    {
        Nome = Nif = Email = Cc = string.Empty;
    }

    public Cliente(Guid id, string nome, string nif, string email, string cc)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("O nome do cliente é obrigatório.");

        if (!NifValido(nif))
            throw new RegraNegocioException("O NIF do cliente é inválido.");
        Id = id;
        Nome = nome;
        Nif = nif;
        Email = email;
        Cc = cc;
    }

    private static bool NifValido(string nif)
    {
        if (string.IsNullOrWhiteSpace(nif))
            return false;

        if (nif.Length != 9 || !nif.All(char.IsDigit))
            return false;

        int primeiroDigito = nif[0] - '0';

        if (primeiroDigito is not (1 or 2 or 3 or 5 or 6 or 8 or 9))
            return false;

        int soma = 0;

        for (int i = 0; i < 8; i++)
            soma += (nif[i] - '0') * (9 - i);

        int resto = soma % 11;
        int digitoControlo = resto < 2 ? 0 : 11 - resto;

        return digitoControlo == nif[8] - '0';
    }
}
