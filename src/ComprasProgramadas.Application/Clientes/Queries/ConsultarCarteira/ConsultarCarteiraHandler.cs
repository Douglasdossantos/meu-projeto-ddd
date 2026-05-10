using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Clientes.Queries.ConsultarCarteira;

public sealed class ConsultarCarteiraHandler : IRequestHandler<ConsultarCarteiraQuery, ConsultarCarteiraResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;

    public ConsultarCarteiraHandler(
        IClienteRepository clienteRepository,
        ICustodiaRepository custodiaRepository,
        ICotacaoRepository cotacaoRepository)
    {
        _clienteRepository = clienteRepository;
        _custodiaRepository = custodiaRepository;
        _cotacaoRepository = cotacaoRepository;
    }

    public async Task<ConsultarCarteiraResponse> Handle(ConsultarCarteiraQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var custodia = await _custodiaRepository.ObterPorClienteIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Custódia não encontrada para o cliente.", "CUSTODIA_NAO_ENCONTRADA");

        var posicoesComQuantidade = custodia.Posicoes.Where(p => p.Quantidade > 0).ToList();

        if (!posicoesComQuantidade.Any())
        {
            return new ConsultarCarteiraResponse(
                cliente.Id, cliente.Nome, cliente.ContaGrafica.NumeroConta,
                DateTime.UtcNow,
                new ResumoCarteiraDto(0, 0, 0, 0),
                []);
        }

        var tickers = posicoesComQuantidade.Select(p => p.Ticker);
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, cancellationToken);

        var ativos = new List<AtivoCarteiraDto>();
        decimal valorAtualTotal = 0;
        decimal custoTotal = 0;

        foreach (var posicao in posicoesComQuantidade)
        {
            if (!cotacoes.TryGetValue(posicao.Ticker, out var cotacao)) continue;

            var valorAtual = posicao.ValorAtual(cotacao.Fechamento);
            var custo = posicao.Quantidade * posicao.PrecoMedio.Valor;
            var pl = posicao.PL(cotacao.Fechamento);
            var plPercentual = posicao.PLPercentual(cotacao.Fechamento);

            valorAtualTotal += valorAtual;
            custoTotal += custo;

            ativos.Add(new AtivoCarteiraDto(
                posicao.Ticker,
                posicao.Quantidade,
                Math.Round(posicao.PrecoMedio.Valor, 2),
                cotacao.Fechamento,
                Math.Round(valorAtual, 2),
                Math.Round(pl, 2),
                Math.Round(plPercentual, 2),
                0));
        }

        var plTotal = valorAtualTotal - custoTotal;
        var rentabilidade = custoTotal == 0 ? 0 : plTotal / custoTotal * 100;

        ativos = ativos.Select(a => a with
        {
            ComposicaoCarteira = valorAtualTotal == 0 ? 0 : Math.Round(a.ValorAtual / valorAtualTotal * 100, 2)
        }).ToList();

        return new ConsultarCarteiraResponse(
            cliente.Id,
            cliente.Nome,
            cliente.ContaGrafica.NumeroConta,
            DateTime.UtcNow,
            new ResumoCarteiraDto(
                Math.Round(custoTotal, 2),
                Math.Round(valorAtualTotal, 2),
                Math.Round(plTotal, 2),
                Math.Round(rentabilidade, 2)),
            ativos);
    }
}
