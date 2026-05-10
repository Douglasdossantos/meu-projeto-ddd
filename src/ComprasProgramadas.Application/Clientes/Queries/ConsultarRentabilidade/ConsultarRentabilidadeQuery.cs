using MediatR;

namespace ComprasProgramadas.Application.Clientes.Queries.ConsultarRentabilidade;

public sealed record ConsultarRentabilidadeQuery(Guid ClienteId) : IRequest<ConsultarRentabilidadeResponse>;

public sealed record ConsultarRentabilidadeResponse(
    Guid ClienteId,
    string Nome,
    DateTime DataConsulta,
    RentabilidadeDto Rentabilidade,
    IReadOnlyList<HistoricoAporteDto> HistoricoAportes,
    IReadOnlyList<EvolucaoCarteiraDto> EvolucaoCarteira
);

public sealed record RentabilidadeDto(
    decimal ValorTotalInvestido,
    decimal ValorAtualCarteira,
    decimal PlTotal,
    decimal RentabilidadePercentual
);

public sealed record HistoricoAporteDto(
    DateOnly Data,
    decimal Valor,
    string Parcela
);

public sealed record EvolucaoCarteiraDto(
    DateOnly Data,
    decimal ValorCarteira,
    decimal ValorInvestido,
    decimal Rentabilidade
);
