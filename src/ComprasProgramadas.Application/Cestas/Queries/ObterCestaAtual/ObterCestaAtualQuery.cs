using MediatR;

namespace ComprasProgramadas.Application.Cestas.Queries.ObterCestaAtual;

public sealed record ObterCestaAtualQuery : IRequest<ObterCestaAtualResponse>;

public sealed record ObterCestaAtualResponse(
    Guid CestaId,
    string Nome,
    bool Ativa,
    DateTime DataCriacao,
    IReadOnlyList<CestaItemComCotacaoDto> Itens
);

public sealed record CestaItemComCotacaoDto(
    string Ticker,
    decimal Percentual,
    decimal? CotacaoAtual
);
