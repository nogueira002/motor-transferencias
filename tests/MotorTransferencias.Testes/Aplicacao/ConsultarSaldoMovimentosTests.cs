using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

public class ConsultarSaldoMovimentosTests
{
    private readonly ContaRepositoryFake _contas = new();
    private readonly TransferenciaRepositoryFake _transferencias = new();
    private readonly ConsultarSaldoMovimentos _casoDeUso;

    private readonly Conta _minha = new("PT50000201231234567890154", 1000m, EstadoConta.Ativa);
    private readonly Conta _outra = new("PT23000201231234567890155", 500m, EstadoConta.Ativa);

    public ConsultarSaldoMovimentosTests()
    {
        _contas.Guardar(_minha);
        _contas.Guardar(_outra);
        _casoDeUso = new ConsultarSaldoMovimentos(_contas, _transferencias);
    }

    [Fact]
    public void Consultar_devolve_saldo_e_iban_da_conta()
    {
        var resultado = _casoDeUso.Executar(_minha.Id);

        Assert.Equal(_minha.Id, resultado.ContaId);
        Assert.Equal("PT50000201231234567890154", resultado.Iban);
        Assert.Equal(1000m, resultado.Saldo);
    }

    [Fact]
    public void Consultar_devolve_transferencias_enviadas_e_recebidas()
    {
        var enviada = Nova(100m, _minha.Id, _outra.Id, dia: 1);
        var recebida = Nova(50m, _outra.Id, _minha.Id, dia: 2);

        var resultado = _casoDeUso.Executar(_minha.Id);

        Assert.Equal(2, resultado.Movimentos.Count);
        Assert.Contains(resultado.Movimentos, t => t.Id == enviada.Id);
        Assert.Contains(resultado.Movimentos, t => t.Id == recebida.Id);
    }

    [Fact]
    public void Consultar_nao_inclui_transferencias_de_outras_contas()
    {
        var terceira = new Conta("PT93000201231234567890156", 0m, EstadoConta.Ativa);
        _contas.Guardar(terceira);
        Nova(30m, _outra.Id, terceira.Id, dia: 1);   // não envolve a minha conta

        var resultado = _casoDeUso.Executar(_minha.Id);

        Assert.Empty(resultado.Movimentos);
    }

    [Fact]
    public void Consultar_ordena_movimentos_do_mais_recente_para_o_mais_antigo()
    {
        var antiga = Nova(100m, _minha.Id, _outra.Id, dia: 1);
        var recente = Nova(200m, _minha.Id, _outra.Id, dia: 5);

        var resultado = _casoDeUso.Executar(_minha.Id);

        Assert.Equal(recente.Id, resultado.Movimentos[0].Id);
        Assert.Equal(antiga.Id, resultado.Movimentos[1].Id);
    }

    [Fact]
    public void Consultar_conta_sem_movimentos_devolve_lista_vazia()
    {
        var resultado = _casoDeUso.Executar(_minha.Id);

        Assert.Empty(resultado.Movimentos);
    }

    [Fact]
    public void Consultar_conta_inexistente_lanca_excecao()
    {
        var excecao = Assert.Throws<NaoEncontradoException>(() =>
            _casoDeUso.Executar(Guid.NewGuid()));

        Assert.Equal("Conta não encontrada.", excecao.Message);
    }

    // Cria e guarda uma transferência num dia de dezembro.
    private Transferencia Nova(decimal valor, Guid origem, Guid destino, int dia)
    {
        var t = new Transferencia(valor, new DateTime(2026, 12, dia, 10, 0, 0, DateTimeKind.Utc), origem, destino);
        _transferencias.Guardar(t);
        return t;
    }
}
