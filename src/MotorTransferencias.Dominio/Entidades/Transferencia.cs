using System;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Transferencia
{
    public Guid Id { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime DataTransferencia { get; private set; }
    public EstadoTransferencia Estado { get; private set; }
    public Guid ContaOrigemId { get; private set; }
    public Guid ContaDestinoId { get; private set; }

    // Só para o EF Core (reconstruir o objeto a partir da base de dados).
    // É private: ninguém de fora o consegue usar, por isso as regras continuam protegidas.
    private Transferencia() { }

    public Transferencia(decimal valor, DateTime dataTransferencia, Guid contaOrigem, Guid contaDestino)
    {
        if (valor <= 0)
            throw new RegraNegocioException("O valor da transferência deve ser positivo.");

        if (contaOrigem == contaDestino)
            throw new RegraNegocioException("A conta de origem e a conta de destino não podem ser iguais.");

        Id = Guid.NewGuid();
        Valor = valor;
        DataTransferencia = dataTransferencia;
        Estado = EstadoTransferencia.Pendente;
        ContaOrigemId = contaOrigem;
        ContaDestinoId = contaDestino;
    }

    public void Concluir()
    {
        if (Estado != EstadoTransferencia.Pendente)
            throw new RegraNegocioException("A transferência só pode ser concluída se estiver pendente.");

        Estado = EstadoTransferencia.Concluida;
    }

    public void Rejeitar()
    {
        if (Estado != EstadoTransferencia.Pendente)
            throw new RegraNegocioException("A transferência só pode ser rejeitada se estiver pendente.");

        Estado = EstadoTransferencia.Rejeitada;
    }
}

