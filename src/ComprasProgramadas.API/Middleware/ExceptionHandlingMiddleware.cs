using ComprasProgramadas.Domain.Shared;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace ComprasProgramadas.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning("Regra de negócio violada: {Codigo} - {Mensagem}", ex.Code, ex.Message);
            await EscreverRespostaAsync(context, HttpStatusCode.BadRequest, ex.Message, ex.Code);
        }
        catch (ValidationException ex)
        {
            var erros = ex.Errors.Select(e => new { campo = e.PropertyName, mensagem = e.ErrorMessage });
            _logger.LogWarning("Validação falhou: {Erros}", JsonSerializer.Serialize(erros));

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                erro = "Dados inválidos.",
                codigo = "VALIDACAO_FALHOU",
                detalhes = erros
            }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado");
            await EscreverRespostaAsync(context, HttpStatusCode.InternalServerError,
                "Ocorreu um erro interno. Tente novamente.", "ERRO_INTERNO");
        }
    }

    private static async Task EscreverRespostaAsync(
        HttpContext context, HttpStatusCode status, string mensagem, string codigo)
    {
        context.Response.StatusCode = (int)status;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { erro = mensagem, codigo }));
    }
}
