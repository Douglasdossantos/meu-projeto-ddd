using ComprasProgramadas.Domain.Cestas;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class CestaRepository : ICestaRepository
{
    private readonly ComprasDbContext _context;

    public CestaRepository(ComprasDbContext context) => _context = context;

    public async Task<CestaTopFive?> ObterAtivaAsync(CancellationToken ct = default)
        => await _context.CestasTopFive
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.Ativa, ct);

    public async Task<CestaTopFive?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await _context.CestasTopFive
            .Include(c => c.Itens)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<CestaTopFive>> ObterHistoricoAsync(CancellationToken ct = default)
        => await _context.CestasTopFive
            .Include(c => c.Itens)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync(ct);

    public async Task AdicionarAsync(CestaTopFive cesta, CancellationToken ct = default)
        => await _context.CestasTopFive.AddAsync(cesta, ct);

    public Task AtualizarAsync(CestaTopFive cesta, CancellationToken ct = default)
    {
        _context.CestasTopFive.Update(cesta);
        return Task.CompletedTask;
    }
}
