using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using MediatR;

namespace ComprasProgramadas.Application.Admin.Queries.ConsultarCustodiaMaster;

public sealed class ConsultarCustodiaMasterHandler : IRequestHandler<ConsultarCustodiaMasterQuery, ConsultarCustodiaMasterResponse>
{
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;

    public ConsultarCustodiaMasterHandler(ICustodiaRepository custodiaRepository, ICotacaoRepository cotacaoRepository)
    {
        _custodiaRepository = custodiaRepository;
        _cotacaoRepository = cotacaoRepository;
    }

    public async Task<ConsultarCustodiaMasterResponse> Handle(ConsultarCustodiaMasterQuery request, CancellationToken cancellationToken)
    {
        var master = await _custodiaRepository.ObterMasterAsync(cancellationToken);
        var posicoesComSaldo = master.Posicoes.Where(p => p.Quantidade > 0).ToList();

        var tickers = posicoesComSaldo.Select(p => p.Ticker);
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, cancellationToken);

        var posicoesDtos = posicoesComSaldo.Select(p =>
        {
            cotacoes.TryGetValue(p.Ticker, out var cotacao);
            var valorAtual = cotacao is not null ? p.ValorAtual(cotacao.Fechamento) : 0;
            return new PosicaoMasterDto(
                p.Ticker,
                p.Quantidade,
                Math.Round(p.PrecoMedio.Valor, 2),
                Math.Round(valorAtual, 2),
                $"Resíduo custódia master");
        }).ToList();

        var valorTotal = posicoesDtos.Sum(p => p.ValorAtual);

        return new ConsultarCustodiaMasterResponse(
            new ContaMasterDto(master.Id, master.NumeroConta, "MASTER"),
            posicoesDtos,
            Math.Round(valorTotal, 2));
    }
}
