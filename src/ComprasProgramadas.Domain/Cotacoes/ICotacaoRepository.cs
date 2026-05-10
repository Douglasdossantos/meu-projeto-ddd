namespace ComprasProgramadas.Domain.Cotacoes;

public interface ICotacaoRepository
{
    Task<Cotacao?> ObterUltimaFechamentoAsync(string ticker, CancellationToken ct = default);
    Task<IReadOnlyDictionary<string, Cotacao>> ObterUltimasFechamantosPorTickersAsync(IEnumerable<string> tickers, CancellationToken ct = default);
    Task<DateOnly?> ObterDataUltimoPregaoAsync(CancellationToken ct = default);
    Task SalvarAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default);
}
