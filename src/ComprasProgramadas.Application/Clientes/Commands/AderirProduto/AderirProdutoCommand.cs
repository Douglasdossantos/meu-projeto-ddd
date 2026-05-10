using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.AderirProduto;

public sealed record AderirProdutoCommand(
    string Nome,
    string CPF,
    string Email,
    decimal ValorMensal
) : IRequest<AderirProdutoResponse>;

public sealed record AderirProdutoResponse(
    Guid ClienteId,
    string Nome,
    string CPF,
    string Email,
    decimal ValorMensal,
    bool Ativo,
    DateTime DataAdesao,
    ContaGraficaDto ContaGrafica
);

public sealed record ContaGraficaDto(
    Guid Id,
    string NumeroConta,
    string Tipo,
    DateTime DataCriacao
);
