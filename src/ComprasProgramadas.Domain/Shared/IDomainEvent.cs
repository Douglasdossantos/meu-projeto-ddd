namespace ComprasProgramadas.Domain.Shared;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredAt { get; }
}
