namespace ComprasProgramadas.Application.Shared;

public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken ct = default);
}
