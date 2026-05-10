using ComprasProgramadas.Application.Admin.Queries.ConsultarCustodiaMaster;
using ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;
using ComprasProgramadas.Application.Cestas.Queries.ObterCestaAtual;
using ComprasProgramadas.Application.Cestas.Queries.ObterHistoricoCestas;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ComprasProgramadas.API.Controllers;

[ApiController]
[Route("api/admin")]
[Produces("application/json")]
public sealed class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator) => _mediator = mediator;

    /// <summary>Cadastra ou altera a cesta Top Five de recomendação. Se houver mudança de ativos, dispara rebalanceamento.</summary>
    [HttpPost("cesta")]
    [ProducesResponseType(typeof(CadastrarCestaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CadastrarCesta(
        [FromBody] CadastrarCestaCommand command,
        CancellationToken ct)
    {
        var resultado = await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Retorna a composição atual da cesta Top Five com cotações.</summary>
    [HttpGet("cesta/atual")]
    [ProducesResponseType(typeof(ObterCestaAtualResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterCestaAtual(CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ObterCestaAtualQuery(), ct);
        return Ok(resultado);
    }

    /// <summary>Retorna o histórico de todas as cestas Top Five.</summary>
    [HttpGet("cesta/historico")]
    [ProducesResponseType(typeof(ObterHistoricoCestasResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterHistoricoCestas(CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ObterHistoricoCestasQuery(), ct);
        return Ok(resultado);
    }

    /// <summary>Consulta a custódia da conta master com os resíduos de distribuição.</summary>
    [HttpGet("conta-master/custodia")]
    [ProducesResponseType(typeof(ConsultarCustodiaMasterResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarCustodiaMaster(CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ConsultarCustodiaMasterQuery(), ct);
        return Ok(resultado);
    }
}
