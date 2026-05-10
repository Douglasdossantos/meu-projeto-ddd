using MediatR;

namespace ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;

public sealed record CadastrarCestaCommand(
    string Nome,
    IReadOnlyList<CestaItemDto> Itens
) : IRequest<CadastrarCestaResponse>;

public sealed record CestaItemDto(string Ticker, decimal Percentual);

public sealed record CadastrarCestaResponse(
    Guid CestaId,
    string Nome,
    bool Ativa,
    DateTime DataCriacao,
    IReadOnlyList<CestaItemDto> Itens,
    CestaAnteriorDto? CestaAnteriorDesativada,
    bool RebalanceamentoDisparado,
    IReadOnlyList<string>? AtivosRemovidos,
    IReadOnlyList<string>? AtivosAdicionados,
    string Mensagem
);

public sealed record CestaAnteriorDto(Guid CestaId, string Nome, DateTime DataDesativacao);
