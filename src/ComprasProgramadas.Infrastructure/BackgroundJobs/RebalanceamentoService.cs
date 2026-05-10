using ComprasProgramadas.Application.Rebalanceamento.Services;
using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Fiscal;
using ComprasProgramadas.Domain.Ordens;
using Microsoft.Extensions.Logging;

namespace ComprasProgramadas.Infrastructure.BackgroundJobs;

public sealed class RebalanceamentoService : IRebalanceamentoService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly IOrdemRepository _ordemRepository;
    private readonly IEventoIRRepository _eventoIRRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<RebalanceamentoService> _logger;

    private const decimal LimiteIsencaoIR = 20_000m;
    private const string TopicoIR = "ir-dedo-duro";
    private const decimal ToleranciaDesvio = 5m;

    public RebalanceamentoService(
        IClienteRepository clienteRepository,
        ICustodiaRepository custodiaRepository,
        ICotacaoRepository cotacaoRepository,
        IOrdemRepository ordemRepository,
        IEventoIRRepository eventoIRRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork uow,
        ILogger<RebalanceamentoService> logger)
    {
        _clienteRepository = clienteRepository;
        _custodiaRepository = custodiaRepository;
        _cotacaoRepository = cotacaoRepository;
        _ordemRepository = ordemRepository;
        _eventoIRRepository = eventoIRRepository;
        _eventPublisher = eventPublisher;
        _uow = uow;
        _logger = logger;
    }

    public async Task ExecutarPorMudancaDeCestaAsync(
        CestaTopFive cestaAnterior,
        CestaTopFive novaCesta,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Rebalanceamento por mudança de cesta iniciado");

        var tickersRemovidos = cestaAnterior.ObterTickersRemovidos(novaCesta);
        var clientes = await _clienteRepository.ObterAtivosAsync(ct);
        var tickers = novaCesta.Itens.Select(i => i.Ticker.Codigo).ToList();
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(
            tickers.Concat(tickersRemovidos), ct);

        foreach (var cliente in clientes)
        {
            await RebalancearClienteAsync(cliente, cestaAnterior, novaCesta, tickersRemovidos, cotacoes, ct);
        }

        _logger.LogInformation("Rebalanceamento concluído para {Count} clientes", clientes.Count);
    }

    public async Task ExecutarPorDesvioDeProportaoAsync(CestaTopFive cestaAtual, CancellationToken ct = default)
    {
        _logger.LogInformation("Rebalanceamento por desvio de proporção iniciado");

        var clientes = await _clienteRepository.ObterAtivosAsync(ct);
        var tickers = cestaAtual.Itens.Select(i => i.Ticker.Codigo).ToList();
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, ct);

        foreach (var cliente in clientes)
        {
            var custodia = await _custodiaRepository.ObterPorClienteIdAsync(cliente.Id, ct);
            if (custodia is null) continue;

            if (!PrecisaRebalancear(custodia, cestaAtual, cotacoes)) continue;

            await RebalancearClienteAsync(cliente, cestaAtual, cestaAtual, [], cotacoes, ct);
        }
    }

    private bool PrecisaRebalancear(
        CustodiaFilhote custodia,
        CestaTopFive cesta,
        IReadOnlyDictionary<string, Cotacao> cotacoes)
    {
        var posicoes = custodia.Posicoes.Where(p => p.Quantidade > 0).ToList();
        if (!posicoes.Any()) return false;

        var valorTotal = posicoes.Sum(p =>
            cotacoes.TryGetValue(p.Ticker, out var c) ? p.ValorAtual(c.Fechamento) : 0);

        if (valorTotal == 0) return false;

        foreach (var item in cesta.Itens)
        {
            var posicao = posicoes.FirstOrDefault(p => p.Ticker == item.Ticker.Codigo);
            if (posicao is null) continue;

            if (!cotacoes.TryGetValue(item.Ticker.Codigo, out var cotacao)) continue;

            var composicaoAtual = posicao.ValorAtual(cotacao.Fechamento) / valorTotal * 100;
            var desvio = Math.Abs(composicaoAtual - item.Percentual.Valor);

            if (desvio >= ToleranciaDesvio) return true;
        }

        return false;
    }

    private async Task RebalancearClienteAsync(
        Cliente cliente,
        CestaTopFive cestaAnterior,
        CestaTopFive novaCesta,
        IReadOnlyList<string> tickersRemovidos,
        IReadOnlyDictionary<string, Cotacao> cotacoes,
        CancellationToken ct)
    {
        var custodia = await _custodiaRepository.ObterPorClienteIdAsync(cliente.Id, ct);
        if (custodia is null) return;

        decimal valorObtidoVendas = 0;
        decimal lucroLiquidoVendas = 0;

        foreach (var ticker in tickersRemovidos)
        {
            var posicao = custodia.ObterPosicao(ticker);
            if (posicao is null || posicao.Quantidade == 0) continue;

            if (!cotacoes.TryGetValue(ticker, out var cotacao)) continue;

            var valorVenda = posicao.ValorAtual(cotacao.Fechamento);
            var custo = posicao.Quantidade * posicao.PrecoMedio.Valor;
            var lucro = valorVenda - custo;

            valorObtidoVendas += valorVenda;
            lucroLiquidoVendas += lucro;

            custodia.Debitar(ticker, posicao.Quantidade);
        }

        var totalVendasMes = await _ordemRepository.ObterTotalVendasClienteNoMesAsync(
            cliente.Id, DateTime.UtcNow.Year, DateTime.UtcNow.Month, ct);
        totalVendasMes += valorObtidoVendas;

        var eventosIR = new List<EventoIR>();

        if (totalVendasMes > LimiteIsencaoIR && lucroLiquidoVendas > 0)
        {
            var irVenda = EventoIR.CriarVendaMensal(cliente.Id, lucroLiquidoVendas, totalVendasMes);
            eventosIR.Add(irVenda);
            valorObtidoVendas -= irVenda.ValorIR;
        }

        if (valorObtidoVendas > 0)
        {
            foreach (var item in novaCesta.Itens)
            {
                if (!cotacoes.TryGetValue(item.Ticker.Codigo, out var cotacao)) continue;

                var valorParaAtivo = valorObtidoVendas * (item.Percentual.Valor / 100m);
                var quantidade = (int)(valorParaAtivo / cotacao.Fechamento);

                if (quantidade <= 0) continue;

                custodia.Creditar(item.Ticker.Codigo, quantidade, cotacao.Fechamento);
            }
        }

        await _custodiaRepository.AtualizarFilhoteAsync(custodia, ct);

        if (eventosIR.Any())
            await _eventoIRRepository.AdicionarRangeAsync(eventosIR, ct);

        await _uow.CommitAsync(ct);

        foreach (var evento in eventosIR)
        {
            try
            {
                await _eventPublisher.PublicarAsync(TopicoIR, new
                {
                    eventoId = evento.Id,
                    clienteId = evento.ClienteId,
                    tipo = evento.Tipo.ToString(),
                    ticker = evento.Ticker,
                    valorBase = evento.ValorBase,
                    valorIR = evento.ValorIR,
                    dataEvento = evento.DataEvento
                }, ct);
                evento.MarcarComoPublicado();
                await _eventoIRRepository.AtualizarAsync(evento, ct);
                await _uow.CommitAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao publicar IR do rebalanceamento no Kafka");
            }
        }
    }
}
