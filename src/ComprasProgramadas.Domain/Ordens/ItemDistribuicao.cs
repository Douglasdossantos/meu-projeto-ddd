using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Ordens;

public sealed class ItemDistribuicao : Entity
{
    public Guid DistribuicaoId { get; private set; }
    public string Ticker { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }
    public decimal ValorOperacao => Quantidade * PrecoUnitario;

    private ItemDistribuicao() : base() { Ticker = string.Empty; }

    internal ItemDistribuicao(Guid distribuicaoId, string ticker, int quantidade, decimal preco) : base()
    {
        DistribuicaoId = distribuicaoId;
        Ticker = ticker;
        Quantidade = quantidade;
        PrecoUnitario = preco;
    }
}
