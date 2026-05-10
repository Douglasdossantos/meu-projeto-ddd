using ComprasProgramadas.Application.Motor.Commands.ExecutarCompra;
using ComprasProgramadas.Application.Motor.Services;
using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Fiscal;
using ComprasProgramadas.Domain.Ordens;
using ComprasProgramadas.Domain.Shared;
using Microsoft.Extensions.Logging;

namespace ComprasProgramadas.Infrastructure.BackgroundJobs;

public sealed class MotorCompraService : IMotorCompraService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICestaRepository _cestaRepository;
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly IOrdemRepository _ordemRepository;
    private readonly IEventoIRRepository _eventoIRRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<MotorCompraService> _logger;

    private const string TopicoIR = "ir-dedo-duro";

    public MotorCompraService(
        IClienteRepository clienteRepository,
        ICestaRepository cestaRepository,
        ICotacaoRepository cotacaoRepository,
        ICustodiaRepository custodiaRepository,
        IOrdemRepository ordemRepository,
        IEventoIRRepository eventoIRRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork uow,
        ILogger<MotorCompraService> logger)
    {
        _clienteRepository = clienteRepository;
        _cestaRepository = cestaRepository;
        _cotacaoRepository = cotacaoRepository;
        _custodiaRepository = custodiaRepository;
        _ordemRepository = ordemRepository;
        _eventoIRRepository = eventoIRRepository;
        _eventPublisher = eventPublisher;
        _uow = uow;
        _logger = logger;
    }

    public bool EhDiaDeCompra(DateOnly data)
    {
        if (data.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return false;

        return data.Day >= 5 && data.Day < 15
            || data.Day >= 15 && data.Day < 25
            || data.Day >= 25;
    }

    public async Task<ExecutarCompraResponse> ExecutarAsync(DateOnly dataReferencia, CancellationToken ct = default)
    {
        _logger.LogInformation("Motor de Compra - Iniciando execução para {Data}", dataReferencia);

        if (await _ordemRepository.ExisteParaDataAsync(dataReferencia, ct))
            throw new DomainException(
                $"Compra já foi executada para a data {dataReferencia}.",
                "COMPRA_JA_EXECUTADA");

        var clientes = await _clienteRepository.ObterAtivosAsync(ct);
        if (!clientes.Any())
        {
            _logger.LogWarning("Nenhum cliente ativo encontrado");
            return new ExecutarCompraResponse(DateTime.UtcNow, 0, 0, [], [], [], 0, "Nenhum cliente ativo.");
        }

        var cesta = await _cestaRepository.ObterAtivaAsync(ct)
            ?? throw new DomainException("Nenhuma cesta ativa encontrada.", "CESTA_NAO_ENCONTRADA");

        var aportesPorCliente = clientes.ToDictionary(c => c.Id, c => c.ValorMensal.Parcela);
        var totalConsolidado = aportesPorCliente.Values.Sum();

        var tickers = cesta.Itens.Select(i => i.Ticker.Codigo).ToList();
        var cotacoes = await _cotacaoRepository.ObterUltimasFechamantosPorTickersAsync(tickers, ct);

        if (!cotacoes.Any())
            throw new DomainException(
                "Nenhuma cotação disponível. Importe os arquivos COTAHIST.",
                "COTACAO_NAO_ENCONTRADA");

        var custodiaMaster = await _custodiaRepository.ObterMasterAsync(ct);

        var comprasPorTicker = new Dictionary<string, (int quantidade, decimal preco)>();

        foreach (var item in cesta.Itens)
        {
            if (!cotacoes.TryGetValue(item.Ticker.Codigo, out var cotacao)) continue;

            var valorParaAtivo = totalConsolidado * (item.Percentual.Valor / 100m);
            var quantidadeBruta = (int)(valorParaAtivo / cotacao.Fechamento);

            var saldoMaster = custodiaMaster.ObterQuantidade(item.Ticker.Codigo);
            var quantidadeAComprar = Math.Max(0, quantidadeBruta - saldoMaster);

            comprasPorTicker[item.Ticker.Codigo] = (quantidadeAComprar, cotacao.Fechamento);
        }

        var ordem = OrdemCompra.Criar(dataReferencia, totalConsolidado);
        foreach (var (ticker, (qtd, preco)) in comprasPorTicker)
        {
            if (qtd > 0)
            {
                ordem.AdicionarCompra(ticker, qtd, preco);
                custodiaMaster.Creditar(ticker, qtd, preco);
            }
        }

        await _ordemRepository.AdicionarOrdemAsync(ordem, ct);
        await _custodiaRepository.AtualizarMasterAsync(custodiaMaster, ct);
        await _uow.CommitAsync(ct);

        var distribuicoesDtos = new List<DistribuicaoClienteDto>();
        int totalEventosIR = 0;

        foreach (var cliente in clientes)
        {
            var aporte = aportesPorCliente[cliente.Id];
            var proporcao = totalConsolidado == 0 ? 0 : aporte / totalConsolidado;

            var custodia = await _custodiaRepository.ObterPorClienteIdAsync(cliente.Id, ct);
            if (custodia is null) continue;

            var distribuicao = Distribuicao.Criar(ordem.Id, cliente.Id, aporte);
            var ativosDistribuicao = new List<AtivoDistribuicaoDto>();
            var eventosIR = new List<EventoIR>();

            foreach (var (ticker, (qtdTotal, preco)) in comprasPorTicker)
            {
                var qtdCliente = (int)(qtdTotal * proporcao);

                if (qtdCliente <= 0) continue;

                custodia.Creditar(ticker, qtdCliente, preco);
                distribuicao.AdicionarItem(ticker, qtdCliente, preco);
                ativosDistribuicao.Add(new AtivoDistribuicaoDto(ticker, qtdCliente));

                var irDedoDuro = EventoIR.CriarDedoDuro(
                    cliente.Id, ticker,
                    qtdCliente * preco,
                    distribuicao.Id);
                eventosIR.Add(irDedoDuro);
            }

            foreach (var itemDist in distribuicao.Itens)
            {
                try { custodiaMaster.Debitar(itemDist.Ticker, itemDist.Quantidade); }
                catch { }
            }

            distribuicao.CalcularIRDedoDuro();

            await _custodiaRepository.AtualizarFilhoteAsync(custodia, ct);
            await _ordemRepository.AdicionarDistribuicaoAsync(distribuicao, ct);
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
                    totalEventosIR++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Falha ao publicar IR no Kafka para cliente {ClienteId}", cliente.Id);
                }
            }

            await _uow.CommitAsync(ct);

            distribuicoesDtos.Add(new DistribuicaoClienteDto(
                cliente.Id,
                cliente.Nome,
                aporte,
                ativosDistribuicao));
        }

        await _custodiaRepository.AtualizarMasterAsync(custodiaMaster, ct);
        await _uow.CommitAsync(ct);

        var ordensDto = comprasPorTicker.Where(kv => kv.Value.quantidade > 0).Select(kv =>
        {
            var (qtd, preco) = kv.Value;
            var detalhes = new List<DetalheOrdemDto>();
            var lote = (qtd / 100) * 100;
            var frac = qtd % 100;
            if (lote > 0) detalhes.Add(new DetalheOrdemDto("LOTE_PADRAO", kv.Key, lote));
            if (frac > 0) detalhes.Add(new DetalheOrdemDto("FRACIONARIO", $"{kv.Key}F", frac));
            return new OrdemCompraDto(kv.Key, qtd, detalhes, preco, Math.Round(qtd * preco, 2));
        }).ToList();

        var residuos = custodiaMaster.Posicoes
            .Where(p => p.Quantidade > 0)
            .Select(p => new ResiduoDto(p.Ticker, p.Quantidade))
            .ToList();

        _logger.LogInformation("Motor de Compra concluído - {Clientes} clientes, {IR} eventos IR", clientes.Count, totalEventosIR);

        return new ExecutarCompraResponse(
            DateTime.UtcNow,
            clientes.Count,
            Math.Round(totalConsolidado, 2),
            ordensDto,
            distribuicoesDtos,
            residuos,
            totalEventosIR,
            $"Compra programada executada com sucesso para {clientes.Count} clientes.");
    }
}
