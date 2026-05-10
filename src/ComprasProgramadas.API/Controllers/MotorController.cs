using ComprasProgramadas.Application.Motor.Commands.ExecutarCompra;
using ComprasProgramadas.Application.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ComprasProgramadas.API.Controllers;

[ApiController]
[Route("api/motor")]
[Produces("application/json")]
public sealed class MotorController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICotahistService _cotahistService;

    public MotorController(IMediator mediator, ICotahistService cotahistService)
    {
        _mediator = mediator;
        _cotahistService = cotahistService;
    }

    /// <summary>Executa manualmente o motor de compra programada para uma data de referência.</summary>
    [HttpPost("executar-compra")]
    [ProducesResponseType(typeof(ExecutarCompraResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExecutarCompra(
        [FromBody] ExecutarCompraRequest request,
        CancellationToken ct)
    {
        var resultado = await _mediator.Send(new ExecutarCompraCommand(request.DataReferencia), ct);
        return Ok(resultado);
    }

    /// <summary>Importa o arquivo COTAHIST mais recente da pasta cotacoes/.</summary>
    [HttpPost("importar-cotacoes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ImportarCotacoes(CancellationToken ct)
    {
        await _cotahistService.ImportarUltimoDisponivel(ct);
        return Ok(new { mensagem = "Importação de cotações concluída." });
    }

    /// <summary>Importa um arquivo COTAHIST específico pelo caminho informado.</summary>
    [HttpPost("importar-cotacoes/arquivo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ImportarCotacoesArquivo(
        [FromBody] ImportarArquivoRequest request,
        CancellationToken ct)
    {
        await _cotahistService.ImportarArquivoAsync(request.CaminhoArquivo, ct);
        return Ok(new { mensagem = $"Arquivo {request.CaminhoArquivo} importado com sucesso." });
    }
}

public sealed record ExecutarCompraRequest(DateOnly DataReferencia);
public sealed record ImportarArquivoRequest(string CaminhoArquivo);
