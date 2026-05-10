using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Ordens;

public sealed class Distribuicao : AggregateRoot
{
    private readonly List<ItemDistribuicao> _itens = [];

    public Guid OrdemCompraId { get; private set; }
    public Guid ClienteId { get; private set; }
    public decimal ValorAporte { get; private set; }
    public DateTime DataDistribuicao { get; private set; }
    public decimal ValorIRDedoDuro { get; private set; }
    public IReadOnlyList<ItemDistribuicao> Itens => _itens.AsReadOnly();

    public decimal ValorTotalOperacao => _itens.Sum(i => i.ValorOperacao);

    private Distribuicao() : base() { }

    public static Distribuicao Criar(Guid ordemCompraId, Guid clienteId, decimal valorAporte)
    {
        var distribuicao = new Distribuicao
        {
            OrdemCompraId = ordemCompraId,
            ClienteId = clienteId,
            ValorAporte = valorAporte,
            DataDistribuicao = DateTime.UtcNow
        };
        return distribuicao;
    }

    public void AdicionarItem(string ticker, int quantidade, decimal preco)
        => _itens.Add(new ItemDistribuicao(Id, ticker, quantidade, preco));

    public void CalcularIRDedoDuro()
    {
        ValorIRDedoDuro = Math.Round(ValorTotalOperacao * 0.00005m, 2);
    }
}
