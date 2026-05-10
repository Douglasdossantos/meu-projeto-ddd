using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Custodias.ValueObjects;

public sealed class PrecoMedio : ValueObject
{
    public decimal Valor { get; }

    private PrecoMedio(decimal valor) => Valor = valor;

    public static PrecoMedio Zero() => new(0m);

    public static PrecoMedio Criar(decimal valor)
    {
        if (valor < 0)
            throw new DomainException("Preço médio não pode ser negativo.", "PRECO_MEDIO_INVALIDO");

        return new PrecoMedio(Math.Round(valor, 6));
    }

    public PrecoMedio Recalcular(int quantidadeAnterior, int quantidadeNova, decimal precoNova)
    {
        if (quantidadeAnterior == 0 && quantidadeNova == 0)
            return Zero();

        var total = quantidadeAnterior + quantidadeNova;
        var novoPreco = (quantidadeAnterior * Valor + quantidadeNova * precoNova) / total;
        return new PrecoMedio(Math.Round(novoPreco, 6));
    }

    public override string ToString() => Valor.ToString("C6");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valor;
    }
}
