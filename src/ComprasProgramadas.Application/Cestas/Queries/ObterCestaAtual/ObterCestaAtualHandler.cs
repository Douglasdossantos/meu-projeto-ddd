using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Cestas.Queries.ObterCestaAtual;

public sealed class ObterCestaAtualHandler : IRequestHandler<ObterCestaAtualQuery, ObterCestaAtualResponse>
{
    private readonly ICestaRepository _cestaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;

    public ObterCestaAtualHandler(ICestaRepository cestaRepository, ICotacaoRepository cotacaoRepository)
    {
        _cestaRepository = cestaRepository;
        _cotacaoRepository = cotacaoRepository;
    }

    public async Task<ObterCestaAtualResponse> Handle(ObterCestaAtualQuery request, CancellationToken cancellationToken)
    {
        var cesta = await _cestaRepository.ObterAtivaAsync(cancellationToken)
            ?? throw new DomainException("Nenhuma cesta ativa encontrada.", "CESTA_NAO_ENCONTRADA");

        var tickers = cesta.Itens.Select(i => i.Ticker.Codigo);
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, cancellationToken);

        var itens = cesta.Itens.Select(i =>
        {
            cotacoes.TryGetValue(i.Ticker.Codigo, out var cotacao);
            return new CestaItemComCotacaoDto(i.Ticker.Codigo, i.Percentual.Valor, cotacao?.Fechamento);
        }).ToList();

        return new ObterCestaAtualResponse(cesta.Id, cesta.Nome, cesta.Ativa, cesta.DataCriacao, itens);
    }
}
