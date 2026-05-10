using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes.ValueObjects;

public sealed class ValorMensal : ValueObject
{
    public const decimal Minimo = 100m;

    public decimal Valor { get; }

    private ValorMensal(decimal valor) => Valor = valor;

    public static ValorMensal Criar(decimal valor)
    {
        if (valor < Minimo)
            throw new DomainException(
                $"O valor mensal mínimo é de R$ {Minimo:N2}.",
                "VALOR_MENSAL_INVALIDO");

        return new ValorMensal(valor);
    }

    public decimal Parcela => Math.Round(Valor / 3, 2, MidpointRounding.ToZero);

    public override string ToString() => Valor.ToString("C2");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valor;
    }
}
