using ComprasProgramadas.Domain.Custodias;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class CustodiaRepository : ICustodiaRepository
{
    private readonly ComprasDbContext _context;

    public CustodiaRepository(ComprasDbContext context) => _context = context;

    public async Task<CustodiaFilhote?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken ct = default)
        => await _context.CustodiasFilhote
            .Include(c => c.Posicoes)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId, ct);

    public async Task<CustodiaMaster> ObterMasterAsync(CancellationToken ct = default)
    {
        var master = await _context.CustodiasMaster
            .Include(c => c.Posicoes)
            .FirstOrDefaultAsync(ct);

        if (master is null)
        {
            master = CustodiaMaster.Criar();
            await _context.CustodiasMaster.AddAsync(master, ct);
        }
        return master;
    }

    public async Task AdicionarFilhoteAsync(CustodiaFilhote custodia, CancellationToken ct = default)
        => await _context.CustodiasFilhote.AddAsync(custodia, ct);

    public Task AtualizarFilhoteAsync(CustodiaFilhote custodia, CancellationToken ct = default)
    {
        _context.CustodiasFilhote.Update(custodia);
        return Task.CompletedTask;
    }

    public Task AtualizarMasterAsync(CustodiaMaster custodia, CancellationToken ct = default)
    {
        _context.CustodiasMaster.Update(custodia);
        return Task.CompletedTask;
    }
}
