using ComprasProgramadas.Application.Clientes.Commands.AderirProduto;
using ComprasProgramadas.Application.Clientes.Commands.AlterarValorMensal;
using ComprasProgramadas.Application.Clientes.Commands.SairProduto;
using ComprasProgramadas.Application.Clientes.Queries.ConsultarCarteira;
using ComprasProgramadas.Application.Clientes.Queries.ConsultarRentabilidade;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ComprasProgramadas.API.Controllers;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public sealed class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator) => _mediator = mediator;

    /// <summary>Realiza adesão do cliente ao produto de compra programada.</summary>
    [HttpPost("adesao")]
    [ProducesResponseType(typeof(AderirProdutoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AderirAoProduto(
        [FromBody] AderirProdutoCommand command,
        CancellationToken ct)
    {
        var resultado = await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    /// <summary>Solicita saída do cliente do produto. A posição em custódia é mantida.</summary>
    [HttpPost("{clienteId:guid}/saida")]
    [ProducesResponseType(typeof(SairProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SairDoProduto(Guid clienteId, CancellationToken ct)
    {
        var resultado = await _mediator.Send(new SairProdutoCommand(clienteId), ct);
        return Ok(resultado);
    }

    /// <summary>Altera o valor de aporte mensal do cliente.</summary>
    [HttpPut("{clienteId:guid}/valor-mensal")]
    [ProducesResponseType(typeof(AlterarValorMensalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarValorMensal(
        Guid clienteId,
        [FromBody] AlterarValorMensalRequest request,
        CancellationToken ct)
    {
        var resultado = await _mediator.Send(
            new AlterarValorMensalCommand(clienteId, request.NovoValorMensal), ct);
        return Ok(resultado);
    }

    /// <summary>Consulta a carteira do cliente com ativos, P/L e rentabilidade.</summary>
    [HttpGet("{clienteId:guid}/carteira")]
    [ProducesResponseType(typeof(ConsultarCarteiraResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarCarteira(Guid clienteId, CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ConsultarCarteiraQuery(clienteId), ct);
        return Ok(resultado);
    }

    /// <summary>Consulta a rentabilidade detalhada com histórico de aportes e evolução da carteira.</summary>
    [HttpGet("{clienteId:guid}/rentabilidade")]
    [ProducesResponseType(typeof(ConsultarRentabilidadeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarRentabilidade(Guid clienteId, CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ConsultarRentabilidadeQuery(clienteId), ct);
        return Ok(resultado);
    }
}

public sealed record AlterarValorMensalRequest(decimal NovoValorMensal);
