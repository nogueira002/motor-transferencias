using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Conta
{
    public Guid Id { get; private set; }
    public string Iban { get; private set; }
    public decimal Saldo { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public EstadoConta Estado { get; private set; }

    private readonly List<ClienteConta> _titulares = new();

    public IReadOnlyCollection<ClienteConta> Titulares => _titulares.AsReadOnly();

    public Conta(string iban, decimal saldo, EstadoConta estado)
    {
        if (string.IsNullOrWhiteSpace(iban))
            throw new RegraNegocioException("O IBAN é obrigatório.");

        if (saldo < 0)
            throw new RegraNegocioException("O saldo não pode ser negativo.");

        Id = Guid.NewGuid();
        Iban = iban;
        Saldo = saldo;
        Estado = estado;
        DataCriacao = DateTime.UtcNow;
    }

    public void AdicionarTitular(Cliente titular, ClientePapel papel)
    {
        if (titular is null)
            throw new RegraNegocioException("O titular é obrigatório.");

        if (_titulares.Any(t => t.Cliente.Id == titular.Id))
            throw new RegraNegocioException("Este cliente já é titular da conta.");

        // RN07: uma conta tem exatamente um titular principal.
        if (papel == ClientePapel.Principal && _titulares.Any(t => t.Papel == ClientePapel.Principal))
            throw new RegraNegocioException("A conta já tem um titular principal.");

        _titulares.Add(new ClienteConta(titular, papel));
    }

    public void Debitar(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException("O valor a debitar deve ser positivo.");

        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException("A conta está bloqueada e não pode ser debitada.");

        if (Saldo < valor)
            throw new RegraNegocioException("Saldo insuficiente para debitar o valor especificado.");

        Saldo -= valor;
    }

    public void Creditar(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException("O valor a creditar deve ser positivo.");

        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException("A conta está bloqueada e não pode ser creditada.");

        Saldo += valor;
    }

    public void Bloquear()
    {
        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException("A conta já está bloqueada.");

        Estado = EstadoConta.Bloqueada;
    }
}
