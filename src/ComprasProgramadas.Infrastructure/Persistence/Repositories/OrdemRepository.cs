using ComprasProgramadas.Domain.Ordens;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class OrdemRepository : IOrdemRepository
{
    private readonly ComprasDbContext _context;

    public OrdemRepository(ComprasDbContext context) => _context = context;

    public async Task<OrdemCompra?> ObterPorDataAsync(DateOnly data, CancellationToken ct = default)
        => await _context.OrdensCompra
            .Include(o => o.Itens)
            .FirstOrDefaultAsync(o => o.DataReferencia == data, ct);

    public async Task<bool> ExisteParaDataAsync(DateOnly data, CancellationToken ct = default)
        => await _context.OrdensCompra.AnyAsync(o => o.DataReferencia == data, ct);

    public async Task AdicionarOrdemAsync(OrdemCompra ordem, CancellationToken ct = default)
        => await _context.OrdensCompra.AddAsync(ordem, ct);

    public async Task AdicionarDistribuicaoAsync(Distribuicao distribuicao, CancellationToken ct = default)
        => await _context.Distribuicoes.AddAsync(distribuicao, ct);

    public async Task<IReadOnlyList<Distribuicao>> ObterDistribuicoesPorClienteAsync(Guid clienteId, CancellationToken ct = default)
        => await _context.Distribuicoes
            .Include(d => d.Itens)
            .Where(d => d.ClienteId == clienteId)
            .OrderBy(d => d.DataDistribuicao)
            .ToListAsync(ct);

    public async Task<decimal> ObterTotalVendasClienteNoMesAsync(Guid clienteId, int ano, int mes, CancellationToken ct = default)
    {
        return await _context.EventosIR
            .Where(e => e.ClienteId == clienteId
                && e.Tipo == Domain.Fiscal.TipoEventoIR.VendaMensal
                && e.DataEvento.Year == ano
                && e.DataEvento.Month == mes)
            .SumAsync(e => e.ValorBase, ct);
    }
}
