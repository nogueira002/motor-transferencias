using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Testes.Dominio;

public class TransferenciaTests
{
    [Fact]
    public void Criar_transferencia_com_valor_negativo_lanca_excecao()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();

        var exception = Assert.Throws<RegraNegocioException>(() =>
            new Transferencia(Guid.NewGuid(), -100m, DateTime.UtcNow, contaOrigem, contaDestino));

        Assert.Equal("O valor da transferência deve ser positivo.", exception.Message);
    }

    [Fact]
    public void Criar_transferencia_com_valor_zero_lanca_excecao()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var exception = Assert.Throws<RegraNegocioException>(() =>
            new Transferencia(Guid.NewGuid(), 0m, DateTime.UtcNow, contaOrigem, contaDestino));
        
        Assert.Equal("O valor da transferência deve ser positivo.", exception.Message);

    }

    [Fact]
    public void Criar_transferencia_com_contas_iguais_lanca_excecao()
    {
        var conta = Guid.NewGuid();

        var exception = Assert.Throws<RegraNegocioException>(() =>
            new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, conta, conta));

        Assert.Equal("A conta de origem e a conta de destino não podem ser iguais.", exception.Message);
    }

    [Fact]
    public void Trasnferencia_nova_e_pendente()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, contaOrigem, contaDestino);

        Assert.Equal(EstadoTransferencia.Pendente, transferencia.Estado);
    }

    [Fact]
    public void Concluir_transferencia_muda_estado_para_concluida()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, contaOrigem, contaDestino); 

        transferencia.Concluir();
        Assert.Equal(EstadoTransferencia.Concluida, transferencia.Estado);
    }

    [Fact]
    public void Rejeitar_transferencia_muda_estado_para_rejeitada()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow , contaOrigem, contaDestino);
        transferencia.Rejeitar();
        Assert.Equal(EstadoTransferencia.Rejeitada, transferencia.Estado);
    }

    [Fact]
    public void Concluir_transferencia_ja_concluida_lanca_excecao()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, contaOrigem, contaDestino);
        transferencia.Concluir();

        var exception = Assert.Throws<RegraNegocioException>(() => transferencia.Concluir());
        Assert.Equal("A transferência só pode ser concluída se estiver pendente.", exception.Message);
    }

    [Fact]
    public void Rejeitar_transferencia_ja_rejeitada_lanca_excecao()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, contaOrigem, contaDestino);
        transferencia.Rejeitar();   

        var exception = Assert.Throws<RegraNegocioException>(() => transferencia.Rejeitar());
        Assert.Equal("A transferência só pode ser rejeitada se estiver pendente.", exception.Message);
    }

    [Fact]
    public void Rejeitar_transferencia_ja_concluida_lanca_excecao()
    {
        var contaOrigem = Guid.NewGuid();
        var contaDestino = Guid.NewGuid();
        var transferencia = new Transferencia(Guid.NewGuid(), 100m, DateTime.UtcNow, contaOrigem, contaDestino);
        transferencia.Concluir();

        var exception = Assert.Throws<RegraNegocioException>(() => transferencia.Rejeitar());
        Assert.Equal("A transferência só pode ser rejeitada se estiver pendente.", exception.Message);
    }

}
