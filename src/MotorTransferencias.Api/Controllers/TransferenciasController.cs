
using Microsoft.AspNetCore.Mvc;
using MotorTransferencias.Api.Dtos;
using MotorTransferencias.Aplicacao.Ports.Entrada;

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

        return Ok(transferencia);
    }

    // UC04 – GET /api/transferencias/pendentes
    [HttpGet("pendentes")]
    public IActionResult ConsultarTransferenciasPendentes()
    {
        var transferencias = _pendentes.ListarPendentes();

        return Ok(transferencias);
    }

    // UC05 – POST /api/transferencias/{id}/aprovar
    [HttpPost("{id}/aprovar")]
    public IActionResult Aprovar(Guid id)
    {
        _pendentes.Aprovar(id);

        return NoContent();
    }

    // UC06 – POST /api/transferencias/{id}/rejeitar
    [HttpPost("{id}/rejeitar")]
    public IActionResult Rejeitar(Guid id)
    {
        _pendentes.Rejeitar(id);

        return NoContent();
    }
}
