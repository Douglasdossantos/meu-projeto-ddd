using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Ordens;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Clientes.Queries.ConsultarRentabilidade;

public sealed class ConsultarRentabilidadeHandler : IRequestHandler<ConsultarRentabilidadeQuery, ConsultarRentabilidadeResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly IOrdemRepository _ordemRepository;

    public ConsultarRentabilidadeHandler(
        IClienteRepository clienteRepository,
        ICustodiaRepository custodiaRepository,
        ICotacaoRepository cotacaoRepository,
        IOrdemRepository ordemRepository)
    {
        _clienteRepository = clienteRepository;
        _custodiaRepository = custodiaRepository;
        _cotacaoRepository = cotacaoRepository;
        _ordemRepository = ordemRepository;
    }

    public async Task<ConsultarRentabilidadeResponse> Handle(ConsultarRentabilidadeQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var custodia = await _custodiaRepository.ObterPorClienteIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Custódia não encontrada.", "CUSTODIA_NAO_ENCONTRADA");

        var distribuicoes = await _ordemRepository.ObterDistribuicoesPorClienteAsync(request.ClienteId, cancellationToken);

        var tickers = custodia.Posicoes.Where(p => p.Quantidade > 0).Select(p => p.Ticker);
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, cancellationToken);

        decimal valorAtualTotal = custodia.Posicoes
            .Where(p => p.Quantidade > 0)
            .Sum(p => cotacoes.TryGetValue(p.Ticker, out var c) ? p.ValorAtual(c.Fechamento) : 0);

        decimal custoTotal = custodia.Posicoes.Sum(p => p.Quantidade * p.PrecoMedio.Valor);
        decimal plTotal = valorAtualTotal - custoTotal;
        decimal rentabilidade = custoTotal == 0 ? 0 : plTotal / custoTotal * 100;

        var historicoAportes = distribuicoes
            .OrderBy(d => d.DataDistribuicao)
            .Select((d, i) => new HistoricoAporteDto(
                DateOnly.FromDateTime(d.DataDistribuicao),
                d.ValorAporte,
                $"{(i % 3) + 1}/3"))
            .ToList();

        var evolucao = distribuicoes
            .GroupBy(d => DateOnly.FromDateTime(d.DataDistribuicao))
            .OrderBy(g => g.Key)
            .Select(g => new EvolucaoCarteiraDto(
                g.Key,
                Math.Round(valorAtualTotal, 2),
                Math.Round(custoTotal, 2),
                Math.Round(rentabilidade, 2)))
            .ToList();

        return new ConsultarRentabilidadeResponse(
            cliente.Id,
            cliente.Nome,
            DateTime.UtcNow,
            new RentabilidadeDto(
                Math.Round(custoTotal, 2),
                Math.Round(valorAtualTotal, 2),
                Math.Round(plTotal, 2),
                Math.Round(rentabilidade, 2)),
            historicoAportes,
            evolucao);
    }
}
