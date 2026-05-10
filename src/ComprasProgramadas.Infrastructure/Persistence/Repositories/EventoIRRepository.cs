using ComprasProgramadas.Domain.Fiscal;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class EventoIRRepository : IEventoIRRepository
{
    private readonly ComprasDbContext _context;

    public EventoIRRepository(ComprasDbContext context) => _context = context;

    public async Task AdicionarAsync(EventoIR evento, CancellationToken ct = default)
        => await _context.EventosIR.AddAsync(evento, ct);

    public async Task AdicionarRangeAsync(IEnumerable<EventoIR> eventos, CancellationToken ct = default)
        => await _context.EventosIR.AddRangeAsync(eventos, ct);

    public Task AtualizarAsync(EventoIR evento, CancellationToken ct = default)
    {
        _context.EventosIR.Update(evento);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<EventoIR>> ObterNaoPublicadosAsync(CancellationToken ct = default)
        => await _context.EventosIR
            .Where(e => !e.Publicado)
            .OrderBy(e => e.DataEvento)
            .ToListAsync(ct);
}
