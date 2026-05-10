using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Cestas.ValueObjects;

public sealed class Percentual : ValueObject
{
    public decimal Valor { get; }

    private Percentual(decimal valor) => Valor = valor;

    public static Percentual Criar(decimal valor)
    {
        if (valor <= 0 || valor > 100)
            throw new DomainException(
                "Percentual deve estar entre 0,01% e 100%.",
                "PERCENTUAL_INVALIDO");

        return new Percentual(Math.Round(valor, 2));
    }

    public override string ToString() => $"{Valor:N2}%";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valor;
    }
}
