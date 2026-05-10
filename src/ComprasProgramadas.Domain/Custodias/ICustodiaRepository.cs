namespace ComprasProgramadas.Domain.Custodias;

public interface ICustodiaRepository
{
    Task<CustodiaFilhote?> ObterPorClienteIdAsync(Guid clienteId, CancellationToken ct = default);
    Task<CustodiaMaster> ObterMasterAsync(CancellationToken ct = default);
    Task AdicionarFilhoteAsync(CustodiaFilhote custodia, CancellationToken ct = default);
    Task AtualizarFilhoteAsync(CustodiaFilhote custodia, CancellationToken ct = default);
    Task AtualizarMasterAsync(CustodiaMaster custodia, CancellationToken ct = default);
}
