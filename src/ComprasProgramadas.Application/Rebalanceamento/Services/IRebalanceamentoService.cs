using ComprasProgramadas.Domain.Cestas;

namespace ComprasProgramadas.Application.Rebalanceamento.Services;

public interface IRebalanceamentoService
{
    Task ExecutarPorMudancaDeCestaAsync(CestaTopFive cestaAnterior, CestaTopFive novaCesta, CancellationToken ct = default);
    Task ExecutarPorDesvioDeProportaoAsync(CestaTopFive cestaAtual, CancellationToken ct = default);
}
