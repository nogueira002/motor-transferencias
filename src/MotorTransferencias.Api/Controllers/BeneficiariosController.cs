using Microsoft.AspNetCore.Mvc;
using MotorTransferencias.Api.Dtos;
using MotorTransferencias.Aplicacao.Ports.Entrada;

namespace MotorTransferencias.Api.Controllers;

// Adapter de entrada REST para os beneficiários favoritos. Usa o port P10. Extra: não faz parte do relatório.
// Os beneficiários pertencem a uma conta, por isso a rota começa pela conta.
[ApiController]
[Route("api/contas/{contaId}/beneficiarios")]
public class BeneficiariosController : ControllerBase
{
    private readonly IGerirBeneficiarios _beneficiarios;

    public BeneficiariosController(IGerirBeneficiarios beneficiarios)
    {
        _beneficiarios = beneficiarios;
    }

    // POST /api/contas/{contaId}/beneficiarios  → 201 Created
    [HttpPost]
    public IActionResult Adicionar(Guid contaId, PedidoBeneficiario pedido)
    {
        var beneficiario = _beneficiarios.Adicionar(contaId, pedido.Nome, pedido.Iban);

        return StatusCode(StatusCodes.Status201Created, RespostaBeneficiario.De(beneficiario));
    }

    // GET /api/contas/{contaId}/beneficiarios  → 200 com a lista
    [HttpGet]
    public IActionResult Listar(Guid contaId)
    {
        var beneficiarios = _beneficiarios.Listar(contaId);

        return Ok(beneficiarios.Select(RespostaBeneficiario.De));
    }

    // DELETE /api/contas/{contaId}/beneficiarios/{beneficiarioId}  → 204
    [HttpDelete("{beneficiarioId}")]
    public IActionResult Remover(Guid contaId, Guid beneficiarioId)
    {
        _beneficiarios.Remover(contaId, beneficiarioId);

        return NoContent();
    }
}
