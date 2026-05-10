using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Custodias;

public sealed class CustodiaMaster : AggregateRoot
{
    private readonly List<PosicaoAtivo> _posicoes = [];

    public string NumeroConta { get; private set; }
    public IReadOnlyList<PosicaoAtivo> Posicoes => _posicoes.AsReadOnly();

    private CustodiaMaster() : base() { NumeroConta = string.Empty; }

    public static CustodiaMaster Criar() => new() { NumeroConta = "MST-000001" };

    public void Creditar(string ticker, int quantidade, decimal preco)
    {
        var posicao = ObterOuCriarPosicao(ticker);
        posicao.Creditar(quantidade, preco);
    }

    public void Debitar(string ticker, int quantidade)
    {
        var posicao = _posicoes.FirstOrDefault(p => p.Ticker == ticker)
            ?? throw new DomainException(
                $"Ativo {ticker} não encontrado na custódia master.",
                "ATIVO_NAO_ENCONTRADO_MASTER");

        posicao.Debitar(quantidade);
    }

    public int ObterQuantidade(string ticker)
        => _posicoes.FirstOrDefault(p => p.Ticker == ticker)?.Quantidade ?? 0;

    public PosicaoAtivo? ObterPosicao(string ticker)
        => _posicoes.FirstOrDefault(p => p.Ticker == ticker);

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
