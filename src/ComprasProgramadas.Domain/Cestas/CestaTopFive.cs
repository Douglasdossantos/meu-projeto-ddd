using ComprasProgramadas.Domain.Cestas.Events;
using ComprasProgramadas.Domain.Cestas.ValueObjects;
using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Cestas;

public sealed class CestaTopFive : AggregateRoot
{
    public const int QuantidadeAtivos = 5;

    private readonly List<CestaItem> _itens = [];

    public string Nome { get; private set; }
    public bool Ativa { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataDesativacao { get; private set; }
    public IReadOnlyList<CestaItem> Itens => _itens.AsReadOnly();

    private CestaTopFive() : base() { Nome = string.Empty; }

    public static CestaTopFive Criar(string nome, IEnumerable<(string ticker, decimal percentual)> itens, Guid? cestaAnteriorId = null)
    {
        var cesta = new CestaTopFive
        {
            Nome = nome.Trim(),
            Ativa = true,
            DataCriacao = DateTime.UtcNow
        };

        var itensList = itens.ToList();

        if (itensList.Count != QuantidadeAtivos)
            throw new DomainException(
                $"A cesta deve conter exatamente {QuantidadeAtivos} ativos. Quantidade informada: {itensList.Count}.",
                "QUANTIDADE_ATIVOS_INVALIDA");

        var soma = itensList.Sum(i => i.percentual);
        if (Math.Abs(soma - 100m) > 0.01m)
            throw new DomainException(
                $"A soma dos percentuais deve ser exatamente 100%. Soma atual: {soma:N2}%.",
                "PERCENTUAIS_INVALIDOS");

        var tickers = itensList.Select(i => i.ticker.Trim().ToUpperInvariant()).ToList();
        if (tickers.Distinct().Count() != QuantidadeAtivos)
            throw new DomainException("A cesta não pode conter tickers duplicados.", "TICKERS_DUPLICADOS");

        foreach (var (ticker, percentual) in itensList)
        {
            cesta._itens.Add(new CestaItem(
                cesta.Id,
                Ticker.Criar(ticker),
                Percentual.Criar(percentual)));
        }

        cesta.RaiseEvent(new CestaCadastradaEvent(cesta.Id, cestaAnteriorId));

        return cesta;
    }

    public void Desativar()
    {
        Ativa = false;
        DataDesativacao = DateTime.UtcNow;
    }

    public IReadOnlyList<string> ObterTickersRemovidos(CestaTopFive novaCesta)
    {
        var tickersAtuais = _itens.Select(i => i.Ticker.Codigo).ToHashSet();
        var tickersNovos = novaCesta.Itens.Select(i => i.Ticker.Codigo).ToHashSet();
        return tickersAtuais.Except(tickersNovos).ToList();
    }

    public IReadOnlyList<string> ObterTickersAdicionados(CestaTopFive novaCesta)
    {
        var tickersAtuais = _itens.Select(i => i.Ticker.Codigo).ToHashSet();
        var tickersNovos = novaCesta.Itens.Select(i => i.Ticker.Codigo).ToHashSet();
        return tickersNovos.Except(tickersAtuais).ToList();
    }
}
