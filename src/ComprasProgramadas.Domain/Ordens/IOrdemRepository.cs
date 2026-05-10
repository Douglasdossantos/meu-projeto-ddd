namespace ComprasProgramadas.Domain.Ordens;

public interface IOrdemRepository
{
    Task<OrdemCompra?> ObterPorDataAsync(DateOnly data, CancellationToken ct = default);
    Task<bool> ExisteParaDataAsync(DateOnly data, CancellationToken ct = default);
    Task AdicionarOrdemAsync(OrdemCompra ordem, CancellationToken ct = default);
    Task AdicionarDistribuicaoAsync(Distribuicao distribuicao, CancellationToken ct = default);
    Task<IReadOnlyList<Distribuicao>> ObterDistribuicoesPorClienteAsync(Guid clienteId, CancellationToken ct = default);
    Task<decimal> ObterTotalVendasClienteNoMesAsync(Guid clienteId, int ano, int mes, CancellationToken ct = default);
}
