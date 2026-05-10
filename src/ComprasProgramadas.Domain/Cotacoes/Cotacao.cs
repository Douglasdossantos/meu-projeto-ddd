using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Cotacoes;

public sealed class Cotacao : Entity
{
    public string Ticker { get; private set; }
    public DateOnly DataPregao { get; private set; }
    public decimal Abertura { get; private set; }
    public decimal Fechamento { get; private set; }
    public decimal Maximo { get; private set; }
    public decimal Minimo { get; private set; }
    public long Volume { get; private set; }

    private Cotacao() : base() { Ticker = string.Empty; }

    public static Cotacao Criar(
        string ticker,
        DateOnly dataPregao,
        decimal abertura,
        decimal fechamento,
        decimal maximo,
        decimal minimo,
        long volume)
    {
        if (string.IsNullOrWhiteSpace(ticker))
            throw new DomainException("Ticker não pode ser vazio.", "TICKER_INVALIDO");

        if (fechamento <= 0)
            throw new DomainException("Cotação de fechamento deve ser positiva.", "COTACAO_INVALIDA");

        return new Cotacao
        {
            Ticker = ticker.Trim().ToUpperInvariant(),
            DataPregao = dataPregao,
            Abertura = abertura,
            Fechamento = fechamento,
            Maximo = maximo,
            Minimo = minimo,
            Volume = volume
        };
    }
}
