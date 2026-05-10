using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Custodias;

public sealed class CustodiaFilhote : AggregateRoot
{
    private readonly List<PosicaoAtivo> _posicoes = [];

    public Guid ClienteId { get; private set; }
    public IReadOnlyList<PosicaoAtivo> Posicoes => _posicoes.AsReadOnly();

    private CustodiaFilhote() : base() { }

    public static CustodiaFilhote Criar(Guid clienteId)
        => new() { ClienteId = clienteId };

    public void Creditar(string ticker, int quantidade, decimal preco)
    {
        var posicao = ObterOuCriarPosicao(ticker);
        posicao.Creditar(quantidade, preco);
    }

    public void Debitar(string ticker, int quantidade)
    {
        var posicao = _posicoes.FirstOrDefault(p => p.Ticker == ticker)
            ?? throw new DomainException(
                $"Ativo {ticker} não encontrado na custódia.",
                "ATIVO_NAO_ENCONTRADO");

        posicao.Debitar(quantidade);
    }

    public PosicaoAtivo? ObterPosicao(string ticker)
        => _posicoes.FirstOrDefault(p => p.Ticker == ticker);

    public int ObterQuantidade(string ticker)
        => _posicoes.FirstOrDefault(p => p.Ticker == ticker)?.Quantidade ?? 0;

    private PosicaoAtivo ObterOuCriarPosicao(string ticker)
    {
        var posicao = _posicoes.FirstOrDefault(p => p.Ticker == ticker);
        if (posicao is null)
        {
            posicao = new PosicaoAtivo(Id, ticker);
            _posicoes.Add(posicao);
        }
        return posicao;
    }
}
