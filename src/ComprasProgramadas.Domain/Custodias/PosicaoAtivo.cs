using ComprasProgramadas.Domain.Custodias.ValueObjects;
using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Custodias;

public sealed class PosicaoAtivo : Entity
{
    public Guid CustodiaId { get; private set; }
    public string Ticker { get; private set; }
    public int Quantidade { get; private set; }
    public PrecoMedio PrecoMedio { get; private set; }
    public DateTime UltimaAtualizacao { get; private set; }

    private PosicaoAtivo() : base() { Ticker = string.Empty; PrecoMedio = null!; }

    internal PosicaoAtivo(Guid custodiaId, string ticker) : base()
    {
        CustodiaId = custodiaId;
        Ticker = ticker;
        Quantidade = 0;
        PrecoMedio = PrecoMedio.Zero();
        UltimaAtualizacao = DateTime.UtcNow;
    }

    internal void Creditar(int quantidade, decimal preco)
    {
        if (quantidade <= 0)
            throw new DomainException("Quantidade para crédito deve ser positiva.", "QUANTIDADE_INVALIDA");

        PrecoMedio = PrecoMedio.Recalcular(Quantidade, quantidade, preco);
        Quantidade += quantidade;
        UltimaAtualizacao = DateTime.UtcNow;
    }

    internal void Debitar(int quantidade)
    {
        if (quantidade <= 0)
            throw new DomainException("Quantidade para débito deve ser positiva.", "QUANTIDADE_INVALIDA");

        if (quantidade > Quantidade)
            throw new DomainException(
                $"Saldo insuficiente para débito de {quantidade} unidades de {Ticker}. Saldo atual: {Quantidade}.",
                "SALDO_INSUFICIENTE");

        Quantidade -= quantidade;
        UltimaAtualizacao = DateTime.UtcNow;
    }

    public decimal ValorAtual(decimal cotacaoAtual) => Quantidade * cotacaoAtual;

    public decimal PL(decimal cotacaoAtual) => (cotacaoAtual - PrecoMedio.Valor) * Quantidade;

    public decimal PLPercentual(decimal cotacaoAtual)
        => PrecoMedio.Valor == 0 ? 0 : (cotacaoAtual - PrecoMedio.Valor) / PrecoMedio.Valor * 100;
}
