using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Ordens;

public enum StatusOrdem { Pendente, Executada, Cancelada }

public sealed class OrdemCompra : AggregateRoot
{
    public const int TamanhoLotePadrao = 100;

    private readonly List<ItemOrdem> _itens = [];

    public DateOnly DataReferencia { get; private set; }
    public DateTime DataExecucao { get; private set; }
    public StatusOrdem Status { get; private set; }
    public decimal ValorConsolidado { get; private set; }
    public IReadOnlyList<ItemOrdem> Itens => _itens.AsReadOnly();

    private OrdemCompra() : base() { }

    public static OrdemCompra Criar(DateOnly dataReferencia, decimal valorConsolidado)
        => new()
        {
            DataReferencia = dataReferencia,
            DataExecucao = DateTime.UtcNow,
            Status = StatusOrdem.Executada,
            ValorConsolidado = valorConsolidado
        };

    public void AdicionarCompra(string ticker, int quantidadeTotal, decimal preco)
    {
        if (quantidadeTotal <= 0) return;

        var lotePadrao = (quantidadeTotal / TamanhoLotePadrao) * TamanhoLotePadrao;
        var fracionario = quantidadeTotal % TamanhoLotePadrao;

        if (lotePadrao > 0)
            _itens.Add(new ItemOrdem(Id, ticker, TipoMercado.LotePadrao, lotePadrao, preco));

        if (fracionario > 0)
            _itens.Add(new ItemOrdem(Id, $"{ticker}F", TipoMercado.Fracionario, fracionario, preco));
    }

    public decimal ValorTotal => _itens.Sum(i => i.ValorTotal);
}
