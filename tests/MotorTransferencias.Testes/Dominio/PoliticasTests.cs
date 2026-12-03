using System;
using MotorTransferencias.Dominio.Politicas;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Testes.Dominio;

public class PoliticasTests
{
    [Fact]
    public void LimiteDiarioFixo_Permite_Transferencia_Se_Valor_Nao_Excede_Limite()
    {
        var limite = 1000m;
        var politica = new LimiteDiarioFixo(limite);
        var totalJaTransferidoHoje = 500m;
        var valor = 400m;

        var resultado = politica.Permite(totalJaTransferidoHoje, valor);

        Assert.True(resultado);
    }

    [Fact]
    public void LimiteDiarioFixo_Nao_Permite_Transferencia_Se_Valor_Excede_Limite()
    {
        var limite = 1000m;
        var politica = new LimiteDiarioFixo(limite);
        var totalJaTransferidoHoje = 800m;
        var valor = 300m;

        var resultado = politica.Permite(totalJaTransferidoHoje, valor);

        Assert.False(resultado);
    }


    [Fact]
    public void AprovacaoPorMontante_PrecisaAprovacao_Se_Valor_Excede_Montante_Maximo()
    {
        var montanteMaximo = 1000m;
        var politica = new AprovacaoPorMontante(montanteMaximo);
        var valor = 1500m;

        var resultado = politica.PrecisaAprovacao(valor);

        Assert.True(resultado);
    }

    [Fact]
    public void AprovacaoPorMontante_Nao_PrecisaAprovacao_Se_Valor_Nao_Excede_Montante_Maximo()
    {
        var montanteMaximo = 1000m;
        var politica = new AprovacaoPorMontante(montanteMaximo);
        var valor = 500m;

        var resultado = politica.PrecisaAprovacao(valor);

        Assert.False(resultado);
    }

    [Fact]
    public void Quando_total_diaria_fica_exatamente_no_limite()
    {
        var limite = 1000m;
        var politica = new LimiteDiarioFixo(limite);
        var totalJaTransferidoHoje = 500m;
        var valor = 500m;

        var resultado = politica.Permite(totalJaTransferidoHoje, valor);

        Assert.True(resultado);
    }

    [Fact]
    public void AprovacaoPorMontante_valor_igual_ao_montante_nao_precisa_aprovacao()
    {
        var montanteMaximo = 1000m;
        var politica = new AprovacaoPorMontante(montanteMaximo);
        var valor = 1000m;

        var resultado = politica.PrecisaAprovacao(valor);

        Assert.False(resultado);
    }

    [Fact]
    public void AprovacaoPorMontante_LancaExcecao_Se_MontanteMaximo_Nao_For_Positivo()
    {
        Assert.Throws<RegraNegocioException>(() => new AprovacaoPorMontante(0));
        Assert.Throws<RegraNegocioException>(() => new AprovacaoPorMontante(-100));
    }

    [Fact]
    public void LimiteDiarioFixo_LancaExcecao_Se_Limite_Nao_For_Positivo()
    {
        Assert.Throws<RegraNegocioException>(() => new LimiteDiarioFixo(0));
        Assert.Throws<RegraNegocioException>(() => new LimiteDiarioFixo(-100));
    }
}
