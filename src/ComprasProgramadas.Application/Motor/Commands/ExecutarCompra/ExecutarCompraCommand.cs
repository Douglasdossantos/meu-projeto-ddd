using MediatR;

namespace ComprasProgramadas.Application.Motor.Commands.ExecutarCompra;

public sealed record ExecutarCompraCommand(DateOnly DataReferencia) : IRequest<ExecutarCompraResponse>;

public sealed record ExecutarCompraResponse(
    DateTime DataExecucao,
    int TotalClientes,
    decimal TotalConsolidado,
    IReadOnlyList<OrdemCompraDto> OrdensCompra,
    IReadOnlyList<DistribuicaoClienteDto> Distribuicoes,
    IReadOnlyList<ResiduoDto> ResiduosCustodiaMaster,
    int EventosIRPublicados,
    string Mensagem
);

public sealed record OrdemCompraDto(
    string Ticker,
    int QuantidadeTotal,
    IReadOnlyList<DetalheOrdemDto> Detalhes,
    decimal PrecoUnitario,
    decimal ValorTotal
);

public sealed record DetalheOrdemDto(string Tipo, string Ticker, int Quantidade);

public sealed record DistribuicaoClienteDto(
    Guid ClienteId,
    string Nome,
    decimal ValorAporte,
    IReadOnlyList<AtivoDistribuicaoDto> Ativos
);

public sealed record AtivoDistribuicaoDto(string Ticker, int Quantidade);

public sealed record ResiduoDto(string Ticker, int Quantidade);
