using ComprasProgramadas.Application.Motor.Services;
using Microsoft.Extensions.Logging;
using Quartz;

namespace ComprasProgramadas.Infrastructure.BackgroundJobs;

[DisallowConcurrentExecution]
public sealed class MotorCompraJob : IJob
{
    private readonly IMotorCompraService _motorCompraService;
    private readonly ILogger<MotorCompraJob> _logger;

    public MotorCompraJob(IMotorCompraService motorCompraService, ILogger<MotorCompraJob> logger)
    {
        _motorCompraService = motorCompraService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);

        if (!_motorCompraService.EhDiaDeCompra(hoje))
        {
            _logger.LogDebug("Hoje ({Data}) não é dia de compra programada", hoje);
            return;
        }

        _logger.LogInformation("Motor de Compra agendado iniciando para {Data}", hoje);

        try
        {
            var resultado = await _motorCompraService.ExecutarAsync(hoje, context.CancellationToken);
            _logger.LogInformation(
                "Motor de Compra concluído: {Clientes} clientes, total R$ {Total:N2}",
                resultado.TotalClientes,
                resultado.TotalConsolidado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro na execução do Motor de Compra para {Data}", hoje);
            throw new JobExecutionException(ex, false);
        }
    }
}
