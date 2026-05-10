using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes.Events;

public sealed record ClienteAderiuAoProdutoEvent(
    Guid EventId,
    DateTime OccurredAt,
    Guid ClienteId,
    string Nome,
    string CPF,
    decimal ValorMensal,
    Guid ContaGraficaId
) : IDomainEvent
{
    public ClienteAderiuAoProdutoEvent(Guid clienteId, string nome, string cpf, decimal valorMensal, Guid contaGraficaId)
        : this(Guid.NewGuid(), DateTime.UtcNow, clienteId, nome, cpf, valorMensal, contaGraficaId) { }
}
