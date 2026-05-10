using MediatR;

namespace ComprasProgramadas.Application.Clientes.Queries.ConsultarCarteira;

public sealed record ConsultarCarteiraQuery(Guid ClienteId) : IRequest<ConsultarCarteiraResponse>;

public sealed record ConsultarCarteiraResponse(
    Guid ClienteId,
    string Nome,
    string ContaGrafica,
    DateTime DataConsulta,
    ResumoCarteiraDto Resumo,
    IReadOnlyList<AtivoCarteiraDto> Ativos
);

public sealed record ResumoCarteiraDto(
    decimal ValorTotalInvestido,
    decimal ValorAtualCarteira,
    decimal PlTotal,
    decimal RentabilidadePercentual
);

public sealed record AtivoCarteiraDto(
    string Ticker,
    int Quantidade,
    decimal PrecoMedio,
    decimal CotacaoAtual,
    decimal ValorAtual,
    decimal Pl,
    decimal PlPercentual,
    decimal ComposicaoCarteira
);
