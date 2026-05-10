using MediatR;

namespace ComprasProgramadas.Application.Cestas.Queries.ObterHistoricoCestas;

public sealed record ObterHistoricoCestasQuery : IRequest<ObterHistoricoCestasResponse>;

public sealed record ObterHistoricoCestasResponse(IReadOnlyList<CestaHistoricoDto> Cestas);

public sealed record CestaHistoricoDto(
    Guid CestaId,
    string Nome,
    bool Ativa,
    DateTime DataCriacao,
    DateTime? DataDesativacao,
    IReadOnlyList<CestaItemHistoricoDto> Itens
);

public sealed record CestaItemHistoricoDto(string Ticker, decimal Percentual);
