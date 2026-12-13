using System;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Validacoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Conta
{
    public Guid Id { get; private set; }
    public string Iban { get; private set; }
    public decimal Saldo { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public EstadoConta Estado { get; private set; }

    private readonly List<Titular> _titulares = new();

    public IReadOnlyCollection<Titular> Titulares => _titulares.AsReadOnly();

    // Só para o EF Core (reconstruir o objeto a partir da base de dados).
    // É private: ninguém de fora o consegue usar, por isso as regras continuam protegidas.
    private Conta()
    {
        Iban = string.Empty;
    }

    public Conta(string iban, decimal saldo, EstadoConta estado)
    {
        if (!ValidadorIban.EValido(iban))
            throw new RegraNegocioException("O IBAN é inválido.");

        if (saldo < 0)
            throw new RegraNegocioException("O saldo não pode ser negativo.");

        Id = Guid.NewGuid();
        Iban = iban;
        Saldo = saldo;
        Estado = estado;
        DataCriacao = DateTime.UtcNow;
    }

    public void AdicionarTitular(Cliente cliente, TipoTitular tipo)
    {
        if (cliente is null)
            throw new RegraNegocioException("O titular é obrigatório.");

        if (_titulares.Any(t => t.Cliente.Id == cliente.Id))
            throw new RegraNegocioException(
                "Este cliente já é titular da conta.");

        if (tipo == TipoTitular.Principal &&
            _titulares.Any(t => t.Tipo == TipoTitular.Principal))
            throw new RegraNegocioException(
                "A conta já tem um titular principal.");

        _titulares.Add(new Titular(cliente, tipo));
    }

    // Verifica se a conta pode ser debitada, SEM mexer no saldo.
    // Os casos de uso chamam ValidarDebito e ValidarCredito antes de mexer em qualquer conta:
    // assim, se uma das pontas falhar, nenhuma das duas fica alterada (RNF03).
    public void ValidarDebito(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException(
                "O valor a debitar deve ser positivo.");

        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException(
                "A conta está bloqueada e não pode ser debitada.");

        if (Saldo < valor)
            throw new RegraNegocioException(
                "Saldo insuficiente para debitar o valor especificado.");
    }

    public void Debitar(decimal valor)
    {
        ValidarDebito(valor);

        Saldo -= valor;
    }

    // Verifica se a conta pode ser creditada, SEM mexer no saldo.
    public void ValidarCredito(decimal valor)
    {
        if (valor <= 0)
            throw new RegraNegocioException(
                "O valor a creditar deve ser positivo.");

        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException(
                "A conta está bloqueada e não pode ser creditada.");
    }

    public void Creditar(decimal valor)
    {
        ValidarCredito(valor);

        Saldo += valor;
    }

    public void Bloquear()
    {
        if (Estado == EstadoConta.Bloqueada)
            throw new RegraNegocioException("A conta já está bloqueada.");

        Estado = EstadoConta.Bloqueada;
    }

    public void Desbloquear()
    {
        if (Estado == EstadoConta.Ativa)
            throw new RegraNegocioException("A conta já está ativa.");

        Estado = EstadoConta.Ativa;
    }
}
