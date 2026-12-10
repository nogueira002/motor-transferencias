using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Testes.Fakes;

namespace MotorTransferencias.Testes.Aplicacao;

// O serviço só reencaminha: basta confirmar que cada método chega ao caso de uso certo.
// As regras em si estão testadas nos testes de cada caso de uso.
public class GerirBeneficiariosTests
{
    private readonly ContaRepositoryFake _contaRepository = new();
    private readonly BeneficiarioRepositoryFake _beneficiarioRepository = new();
    private readonly GerirBeneficiarios _servico;

    public GerirBeneficiariosTests()
    {
        _servico = new GerirBeneficiarios(
            new AdicionarBeneficiario(_contaRepository, _beneficiarioRepository),
            new ListarBeneficiarios(_beneficiarioRepository),
            new RemoverBeneficiario(_beneficiarioRepository));
    }

    [Fact]
    public void Adicionar_Listar_e_Remover_passam_pelos_casos_de_uso()
    {
        var conta = new AbrirConta(_contaRepository)
            .Executar("João Silva", "123456789", "joao@email.com", "12345678", "PT50000201231234567890154", 500m);

        var beneficiario = _servico.Adicionar(conta.Id, "Maria Silva", "PT23000201231234567890155");
        Assert.Single(_servico.Listar(conta.Id));

        _servico.Remover(conta.Id, beneficiario.Id);
        Assert.Empty(_servico.Listar(conta.Id));
    }
}
