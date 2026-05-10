using ComprasProgramadas.Domain.Cotacoes;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class CotacaoRepository : ICotacaoRepository
{
    private readonly ComprasDbContext _context;

    public CotacaoRepository(ComprasDbContext context) => _context = context;

    public async Task<Cotacao?> ObterUltimaFechamentoAsync(string ticker, CancellationToken ct = default)
        => await _context.Cotacoes
            .Where(c => c.Ticker == ticker.ToUpperInvariant())
            .OrderByDescending(c => c.DataPregao)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<string, Cotacao>> ObterUltimasFechamantosPorTickersAsync(
        IEnumerable<string> tickers,
        CancellationToken ct = default)
    {
        var tickersUpper = tickers.Select(t => t.ToUpperInvariant()).ToList();

        var ultimaData = await _context.Cotacoes
            .Where(c => tickersUpper.Contains(c.Ticker))
            .MaxAsync(c => (DateOnly?)c.DataPregao, ct);

        if (ultimaData is null)
            return new Dictionary<string, Cotacao>();

        var cotacoes = await _context.Cotacoes
            .Where(c => tickersUpper.Contains(c.Ticker) && c.DataPregao == ultimaData.Value)
            .ToListAsync(ct);

        return cotacoes.ToDictionary(c => c.Ticker);
    }

    public async Task<DateOnly?> ObterDataUltimoPregaoAsync(CancellationToken ct = default)
        => await _context.Cotacoes.MaxAsync(c => (DateOnly?)c.DataPregao, ct);

    public async Task SalvarAsync(IEnumerable<Cotacao> cotacoes, CancellationToken ct = default)
    {
        var lista = cotacoes.ToList();
        foreach (var cotacao in lista)
        {
            var existente = await _context.Cotacoes
                .FirstOrDefaultAsync(c => c.Ticker == cotacao.Ticker && c.DataPregao == cotacao.DataPregao, ct);

            if (existente is null)
                await _context.Cotacoes.AddAsync(cotacao, ct);
        }
    }
}
