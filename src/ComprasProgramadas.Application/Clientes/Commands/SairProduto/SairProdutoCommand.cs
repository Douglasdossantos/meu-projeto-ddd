using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.SairProduto;

public sealed record SairProdutoCommand(Guid ClienteId) : IRequest<SairProdutoResponse>;

public sealed record SairProdutoResponse(
    Guid ClienteId,
    string Nome,
    bool Ativo,
    DateTime DataSaida,
    string Mensagem
);
