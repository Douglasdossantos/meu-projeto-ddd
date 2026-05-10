namespace ComprasProgramadas.Domain.Cestas;

public interface ICestaRepository
{
    Task<CestaTopFive?> ObterAtivaAsync(CancellationToken ct = default);
    Task<CestaTopFive?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<CestaTopFive>> ObterHistoricoAsync(CancellationToken ct = default);
    Task AdicionarAsync(CestaTopFive cesta, CancellationToken ct = default);
    Task AtualizarAsync(CestaTopFive cesta, CancellationToken ct = default);
}
