using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Ordens;

public enum TipoMercado { LotePadrao, Fracionario }

public sealed class ItemOrdem : Entity
{
    public Guid OrdemCompraId { get; private set; }
    public string Ticker { get; private set; }
    public TipoMercado TipoMercado { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal ValorTotal => Quantidade * PrecoUnitario;

    private ItemOrdem() : base() { Ticker = string.Empty; }

    internal ItemOrdem(Guid ordemId, string ticker, TipoMercado tipo, int quantidade, decimal preco) : base()
    {
        OrdemCompraId = ordemId;
        Ticker = ticker;
        TipoMercado = tipo;
        Quantidade = quantidade;
        PrecoUnitario = preco;
    }
}
