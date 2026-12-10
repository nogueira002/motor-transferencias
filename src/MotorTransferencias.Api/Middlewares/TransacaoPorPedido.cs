using MotorTransferencias.Infraestrutura.Persistencia;

namespace MotorTransferencias.Api.Middlewares;

// RNF03 – O débito e o crédito de uma transferência têm de ser atómicos.
//
// Cada pedido que altera dados (POST, PUT, DELETE…) corre dentro de UMA transação da base de dados.
// Os repositórios (A3, A5) fazem SaveChanges várias vezes, mas como partilham o mesmo DbContext
// durante o pedido, todos esses SaveChanges ficam dentro desta transação:
//   - o pedido corre bem  → Commit: fica tudo gravado (contas + transferência);
//   - rebenta a meio      → a transação é descartada sem Commit: não fica NADA gravado.
//
// Fica aqui, na ponta de fora (adapter), e não no núcleo: o domínio e os casos de uso
// não sabem que existe base de dados, nem transações (RNF01).
public class TransacaoPorPedido
{
    private readonly RequestDelegate _proximo;

    public TransacaoPorPedido(RequestDelegate proximo)
    {
        _proximo = proximo;
    }

    public async Task InvokeAsync(HttpContext contexto, MotorDbContext db)
    {
        // Consultas (GET) não alteram nada: não precisam de transação.
        if (HttpMethods.IsGet(contexto.Request.Method))
        {
            await _proximo(contexto);
            return;
        }

        await using var transacao = await db.Database.BeginTransactionAsync();

        await _proximo(contexto);

        // Só grava se o pedido terminou com sucesso (2xx). Um 409 tratado no controller, por exemplo, não grava.
        if (contexto.Response.StatusCode < 400)
            await transacao.CommitAsync();
    }
}
