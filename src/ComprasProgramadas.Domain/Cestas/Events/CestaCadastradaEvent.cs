using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Cestas.Events;

public sealed record CestaCadastradaEvent(
    Guid EventId,
    DateTime OccurredAt,
    Guid CestaId,
    Guid? CestaAnteriorId
) : IDomainEvent
{
    public CestaCadastradaEvent(Guid cestaId, Guid? cestaAnteriorId)
        : this(Guid.NewGuid(), DateTime.UtcNow, cestaId, cestaAnteriorId) { }
}
