using ComprasProgramadas.Domain.Cestas;
using MediatR;

namespace ComprasProgramadas.Application.Cestas.Queries.ObterHistoricoCestas;

public sealed class ObterHistoricoCestasHandler : IRequestHandler<ObterHistoricoCestasQuery, ObterHistoricoCestasResponse>
{
    private readonly ICestaRepository _cestaRepository;

    public ObterHistoricoCestasHandler(ICestaRepository cestaRepository) => _cestaRepository = cestaRepository;

    public async Task<ObterHistoricoCestasResponse> Handle(ObterHistoricoCestasQuery request, CancellationToken cancellationToken)
    {
        var cestas = await _cestaRepository.ObterHistoricoAsync(cancellationToken);

        var dtos = cestas.Select(c => new CestaHistoricoDto(
            c.Id,
            c.Nome,
            c.Ativa,
            c.DataCriacao,
            c.DataDesativacao,
            c.Itens.Select(i => new CestaItemHistoricoDto(i.Ticker.Codigo, i.Percentual.Valor)).ToList()
        )).ToList();

        return new ObterHistoricoCestasResponse(dtos);
    }
}
