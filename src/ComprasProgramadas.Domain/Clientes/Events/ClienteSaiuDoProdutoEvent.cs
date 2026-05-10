using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes.Events;

public sealed record ClienteSaiuDoProdutoEvent(
    Guid EventId,
    DateTime OccurredAt,
    Guid ClienteId,
    DateTime DataSaida
) : IDomainEvent
{
    public ClienteSaiuDoProdutoEvent(Guid clienteId)
        : this(Guid.NewGuid(), DateTime.UtcNow, clienteId, DateTime.UtcNow) { }
}
