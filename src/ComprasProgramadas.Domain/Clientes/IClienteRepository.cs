namespace ComprasProgramadas.Domain.Clientes;

public interface IClienteRepository
{
    Task<Cliente?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<Cliente?> ObterPorCPFAsync(string cpf, CancellationToken ct = default);
    Task<IReadOnlyList<Cliente>> ObterAtivosAsync(CancellationToken ct = default);
    Task<bool> ExistePorCPFAsync(string cpf, CancellationToken ct = default);
    Task<int> ObterProximoSequencialContaAsync(CancellationToken ct = default);
    Task AdicionarAsync(Cliente cliente, CancellationToken ct = default);
    Task AtualizarAsync(Cliente cliente, CancellationToken ct = default);
}
