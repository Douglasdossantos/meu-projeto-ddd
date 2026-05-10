using MediatR;

namespace ComprasProgramadas.Application.Admin.Queries.ConsultarCustodiaMaster;

public sealed record ConsultarCustodiaMasterQuery : IRequest<ConsultarCustodiaMasterResponse>;

public sealed record ConsultarCustodiaMasterResponse(
    ContaMasterDto ContaMaster,
    IReadOnlyList<PosicaoMasterDto> Custodia,
    decimal ValorTotalResiduo
);

public sealed record ContaMasterDto(Guid Id, string NumeroConta, string Tipo);

public sealed record PosicaoMasterDto(
    string Ticker,
    int Quantidade,
    decimal PrecoMedio,
    decimal ValorAtual,
    string Origem
);
