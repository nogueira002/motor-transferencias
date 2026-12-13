using Microsoft.AspNetCore.Mvc;
using MotorTransferencias.Api.Dtos;
using MotorTransferencias.Aplicacao.Ports.Entrada;

namespace MotorTransferencias.Api.Controllers;

// A2 – Adapter de entrada REST para contas. Usa os ports P3 e P4.
[ApiController]
[Route("api/contas")]
public class ContasController : ControllerBase
{
    private readonly IGerirContas _gerir;
    private readonly IConsultarContas _consultar;

    public ContasController(
        IGerirContas gerir,
        IConsultarContas consultar)
    {
        _gerir = gerir;
        _consultar = consultar;
    }

    // UC07 – POST /api/contas
    [HttpPost]
    public IActionResult AbrirConta(PedidoAbrirConta pedido)
    {
        var conta = _gerir.AbrirConta(
            pedido.Nome,
            pedido.Nif,
            pedido.Email,
            pedido.Cc,
            pedido.Iban,
            pedido.SaldoInicial);

        return Ok(RespostaConta.De(conta));
    }

    // UC08 – POST /api/contas/{id}/bloquear
    [HttpPost("{id}/bloquear")]
    public IActionResult Bloquear(Guid id)
    {
        _gerir.Bloquear(id);

        return NoContent();
    }

    // UC08 – POST /api/contas/{id}/desbloquear
    [HttpPost("{id}/desbloquear")]
    public IActionResult Desbloquear(Guid id)
    {
        _gerir.Desbloquear(id);

        return NoContent();
    }

    // UC02 – GET /api/contas/{id}/saldo
    [HttpGet("{id}/saldo")]
    public IActionResult ConsultarSaldoMovimentos(Guid id)
    {
        var saldoMovimentos = _consultar.ConsultarSaldoMovimentos(id);

        return Ok(RespostaSaldoMovimentos.De(saldoMovimentos));
    }

    // UC03 – GET /api/contas/cliente/{clienteId}
    // O nome do parâmetro tem de ser igual ao da rota ({clienteId}), senão chega vazio.
    // Extra – GET /api/contas → 200 com todas as contas (usado pela Consola Backoffice)
    [HttpGet]
    public IActionResult ListarTodas()
    {
        var contas = _consultar.ListarTodasAsContas();

        return Ok(contas.Select(RespostaConta.De));
    }

    [HttpGet("cliente/{clienteId}")]
    public IActionResult ListarContasDoCliente(Guid clienteId)
    {
        var contas = _consultar.ListarContasDoCliente(clienteId);

        return Ok(contas.Select(RespostaConta.De));
    }
}
