using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Validacoes;

namespace MotorTransferencias.Dominio.Entidades;

// Beneficiário favorito de uma conta: um IBAN guardado com um nome ("Mãe", "Senhorio"…),
// para o cliente não ter de o escrever sempre que transfere.
public class Beneficiario
{
    public const int TamanhoMaximoNome = 100;

    public Guid Id { get; private set; }
    public Guid ContaId { get; private set; }
    public string Nome { get; private set; }
    public string Iban { get; private set; }
    public DateTime DataCriacao { get; private set; }

    // Só para o EF Core.
    private Beneficiario()
    {
        Nome = string.Empty;
        Iban = string.Empty;
    }

    // Recebe a Conta inteira (e não só o Id) porque precisa do IBAN dela para validar a última regra.
    public Beneficiario(Conta conta, string nome, string iban)
    {
        if (conta is null)
            throw new RegraNegocioException("A conta é obrigatória.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("O nome do beneficiário é obrigatório.");

        nome = nome.Trim();

        if (nome.Length > TamanhoMaximoNome)
            throw new RegraNegocioException($"O nome do beneficiário não pode ter mais de {TamanhoMaximoNome} caracteres.");

        if (!ValidadorIban.EValido(iban))
            throw new RegraNegocioException("O IBAN do beneficiário é inválido.");

        iban = ValidadorIban.Normalizar(iban);

        if (iban == ValidadorIban.Normalizar(conta.Iban))
            throw new RegraNegocioException("Não pode adicionar a própria conta como beneficiário.");

        Id = Guid.NewGuid();
        ContaId = conta.Id;
        Nome = nome;
        Iban = iban;
        DataCriacao = DateTime.UtcNow;
    }
}
