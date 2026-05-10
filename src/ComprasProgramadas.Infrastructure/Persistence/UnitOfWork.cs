using ComprasProgramadas.Application.Shared;

namespace ComprasProgramadas.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ComprasDbContext _context;

    public UnitOfWork(ComprasDbContext context) => _context = context;

    public async Task<int> CommitAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
