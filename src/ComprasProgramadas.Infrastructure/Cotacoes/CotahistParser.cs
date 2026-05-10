using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Cotacoes;
using Microsoft.Extensions.Logging;

namespace ComprasProgramadas.Infrastructure.Cotacoes;

public sealed class CotahistParser : ICotahistService
{
    private readonly ICotacaoRepository _cotacaoRepository;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CotahistParser> _logger;
    private readonly string _pastaBase;

    public CotahistParser(
        ICotacaoRepository cotacaoRepository,
        IUnitOfWork uow,
        ILogger<CotahistParser> logger,
        string pastaBase = "cotacoes")
    {
        _cotacaoRepository = cotacaoRepository;
        _uow = uow;
        _logger = logger;
        _pastaBase = pastaBase;
    }

    public async Task ImportarArquivoAsync(string caminhoArquivo, CancellationToken ct = default)
    {
        if (!File.Exists(caminhoArquivo))
            throw new FileNotFoundException($"Arquivo COTAHIST não encontrado: {caminhoArquivo}");

        _logger.LogInformation("Importando COTAHIST: {Arquivo}", caminhoArquivo);

        var cotacoes = new List<Cotacao>();

        await foreach (var linha in File.ReadLinesAsync(caminhoArquivo, ct))
        {
            if (linha.Length < 245) continue;

            var tipoRegistro = linha[..2];
            if (tipoRegistro != "01") continue;

            try
            {
                var cotacao = ParseLinha(linha);
                if (cotacao is not null)
                    cotacoes.Add(cotacao);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Erro ao parsear linha do COTAHIST");
            }
        }

        await _cotacaoRepository.SalvarAsync(cotacoes, ct);
        await _uow.CommitAsync(ct);

        _logger.LogInformation("Importados {Total} registros do COTAHIST", cotacoes.Count);
    }

    public async Task ImportarUltimoDisponivel(CancellationToken ct = default)
    {
        if (!Directory.Exists(_pastaBase))
        {
            _logger.LogWarning("Pasta de cotações não encontrada: {Pasta}", _pastaBase);
            return;
        }

        var arquivos = Directory.GetFiles(_pastaBase, "COTAHIST_D*.TXT")
            .OrderByDescending(f => f)
            .ToList();

        if (!arquivos.Any())
        {
            _logger.LogWarning("Nenhum arquivo COTAHIST encontrado em: {Pasta}", _pastaBase);
            return;
        }

        await ImportarArquivoAsync(arquivos[0], ct);
    }

    private static Cotacao? ParseLinha(string linha)
    {
        var tipoMercado = linha[24..27].Trim();
        if (tipoMercado != "010" && tipoMercado != "012") return null;

        var ticker = linha[12..24].Trim();
        if (string.IsNullOrWhiteSpace(ticker)) return null;

        var dataStr = linha[2..10];
        if (!DateOnly.TryParseExact(dataStr, "yyyyMMdd", out var dataPregao))
            return null;

        if (!TryParsePreco(linha[108..121], out var abertura)) return null;
        if (!TryParsePreco(linha[121..134], out var maximo)) return null;
        if (!TryParsePreco(linha[134..147], out var minimo)) return null;
        if (!TryParsePreco(linha[147..160], out var fechamento)) return null;
        if (!long.TryParse(linha[170..188].Trim(), out var volume)) volume = 0;

        if (fechamento <= 0) return null;

        return Cotacao.Criar(ticker, dataPregao, abertura, fechamento, maximo, minimo, volume);
    }

    private static bool TryParsePreco(string raw, out decimal valor)
    {
        valor = 0;
        if (!long.TryParse(raw.Trim(), out var inteiro)) return false;
        valor = inteiro / 100m;
        return valor > 0;
    }
}
