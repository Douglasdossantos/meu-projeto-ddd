using ComprasProgramadas.Domain.Clientes;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence.Repositories;

public sealed class ClienteRepository : IClienteRepository
{
    private readonly ComprasDbContext _context;

    public ClienteRepository(ComprasDbContext context) => _context = context;

    public async Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Clientes
            .Include(c => c.ContaGrafica)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Cliente?> ObterPorCPFAsync(string cpf, CancellationToken ct = default)
        => await _context.Clientes
            .Include(c => c.ContaGrafica)
            .FirstOrDefaultAsync(c => EF.Property<string>(c, "CPF_Numero") == cpf, ct);

    public async Task<IReadOnlyList<Cliente>> ObterAtivosAsync(CancellationToken ct = default)
        => await _context.Clientes
            .Include(c => c.ContaGrafica)
            .Where(c => c.Ativo)
            .ToListAsync(ct);

    public async Task<bool> ExistePorCPFAsync(string cpf, CancellationToken ct = default)
        => await _context.Clientes.AnyAsync(c => EF.Property<string>(c, "CPF_Numero") == cpf, ct);

    public async Task<int> ObterProximoSequencialContaAsync(CancellationToken ct = default)
        => await _context.ContasGraficas.CountAsync(ct) + 1;

    public async Task AdicionarAsync(Cliente cliente, CancellationToken ct = default)
        => await _context.Clientes.AddAsync(cliente, ct);

    public Task AtualizarAsync(Cliente cliente, CancellationToken ct = default)
    {
        _context.Clientes.Update(cliente);
        return Task.CompletedTask;
    }
}
