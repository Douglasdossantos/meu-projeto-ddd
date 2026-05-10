namespace ComprasProgramadas.Domain.Fiscal;

public interface IEventoIRRepository
{
    Task AdicionarAsync(EventoIR evento, CancellationToken ct = default);
    Task AdicionarRangeAsync(IEnumerable<EventoIR> eventos, CancellationToken ct = default);
    Task AtualizarAsync(EventoIR evento, CancellationToken ct = default);
    Task<IReadOnlyList<EventoIR>> ObterNaoPublicadosAsync(CancellationToken ct = default);
}
