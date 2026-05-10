using ComprasProgramadas.Domain.Cestas.ValueObjects;
using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Cestas;

public sealed class CestaItem : Entity
{
    public Guid CestaTopFiveId { get; private set; }
    public Ticker Ticker { get; private set; }
    public Percentual Percentual { get; private set; }

    private CestaItem() : base() { Ticker = null!; Percentual = null!; }

    internal CestaItem(Guid cestaId, Ticker ticker, Percentual percentual) : base()
    {
        CestaTopFiveId = cestaId;
        Ticker = ticker;
        Percentual = percentual;
    }
}
