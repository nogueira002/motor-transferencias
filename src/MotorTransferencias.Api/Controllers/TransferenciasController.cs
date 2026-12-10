
using Microsoft.AspNetCore.Mvc;
using MotorTransferencias.Api.Dtos;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Api.Controllers;

// A1 – Adapter de entrada REST para transferências. Usa os ports P1 e P2.
[ApiController]
[Route("api/transferencias")]
public class TransferenciasController : ControllerBase
{
    private readonly IEfetuarTransferencia _efetuar;
    private readonly IGerirPendentes _pendentes;

    public TransferenciasController(
        IEfetuarTransferencia efetuar,
        IGerirPendentes pendentes)
    {
        _efetuar = efetuar;
        _pendentes = pendentes;
    }

    // UC01 – POST /api/transferencias
    [HttpPost]
    public IActionResult Efetuar(PedidoTransferencia pedido)
    {
        var transferencia = _efetuar.Executar(
            pedido.ContaOrigemId,
            pedido.ContaDestinoId,
            pedido.Valor);

        // Fluxo 1 do relatório: pendente (RN05) → 202 Accepted; concluída → 201 Created.
        if (transferencia.Estado == EstadoTransferencia.Pendente)
            return Accepted(RespostaTransferencia.De(transferencia));

        return StatusCode(StatusCodes.Status201Created, RespostaTransferencia.De(transferencia));
    }

    // UC04 – GET /api/transferencias/pendentes
    [HttpGet("pendentes")]
    public IActionResult ConsultarTransferenciasPendentes()
    {
        var transferencias = _pendentes.ListarPendentes();

        return Ok(transferencias.Select(RespostaTransferencia.De));
    }

    // UC05 – POST /api/transferencias/{id}/aprovar
    [HttpPost("{id}/aprovar")]
    public IActionResult Aprovar(Guid id)
    {
        // Fluxo 2 do relatório: se já não for possível aprovar (ex.: o saldo ou o estado da conta
        // mudaram desde o pedido) → 409 Conflict. Aprovada → 200 OK.
        // É o único endpoint com try/catch: aqui a regra violada é um conflito, não um pedido inválido (400).
        try
        {
            _pendentes.Aprovar(id);
        }
        // "Não encontrada" não é conflito: deixa passar para o tratador de erros responder 404.
        catch (RegraNegocioException excecao) when (excecao is not NaoEncontradoException)
        {
            return Conflict(new { erro = excecao.Message });
        }

        return Ok();
    }

    // UC06 – POST /api/transferencias/{id}/rejeitar
    [HttpPost("{id}/rejeitar")]
    public IActionResult Rejeitar(Guid id)
    {
        _pendentes.Rejeitar(id);

        return NoContent();
    }
}
