using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes.Events;

public sealed record ValorMensalAlteradoEvent(
    Guid EventId,
    DateTime OccurredAt,
    Guid ClienteId,
    decimal ValorAnterior,
    decimal ValorNovo
) : IDomainEvent
{
    public ValorMensalAlteradoEvent(Guid clienteId, decimal valorAnterior, decimal valorNovo)
        : this(Guid.NewGuid(), DateTime.UtcNow, clienteId, valorAnterior, valorNovo) { }
}
